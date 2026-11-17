using UnityEngine;

/// <summary>
/// Ustawia kamerę za okrętem i kopiuje jego kierunek patrzenia.
/// </summary>
public class SubmarineFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 1.5f, -7f);
    [SerializeField, Min(0.01f)] private float positionLag = 0.35f;
    [SerializeField, Min(0.01f)] private float rotationLag = 0.22f;

    private bool initialized;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // Odczytujemy tylko składowe już wyliczone przez skrypt sterowania.
        // MyQuaternion sam obraca przesunięcie kamery względem okrętu.
        UnityEngine.Quaternion targetRotation = target.rotation;
        MyQuaternion orientation = new MyQuaternion(
            targetRotation.x,
            targetRotation.y,
            targetRotation.z,
            targetRotation.w).Normalized();

        Vector3 worldOffset = orientation.RotateVector(followOffset);
        Vector3 desiredPosition = target.position + worldOffset;

        UnityEngine.Quaternion desiredRotation = new UnityEngine.Quaternion(
            orientation.x,
            orientation.y,
            orientation.z,
            orientation.w);

        // Snap into the initial chase position once, then smoothly lag behind.
        if (!initialized)
        {
            transform.SetPositionAndRotation(desiredPosition, desiredRotation);
            initialized = true;
            return;
        }

        float positionBlend = 1f - Mathf.Exp(-Time.deltaTime / positionLag);
        float rotationBlend = 1f - Mathf.Exp(-Time.deltaTime / rotationLag);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, positionBlend);
        transform.rotation = UnityEngine.Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            rotationBlend);
    }
}
