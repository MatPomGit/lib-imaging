using System;
using System.IO;
using UnityEditor;
using Unity.InferenceEngine;
using UnityEngine;

namespace MatPom.Imaging.Editor
{
    public static class NeuralFinishing
    {
        // Explicit SDR display-RGB, top-to-bottom, NCHW float [0,1]. No automatic resize or normalization.
        public static string ExportOnnx(string sourceDirectory, ModelAsset modelAsset, string modelLicense,
            int scale = 1, bool gpu = false, Func<int, int, bool> cancel = null)
        {
            if (!modelAsset || string.IsNullOrWhiteSpace(modelLicense) || (scale != 1 && scale != 2 && scale != 4))
                throw new ArgumentException("Choose a trusted ONNX asset, license and scale (1, 2 or 4).");
            string path = AssetDatabase.GetAssetPath(modelAsset);
            if (!path.StartsWith("Assets/", StringComparison.Ordinal) || !path.EndsWith(".onnx", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Use a locally imported ONNX model in Assets.");
            if (gpu && !SystemInfo.supportsComputeShaders) throw new NotSupportedException("GPU compute is unavailable.");
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(Worker).Assembly);
            if (package == null) throw new InvalidOperationException("Cannot identify installed inference package.");
            var info = new FrameFinishing.FinishInfo
            {
                operation = "onnx-display-rgb-nchw-v1", modelSha256 = FrameFinishing.HashFile(path),
                importedModelHash = AssetDatabase.GetAssetDependencyHash(path).ToString(), modelLicense = modelLicense.Trim(),
                scale = scale, backend = gpu ? "GPUCompute" : "CPU", inferenceVersion = package.version
            };
            var model = ModelLoader.Load(modelAsset);
            if (model.inputs.Count != 1 || model.outputs.Count != 1 || model.inputs[0].dataType != DataType.Float)
                throw new ArgumentException("The image model must have exactly one input and one output.");
            var shape = model.inputs[0].shape;
            if (!shape.isRankDynamic && shape.rank != 4) throw new ArgumentException("Expected a rank-four NCHW input.");
            using var worker = new Worker(model, gpu ? BackendType.GPUCompute : BackendType.CPU);
            return FrameFinishing.Export(sourceDirectory, info, (pixels, width, height) =>
            {
                if (shape.IsStatic() && shape.ToTensorShape() != new TensorShape(1, 3, height, width))
                    throw new InvalidDataException("Source dimensions do not match the fixed model shape.");
                return RunFrame(worker, pixels, width, height, scale);
            }, cancel, () =>
                {
                    if (FrameFinishing.HashFile(path) != info.modelSha256 ||
                        AssetDatabase.GetAssetDependencyHash(path).ToString() != info.importedModelHash)
                        throw new InvalidDataException("Model changed during finishing.");
                });
        }

        public static Color32[] RunFrame(Worker worker, Color32[] pixels, int width, int height, int scale)
        {
            if (worker == null || pixels == null || width < 1 || height < 1 || (long)width * height != pixels.Length ||
                (scale != 1 && scale != 2 && scale != 4) || (long)width * scale > 8192 || (long)height * scale > 8192 ||
                (long)width * height * scale * scale > 33554432L)
                throw new ArgumentException("Invalid input pixels or output dimensions.");
            int n = width * height, outWidth = width * scale, outHeight = height * scale, outN = outWidth * outHeight;
            var values = new float[3 * n];
            // Unity pixel rows start at the bottom, ONNX rows at the top.
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var p = pixels[(height - 1 - y) * width + x];
                int i = y * width + x;
                values[i] = p.r / 255f;
                values[n + i] = p.g / 255f;
                values[2 * n + i] = p.b / 255f;
            }
            using var input = new Tensor<float>(new TensorShape(1, 3, height, width), values);
            worker.Schedule(input);
            var output = worker.PeekOutput() as Tensor<float>; // Worker owns output; do not dispose it.
            if (output == null || output.shape.rank != 4 || output.shape[0] != 1 || output.shape[1] != 3 ||
                output.shape[2] != outHeight || output.shape[3] != outWidth)
                throw new InvalidDataException("Model output must match [1,3,H*scale,W*scale] float32.");
            float[] rgb = output.DownloadToArray(); // Blocking, offline; array is a copy.
            if (rgb.Length != 3 * outN) throw new InvalidDataException("Unexpected tensor length.");
            var result = new Color32[outN];
            for (int y = 0; y < outHeight; y++)
            for (int x = 0; x < outWidth; x++)
            {
                int i = y * outWidth + x;
                byte alpha = pixels[(height - 1 - y / scale) * width + x / scale].a;
                result[(outHeight - 1 - y) * outWidth + x] = new Color32(Byte(rgb[i]), Byte(rgb[outN + i]), Byte(rgb[2 * outN + i]), alpha);
            }
            return result;
        }

        static byte Byte(float value)
        {
            if (float.IsNaN(value) || value < -0.0001f || value > 1.0001f)
                throw new InvalidDataException("Expected finite normalized RGB output in [0,1].");
            return (byte)Mathf.RoundToInt(Mathf.Clamp01(value) * 255f);
        }
    }
}
