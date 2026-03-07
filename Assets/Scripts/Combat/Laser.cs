using UnityEngine;

public class Laser : MonoBehaviour
{
    public float speed = 150f;
    public float lifetime = 3f;

    void Start()
    {
        Debug.Log("Laser Start: " + gameObject.name);
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
