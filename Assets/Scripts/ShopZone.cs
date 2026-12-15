using UnityEngine;

// Put on an invisible trigger area. Opens the shop when the player walks in.
public class ShopZone : MonoBehaviour
{
    public ShopPanel shop;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            shop.Open();
    }
}