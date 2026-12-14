using UnityEngine;

public class PoweredDoor : MonoBehaviour
{
    [Header("Door Movement")]
    public Vector3 openOffset = new Vector3(0, -5, 0);
    public float openSpeed = 3f;

    [Header("Status Indicator")]
    public Renderer indicatorRenderer;
    public Color closedColor = new Color(1f, 0.25f, 0f);
    public Color openColor = Color.cyan;
    public float emissionIntensity = 3f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen = false;
    private Material indicatorMaterial;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + openOffset;

        if (indicatorRenderer != null)
        {
            indicatorMaterial = indicatorRenderer.material;
            SetIndicatorColor(closedColor);
        }
    }

    void Update()
    {
        if (isOpen)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                openPosition,
                openSpeed * Time.deltaTime
            );
        }
    }

    /*public void Open()
    {
        isOpen = true;
        SetIndicatorColor(openColor);
    }*/
    public void Open()
{
    Debug.Log(gameObject.name + ": Open() triggered");
    isOpen = true;
    SetIndicatorColor(openColor);
}

    void SetIndicatorColor(Color color)
    {
        if (indicatorMaterial == null)
            return;

        indicatorMaterial.SetColor("_BaseColor", color);
        indicatorMaterial.EnableKeyword("_EMISSION");
        indicatorMaterial.SetColor(
            "_EmissionColor",
            color * emissionIntensity
        );
    }
}