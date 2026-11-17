
using System;
using UnityEngine;

/// <summary>
/// Własny kwaternion, który służy do opisywania obrotu okrętu i kamery.
/// Składa się z czterech wartości: x, y, z i w.
/// Wszystkie cztery wartości razem określają obrót obiektu.
/// </summary>
[Serializable]
public struct MyQuaternion
{
    // Cztery wartości opisujące obrót obiektu.
    public float x;
    public float y;
    public float z;
    public float w;

    // Ustawia cztery wartości kwaternionu.
    public MyQuaternion(float x, float y, float z, float w)
    {
        this.x = x;
        this.y = y;
        this.z = z;
        this.w = w;
    }

    // Zwraca kwaternion oznaczający brak obrotu.
    // Dzięki temu obiekt zachowuje swoją początkową orientację.
    public static MyQuaternion Identity =>
        new MyQuaternion(0f, 0f, 0f, 1f);

    /// <summary>
    /// Tworzy kwaternion na podstawie osi i kąta obrotu.
    /// Axis określa oś, wokół której obracamy obiekt,
    /// a angleDegrees określa kąt obrotu w stopniach.
    /// </summary>
    public static MyQuaternion FromAxisAngle(
        Vector3 axis, float angleDegrees)
    {
        // Oblicza długość wektora osi obrotu.
        float axisLength = Mathf.Sqrt(
            axis.x * axis.x +
            axis.y * axis.y +
            axis.z * axis.z);

        // Jeśli oś ma zerową długość, zwraca brak obrotu.
        if (axisLength < 0.000001f)
        {
            return Identity;
        }

        // Zamienia kąt na radiany i dzieli go przez dwa,
        // ponieważ wzór kwaternionu korzysta z połowy kąta.
        float halfAngleRadians =
            angleDegrees * Mathf.Deg2Rad * 0.5f;

        // Oblicza wartości potrzebne do utworzenia kwaternionu.
        float sine = Mathf.Sin(halfAngleRadians);
        float cosine = Mathf.Cos(halfAngleRadians);

        // Tworzy kwaternion na podstawie osi i kąta.
        // Wartości x, y, z zależą od osi i sinusa kąta,
        // w jest obliczane za pomocą cosinusa kąta.
        // Na końcu porządkuje wartości, aby opisywały obrót.
        return new MyQuaternion(
            axis.x / axisLength * sine,
            axis.y / axisLength * sine,
            axis.z / axisLength * sine,
            cosine).Normalized();
    }

    /// <summary>
    /// Łączy dwa obroty w jeden kwaternion.
    /// Kolejność ma znaczenie: najpierw wykonywany jest obrót b,
    /// a następnie obrót a.
    /// </summary>
    public static MyQuaternion operator *(
        MyQuaternion a, MyQuaternion b)
    {
        // Oblicza nowe wartości x, y, z i w
        // na podstawie obu łączonych obrotów.
        return new MyQuaternion(
            a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y,
            a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x,
            a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w,
            a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
    }

    /// <summary>
    /// Normalizuje kwaternion, czyli przelicza jego wartości,
    /// aby jego długość wynosiła 1.
    /// Pomaga to zachować poprawny obrót bez skalowania.
    /// </summary>
    public MyQuaternion Normalized()
    {
        // Oblicza długość kwaternionu.
        float length = Mathf.Sqrt(
            x * x + y * y + z * z + w * w);

        // Jeśli długość jest bliska zeru, zwraca brak obrotu.
        if (length < 0.000001f)
        {
            return Identity;
        }

        // Dzieli każdą wartość przez długość kwaternionu.
        float inverseLength = 1f / length;

        return new MyQuaternion(
            x * inverseLength,
            y * inverseLength,
            z * inverseLength,
            w * inverseLength);
    }

    /// <summary>
    /// Zmienia kwaternion tak, aby opisywał obrót przeciwny
    /// do pierwotnego, jeśli kwaternion ma długość 1.
    /// </summary>
    public MyQuaternion Conjugate()
    {
        // Zmienia znaki x, y i z, a w pozostawia bez zmian.
        return new MyQuaternion(-x, -y, -z, w);
    }

    /// <summary>
    /// Obraca podany wektor zgodnie z kwaternionem.
    /// Na przykład może obliczyć nowy kierunek, w którym
    /// skierowany jest dziób okrętu po wykonaniu obrotu.
    /// </summary>
    public Vector3 RotateVector(Vector3 vector)
    {
        // Upewnia się, że kwaternion poprawnie opisuje obrót.
        MyQuaternion unitRotation = Normalized();

        // Zapisuje wektor jako kwaternion, ustawiając w na zero.
        MyQuaternion pureVector = new MyQuaternion(
            vector.x, vector.y, vector.z, 0f);

        // Wykonuje obliczenia potrzebne do obrócenia wektora.
        // Najpierw używa kwaternionu obrotu,
        // a następnie jego sprzężenia.
        MyQuaternion rotated =
            unitRotation * pureVector * unitRotation.Conjugate();

        // Zwraca nowe współrzędne obróconego wektora.
        return new Vector3(
            rotated.x, rotated.y, rotated.z);
    }
}
