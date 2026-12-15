using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RatAnomaly : MonoBehaviour
{
    public static RatAnomaly Active { get; private set; }

    public Tilemap floor;
    public KitchenCounter counter;
    public Transform door;
    public Transform stealPoint;
    public Transform[] lapPoints;
    public Animator animator;
    public SpriteRenderer dishRenderer;
    public GameObject blood;
    public float speed = 1.8f;
    public float firstArrival = 20f;

    public float minComeBackAfter = 15f;
    public float maxComeBackAfter = 60f;

    enum State { Away, Lapping, Stealing, Escaping, Exiting }
    State state;

    CafeNavGrid grid;
    List<Vector3> path;
    int pathIndex;
    int nextLapPoint;
    int pointsLeft;
    int dish = -1;
    float timer;

    void Awake() => Active = this;

    void Start()
    {
        grid = new CafeNavGrid(floor, new Vector2(0.4f, 0.2f));
        Hide(firstArrival);
    }

    void Update()
    {
        if (state == State.Away)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) Appear();
            return;
        }

        if (state == State.Lapping && counter.Count > 0)
        {
            state = State.Stealing;
            WalkTo(stealPoint.position);
        }

        if (!Move()) return;

        if (state == State.Lapping) GoToNextLapPoint();
        else if (state == State.Stealing) Steal();
        else if (state == State.Exiting) Escape();
        else if (pointsLeft > 0)
        {
            pointsLeft--;
            GoToNextLapPoint();
        }
        else
        {
            state = State.Exiting;
            WalkTo(door.position);
        }
    }

    void Appear()
    {
        transform.position = door.position;
        animator.gameObject.SetActive(true);
        state = State.Lapping;
        GoToNextLapPoint();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayAnomalyEnter();
    }

    void Hide(float wait)
    {
        state = State.Away;
        timer = wait;
        dish = -1;
        dishRenderer.enabled = false;
        animator.gameObject.SetActive(false);
    }

    void Steal()
    {
        dish = counter.StealDish();
        if (dish < 0)
        {
            state = State.Lapping;
        }
        else
        {
            state = State.Escaping;
            pointsLeft = lapPoints.Length - 1;
            dishRenderer.sprite = DishData.Get(dish).sprite;
            dishRenderer.enabled = true;
        }
        GoToNextLapPoint();
    }
    void Escape()
    {
        counter.LoseStolenDish();
        if (GameManager.Instance != null) GameManager.Instance.AnomalyEscaped(false);
        Hide(Random.Range(minComeBackAfter, maxComeBackAfter));
    }

    public bool TryKill(Vector2 from, float range)
    {
        if (state == State.Away || Vector2.Distance(from, transform.position) > range) return false;

        if (dish >= 0) counter.ReturnDish(dish);
        if (blood != null) Instantiate(blood, transform.position, Quaternion.identity);
        if (GameManager.Instance != null) GameManager.Instance.Killed(true);
        Hide(Random.Range(minComeBackAfter, maxComeBackAfter));
        return true;
    }

    void GoToNextLapPoint()
    {
        WalkTo(lapPoints[nextLapPoint].position);
        nextLapPoint = (nextLapPoint + 1) % lapPoints.Length;
    }

    void WalkTo(Vector3 target)
    {
        path = grid.FindPath(transform.position, target) ?? new List<Vector3> { target };
        pathIndex = 0;
    }

    bool Move()
    {
        Vector3 target = path[pathIndex];
        target.z = transform.position.z;
        Vector3 direction = target - transform.position;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (direction.sqrMagnitude > 0.0001f)
        {
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y) * 0.9f)
                animator.Play(direction.x > 0f ? "RatRight" : "RatLeft");
            else
                animator.Play(direction.y > 0f ? "RatBack" : "RatFront");
        }

        if (transform.position == target) pathIndex++;
        return pathIndex >= path.Count;
    }
}
