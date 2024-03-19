using UnityEngine;

public class ExhaustibleItem : InteractionMaster
{
    protected override void Interact()
    {
        base.Interact();
        UseItem();
        Destroy(gameObject);
    }

    private void UseItem()
    {
        Debug.Log("Used the exhaustible item!");
    }
}