using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

//one per scene. Owns the round: coins, meat, sanity, the 3 minute timer, game over and restart.
//other scripts only REPORT what happened (table cleaned, customer killed...). The rules for
//how many coins / how much sanity that is worth all live here, so balancing is one place.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Round")]
    public float roundSeconds = 180f;      //3 minutes

    [Header("Coins")]
    public int coinsForCleanTable = 3;     //cleaned a normal customer's table
    public int coinsServedAnomaly = -3;    //cleaned the table of an anomaly you served
    public int coinsUnservedLeft = -1;     //normal customer walked out without food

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

    int mistakes;   //sanity hits this round, sent to analytics as "strikes"

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;   //in case the last round ended frozen
        TimeLeft = roundSeconds;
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
            EndGame("Time's up!");
        }
        if (hud != null) hud.SetTimer(TimeLeft);
    }

    // ---------- things that happen in the cafe ----------

    //player pressed Q on a dirty table.
    public void TableCleaned(bool servedAnomalyHere)
    {
        AddCoins(servedAnomalyHere ? coinsServedAnomaly : coinsForCleanTable);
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

    //player pressed F on someone.
    public void Killed(bool wasAnomaly)
    {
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

    // ---------- helpers ----------

    void AddCoins(int amount)
    {
        if (IsOver || amount == 0) return;
        Coins += amount;
        if (hud != null) hud.SetCoins(Coins);
    }

    void LoseSanity(float amount, string reason)
    {
        if (IsOver) return;
        mistakes++;
        GameAnalytics.Record("strikeAdded", "reason", reason);   //same event name as the strike system, so the dashboard keeps working
        Debug.Log("[Sanity] " + reason + " (-" + Mathf.RoundToInt(amount * 100f) + "%)");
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

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
