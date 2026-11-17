
using UnityEngine;

/// <summary>
/// Odpowiada za sterowanie emisja babelkow symulujacych slad pozostawiany przez poruszajacy sie okret podwodny.
/// Emisja oraz predkosc czasteczek sa dostosowywane do aktualnej predkosci i kierunku ruchu okretu.
/// </summary>
public sealed class SubmarineBubbleEmitter : MonoBehaviour
{
    // Referencja do systemu czasteczek odpowiedzialnego za generowanie babelkow.
    [SerializeField] private ParticleSystem bubbles;

    // Minimalna predkosc okretu wymagana do uruchomienia emisji babelkow.
    [SerializeField, Min(0f)] private float movementThreshold = 0.12f;

    // Podstawowa liczba emitowanych babelkow na sekunde podczas ruchu.
    [SerializeField, Min(0f)] private float bubblesPerSecond = 5f;

    // Predkosc referencyjna wykorzystywana do skalowania intensywnosci emisji.
    [SerializeField, Min(0.1f)] private float referenceSpeed = 5f;

    // Predkosc unoszenia sie babelkow wzdluz lokalnej osi Y.
    [SerializeField, Min(0f)] private float riseSpeed = 0.8f;

    // Predkosc przemieszczania sie babelkow wzdluz lokalnej osi Z, tworzaca efekt sladu za okretem.
    [SerializeField, Min(0f)] private float wakeSpeed = 0.4f;

    // Buforuje modul emisji systemu czasteczek, aby mozna bylo zmieniac parametry emisji.
    private ParticleSystem.EmissionModule emission;

    // Buforuje modul predkosci czasteczek, odpowiedzialny za ich ruch w czasie zycia.
    private ParticleSystem.VelocityOverLifetimeModule velocity;

    /// <summary>
    /// Przypisuje wskazany system czasteczek i inicjalizuje dostep do jego modulow.
    /// </summary>
    /// <param name="particleSystem">System czasteczek wykorzystywany do generowania babelkow.</param>
    public void Configure(ParticleSystem particleSystem)
    {
        // Zapisuje przekazana referencje do systemu czasteczek.
        bubbles = particleSystem;

        // Pobiera moduly emisji i predkosci oraz konfiguruje ich ustawienia.
        CacheModules();
    }

    private void Awake()
    {
        // Jesli system czasteczek nie zostal przypisany w Inspectorze,
        // probuje znalezc go w obiekcie lub jego hierarchii potomnej.
        if (bubbles == null)
            bubbles = GetComponentInChildren<ParticleSystem>();

        // Inicjalizuje referencje do modulow systemu czasteczek.
        CacheModules();

        // Uruchamia system czasteczek, jesli nie jest jeszcze aktywny.
        if (bubbles != null && !bubbles.isPlaying)
            bubbles.Play();

        // Ustawia poczatkowy stan bez ruchu, wylaczajac emisje nowych babelkow.
        SetMovement(Vector3.zero);
    }

    /// <param name="actualVelocity">Rzeczywista predkosc okretu w przestrzeni swiata, uwzgledniajaca wykryte kolizje.</param>
    public void SetMovement(Vector3 actualVelocity)
    {
        // Pomija dalsze operacje, jesli nie przypisano systemu czasteczek.
        if (bubbles == null)
            return;

        // Oblicza wartosc predkosci na podstawie przekazanego wektora ruchu.
        float speed = actualVelocity.magnitude;

        // Okresla, czy predkosc okretu jest wystarczajaca do generowania babelkow.
        bool moving = speed >= movementThreshold;

        // Aktywuje modul emisji, aby mozliwe bylo dynamiczne sterowanie liczba czasteczek.
        emission.enabled = true;

        // Ustawia intensywnosc emisji proporcjonalnie do predkosci okretu.
        // Funkcja Clamp ogranicza wspolczynnik emisji do zakresu od 0.45 do 1.4.
        // Gdy okret stoi lub porusza sie zbyt wolno, emisja zostaje wstrzymana.
        emission.rateOverTime = moving
            ? bubblesPerSecond * Mathf.Clamp(speed / referenceSpeed, 0.45f, 1.4f)
            : 0f;

        if (moving)
        {
            // Okresla kierunek ruchu okretu wzgledem jego lokalnej osi Z.
            // Znak wyniku pozwala dostosowac kierunek przemieszczania sie babelkow do kierunku plyniecia.
            float localTravelDirection = Mathf.Sign(Vector3.Dot(actualVelocity, transform.forward));

            // Wprowadza niewielkie zroznicowanie predkosci babelkow wzdluz lokalnej osi X.
            velocity.x = new ParticleSystem.MinMaxCurve(-0.12f, 0.12f);

            // Ustawia zakres predkosci unoszenia babelkow wzdluz lokalnej osi Y.
            // Zroznicowanie wartosci nadaje czasteczkom bardziej naturalny ruch.
            velocity.y = new ParticleSystem.MinMaxCurve(riseSpeed * 0.75f, riseSpeed * 1.25f);

            // Ustawia predkosc babelkow wzdluz lokalnej osi Z.
            // Wszystkie trzy osie korzystaja z trybu TwoConstants MinMaxCurve;
            // Particle System wymaga jednakowego trybu dla calego modulu Velocity.
            float trailVelocity = -localTravelDirection * wakeSpeed;
            velocity.z = new ParticleSystem.MinMaxCurve(trailVelocity, trailVelocity);
        }
    }

    /// <summary>
    /// Pobiera i konfiguruje moduly systemu czasteczek wykorzystywane do sterowania emisja i ruchem babelkow.
    /// </summary>
    private void CacheModules()
    {
        // Nie wykonuje konfiguracji, jesli nie przypisano systemu czasteczek.
        if (bubbles == null)
            return;

        // Pobiera modul odpowiedzialny za czestotliwosc emisji czasteczek.
        emission = bubbles.emission;

        // Pobiera modul odpowiedzialny za zmiane predkosci czasteczek w czasie ich zycia.
        velocity = bubbles.velocityOverLifetime;

        // Aktywuje modul predkosci, aby ustawione skladowe ruchu byly uwzgledniane.
        // Krzywe zostaly skonfigurowane w tym samym trybie przez narzedzie edytora.
        velocity.enabled = true;

        // Ustawia interpretacje predkosci wzgledem lokalnego ukladu wspolrzednych systemu czasteczek.
        velocity.space = ParticleSystemSimulationSpace.Local;
    }
}
