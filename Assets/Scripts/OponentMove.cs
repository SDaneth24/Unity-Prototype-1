using UnityEngine;

public class MoveForward : MonoBehaviour
{
    // Adjust this to make the oncoming traffic faster or slower
    public float speed = 10.0f;

    // Update is called once per frame
    void Update()
    {
        // Moves the object forward relative to its own orientation
        transform.Translate(Vector3.back * Time.deltaTime * speed);
    }
}
