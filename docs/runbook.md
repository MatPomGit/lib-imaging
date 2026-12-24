# Obsługa

1. Zarejestruj neutralne ujęcie w Studio; zachowaj receipt i master PNG.
2. Tools > Imaging > Finish PNG Sequence. Wybierz nasycenie i kontrast albo lokalnie zaimportowany, licencjonowany ONNX przeznaczony do RGB NCHW [0,1]. Wpisz licencję/pochodzenie i ustaw skalę, zgodnie z kontraktem modelu. Najpierw CPU i mała sekwencja; GPUCompute wybieraj po weryfikacji. Nie używaj modeli o nieznanym pochodzeniu.
3. Wybierz Export grade lub Export ONNX result oraz katalog mastera. Wynik otworzy się w odrębnym `finish-*`. Przerwanie między klatkami zachowuje niepełne pliki bez receipt.
4. Porównaj oryginał i pochodną; sprawdź liczbę klatek, rozmiar, FPS, czas/klatkę, VRAM, zachowanie detali, migotanie. Nie używaj pochodnej w finalnym montażu przed odbiorem. Master pozostaje dostępny.

Nie importuj sekwencji do Assets. Modele z prawami pozostają lokalne; nie commituj prywatnych modeli/nagrań. Nie jest to model odszumiania dostarczony z pakietem; skuteczność zależy od konkretnego modelu. [Kontrakt](contracts.md).
