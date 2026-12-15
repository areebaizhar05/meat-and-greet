using TMPro;
using UnityEngine;
using UnityEngine.UI;

//this is one order card: dish pic, table number and the patience bar
//its on the OrderCard prefab, OrderBoard is the one that makes and deletes them
public class OrderCard : MonoBehaviour
{
    public Image dishImage;      //the dish png
    public TMP_Text tableText;   //says "Table 3" etc
    public Image barFill;        //the coloured part of the bar, gets smaller from right to left

    //puts the right dish pic and table number on the card
    public void Setup(Order order)
    {
        if (dishImage) dishImage.sprite = DishData.Get(order.dish).sprite;
        if (tableText) tableText.text = "Table " + (order.table + 1);
    }

    //amount 1 = full bar, 0 = empty bar (customer left)
    public void SetBar(float amount, Color colour)
    {
        if (!barFill) return;
        RectTransform r = barFill.rectTransform;
        r.anchorMin = new Vector2(0f, 0f);
        r.anchorMax = new Vector2(Mathf.Clamp01(amount), 1f);   //right edge moves left as time runs out
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
        barFill.color = colour;
    }
}
