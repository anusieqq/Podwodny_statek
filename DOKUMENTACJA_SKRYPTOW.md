# Dokumentacja własnych skryptów

Dokument opisuje wyłącznie siedem własnych plików C# z folderu `Assets/Scripts`. Każdy opis wyjaśnia rolę skryptu, jego główne działanie i najważniejsze ustawienia.

## 1. `SubmarineMovement.cs` — sterowanie okrętem

Odczytuje klawiaturę i porusza okrętem. **Spacja** uruchamia ruch do przodu, **Shift** ruch do tyłu, a przytrzymanie **Ctrl** zwiększa prędkość. **W/S** pochylają dziób, **A/D** lub strzałki zmieniają kierunek, a **Q/E** przechylają kadłub.

Ruch i obrót są liczone z uwzględnieniem czasu klatki, więc ich szybkość nie zależy bezpośrednio od liczby klatek na sekundę. Przed ruchem skrypt sprawdza przeszkody za pomocą collidera okrętu. Jeśli ruch jest zablokowany, okręt nie przesuwa się przez przeszkodę. Rzeczywistą prędkość przekazuje do `SubmarineBubbleEmitter`.

W Inspectorze można zmieniać prędkość, mnożnik przyspieszenia oraz szybkość pochylania, skręcania i przechylania. Skrypt wymaga komponentu `BoxCollider` i `SubmarineBubbleEmitter` na obiekcie okrętu.

## 2. `SubmarineBubbleEmitter.cs` — bąbelki za okrętem

Steruje Particle Systemem `Engine Bubbles`. `SubmarineMovement` informuje go, czy i jak szybko okręt płynie. Gdy okręt stoi albo nie może ruszyć, emisja ustaje. Podczas ruchu cząsteczki są tworzone za silnikiem i wypływają ku górze.

W Inspectorze można ustawić próg ruchu, liczbę bąbelków na sekundę, prędkość odniesienia oraz prędkość unoszenia i ruchu wstecznego. W ustawieniu `Velocity over Lifetime` osie X, Y i Z muszą korzystać z tego samego trybu `MinMaxCurve`; inaczej Unity zgłasza błąd o różnych trybach krzywych prędkości.

## 3. `SubmarineFollowCamera.cs` — kamera za okrętem

Kamera podąża za obiektem wskazanym w polu `Target`. `Follow Offset` określa, gdzie kamera ma być względem okrętu. Przesunięcie obraca się razem z kursem, więc kamera pozostaje za łodzią. `Position Lag` i `Rotation Lag` regulują opóźnienie oraz płynność podążania. Skrypt wykonuje ruch kamery w `LateUpdate`, czyli po aktualizacji ruchu okrętu.

## 4. `SubmarineWaterMotion.cs` — delikatne kołysanie

Dodaje wizualnej części okrętu niewielkie unoszenie, opadanie i przechyły, aby nie wyglądał na nieruchomy w wodzie. Powinien działać na wizualnym elemencie lub pivocie, a nie na głównym obiekcie sterowania i jego colliderze.

`Bob Height` ustawia wysokość kołysania, `Bob Period` czas pełnego cyklu, a `Roll Angle` i `Pitch Angle` maksymalne kąty przechyłu i pochylenia. Ruch jest liczony od zapamiętanej pozycji i rotacji początkowej, więc nie narasta z czasem.

## 5. `MyQuaternion.cs` — własne obliczenia obrotu

To własna struktura danych do opisywania obrotu w przestrzeni 3D. Kwaternion ma cztery składowe: `x`, `y`, `z` i `w`. Wspólnie kodują one jeden obrót — nie są po prostu trzema kątami wokół osi X, Y i Z.

> **Proste wyobrażenie:** kwaternion to specjalny zapis obrotu obiektu. Pozwala płynnie łączyć obroty wokół różnych osi, np. skręt okrętu i jednoczesne pochylenie jego dziobu. Unity również używa kwaternionów — wbudowany typ nazywa się `Quaternion`.

Najważniejsze metody:

- `FromAxisAngle` tworzy obrót wokół wskazanej osi.
- Operator mnożenia łączy dwa obroty; ich kolejność ma znaczenie.
- `Normalized` porządkuje wartości, aby opisywały prawidłowy obrót.
- `Conjugate` zwraca obrót przeciwny dla kwaternionu jednostkowego.
- `RotateVector` obraca wektor, np. kierunek „do przodu”.

Z tego typu korzystają `SubmarineMovement` i `SubmarineFollowCamera`. Nie dodaje się go jako komponentu w Inspectorze.

## 6. `HelpOverlay.cs` — pomoc na ekranie

Wyświetla w Game View panel z opisem sterowania. **H** ukrywa panel lub pokazuje go ponownie. Tekst jest rysowany przez Unity GUI, a nie przez obiekt Canvas. Jeśli zmienią się klawisze w `SubmarineMovement`, tekst pomocy należy zaktualizować również w tym pliku.

## 7. `FishSchoolSwim.cs` — ruch ryby

Prowadzi rybę po eliptycznej trasie w pobliżu jej punktu startowego. `Radius X` i `Radius Z` określają rozmiar trasy, `Height` zakres ruchu pionowego, `Speed` tempo, a `Phase` indywidualne przesunięcie ruchu. Ryba obraca się w stronę, w którą płynie.

Skrypt wyłącza `FishWander` na tym samym obiekcie, aby dwa skrypty nie próbowały jednocześnie ustawiać jego pozycji.

---

**Liczba opisanych własnych skryptów C#: 7.**
