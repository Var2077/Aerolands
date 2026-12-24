using UnityEngine;
public class Cowmovement : MonoBehaviour
{
    public float speed = 1f;
    void Update()
    {
    transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}