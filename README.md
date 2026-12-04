# Strzelnica VR 

**Projekt zaliczeniowy z przedmiotu „Programowanie systemów VR”**  
**Autor:** Jakub Handke  
**Silnik:** Unity 2022.3.50f1  
**Język:** C#  
**Technologie:** XR Interaction Toolkit, TextMeshPro, Universal Render Pipeline (URP)  
**Urządzenie testowe:** Meta Quest 2 (połączenie z komputerem)

## Opis projektu

Strzelnica VR to krótka gra zręcznościowa w wirtualnej rzeczywistości. Gracz chwyta pistolet za pomocą kontrolera VR i zdobywa punkty, celując do trzech ruchomych tarcz. Rozgrywka trwa **20 sekund**, a po jej zakończeniu gracz może wpisać pseudonim przy użyciu klawiatury VR i zapisać rezultat w lokalnej tabeli **TOP 10**.

Scenę umieszczono w zadaszonej strzelnicy z ceglanymi ścianami, drewnianą podłogą, oświetleniem i leśnym otoczeniem.

## Funkcjonalności

* **Sterowanie VR:** chwytanie i obsługa pistoletu za pomocą kontrolerów, interakcje oparte na XR Interaction Toolkit.
* **Strzelanie:** wykrywanie trafień za pomocą `Physics.Raycast`, dźwięk wystrzału, efekt wylotowy oraz znaczniki trafień pozostające na ruchomych tarczach do restartu rundy.
* **Ruchome tarcze:** lewa i prawa poruszają się poziomo, a środkowa pionowo; zróżnicowano parametry ich ruchu.
* **Punktacja:** liczba przyznanych punktów zależy od trafionego obszaru tarczy; aktualny wynik jest wyświetlany w scenie.
* **Runda na czas:** odliczanie 20 sekund rozpoczyna się przy pierwszym strzale; możliwe jest rozpoczęcie kolejnej rundy.
* **Ranking TOP 10:** zapisywanie nicków i wyników, sortowanie malejąco oraz lokalne utrwalanie rekordów z użyciem `PlayerPrefs`.
* **Klawiatura VR:** wpisywanie pseudonimu przyciskami QWERTY obsługiwanymi kontrolerem, usuwanie znaków i zatwierdzenie wyniku (maksymalnie 10 znaków).
* **Otoczenie:** materiały cegły i drewna, oświetlenie, drzewa, skały, dekoracje i plakaty.

## Uruchomienie projektu

1. Pobierz repozytorium (`Code → Download ZIP` lub `git clone`) i rozpakuj je, jeśli jest to ZIP.
2. W **Unity Hub** wybierz **Add project from disk** i wskaż folder zawierający `Assets`, `Packages` oraz `ProjectSettings`.
3. Otwórz projekt w **Unity 2022.3.50f1**. Przy pierwszym uruchomieniu Unity może przez chwilę importować zasoby i instalować pakiety.
4. W panelu **Project** znajdź i otwórz scenę **`ShootingRange`**.
5. Aby przetestować projekt w VR na komputerze, podłącz **Meta Quest 2** i uruchom połączenie z komputerem (Quest Link), z działającym środowiskiem XR/OpenXR zgodnym z konfiguracją urządzenia.
6. Uruchom **Play** w edytorze Unity, chwyć pistolet i rozpocznij strzelanie.

> Projekt był przygotowywany i testowany z goglami Meta Quest 2 podłączonymi do laptopa. Repozytorium zawiera \*\*projekt źródłowy Unity\*\*, a nie gotową samodzielną wersję `.exe` ani aplikację Android `.apk`. Na innych komputerach może być konieczna konfiguracja środowiska VR.

## Najważniejsze skrypty

|Skrypt|Zadanie|
|-|-|
|`GunShooter.cs`|Strzelanie, czas rundy, punkty, efekty trafień i restart|
|`TargetScoring.cs`|Wyznaczanie punktów za trafienie w tarczę|
|`TargetMover.cs`|Ruch tarcz w poziomie lub pionie|
|`LeaderboardManager.cs`|Przechowywanie i zapis rekordów|
|`LeaderboardDisplay.cs`|Wyświetlanie tabeli TOP 10|
|`VRKeyboard.cs`|Obsługa klawiatury VR i wpisywanego nicku|
|`ScoreEntryController.cs`|Powiązanie końca rundy z zapisem i odświeżaniem rankingu|

## Realizacja i wykorzystanie AI

Podczas realizacji projektu przygotowano i skonfigurowano scenę, interakcje VR, mechanikę strzelania, ruch tarcz, interfejs oraz system zapisu wyników. **Przy pisaniu, modyfikowaniu i debugowaniu skryptów C# korzystano ze wsparcia narzędzi sztucznej inteligencji.** Kod oraz działanie poszczególnych funkcji były następnie integrowane i testowane w Unity.

Projekt wykorzystuje również zewnętrzne zasoby, m.in. przykładowe komponenty XR Interaction Toolkit oraz importowane modele i tekstury. Prawa do tych zasobów pozostają przy ich autorach i obowiązują ich odpowiednie licencje.

