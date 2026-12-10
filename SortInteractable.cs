using UnityEngine;

/// <summary>
/// Maps object and bin categories to the same five pulse-count rhythms.
/// Every frame is 100 ms; a pulse is followed by a 100 ms silent gap.
/// </summary>
public class SortInteractable : HapticInteractable
{
    public ObjectCategory objectCategory = ObjectCategory.Concrete;

    private const float PulseFrequency = 0.5f;

    private static readonly float[] OnePulse    = { 0.8f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f };
    private static readonly float[] TwoPulses   = { 0.8f, 0f, 0.8f, 0f, 0f, 0f, 0f, 0f, 0f };
    private static readonly float[] ThreePulses = { 0.8f, 0f, 0.8f, 0f, 0.8f, 0f, 0f, 0f, 0f };
    private static readonly float[] FourPulses  = { 0.8f, 0f, 0.8f, 0f, 0.8f, 0f, 0.8f, 0f, 0f };
    private static readonly float[] FivePulses  = { 0.8f, 0f, 0.8f, 0f, 0.8f, 0f, 0.8f, 0f, 0.8f };

    public override float[] GetHapticBufferAmplitudes()
    {
        return GetAmplitudesForCategory(objectCategory);
    }

    public override float[] GetHapticBufferFrequencies()
    {
        return GetFrequenciesForCategory(objectCategory);
    }

    public static float[] GetAmplitudesForCategory(ObjectCategory category)
    {
        // Return copies so callers cannot accidentally modify shared patterns.
        switch (category)
        {
            case ObjectCategory.Concrete: return (float[])OnePulse.Clone();
            case ObjectCategory.Squishy:  return (float[])TwoPulses.Clone();
            case ObjectCategory.Chalky:   return (float[])ThreePulses.Clone();
            case ObjectCategory.Bruisy:   return (float[])FourPulses.Clone();
            case ObjectCategory.Alien:    return (float[])FivePulses.Clone();
            default:                      return (float[])OnePulse.Clone();
        }
    }

    public static float[] GetFrequenciesForCategory(ObjectCategory category)
    {
        float[] amplitudes = GetAmplitudesForCategory(category);
        float[] frequencies = new float[amplitudes.Length];

        for (int i = 0; i < frequencies.Length; i++)
            frequencies[i] = PulseFrequency;

        return frequencies;
    }

    public ObjectCategory GetCategory()
    {
        return objectCategory;
    }
}
