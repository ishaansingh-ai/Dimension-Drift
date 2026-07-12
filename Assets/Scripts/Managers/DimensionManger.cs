using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DimensionManager : MonoBehaviour
{
    public static DimensionManager Instance;

    [SerializeField] private TMP_Text dimensionText;

    private bool isDimensionA = true;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateDimensionVisuals();
    }

    private void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            ToggleDimension();
        }
    }

    public void ToggleDimension()
    {
        isDimensionA = !isDimensionA;

        UpdateDimensionVisuals();
    }

    private void UpdateDimensionVisuals()
    {
        if (isDimensionA)
        {
            Camera.main.backgroundColor =
                new Color(0.3f, 0.5f, 1f);

            dimensionText.text =
                "Dimension A";
        }
        else
        {
            Camera.main.backgroundColor =
                new Color(0.7f, 0.2f, 0.8f);

            dimensionText.text =
                "Dimension B";
        }
    }

    public bool IsDimensionA => isDimensionA;
}