using UnityEngine;
using UnityEngine.UI;

//star rating on the game over screen, lights up 0-5 stars depending on how many coins u got
//its inside GameOverPanel so it updates by itself whenever the panel shows up
public class StarRating : MonoBehaviour
{
    public Image[] stars;                                   //the 5 star images (left to right)
    public int[] coinsNeeded = { 20, 40, 60, 80, 95 };      //coins u need for 1, 2, 3, 4, 5 stars
    public Color earnedColour = Color.white;                //white = star stays its normal yellow
    public Color missingColour = new Color(0.2f, 0.2f, 0.2f, 0.6f);   //dark see through star for the ones u didnt get

    //runs when the game over panel turns on
    void OnEnable()
    {
        int coins = GameManager.Instance != null ? GameManager.Instance.Coins : 0;
        Show(coins);
    }

    //counts how many stars the coins are worth
    public int StarsFor(int coins)
    {
        int earned = 0;
        foreach (int need in coinsNeeded)
            if (coins >= need) earned++;
        return earned;
    }

    //colours the earned stars yellow and the rest dark
    public void Show(int coins)
    {
        int earned = StarsFor(coins);
        for (int i = 0; i < stars.Length; i++)
            if (stars[i] != null) stars[i].color = i < earned ? earnedColour : missingColour;
    }
}
