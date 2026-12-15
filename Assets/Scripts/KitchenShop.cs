using TMPro;
using UnityEngine;
using UnityEngine.UI;

//Kitchen: spend meat, cook a dish onto the counter. Circles you can't use are greyed out.
public class KitchenShop : ShopPanel
{
    [System.Serializable]
    public class Offer
    {
        public Button button;       //the circle
        public TMP_Text priceText;  //the "x1" text next to the meat icon
        public int dish;            //0, 1 or 2 (index in DishData)
    }

    public Offer[] offers;
    public KitchenCounter counter;
    public TMP_Text slotsText;        //optional: shows "Counter: 1/3"
    public GameObject fullMessage;    //shown only when the counter is full
    public GameObject titleText;      //"CLICK TO COOK YOUR DISH", hidden when the counter is full

    void Start()
    {
        for (int i = 0; i < offers.Length; i++)
        {
            Offer offer = offers[i];
            offer.priceText.text = "x" + DishData.Get(offer.dish).meatCost;
            offer.button.onClick.AddListener(() => Cook(offer));
        }
    }

    void Cook(Offer offer)
    {
        if (counter.Cook(offer.dish))
            Debug.Log("[Kitchen] Cooked dish " + (offer.dish + 1));
        Refresh();
    }

    protected override void Refresh()
    {
        bool full = !counter.HasSpace;

        foreach (Offer offer in offers)
        {
            bool canCook = !full && GameManager.Instance.Meat >= DishData.Get(offer.dish).meatCost;
            offer.button.interactable = canCook;

            CanvasGroup group = offer.button.GetComponent<CanvasGroup>();
            if (group == null) group = offer.button.gameObject.AddComponent<CanvasGroup>();
            group.alpha = canCook ? 1f : 0.4f;
        }

        if (fullMessage != null) fullMessage.SetActive(full);
        if (titleText != null) titleText.SetActive(!full);
        if (slotsText != null) slotsText.text = "Counter: " + counter.Count + "/" + counter.Capacity;
    }
}