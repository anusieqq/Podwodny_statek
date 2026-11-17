
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Odpowiada za sterowanie ruchem, obrotem oraz wykrywaniem przeszkod okretu podwodnego.
/// Wykorzystuje wlasna implementacje kwaternionow MyQuaternion do obliczania orientacji.
/// </summary>
public class SubmarineMovement : MonoBehaviour
{
    // Podstawowa predkosc poruszania sie okretu.
    [SerializeField] private float moveSpeed = 5f;

    // Mnoznik predkosci aktywowany podczas przytrzymania klawisza Ctrl.
    [SerializeField] private float boostMultiplier = 2.2f;

    // Predkosc obrotu okretu wokol osi X, odpowiadajaca za ruch dziobu w gore i w dol.
    [SerializeField] private float pitchSpeed = 60f;

    // Predkosc obrotu okretu wokol osi Y, odpowiadajaca za zmiane kierunku plyniecia.
    [SerializeField] private float yawSpeed = 90f;

    // Predkosc obrotu okretu wokol osi Z, odpowiadajaca za przechylanie na boki.
    [SerializeField] private float rollSpeed = 90f;

    // Przechowuje aktualna orientacje okretu za pomoca wlasnej implementacji kwaternionu.
    private MyQuaternion orientation;

    // Referencja do komponentu odpowiedzialnego za generowanie babelkow.
    private SubmarineBubbleEmitter bubbleEmitter;

    private void Awake()
    {
        // Pobiera komponent emitera babelkow z tego samego obiektu.
        bubbleEmitter = GetComponent<SubmarineBubbleEmitter>();

        // Odczytuje poczatkowy obrot obiektu zapisany w systemie Unity.
        UnityEngine.Quaternion startingRotation = transform.rotation;

        // Konwertuje kwaternion Unity na wlasna implementacje MyQuaternion.
        // Normalizacja zapewnia prawidlowa dlugosc kwaternionu przed dalszymi obliczeniami.
        orientation = new MyQuaternion(
            startingRotation.x,
            startingRotation.y,
            startingRotation.z,
            startingRotation.w
        ).Normalized();

        // Ustawia poczatkowa orientacje obiektu na podstawie wlasnego kwaternionu.
        ApplyOrientation();
    }

