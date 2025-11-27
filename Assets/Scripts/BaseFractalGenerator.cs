using UnityEngine;

public abstract class BaseFractalGenerator : MonoBehaviour
{
    public abstract void Generate();
    public abstract void StepIteration();
    public abstract void ResetGeneration();
    public abstract void UpperScale();
    public abstract void LowerScale();
}