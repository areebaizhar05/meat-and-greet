using TMPro;
using UnityEngine;
using UnityEngine.UI;

//the GameManager calls these methods whenever something changes. dispaly resources like coin and meat count, sanity, timer, gaemover screen 
public class GameHUD : MonoBehaviour
{
    [Header("Top right")]
    public TMP_Text coinText;
    public TMP_Text meatText;

    [Header("Top middle")]
    public TMP_Text timerText;
    public float timerWarningSeconds = 30f;   //timer turns red below this

    [Header("Bottom")]

    [Header("Low sanity warning")]
    public CanvasGroup sanityWarning;        
    public float sanityWarningLevel = 0.35f;   //shows at or below this (1/3 = after two customer kills)
    bool warningOn;
    public Slider sanityBar;
    public Image sanityFill;                  //the Fill image inside the slider
    public Color sanityFull = new Color(0.35f, 0.85f, 0.4f);
    public Color sanityEmpty = new Color(0.85f, 0.2f, 0.2f);

    [Header("Game over")]
    public GameObject gameOverPanel;
    public TMP_Text gameOverReasonText;
    public TMP_Text summaryText;

    public void SetCoins(int coins) { if (coinText) coinText.text = coins.ToString(); }

    public void SetMeat(int meat) { if (meatText) meatText.text = meat.ToString(); }

    public void SetTimer(float secondsLeft)
    {
        if (!timerText) return;
        int total = Mathf.CeilToInt(secondsLeft);
        timerText.text = (total / 60) + ":" + (total % 60).ToString("00");
        timerText.color = secondsLeft <= timerWarningSeconds ? sanityEmpty : Color.white;
    }

    public void SetSanity(float value)
    {
        if (sanityBar) sanityBar.value = value;
        if (sanityFill) sanityFill.color = Color.Lerp(sanityEmpty, sanityFull, value);
        warningOn = value <= sanityWarningLevel;
    }

    void Update()
    {
        if (sanityWarning == null) return;
        if (!warningOn) { sanityWarning.alpha = 0f; return; }
        sanityWarning.alpha = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 6f);  
    }

    public void ShowGameOver(string reason, int coins, int meat) // gameover screen
    {
        warningOn = false;
        if (gameOverReasonText) gameOverReasonText.text = reason;
        if (summaryText) summaryText.text = "Coins collected: " + coins + "\nMeat collected: " + meat;
        if (gameOverPanel) gameOverPanel.SetActive(true);
    }

    public void HideGameOver() // keep it hidden lowk until event is triggered
    {
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }
}