    private void Update()
    {
        // Pobiera dostep do aktualnego stanu klawiatury z nowego systemu Input System.
        Keyboard keyboard = Keyboard.current;

        // Przerywa wykonywanie metody, jesli klawiatura nie jest dostepna.
        if (keyboard == null)
        {
            return;
        }

        // Wyznacza kierunek obrotu wokol osi X na podstawie wcisnietych klawiszy.
        float pitchDirection = 0f;

        if (keyboard.wKey.isPressed)
        {
            pitchDirection += 1f; // W powoduje unoszenie dziobu.
        }

        if (keyboard.sKey.isPressed)
        {
            pitchDirection -= 1f; // S powoduje opuszczanie dziobu.
        }

        // Wyznacza kierunek obrotu wokol osi Y, czyli zmiany kursu okretu.
        float yawDirection = 0f;

        if (keyboard.dKey.isPressed ||
            keyboard.rightArrowKey.isPressed)
        {
            yawDirection += 1f; // D lub strzalka w prawo powoduje skret w prawo.
        }

        if (keyboard.aKey.isPressed ||
            keyboard.leftArrowKey.isPressed)
        {
            yawDirection -= 1f; // A lub strzalka w lewo powoduje skret w lewo.
        }

        // Wyznacza kierunek przechylenia okretu wokol osi Z.
        float rollDirection = 0f;

        if (keyboard.qKey.isPressed)
        {
            rollDirection += 1f; // Q powoduje przechylenie okretu w lewo.
        }

        if (keyboard.eKey.isPressed)
        {
            rollDirection -= 1f; // E powoduje przechylenie okretu w prawo.
        }

        // Oblicza katy obrotu wykonywane w biezacej klatce.
        // Uwzglednienie Time.deltaTime uniezaleznia predkosc obrotu od liczby klatek na sekunde.
        float pitchAngle = -pitchDirection * pitchSpeed * Time.deltaTime;
        float yawAngle = yawDirection * yawSpeed * Time.deltaTime;
        float rollAngle = rollDirection * rollSpeed * Time.deltaTime;

        // Tworzy kwaterniony reprezentujace obroty wokol poszczegolnych osi.
        // Os X odpowiada za unoszenie i opuszczanie dziobu.
        MyQuaternion pitchStep =
            MyQuaternion.FromAxisAngle(Vector3.right, pitchAngle);

        // Os Y odpowiada za zmiane kursu okretu.
        MyQuaternion yawStep =
            MyQuaternion.FromAxisAngle(Vector3.up, yawAngle);

        // Os Z odpowiada za przechylanie okretu na boki.
        MyQuaternion rollStep =
            MyQuaternion.FromAxisAngle(Vector3.forward, rollAngle);

        // Laczy obroty wokol trzech osi z dotychczasowa orientacja okretu.
        // Normalizacja zapobiega narastaniu bledow numerycznych podczas kolejnych obliczen.
        orientation = (
            orientation * pitchStep * yawStep * rollStep
        ).Normalized();

        // Aktualizuje obrot obiektu w scenie na podstawie obliczonej orientacji.
        ApplyOrientation();

        // Wyznacza kierunek ruchu wzdluz osi podluznej okretu.
        float thrustDirection = 0f;

        if (keyboard.spaceKey.isPressed)
        {
            thrustDirection += 1f; // Spacja uruchamia ruch do przodu.
        }

        if (keyboard.leftShiftKey.isPressed ||
            keyboard.rightShiftKey.isPressed)
        {
            thrustDirection -= 1f; // Shift uruchamia ruch do tylu.
        }

        // Sprawdza, czy aktywny jest tryb przyspieszenia.
        bool isBoosting = keyboard.leftCtrlKey.isPressed ||
                          keyboard.rightCtrlKey.isPressed;

        // Ustala aktualna predkosc, uwzgledniajac ewentualne przyspieszenie.
        float currentMoveSpeed = moveSpeed * (isBoosting ? boostMultiplier : 1f);

        // Przeksztalca lokalny kierunek do przodu na kierunek w przestrzeni swiata.
        // Wykorzystuje do tego metode RotateVector wlasnej implementacji kwaternionu.
        Vector3 forwardDirection =
            orientation.RotateVector(Vector3.forward);

        // Oblicza wektor przesuniecia okretu w biezacej klatce.
        // Uwzglednia kierunek ruchu, aktualna predkosc oraz czas trwania klatki.
        Vector3 displacement =
            forwardDirection * thrustDirection *
            currentMoveSpeed * Time.deltaTime;

        // Sprawdza, czy planowane przesuniecie nie spowoduje kolizji z przeszkoda.
        // Obiekty dekoracyjne, takie jak roslinnosc podwodna, sa pomijane podczas wykrywania kolizji.
        Vector3 actualVelocity = Vector3.zero;
        if (!WouldHitObstacle(displacement))
        {
            // Wykonuje przesuniecie tylko wtedy, gdy na drodze okretu nie ma przeszkody.
            transform.position += displacement;

            // Wyznacza rzeczywista predkosc na podstawie wykonanego przesuniecia.
            actualVelocity = displacement / Mathf.Max(Time.deltaTime, 0.0001f);
        }

        // Przekazuje aktualna predkosc do emitera babelkow, aby mogl dostosowac ich emisje do ruchu okretu.
        if (bubbleEmitter != null)
            bubbleEmitter.SetMovement(actualVelocity);
    }

