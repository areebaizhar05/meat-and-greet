using System.Collections.Generic;
using UnityEngine;

//this is the row of order cards on top of the screen. its on the OrderBoard object in the HUD
//when a customer orders a card pops up, when they get served or leave the card goes away
public class OrderBoard : MonoBehaviour
{
    public OrderCard cardPrefab;
    public Transform cardParent;    //where the cards go (the thing with horizontal layout group, can just be this object)

    [Header("Bar colours")]
    public Color fullColour = new Color(0.35f, 0.85f, 0.4f);   //green = customer is chill
    public Color midColour = new Color(0.95f, 0.8f, 0.2f);     //yellow = half time gone
    public Color lowColour = new Color(0.9f, 0.25f, 0.2f);     //red = theyre about to leave

    readonly Dictionary<Order, OrderCard> cards = new Dictionary<Order, OrderCard>();   //which card belongs to which order
    readonly List<Order> gone = new List<Order>();   //orders whose card has to be removed this frame

    void Update()
    {
        if (cardPrefab == null) return;
        if (cardParent == null) cardParent = transform;

        //if game is over remove all cards
        if (GameManager.Instance != null && GameManager.Instance.IsOver)
        {
            foreach (OrderCard c in cards.Values)
                if (c != null) Destroy(c.gameObject);
            cards.Clear();
            return;
        }

        //every order thats still waiting gets a card (if it doesnt have one yet) and the bar gets updated
        foreach (Order order in OrderManager.Active)
        {
            if (order.served) continue;

            if (!cards.TryGetValue(order, out OrderCard card))
            {
                card = Instantiate(cardPrefab, cardParent);
                card.Setup(order);
                cards.Add(order, card);
            }
            card.SetBar(order.patience, BarColour(order.patience));
        }

        //if the order got served or the customer left/got killed, remove its card
        gone.Clear();
        foreach (var pair in cards)
        {
            bool stillWaiting = false;
            foreach (Order order in OrderManager.Active)
                if (order == pair.Key && !order.served) { stillWaiting = true; break; }
            if (!stillWaiting) gone.Add(pair.Key);
        }
        foreach (Order order in gone)
        {
            if (cards[order] != null) Destroy(cards[order].gameObject);
            cards.Remove(order);
        }
    }

    //bar goes green -> yellow -> red as patience goes down
    Color BarColour(float amount)
    {
        return amount > 0.5f
            ? Color.Lerp(midColour, fullColour, (amount - 0.5f) * 2f)
            : Color.Lerp(lowColour, midColour, amount * 2f);
    }
}
