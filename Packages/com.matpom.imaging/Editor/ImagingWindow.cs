using System;
using MatPom.Cinematic.Editor;
using Unity.InferenceEngine;
using UnityEditor;
using UnityEngine;

namespace MatPom.Imaging.Editor
{
    public sealed class ImagingWindow : EditorWindow
    {
        [SerializeField] float saturation = 1f, contrast = 1f;
        [SerializeField] ModelAsset model;
        [SerializeField] string license = "";
        [SerializeField] int scaleIndex;
        [SerializeField] bool gpu;
        static readonly string[] ScaleLabels = { "1x", "2x", "4x" };
        static readonly int[] Scales = { 1, 2, 4 };

        [MenuItem("Tools/Imaging/Finish PNG Sequence")]
        public static void Open() => GetWindow<ImagingWindow>("Image Finishing");

        void OnGUI()
        {
            using (new EditorGUI.DisabledScope(QueueRunner.Running || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                EditorGUILayout.HelpBox("Select a sealed SDR PNG shot. Every export writes a separate result and receipt.", MessageType.Info);
                EditorGUILayout.LabelField("Color grade", EditorStyles.boldLabel);
                saturation = EditorGUILayout.Slider("Saturation", saturation, 0f, 2f);
                contrast = EditorGUILayout.Slider("Contrast", contrast, 0.5f, 1.5f);
                if (GUILayout.Button("Export grade")) Run(false);
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Local ONNX model (Sentis)", EditorStyles.boldLabel);
                model = (ModelAsset)EditorGUILayout.ObjectField("Model", model, typeof(ModelAsset), false);
                license = EditorGUILayout.TextField("Model license/provenance", license);
                scaleIndex = EditorGUILayout.Popup("Output scale", Mathf.Clamp(scaleIndex, 0, 2), ScaleLabels);
                gpu = EditorGUILayout.Toggle("GPU compute", gpu);
                EditorGUILayout.HelpBox("Only a compatible NCHW RGB [0,1] image-to-image model. Start with a short, small image sequence; no tiling or implicit model conversion.", MessageType.Info);
                using (new EditorGUI.DisabledScope(!model || string.IsNullOrWhiteSpace(license)))
                    if (GUILayout.Button("Export ONNX result")) Run(true);
            }
        }

        void Run(bool neural)
        {
            string source = EditorUtility.OpenFolderPanel("Select a verified shot", QueueRunner.OutputRoot, "");
            if (string.IsNullOrEmpty(source)) return;
            bool Cancel(int index, int count) => EditorUtility.DisplayCancelableProgressBar("Finish PNG sequence", $"Frame {index + 1} of {count}", (float)index / count);
            try
            {
                string result = neural ? NeuralFinishing.ExportOnnx(source, model, license, Scales[scaleIndex], gpu, Cancel) :
                    FrameFinishing.ExportGrade(source, saturation, contrast, Cancel);
                Debug.Log("Verified image sequence: " + result);
                EditorUtility.RevealInFinder(result);
            }
            catch (OperationCanceledException) { Debug.Log("Finishing cancelled; master unchanged."); }
            catch (Exception ex) { Debug.LogException(ex); }
            finally { EditorUtility.ClearProgressBar(); }
        }
    }
}
