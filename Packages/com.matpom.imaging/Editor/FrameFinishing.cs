using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using MatPom.Cinematic.Editor;
using UnityEngine;

namespace MatPom.Imaging.Editor
{
    public static class FrameFinishing
    {
        [Serializable]
        internal sealed class FinishInfo
        {
            public string operation, sourceReceiptSha256, modelSha256, importedModelHash, modelLicense, backend, inferenceVersion;
            public float saturation = 1f, contrast = 1f;
            public int scale = 1;
        }

        internal static string Hash(byte[] bytes)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }

        internal static string HashFile(string path)
        {
            using var sha = SHA256.Create();
            using var stream = File.OpenRead(path);
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }

        public static string ExportGrade(string sourceDirectory, float saturation, float contrast, Func<int, int, bool> cancel = null)
        {
            if (float.IsNaN(saturation) || float.IsNaN(contrast) || saturation < 0f || saturation > 2f || contrast < 0.5f || contrast > 1.5f)
                throw new ArgumentException("Saturation must be 0–2 and contrast 0.5–1.5.");
            var info = new FinishInfo { operation = "display-rgb-grade-v1", saturation = saturation, contrast = contrast };
            return Export(sourceDirectory, info, (pixels, width, height) =>
            {
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Grade(pixels[i], saturation, contrast);
                return pixels;
            }, cancel, null);
        }

        internal static string Export(string sourceDirectory, FinishInfo info, Func<Color32[], int, int, Color32[]> transform,
            Func<int, int, bool> cancel, Action confirmModel)
        {
            if (string.IsNullOrWhiteSpace(sourceDirectory)) throw new ArgumentException("Select a source sequence.");
            string source = Path.GetFullPath(sourceDirectory);
            string receipt = Path.Combine(source, "receipt.json");
            info.sourceReceiptSha256 = HashFile(receipt);
            var input = FrameSequence.ReadVerified(source);
            if (HashFile(receipt) != info.sourceReceiptSha256) throw new InvalidDataException("Receipt changed during verification.");
            int width = checked(input.width * info.scale), height = checked(input.height * info.scale);
            if (width > 8192 || height > 8192 || (long)width * height > 33554432L)
                throw new ArgumentException("Maximum output: 8192 pixels per axis and 32 Mi pixels. Try a smaller render.");
            var parent = new DirectoryInfo(source).Parent ?? throw new ArgumentException("Select a shot directory, not a filesystem root.");
            string destination = Path.Combine(parent.FullName, "finish-" + Guid.NewGuid().ToString("N"));
            if (Directory.Exists(destination)) throw new IOException("Output already exists.");
            string metadata = JsonUtility.ToJson(info, true);
            string fingerprint = Hash(Encoding.UTF8.GetBytes(metadata));
            Directory.CreateDirectory(destination);
            try
            {
                for (int i = 0; i < input.frames; i++)
                {
                    if (cancel?.Invoke(i, input.frames) == true) throw new OperationCanceledException();
                    string name = "frame_" + i.ToString("0000", CultureInfo.InvariantCulture) + ".png";
                    var original = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    Texture2D result = null;
                    try
                    {
                        byte[] bytes = File.ReadAllBytes(Path.Combine(source, name));
                        if (Hash(bytes) != input.hashes[i] || !original.LoadImage(bytes) || original.width != input.width || original.height != input.height)
                            throw new InvalidDataException("Source frame changed: " + name);
                        Color32[] pixels = transform(original.GetPixels32(), input.width, input.height);
                        if (pixels == null || pixels.Length != width * height) throw new InvalidDataException("Invalid output dimensions.");
                        result = new Texture2D(width, height, TextureFormat.RGBA32, false);
                        result.SetPixels32(pixels);
                        result.Apply(false);
                        using var output = new FileStream(Path.Combine(destination, name), FileMode.CreateNew, FileAccess.Write);
                        byte[] encoded = result.EncodeToPNG();
                        output.Write(encoded, 0, encoded.Length);
                    }
                    finally
                    {
                        if (result) UnityEngine.Object.DestroyImmediate(result);
                        UnityEngine.Object.DestroyImmediate(original);
                    }
                }
                confirmModel?.Invoke();
                if (HashFile(receipt) != info.sourceReceiptSha256 || !FrameSequence.Verify(source, input.fingerprint, input.frames, input.width, input.height, input.fps))
                    throw new InvalidDataException("Source changed during finishing.");
                File.WriteAllText(Path.Combine(destination, "finish.json"), metadata);
                FrameSequence.Seal(destination, fingerprint, input.frames, width, height, input.fps);
                return destination;
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { throw new IOException("Finishing incomplete: " + destination, ex); }
        }

        public static bool Verify(string directory)
        {
            try
            {
                var output = FrameSequence.ReadVerified(directory);
                return output.fingerprint == HashFile(Path.Combine(directory, "finish.json"));
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is InvalidDataException || ex is UnauthorizedAccessException) { return false; }
        }

        static Color32 Grade(Color32 px, float saturation, float contrast)
        {
            float luma = 0.2126f * px.r + 0.7152f * px.g + 0.0722f * px.b;
            byte Channel(byte value) => (byte)Mathf.Clamp(Mathf.RoundToInt((luma + (value - luma) * saturation - 127.5f) * contrast + 127.5f), 0, 255);
            return new Color32(Channel(px.r), Channel(px.g), Channel(px.b), px.a);
        }
    }
}
