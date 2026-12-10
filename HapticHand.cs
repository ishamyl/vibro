using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays an object's category-identification rhythm when a controller touches it.
/// The rhythm describes object identity only; it does not report sorting correctness.
/// </summary>
public class HapticHand : MonoBehaviour
{
    public HapticsManager hM;
    public OVRInput.Controller controller;

    // A hand may have multiple colliders. Track contacts so one object does not
    // retrigger its pattern repeatedly while the hand remains inside its collider.
    private readonly HashSet<int> activeContacts = new HashSet<int>();

    private void OnTriggerEnter(Collider other)
    {
        // Objects use the Haptic layer; bin identity is exposed by BinCheck
        // on the bin's child trigger collider (which uses its own layer).
        bool isHapticObject = other.gameObject.layer == LayerMask.NameToLayer("Haptic");
        bool isBin = other.GetComponent<BinCheck>() != null;
        if (!isHapticObject && !isBin)
            return;

        if (!activeContacts.Add(other.GetInstanceID()))
            return;

        if (hM == null)
            return;

        HapticInteractable interactable = other.GetComponent<HapticInteractable>();
        if (interactable == null)
            interactable = other.GetComponentInParent<HapticInteractable>();

        if (interactable == null)
            return;

        hM.PlayPattern(
            controller,
            interactable.GetHapticBufferFrequencies(),
            interactable.GetHapticBufferAmplitudes()
        );
    }

    private void OnTriggerExit(Collider other)
    {
        activeContacts.Remove(other.GetInstanceID());
        // The category cue is intentionally finite. Do not cut it off just
        // because the hand leaves the collider a moment after touching it.
    }

    private void OnDisable()
    {
        activeContacts.Clear();
        if (hM != null)
            hM.StopController(controller);
    }
}
