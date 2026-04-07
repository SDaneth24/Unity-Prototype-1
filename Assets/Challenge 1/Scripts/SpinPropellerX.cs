using UnityEngine;

public class SpinPropellerX : MonoBehaviour
{
    public float propSpeed = 1000.0f;

    void Update()
    {
        // Rotate the propeller around the Z axis
        transform.Rotate(Vector3.forward * propSpeed * Time.deltaTime);
    }
}
