using TMPro;
using UnityEngine;
using UnityEngine.UI;

//pantry is just for buying meat only when u can afford it
//so the circles get greyed out when player is poor lol
public class PantryShop : ShopPanel
{
    [System.Serializable]
    public class Offer
    {
        public Button button;       //the circle stuff u click to buy meat yum
        public TMP_Text priceText;  //the price of each meat bundle
        public int meat;         
        public int coinPrice; 
    }

    public Offer[] offers;

    void Start()
    {
        for (int i = 0; i < offers.Length; i++)
        {
            Offer offer = offers[i];
            offer.priceText.text = "x" + offer.coinPrice;
            offer.button.onClick.AddListener(() => Buy(offer));
        }
    }

    void Buy(Offer offer)
    {
        if (GameManager.Instance.TrySpendCoins(offer.coinPrice))
        {
            GameManager.Instance.AddMeat(offer.meat);
            Debug.Log("[Pantry] Bought " + offer.meat + " meat for " + offer.coinPrice + " coins");
        }
        Refresh();
    }

    protected override void Refresh()
    {
        foreach (Offer offer in offers)
        {
            bool canAfford = GameManager.Instance.Coins >= offer.coinPrice;
            offer.button.interactable = canAfford;

            CanvasGroup group = offer.button.GetComponent<CanvasGroup>();
            if (group == null) group = offer.button.gameObject.AddComponent<CanvasGroup>();
            group.alpha = canAfford ? 1f : 0.4f;   // grey out
        }
    }
}