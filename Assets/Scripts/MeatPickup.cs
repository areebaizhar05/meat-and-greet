using System.Collections.Generic;
using UnityEngine;


public class MeatPickup : MonoBehaviour
{
    public float gravity = 25f;        
    public float bounciness = 0.5f;    
    public float pickupRadius = 0.7f;  

    Vector2 ground;      
    float height;        
    float upSpeed;       
    Vector2 slide;      
    float z;
    bool landed;
    bool collected;
    List<MeatPickup> group;   

    public void Launch(List<MeatPickup> pieces)
    {
        group = pieces;
        ground = transform.position;
        z = transform.position.z;
        upSpeed = Random.Range(6f, 8f);
        slide = Random.insideUnitCircle.normalized * Random.Range(0.8f, 1.8f);
    }

    void Update()
    {
        if (collected || group == null) return;

        if (!landed)
        {
            float dt = Time.deltaTime;
            upSpeed -= gravity * dt;
            height += upSpeed * dt;
            ground += slide * dt;

            if (height <= 0f)
            {
                height = 0f;
                upSpeed = -upSpeed * bounciness;   
                slide *= 0.6f;                     
                if (upSpeed < 1.5f)              
                {
                    landed = true;
                    slide = Vector2.zero;
                }
            }

            transform.position = new Vector3(ground.x, ground.y + height, z);
            return;
        }

        PlayerController player = PlayerController.Active;
        if (player == null) return;
        if (Vector2.Distance(player.FeetPosition, ground) <= pickupRadius)
            Collect();
    }

    void Collect()
    {
        int count = group.Count;
        foreach (MeatPickup piece in group)
        {
            if (piece == null) continue;
            piece.collected = true;
            Destroy(piece.gameObject);
        }
        GameAnalytics.Record("meatCollected", "count", count);
        if (GameManager.Instance != null) GameManager.Instance.MeatCollected(count);   //3 pieces = +3 meat
    }
}
