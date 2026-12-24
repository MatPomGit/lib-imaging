using System;
using System.IO;
using MatPom.Cinematic.Editor;
using MatPom.Imaging.Editor;
using NUnit.Framework;
using Unity.InferenceEngine;
using UnityEngine;

namespace MatPom.Imaging.Tests
{
    public sealed class ImagingTests
    {
        [Test]
        public void GradeProducesVerifiedDerivativeWithoutMasterChanges()
        {
            string root = Path.Combine(Path.GetTempPath(), "imaging-" + Guid.NewGuid().ToString("N"));
            string source = Path.Combine(root, "original");
            Directory.CreateDirectory(source);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                var red = new Color32(255, 0, 0, 129);
                tex.SetPixels32(new[] { red, red, red, red });
                tex.Apply();
                string frame = Path.Combine(source, "frame_0000.png");
                File.WriteAllBytes(frame, tex.EncodeToPNG());
                FrameSequence.Seal(source, "original", 1, 2, 2, 24);
                byte[] original = File.ReadAllBytes(frame);
                string target = FrameFinishing.ExportGrade(source, 0f, 1f);
                Assert.IsTrue(FrameFinishing.Verify(target));
                Assert.IsTrue(FrameSequence.Verify(source, "original", 1, 2, 2, 24));
                CollectionAssert.AreEqual(original, File.ReadAllBytes(frame));
                Assert.IsTrue(tex.LoadImage(File.ReadAllBytes(Path.Combine(target, "frame_0000.png"))));
                var gray = tex.GetPixels32()[0];
                Assert.AreEqual(gray.r, gray.g);
                Assert.AreEqual(gray.g, gray.b);
                Assert.AreEqual(129, gray.a);
                File.AppendAllText(Path.Combine(target, "finish.json"), "tamper");
                Assert.IsFalse(FrameFinishing.Verify(target));
                Assert.Throws<ArgumentException>(() => FrameFinishing.ExportGrade(source, float.NaN, 1f));
                Assert.Throws<OperationCanceledException>(() => FrameFinishing.ExportGrade(source, 1f, 1f, (i, n) => true));
                Assert.AreEqual(2, Directory.GetFiles(root, "receipt.json", SearchOption.AllDirectories).Length);
                File.WriteAllText(frame, "damaged");
                Assert.Throws<InvalidDataException>(() => FrameFinishing.ExportGrade(source, 0f, 1f));
            }
            finally { UnityEngine.Object.DestroyImmediate(tex); Directory.Delete(root, true); }
        }

        [Test]
        public void CpuIdentityGraphPreservesOrientationChannelsAndAlpha()
        {
            var graph = new FunctionalGraph();
            var input = graph.AddInput<float>(new TensorShape(1, 3, 2, 3));
            var model = graph.Compile(input * 1f);
            using var worker = new Worker(model, BackendType.CPU);
            var pixels = new[] { new Color32(255,0,0,13), new Color32(0,255,0,23), new Color32(0,0,255,33),
                new Color32(5,12,250,43), new Color32(231,20,17,53), new Color32(2,75,125,63) };
            CollectionAssert.AreEqual(pixels, NeuralFinishing.RunFrame(worker, pixels, 3, 2, 1));
            Assert.Throws<InvalidDataException>(() => NeuralFinishing.RunFrame(worker, pixels, 3, 2, 2));
        }

        [Test]
        public void CpuOutOfRangeOutputIsRejected()
        {
            var graph = new FunctionalGraph();
            var input = graph.AddInput<float>(new TensorShape(1, 3, 1, 1));
            var model = graph.Compile(input + 2f);
            using var worker = new Worker(model, BackendType.CPU);
            Assert.Throws<InvalidDataException>(() => NeuralFinishing.RunFrame(worker, new[] { new Color32(250,0,0,255) }, 1, 1, 1));
        }
    }
}
