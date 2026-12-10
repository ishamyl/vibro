using UnityEngine;

/// <summary>
/// Bin trigger and haptic identity source. Touching a bin plays the same
/// category rhythm as touching an object of that category.
/// </summary>
public class BinCheck : HapticInteractable
{
    public ObjectCategory binCategory = ObjectCategory.Concrete;
    public Scoreboard sb;

    public override float[] GetHapticBufferAmplitudes()
    {
        return SortInteractable.GetAmplitudesForCategory(binCategory);
    }

    public override float[] GetHapticBufferFrequencies()
    {
        return SortInteractable.GetFrequenciesForCategory(binCategory);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Haptic"))
            return;

        SortInteractable item = other.GetComponent<SortInteractable>();
        if (item == null)
            item = other.GetComponentInParent<SortInteractable>();

        if (item == null || sb == null)
            return;

        sb.DecreaseObjectsLeft();

        if (item.GetCategory() == binCategory)
            sb.IncreaseCorrectScore();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Haptic"))
            return;

        SortInteractable item = other.GetComponent<SortInteractable>();
        if (item == null)
            item = other.GetComponentInParent<SortInteractable>();

        if (item == null || sb == null)
            return;

        sb.IncreaseObjectsLeft();

        if (item.GetCategory() == binCategory)
            sb.DecreaseCorrectScore();
    }
}
