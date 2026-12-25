using UnityEngine;

public class WindSimulationSystem : MonoBehaviour
{
    public Transform brush;                 // la esfera
    public float radius = 1f;               // radio de interacción
    public float interactionStrength = 0.5f;
    public float recoveryTime = 1f;         // segundos
    [Range(0, 1)] public float influence;   // visible para comprobarlo

    Vector3 lastPosition;

    void Start()
    {
        if (brush != null)
            lastPosition = brush.position;
    }

    void Update()
    {
        if (brush == null) return;

        bool moved = (brush.position - lastPosition).sqrMagnitude > 0.000001f;
        lastPosition = brush.position;

        // Al moverse vale 1; quieta, baja poco a poco a 0
        if (moved)
            influence = 1f;
        else
            influence = Mathf.MoveTowards(
                influence,
                0f,
                Time.deltaTime / Mathf.Max(recoveryTime, 0.01f)
            );

        // Variables globales: las puede leer cualquier shader
        Shader.SetGlobalVector("_BrushPosition", brush.position);
        Shader.SetGlobalFloat("_BrushRadius", radius);
        Shader.SetGlobalFloat("_InteractionStrength", interactionStrength * influence);
    }
}