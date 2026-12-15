using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

//Base for the pantry and kitchen shops so it opens a panel + pauses game + closes with X or Esc.
public class ShopPanel : MonoBehaviour
{
    public GameObject panel;     //dim overlay + circles which is not visible until player comes there 
    public Button closeButton; //x button to close hehe

    public bool IsOpen => panel != null && panel.activeSelf;

    protected virtual void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
    }

    void Update()
    {
        if (IsOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Open()
    {
        GameManager gm = GameManager.Instance;
        if (IsOpen || gm == null || gm.IsOver || gm.ShopOpen) return;
        panel.SetActive(true);
        gm.OpenShop();
        Refresh();
    }

    public void Close()
    {
        if (!IsOpen) return;
        panel.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.CloseShop();
    }

    protected virtual void Refresh() { }
}