using UnityEngine;

public class DimensionObject : MonoBehaviour
{
    [SerializeField] private bool dimensionAObject = true;

    private void Update()
    {
        bool isDimensionA =
            DimensionManager.Instance.IsDimensionA;

        gameObject.SetActive(
            dimensionAObject == isDimensionA
        );
    }
}