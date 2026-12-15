using UnityEngine;

//the service counter. Holds up to 3 cooked dishes. Press E near it to pick one up.
public class KitchenCounter : MonoBehaviour, Interactable
{
    public SpriteRenderer[] slotRenderers;   //one per spot on the counter (3)

    int[] slotDish;   //-1 = empty
    int stolen;

    void Awake()
    {
        slotDish = new int[slotRenderers.Length];
        for (int i = 0; i < slotDish.Length; i++)
        {
            slotDish[i] = -1;
            slotRenderers[i].enabled = false;
        }
    }

    public int Capacity => slotDish.Length;

    public int Count
    {
        get
        {
            int n = 0;
            foreach (int d in slotDish) if (d >= 0) n++;
            return n;
        }
    }

    public bool HasSpace => Count + stolen < Capacity;

    public int StealDish()
    {
        for (int i = 0; i < slotDish.Length; i++)
        {
            if (slotDish[i] == -1) continue;

            int dish = slotDish[i];
            slotDish[i] = -1;
            slotRenderers[i].enabled = false;
            stolen++;
            return dish;
        }
        return -1;
    }

    public void ReturnDish(int dish)
    {
        stolen--;
        for (int i = 0; i < slotDish.Length; i++)
        {
            if (slotDish[i] != -1) continue;

            slotDish[i] = dish;
            slotRenderers[i].sprite = DishData.Get(dish).sprite;
            slotRenderers[i].enabled = true;
            return;
        }
    }

    public void LoseStolenDish() => stolen--;

    //called by the kitchen shop. Spends meat and puts the dish on a free spot.
    public bool Cook(int dish)
    {
        if (!HasSpace) return false;

        for (int i = 0; i < slotDish.Length; i++)
        {
            if (slotDish[i] != -1) continue;
            if (!GameManager.Instance.TrySpendMeat(DishData.Get(dish).meatCost)) return false;

            slotDish[i] = dish;
            slotRenderers[i].sprite = DishData.Get(dish).sprite;
            slotRenderers[i].enabled = true;
            return true;
        }
        return false;   //counter full
    }

    //press E with nothing in hand = pick up dish, press E while holding a dish = put it back (only if theres space)
    public bool CanInteract(PlayerController player)
    {
        if (player.holdingPlate) return player.heldDish >= 0 && HasSpace;
        return Count > 0;
    }

    public void Interact(PlayerController player)
    {
        if (player.holdingPlate)
        {
            PutBack(player);
            return;
        }

        //find the filled slot closest to the player
        int best = -1;
        float bestDistance = Mathf.Infinity;
        for (int i = 0; i < slotDish.Length; i++)
        {
            if (slotDish[i] == -1) continue;

            float distance = Vector2.Distance(slotRenderers[i].transform.position, player.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }
        if (best == -1) return;

        player.holdingPlate = true;
        player.heldDish = slotDish[best];     //the held plate shows the exact same dish
        slotDish[best] = -1;
        slotRenderers[best].enabled = false;
    }

    //puts the dish back on the closest empty spot. u dont get meat back, its just sitting there again
    void PutBack(PlayerController player)
    {
        int best = -1;
        float bestDistance = Mathf.Infinity;
        for (int i = 0; i < slotDish.Length; i++)
        {
            if (slotDish[i] != -1) continue;

            float distance = Vector2.Distance(slotRenderers[i].transform.position, player.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }
        if (best == -1) return;   //counter full

        slotDish[best] = player.heldDish;
        slotRenderers[best].sprite = DishData.Get(player.heldDish).sprite;
        slotRenderers[best].enabled = true;

        player.holdingPlate = false;
        player.heldDish = -1;
    }
}