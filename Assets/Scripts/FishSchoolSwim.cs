
using UnityEngine;

/// <summary>
/// Odpowiada za ruch grupy ryb po ograniczonej, eliptycznej trajektorii.
/// Zapewnia plynne przemieszczanie sie ryb w wyznaczonym obszarze rafy.
/// </summary>
public sealed class FishSchoolSwim : MonoBehaviour
{
    // Promien ruchu wzdluz osi X.
    public float radiusX = 7f;

    // Promien ruchu wzdluz osi Z.
    public float radiusZ = 10f;

    // Maksymalna amplituda ruchu w pionie.
    public float height = 2f;

    // Predkosc przemieszczania sie wzdluz trajektorii.
    public float speed = 0.2f;

    // Indywidualne przesuniecie fazowe pozwalajace
    // zroznicowac ruch poszczegolnych grup ryb.
    public float phase;

    // Pozycja poczatkowa wyznaczajaca srodek trajektorii.
    private Vector3 origin;

    // Czas rozpoczecia animacji ruchu.
    private float startTime;

    private void Start()
    {
        // Wylacza domyslny skrypt swobodnego poruszania sie ryby,
        // aby uniknac konfliktu pomiedzy dwoma systemami ruchu.
        var existingWander = GetComponent<FishWander>();
        if (existingWander) existingWander.enabled = false;

        // Zapisuje pozycje poczatkowa jako punkt odniesienia
        // dla dalszego ruchu po wyznaczonej trajektorii.
        origin = transform.position;

        // Zapisuje moment rozpoczecia animacji.
        startTime = Time.time;
    }

    private void Update()
    {
        // Oblicza aktualny kat na podstawie uplywu czasu,
        // predkosci ruchu oraz indywidualnego przesuniecia fazowego.
        float angle = (Time.time - startTime) * speed + phase;

        // Wyznacza nowa pozycje ryby na trajektorii eliptycznej.
        // Dodatkowa skladowa sinusoidalna wprowadza ruch pionowy.
        Vector3 next = origin + new Vector3(
            Mathf.Sin(angle) * radiusX,
            Mathf.Sin(angle * 1.7f + phase) * height,
            Mathf.Cos(angle) * radiusZ
        );

        // Oblicza kierunek przemieszczania sie ryby.
        Vector3 direction = next - transform.position;

        // Aktualizuje pozycje obiektu zgodnie z wyznaczona trajektoria.
        transform.position = next;

        // Aktualizuje orientacje tylko wtedy, gdy obiekt zmienia polozenie.
        if (direction.sqrMagnitude > 0.0001f)
        {
            // Wyznacza docelowa rotacje zgodna z kierunkiem ruchu.
            Quaternion facing = Quaternion.LookRotation(
                direction.normalized,
                Vector3.up
            );

            // Zapewnia plynne obracanie obiektu w kierunku ruchu.
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                facing,
                Time.deltaTime * 3f
            );
        }
    }
}
