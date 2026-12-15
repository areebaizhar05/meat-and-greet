using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialScreen : MonoBehaviour
{
    void Start() => GameManager.Instance.OpenShop();

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.spaceKey.wasPressedThisFrame) return;

        GameManager.Instance.CloseShop();
        gameObject.SetActive(false);
    }
}
