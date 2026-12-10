using UnityEngine;

/// <summary>
/// Base component for an object that provides a finite haptic cue.
/// </summary>
public class HapticInteractable : MonoBehaviour
{
    [Tooltip("Fallback amplitude frames (0-1).")]
    public float[] hapticBuffer_amp = new float[] { 0.8f, 0f, 0.8f, 0f };

    [Tooltip("Frequency frames (0-1), one for each amplitude frame.")]
    public float[] hapticBuffer_freq = new float[] { 0.5f, 0.5f, 0.5f, 0.5f };

    [Tooltip("Kept for compatibility with the original template. Category cues are finite.")]
    public bool isLoopableHaptic = false;

    public virtual float[] GetHapticBufferAmplitudes()
    {
        return hapticBuffer_amp;
    }

    public virtual float[] GetHapticBufferFrequencies()
    {
        return hapticBuffer_freq;
    }

    public bool GetIsLoopable()
    {
        return isLoopableHaptic;
    }
}
