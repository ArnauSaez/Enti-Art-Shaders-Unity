using UnityEngine;

public class SimulationSystem : MonoBehaviour
{
    public CustomRenderTexture simulationTexture;
    public MeshRenderer planeSimulation;
    public GameObject brush;
    public float radius;
    void Start()
    {
        var simulationDIM = simulationTexture.material;
        var bounds = planeSimulation.bounds;

        simulationDIM.SetVector("_MinBounds", bounds.min);
        simulationDIM.SetVector("_MaxBounds", bounds.max);
    }

    void Update()
    {
        var simulationDIM = simulationTexture.material;
        var brushTransform = brush.transform;

        simulationDIM.SetVector("_Brush_Position", brushTransform.position);
        simulationDIM.SetFloat("_BrushRadius", radius);
    }
}
