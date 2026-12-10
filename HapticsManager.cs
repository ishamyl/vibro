using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// Plays one finite haptic pattern at a time on each Quest controller.
/// This component never reads the scoreboard or sorting correctness.
/// </summary>
public class HapticsManager : MonoBehaviour
{
    public TextMeshProUGUI debugText; // Retained for compatibility with the template scene.

    [Min(10)]
    public int hapticFrameMilli = 100;

    // Retain the original serialized fields so existing scene data remains compatible.
    [HideInInspector] public bool leftHapticLoop = false;
    [HideInInspector] public float leftHapticStartTime = 0f;
    [HideInInspector] public bool rightHapticLoop = false;
    [HideInInspector] public float rightHapticStartTime = 0f;

    private Coroutine leftRoutine;
    private Coroutine rightRoutine;

    private void Start()
    {
        StopController(OVRInput.Controller.LTouch);
        StopController(OVRInput.Controller.RTouch);
    }

    /// <summary>
    /// Plays the supplied frequency/amplitude arrays once.
    /// </summary>
    public void PlayPattern(
        OVRInput.Controller controller,
        float[] frequencies,
        float[] amplitudes)
    {
        if (frequencies == null || amplitudes == null ||
            frequencies.Length == 0 || amplitudes.Length == 0)
            return;

        int frameCount = Mathf.Min(frequencies.Length, amplitudes.Length);
        StopController(controller);

        Coroutine routine = StartCoroutine(
            PlaySequence(controller, frequencies, amplitudes, frameCount));

        if (controller == OVRInput.Controller.LTouch)
            leftRoutine = routine;
        else if (controller == OVRInput.Controller.RTouch)
            rightRoutine = routine;
    }

    private IEnumerator PlaySequence(
        OVRInput.Controller controller,
        float[] frequencies,
        float[] amplitudes,
        int frameCount)
    {
        for (int i = 0; i < frameCount; i++)
        {
            OVRInput.SetControllerVibration(
                Mathf.Clamp01(frequencies[i]),
                Mathf.Clamp01(amplitudes[i]),
                controller);

            yield return new WaitForSecondsRealtime(hapticFrameMilli / 1000f);
        }

        OVRInput.SetControllerVibration(0f, 0f, controller);

        if (controller == OVRInput.Controller.LTouch)
            leftRoutine = null;
        else if (controller == OVRInput.Controller.RTouch)
            rightRoutine = null;
    }

    public void End(OVRInput.Controller controller)
    {
        StopController(controller);
    }

    public void StopController(OVRInput.Controller controller)
    {
        if (controller == OVRInput.Controller.LTouch)
        {
            if (leftRoutine != null)
                StopCoroutine(leftRoutine);
            leftRoutine = null;
        }
        else if (controller == OVRInput.Controller.RTouch)
        {
            if (rightRoutine != null)
                StopCoroutine(rightRoutine);
            rightRoutine = null;
        }

        OVRInput.SetControllerVibration(0f, 0f, controller);
    }

    private void OnDisable()
    {
        StopController(OVRInput.Controller.LTouch);
        StopController(OVRInput.Controller.RTouch);
    }
}