    /// <summary>
    /// Sprawdza, czy planowane przesuniecie okretu spowoduje kolizje z przeszkoda.
    /// Wykorzystuje obszar BoxCollider do wykrywania obiektow na docelowej pozycji.
    /// </summary>
    /// <param name="displacement">Wektor planowanego przesuniecia okretu.</param>
    /// <returns>True, jesli wykryto przeszkode blokujaca ruch; w przeciwnym razie false.</returns>
    private bool WouldHitObstacle(Vector3 displacement)
    {
        // Pobiera komponent BoxCollider reprezentujacy kadlub okretu.
        BoxCollider hull = GetComponent<BoxCollider>();

        // Pomija sprawdzanie, jesli collider nie istnieje lub przesuniecie jest praktycznie zerowe.
        if (hull == null || displacement.sqrMagnitude < 0.000001f)
        {
            return false;
        }

        // Oblicza polowe wymiarow obszaru kolizji, uwzgledniajac skale obiektu.
        Vector3 halfExtents = Vector3.Scale(hull.size, transform.lossyScale) * 0.5f;

        // Wyznacza srodek obszaru kolizji w miejscu, do ktorego okret ma sie przesunac.
        Vector3 center = transform.position + displacement + transform.rotation * hull.center;

        // Wyszukuje collidery znajdujace sie w obszarze przyszlej pozycji okretu.
        // Uwzglednia aktualna orientacje kadluba i pomija obiekty typu Trigger.
        Collider[] nearby = Physics.OverlapBox(
            center,
            halfExtents,
            transform.rotation,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        // Analizuje wszystkie obiekty wykryte w obszarze kolizji.
        foreach (Collider obstacle in nearby)
        {
            // Pomija sam okret, jego obiekty potomne oraz dekoracyjna roslinnosc.
            if (obstacle.transform != transform &&
                !obstacle.transform.IsChildOf(transform) &&
                !IsDecorativeVegetation(obstacle.transform))
            {
                // Wykryto obiekt, ktory blokuje dalszy ruch.
                return true;
            }
        }

        // Nie znaleziono przeszkod blokujacych ruch.
        return false;
    }

    /// <summary>
    /// Sprawdza, czy wskazany obiekt nalezy do dekoracyjnej roslinnosci podwodnej.
    /// Analizuje nazwy obiektu oraz wszystkich jego obiektow nadrzednych.
    /// </summary>
    /// <param name="candidate">Transform sprawdzanego obiektu.</param>
    /// <returns>True, jesli obiekt zostanie rozpoznany jako dekoracyjna roslinnosc.</returns>
    private static bool IsDecorativeVegetation(Transform candidate)
    {
        // Przechodzi od wskazanego obiektu przez kolejne poziomy hierarchii do obiektu glownego.
        // Pozwala rozpoznac roslinnosc rowniez wtedy, gdy jej nazwa znajduje sie w obiekcie nadrzednym.
        for (Transform current = candidate; current != null; current = current.parent)
        {
            // Zamienia nazwe na male litery, aby porownywanie nie bylo zalezne od wielkosci znakow.
            string objectName = current.name.ToLowerInvariant();

            // Rozpoznaje roslinnosc i formacje koralowe na podstawie charakterystycznych fragmentow nazw.
            if (objectName.Contains("kelp") ||
                objectName.Contains("coral") ||
                objectName.Contains("seaweed") ||
                objectName.Contains("sea fan") ||
                objectName.Contains("seafan") ||
                objectName.Contains("seagrass") ||
                objectName.Contains("algae") ||
                objectName.Contains("plant") ||
                objectName.Contains("flora"))
            {
                return true;
            }
        }

        // Obiekt nie zostal rozpoznany jako dekoracyjna roslinnosc.
        return false;
    }

    /// <summary>
    /// Przekazuje aktualna orientacje obliczona za pomoca MyQuaternion do transformacji Unity.
    /// </summary>
    private void ApplyOrientation()
    {
        // Konwertuje wlasny kwaternion na typ UnityEngine.Quaternion.
        // Umozliwia to zastosowanie obliczonego obrotu do transformacji obiektu.
        transform.rotation = new UnityEngine.Quaternion(
            orientation.x,
            orientation.y,
            orientation.z,
            orientation.w
        );
    }
}
