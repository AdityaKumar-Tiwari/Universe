using UnityEngine;

public class PlanetRotation : MonoBehaviour
{
    public GameObject target;
    public float rotationSpeed = 10f;

    void Update()
    {
        transform.RotateAround(target.transform.position, Vector3.up, rotationSpeed * Time.deltaTime);
    }
}