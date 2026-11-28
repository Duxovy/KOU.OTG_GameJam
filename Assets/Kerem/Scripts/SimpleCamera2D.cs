using UnityEngine;

public class SimpleCamera2D : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 8f;

    private void LateUpdate()
    {
        if (target == null) return;

        // Kameranın Z'sini (-10 gibi) bozmadan sadece X ve Y'de karakteri takip eder
        Vector3 desiredPos = new Vector3(target.position.x, target.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
    }
}