using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

//singleton main hub of the whole game, all fucntions likee coin count strike coutn etc are called in ehre.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Round")]
    public float roundSeconds = 12f;      //2 minutes

    [Header("Coins")]
    public int startingCoins = 10;
    public int coinsForCleanTable = 3;     //cleaned a normal customer's table
    public int coinsServedAnomaly = -3;    //cleaned the table of an anomaly you served
    public int coinsUnservedLeft = -1;     //normal customer walked out without food
    public int coinsWrongDish = -1;        //served the wrong dish to a normal customer

    [Header("Sanity (1 = full bar)")]
    public float sanityKillCustomer = 1f / 3f;     //lost for killing a normal customer
    public float sanityAnomalyEscaped = 1f / 6f;   //lost when an anomaly walks out unserved and alive
    public float sanityServedAnomaly = 0f;         //lost when a served anomaly walks out (0 = coins only)
    public float sanityKillAnomaly = 1f / 8f;      //gained for killing an anomaly

    [Header("UI")]
    public GameHUD hud;

    public int Coins { get; private set; }
    public int Meat { get; private set; }
    public float Sanity { get; private set; } = 1f;
    public float TimeLeft { get; private set; }
    public bool IsOver { get; private set; }
    public bool ShopOpen { get; private set; }

    public float Progress => roundSeconds > 0f ? 1f - TimeLeft / roundSeconds : 0f;   //how far the round is, 0 = just started, 1 = over

    int mistakes;   //sanity hits this round, sent to analytics as "strikes"

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;   //in case the last round ended frozen
        TimeLeft = roundSeconds;
        Coins = startingCoins; 
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        GameAnalytics.RoundStarted();
        if (hud != null)
        {
            hud.HideGameOver();
            hud.SetCoins(Coins);
            hud.SetMeat(Meat);
            hud.SetSanity(Sanity);
            hud.SetTimer(TimeLeft);
        }
    }

    void Update()
    {
        if (IsOver)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                Restart();
            return;
        }

        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            EndGame("You reached the end of your shift. Good work today!");
        }
        if (hud != null) hud.SetTimer(TimeLeft);
    }

    public void OpenShop()
    {
        if (IsOver || ShopOpen) return;
        ShopOpen = true;
        Time.timeScale = 0f;   // freezes customers, timers, spawner
    }

    public void CloseShop()
    {
        if (!ShopOpen) return;
        ShopOpen = false;
        if (!IsOver) Time.timeScale = 1f;
    }

    //in gameplay options:

    //player pressed Q on a dirty table. payout = coins for the dish that was served there.
    public void TableCleaned(bool servedAnomalyHere, int payout)
    {
        int amount = servedAnomalyHere ? coinsServedAnomaly : payout;
        AddCoins(amount);
        Debug.Log("[Coins] Table cleaned: " + (amount >= 0 ? "+" : "") + amount + " (now " + Coins + ")");
    }

    //served the wrong dish to a normal customer.
    public void WrongDishServed()
    {
        AddCoins(coinsWrongDish);
    }

    //a normal customer got up without being served.
    public void CustomerLeftUnserved()
    {
        AddCoins(coinsUnservedLeft);
    }

    //an anomaly made it out the door alive.
    public void AnomalyEscaped(bool wasServed)
    {
        if (wasServed)
        {
            if (sanityServedAnomaly > 0f) LoseSanity(sanityServedAnomaly, "You shouldn't have served it");
        }
        else
        {
            LoseSanity(sanityAnomalyEscaped, "Anomaly slipped away...");
        }
    }

    //player pressed F on customer
    public void Killed(bool wasAnomaly)
    {
        if (wasAnomaly && AudioManager.Instance != null) AudioManager.Instance.PlaySquish();
        if (wasAnomaly) ChangeSanity(sanityKillAnomaly);
        else LoseSanity(sanityKillCustomer, "Killed a customer");
    }

    //player walked over the meat from one anomaly.
    public void MeatCollected(int count)
    {
        if (IsOver) return;
        Meat += count;
        if (hud != null) hud.SetMeat(Meat);
    }

    //resource manage


    public void AddCoins(int amount)
    {
        if (IsOver || amount == 0) return;
        Coins = Mathf.Max(0, Coins + amount);
        if (hud != null) hud.SetCoins(Coins);
        if (amount > 0 && AudioManager.Instance != null) AudioManager.Instance.PlayCash();
    }

    // Returns false (and changes nothing) if the player can't afford it.
    public bool TrySpendCoins(int amount)
    {
        if (IsOver || amount > Coins) return false;
        Coins -= amount;
        if (hud != null) hud.SetCoins(Coins);
        return true;
    }

    public bool TrySpendMeat(int amount)
    {
        if (IsOver || amount > Meat) return false;
        Meat -= amount;
        if (hud != null) hud.SetMeat(Meat);
        return true;
    }

    public void AddMeat(int amount)
    {
        if (IsOver) return;
        Meat += amount;
        if (hud != null) hud.SetMeat(Meat);
    }

    void LoseSanity(float amount, string reason)
    {
        if (IsOver) return;
        mistakes++;
        GameAnalytics.Record("strikeAdded", "reason", reason);   //same event name as the strike system, so the dashboard keeps working
        Debug.Log("[Sanity] " + reason + " (-" + Mathf.RoundToInt(amount * 100f) + "%)");
        if (AudioManager.Instance != null) AudioManager.Instance.PlayOof();
        ChangeSanity(-amount);
    }

    void ChangeSanity(float amount)
    {
        if (IsOver) return;
        Sanity = Mathf.Clamp01(Sanity + amount);
        if (hud != null) hud.SetSanity(Sanity);

        //tiny margin so 3 x (1/3) really reaches zero despite float rounding
        if (Sanity <= 0.001f)
        {
            Sanity = 0f;
            EndGame("You lost your mind...");
        }
    }

    void EndGame(string reason)
    {
        if (IsOver) return;
        IsOver = true;
        Time.timeScale = 0f;   //freezes customers, spawner, meat and the timer
        Debug.Log("GAME OVER: " + reason + " Coins " + Coins + ", Meat " + Meat + ". Press R to restart.");

        if (hud != null) hud.ShowGameOver(reason, Coins, Meat);

        GameAnalytics.Record("gameOver", "strikes", mistakes);
        GameAnalytics.Flush();
    }

    //press R

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
