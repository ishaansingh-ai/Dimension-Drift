using UnityEngine;

public class CoinRotate : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 180f;

    private void Update()
    {
        transform.Rotate(
            Vector3.up,
            rotateSpeed * Time.deltaTime
        );
    }
}