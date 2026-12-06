using UnityEngine;


public class AnomalyLook : MonoBehaviour
{
    public RuntimeAnimatorController[] controllers;   
    public Sprite[] firstFrames;                      

    void Awake()
    {
        if (controllers == null || controllers.Length == 0) return;

        int pick = Random.Range(0, controllers.Length);
        GetComponentInChildren<Animator>().runtimeAnimatorController = controllers[pick];

        if (firstFrames != null && pick < firstFrames.Length)
            GetComponentInChildren<SpriteRenderer>().sprite = firstFrames[pick];
    }
}
