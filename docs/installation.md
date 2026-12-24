# Instalacja

Unity 6000.7.1f1. W projekcie konsumenta przypnij Git SHA pakietu `com.matpom.cinematic` 0.2.0 i `com.matpom.imaging` w `Packages/manifest.json` przez Git UPM URL z `?path=/Packages/<id>#<SHA>`. Cinematic musi zawierać publiczne `FrameSequence.ReadVerified`. Unity rozwiązuje zależność Sentis `com.unity.ai.inference` 2.4.1 i generuje lockfile. Nie twórz lockfile ręcznie.

Dodaj `com.matpom.imaging` do `testables`; uruchom EditMode. Panel `Tools > Imaging > Finish PNG Sequence`. Pakiet rozwojowy, brak wydania; nie nadpisuj historycznych pinów.
