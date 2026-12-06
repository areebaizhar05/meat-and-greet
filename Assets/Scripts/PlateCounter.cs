using UnityEngine;

//put this on the service counter. Press E near it to pick up a plate.
public class PlateCounter : MonoBehaviour, Interactable
{
    //only works when the player's hands are empty (one plate at a time).
    public bool CanInteract(PlayerController player)
    {
        return !player.holdingPlate;
    }

    public void Interact(PlayerController player)
    {
        player.holdingPlate = true;
        //Debug.Log("[Player] Picked up a " + OrderManager.Dish);
    }
}
