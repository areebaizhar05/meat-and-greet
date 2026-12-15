using UnityEngine;


public class AnomalyLook : MonoBehaviour 
{
    public RuntimeAnimatorController[] controllers;   
    public Sprite[] firstFrames;                      

    static int lastPick = -1;

    void Awake()
    {
        if (controllers == null || controllers.Length == 0) return;

        int pick = Random.Range(0, controllers.Length);
        if (controllers.Length > 1)
        {
            while (pick == lastPick)
                pick = Random.Range(0, controllers.Length);
        }
        lastPick = pick;

        GetComponentInChildren<Animator>().runtimeAnimatorController = controllers[pick];

        if (firstFrames != null && pick < firstFrames.Length)
            GetComponentInChildren<SpriteRenderer>().sprite = firstFrames[pick];
    }
}