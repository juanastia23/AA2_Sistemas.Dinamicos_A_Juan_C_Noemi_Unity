using UnityEngine;

public class WindSimulationSystem : MonoBehaviour
{
    public Transform brush;                    // la esfera
    public float windRadius = 1f;              // radio de interacción
    public float windEffectTime = 1f;          // recuperación (antes recoveryTime)
    public float windDirectionRotation = 0f;   // NUEVA: dirección (radianes)
    public float strength = 1f;                // ahora es la intensidad del viento
    public float interactionStrength = 0.2f;   // NUEVA
    public float windSpeed = 1f;               // NUEVA
    public float turbulance = 0f;              // NUEVA
    [Range(0, 1)] public float influence;

    Vector3 lastPosition;
    Vector2 windOffset;

    void Start()
    {
        if (brush != null)
            lastPosition = brush.position;
    }

    void Update()
    {
        // Viento
        Vector2 direction = new Vector2(Mathf.Cos(windDirectionRotation),
                                        Mathf.Sin(windDirectionRotation));
        windOffset += direction * windSpeed * Time.deltaTime;

        Shader.SetGlobalVector("_WindDirection", direction);
        Shader.SetGlobalVector("_WindOffset", windOffset);
        Shader.SetGlobalFloat("_WindStrength", strength * 0.2f);
        Shader.SetGlobalFloat("_WindTiling", 0.2f + turbulance * 0.3f);

        // Interacción
        if (brush == null) return;

        bool moved = (brush.position - lastPosition).sqrMagnitude > 0.000001f;
        lastPosition = brush.position;

        if (moved)
            influence = 1f;
        else
            influence = Mathf.MoveTowards(influence, 0f,
                Time.deltaTime / Mathf.Max(windEffectTime, 0.01f));

        Shader.SetGlobalVector("_BrushPosition", brush.position);
        Shader.SetGlobalFloat("_BrushRadius", windRadius);
        Shader.SetGlobalFloat("_Strength", interactionStrength * influence);
    }
}