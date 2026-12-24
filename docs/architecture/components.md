# Komponenty

- `ImagingWindow`: wybór sekwencji, jawna operacja, postęp i anulowanie.
- `FrameFinishing`: grade, wspólna ścieżka weryfikacji, zapisu pochodnej i receipt.
- `NeuralFinishing`: lokalny ONNX, jawna konwersja RGB/NCHW, sprawdzenie wyjścia i pochodzenia modelu.
- `FrameSequence` z lib-cinematic: jedyny właściciel schematu receipt i walidacji klatek.

[API](../contracts.md). Bez kodu Runtime, bez zależności serwerowych i bez zmiany scen.
