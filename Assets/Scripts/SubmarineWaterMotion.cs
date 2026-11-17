
using UnityEngine;

/// <summary>
/// Odpowiada za symulowanie delikatnego ruchu okretu podwodnego wywolanego przez wypor i ruch wody.
/// Animuje pionowe przemieszczanie oraz niewielkie przechylenia wizualnego elementu okretu.
/// </summary>
public sealed class SubmarineWaterMotion : MonoBehaviour
{
    // Maksymalna amplituda pionowego ruchu okretu podczas unoszenia i opadania.
    [SerializeField, Min(0f)] private float bobHeight = 0.055f;

    // Okres jednego pelnego cyklu pionowego ruchu, wyrazony w sekundach.
    [SerializeField, Min(0.1f)] private float bobPeriod = 4.2f;

    // Maksymalny kat przechylenia okretu wokol lokalnej osi Z.
    [SerializeField, Min(0f)] private float rollAngle = 1.25f;

    // Maksymalny kat pochylenia okretu wokol lokalnej osi X.
    [SerializeField, Min(0f)] private float pitchAngle = 0.7f;

    // Zapamietuje poczatkowa pozycje lokalna obiektu, wzgledem ktorej wykonywany jest ruch.
    private Vector3 restPosition;

    // Zapamietuje poczatkowa rotacje lokalna obiektu, wykorzystywana jako punkt odniesienia dla przechylen.
    private Quaternion restRotation;

    private void Awake()
    {
        // Zapisuje poczatkowa pozycje lokalna obiektu.
        restPosition = transform.localPosition;

        // Zapisuje poczatkowa rotacje lokalna obiektu.
        restRotation = transform.localRotation;
    }

    private void Update()
    {
        // Oblicza aktualna faze animacji na podstawie czasu i okresu ruchu.
        // Przeliczenie na radiany pozwala wykorzystac funkcje sinus do uzyskania cyklicznego ruchu.
        float phase = Time.time * (Mathf.PI * 2f / bobPeriod);

        // Symuluje delikatne unoszenie i opadanie obiektu wzdluz osi Y.
        // Funkcja sinus zapewnia plynne przejscia pomiedzy kolejnymi fazami ruchu.
        transform.localPosition = restPosition + Vector3.up * (Mathf.Sin(phase) * bobHeight);

        // Wyznacza wolniejszy, przesuniety w fazie ruch odpowiadajacy za pochylenie okretu.
        float slowSway = Mathf.Sin(phase * 0.73f + 0.8f);

        // Wyznacza cykliczny ruch odpowiedzialny za przechylanie okretu na boki.
        // Przesuniecie fazowe sprawia, ze przechylenie nie jest zsynchronizowane z ruchem pionowym.
        float gentleRoll = Mathf.Sin(phase + 0.55f);

        // Naklada niewielkie obroty na zapisana rotacje poczatkowa.
        // Dzieki temu animacja zachowuje bazowa orientacje obiektu i nie powoduje narastania obrotu.
        transform.localRotation = restRotation * Quaternion.Euler(
            slowSway * pitchAngle,
            0f,
            gentleRoll * rollAngle);
    }
}
