using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

//sits at the entrance. Spawns customers, but only at clean tables.
//table life: Clean -> Occupied -> Dirty (only if the customer was served) -> Clean (player presses Q).
public class CafeCustomerSpawner : MonoBehaviour
{
    public enum TableState { Clean, Occupied, Dirty }

    public CafeCustomer customerPrefab;
    public CafeCustomer anomalyPrefab;   //the Anomaly prefab
    public Texture2D[] customerSheets;   //random look for each customer
    public Transform[] seats;            //one empty object per stool
    public Tilemap floor;               

    public float firstDelay = 1f; //delay before 1st cusotmer spawn
  

    [Header("Pace (start of round -> end of round)")]
    public Vector2 gapAtStart = new Vector2(5f, 8f);    //gap between customers at start of round, slow
    public Vector2 gapAtEnd = new Vector2(1.5f, 3f);    //gap near the end, way faster
    public float waitMultiplierAtStart = 1.5f;          //at start customers wait longer (1.5x the wait seconds on the prefab)
    public float waitMultiplierAtEnd = 0.6f;            //near the end they get impatient (0.6x)


    public Vector2 feetClearance = new Vector2(0.6f, 0.3f);
    public int firstAnomalyMax = 5;      //first anomaly is customer number 1 to this

    CafeNavGrid grid;
    TableState[] tables;
    bool[] servedAnomalyAt;   //true while a table is dirty because an anomaly was served there
    int[] payoutAt;   //coins this table pays when cleaned (0 if the wrong dish was served)
    float timer;
    int customersSpawned;
    int nextAnomalyAt;

    void Start()
    {
        if (floor == null)
            floor = GameObject.Find("floor").GetComponent<Tilemap>();
        grid = new CafeNavGrid(floor, feetClearance);

        //every table starts clean.
        tables = new TableState[seats.Length];
        servedAnomalyAt = new bool[seats.Length];
        payoutAt = new int[seats.Length];
        for (int i = 0; i < tables.Length; i++)
            tables[i] = TableState.Clean;

        OrderManager.Clear(); //empty order list
        //Debug.Log("[Table] All " + tables.Length + " tables are clean"); lowk dont need console anymore because audios and table cards would coop
        timer = firstDelay;

        customersSpawned = 0;
        nextAnomalyAt = Random.Range(1, firstAnomalyMax + 1);
    }

    //called by the customer when a plate is served
    public void SetPayout(int table, int payout)
    {
        payoutAt[table] = payout;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        int table = PickCleanTable();
        if (table == -1)
        {
            timer = 0.5f;   //no clean table, check again soon
            return;
        }

        SpawnCustomer(table);
        //timer = Random.Range(minGap, maxGap);

        Vector2 gap = Vector2.Lerp(gapAtStart, gapAtEnd, Progress());
        timer = Random.Range(gap.x, gap.y);
    }

    //returns a random clean table, or -1 if there is none.
    int PickCleanTable()
    {
        List<int> cleanTables = new List<int>();
        for (int i = 0; i < tables.Length; i++)
        {
            if (tables[i] == TableState.Clean)
                cleanTables.Add(i);
        }

        if (cleanTables.Count == 0) return -1;
        return cleanTables[Random.Range(0, cleanTables.Count)];
    }

    void SpawnCustomer(int table)
    {
        customersSpawned++;
        bool anomaly = anomalyPrefab != null && customersSpawned == nextAnomalyAt;

        Texture2D look = null;     //anomalies dont need a sheet, their Animator does the look lwk
        CafeCustomer customer;
        if (anomaly)
        {
            customer = Instantiate(anomalyPrefab, transform.position, Quaternion.identity);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayAnomalyEnter();
            Debug.Log("Customer In!!");
            nextAnomalyAt = customersSpawned + Random.Range(3, 7);   //next one in 3 to 6 customers
            //Debug.Log("[Spawner] Anomaly arrived (customer #" + customersSpawned + ")");
            Debug.Log("Customer In??"); // for playtesting funny
        }
        else
        {
            look = customerSheets[Random.Range(0, customerSheets.Length)];
            customer = Instantiate(customerPrefab, transform.position, Quaternion.identity);
        }
        customer.waitSeconds *= Mathf.Lerp(waitMultiplierAtStart, waitMultiplierAtEnd, Progress());
        tables[table] = TableState.Occupied;
        customer.Init(this, grid, look, table, seats[table].position, transform.position);
    }

    //called by a customer when it gets up to leave (or is killed).
    public void CustomerLeft(int table, bool wasServed, bool wasAnomaly)
    {
        TableVisuals visuals = TableVisuals.Get(table);
        visuals?.SetPlate(false);   //the plate goes away when the customer gets up

        if (wasServed)
        {
            tables[table] = TableState.Dirty;
            servedAnomalyAt[table] = wasAnomaly;   //cleaning this table later costs coins instead of earning them
            visuals?.SetDirty(true);
            Debug.Log("[Table] Table " + (table + 1) + " is dirty. Press Q near it to clean.");
        }
        else
        {
            tables[table] = TableState.Clean;
            visuals?.SetDirty(false);
            //Debug.Log("[Table] Table " + (table + 1) + " is free (customer was not served)");
            payoutAt[table] = 0;
        }
    }

    //called by the player on Q. Cleans the first dirty table in range.
    public bool CleanTableNear(Vector2 playerPosition, float range)
    {
        for (int i = 0; i < tables.Length; i++)
        {
            if (tables[i] != TableState.Dirty) continue;

            //use the table's visual position if it has one, otherwise the seat.
            TableVisuals visuals = TableVisuals.Get(i);
            Vector2 anchor = visuals != null ? (Vector2)visuals.transform.position : (Vector2)seats[i].position;

            if (Vector2.Distance(anchor, playerPosition) <= range)
            {
                tables[i] = TableState.Clean;
                visuals?.SetDirty(false);
                //Debug.Log("[Table] Table " + (i + 1) + " cleaned");
                if (GameManager.Instance != null) GameManager.Instance.TableCleaned(servedAnomalyAt[i], payoutAt[i]);
                servedAnomalyAt[i] = false;
                payoutAt[i] = 0;
                return true;
            }
        }
        return false;
    }

    //green circle = entrance, cyan circles = seats (only in the scene view)

    float Progress() => GameManager.Instance != null ? GameManager.Instance.Progress : 0f;
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
        if (seats == null) return;
        Gizmos.color = Color.cyan;
        foreach (Transform s in seats)
            if (s != null) Gizmos.DrawWireSphere(s.position, 0.2f);
    }
}
