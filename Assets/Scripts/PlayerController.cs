using UnityEngine;
using UnityEngine.Tilemaps;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

//the all in one player script
//1 Update func (input, actions, animation) 1 FixedUpdate func (physics movement).
//
//PLAYER CONTROLS:
// WASD / arrows = move
// E = use the closest thing nearby for picking and srving orders
// Q = clean the closest dirty table
// F = kill the nearest customer or anomaly
// R = restart after game over (handled by the GameManager)
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [Tooltip("The player's feet must stay on a tile of this tilemap. Defaults to the object named 'floor'.")]
    [SerializeField] private Tilemap walkableArea;
    [Tooltip("Extra gap kept between the feet and the floor edge, in world units.")]
    [SerializeField, Min(0f)] private float edgePadding = 0.05f;

    [Header("Interaction")]
    public float radius = 1.2f;
    public bool holdingPlate;            //is the player carrying a plate? (only one at a time)
    public int heldDish = -1;   //which dish is being carried (0, 1, 2)
    public GameObject heldPlateVisual;

    [Header("Animation")]
    [Tooltip("Animator on the Visual child. Found automatically if left empty.")]
    [SerializeField] private Animator animator;

    public static PlayerController Active { get; private set; }

    //bottom-centre of the feet collider. Meat pickups use this.
    public Vector2 FeetPosition
    {
        get
        {
            var b = playerCollider.bounds;
            return new Vector2(b.center.x, b.min.y);
        }
    }

    Rigidbody2D body;
    BoxCollider2D playerCollider;
    Vector2 moveInput;
    CafeCustomerSpawner spawner;

    void OnEnable() => Active = this;

    void OnDisable()
    {
        if (Active == this) Active = null;
    }

    //Rigidbody 2D and Box Collider 2D settings come from the Inspector (the collider should be a small box around her feet).
    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<BoxCollider2D>();

        if (walkableArea == null)
        {
            var floor = GameObject.Find("floor");
            if (floor != null) walkableArea = floor.GetComponent<Tilemap>();
        }

        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        spawner = FindFirstObjectByType<CafeCustomerSpawner>();
    }

    
    void Update()
    {
        if (heldPlateVisual != null)
        {
            heldPlateVisual.SetActive(holdingPlate);
            if (holdingPlate && heldDish >= 0)
            {
                SpriteRenderer sr = heldPlateVisual.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = DishData.Get(heldDish).sprite;
            }
        }

        //game over (or pause when in shop): stand still, ignore E/Q/F. (R is the GameManager's job.)
        if (GameManager.Instance != null && (GameManager.Instance.IsOver || GameManager.Instance.ShopOpen))
        {
            moveInput = Vector2.zero;
            Animate();
            return;
        }

        ReadMoveInput();
        Animate();

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return;
        if (Keyboard.current.eKey.wasPressedThisFrame) PressE();
        if (Keyboard.current.qKey.wasPressedThisFrame) PressQ();
        if (Keyboard.current.fKey.wasPressedThisFrame) PressF();
#endif
    }

    void FixedUpdate()
    {
        var view = Camera.main;
        Vector3 screenDirection = view == null
            ? new Vector3(moveInput.x, moveInput.y, 0f)
            : view.transform.right * moveInput.x + view.transform.up * moveInput.y;
        Vector2 gridDirection = new Vector2(screenDirection.x, screenDirection.y);
        if (gridDirection.sqrMagnitude > 0f) gridDirection.Normalize();

        Vector2 step = gridDirection * moveSpeed * Time.fixedDeltaTime;

        //stay on the floor. If the full step leaves it, try sliding along one axis.
        if (!CanStandAfter(step))
        {
            if (CanStandAfter(new Vector2(step.x, 0f))) step = new Vector2(step.x, 0f);
            else if (CanStandAfter(new Vector2(0f, step.y))) step = new Vector2(0f, step.y);
            else step = Vector2.zero;
        }

        //velocity (not MovePosition) lets the physics solver stop us at colliders.
        body.linearVelocity = step / Time.fixedDeltaTime;
    }

    // movement direcitons (wasd or up down left right)

    void ReadMoveInput()
    {
        moveInput = new Vector2(
            (Pressed(KeyCode.D, Key.D) || Pressed(KeyCode.RightArrow, Key.RightArrow) ? 1f : 0f) -
            (Pressed(KeyCode.A, Key.A) || Pressed(KeyCode.LeftArrow, Key.LeftArrow) ? 1f : 0f),
            (Pressed(KeyCode.W, Key.W) || Pressed(KeyCode.UpArrow, Key.UpArrow) ? 1f : 0f) -
            (Pressed(KeyCode.S, Key.S) || Pressed(KeyCode.DownArrow, Key.DownArrow) ? 1f : 0f));
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }

    static bool Pressed(KeyCode legacyKey, Key inputKey)
    {
        bool pressed = false;
#if ENABLE_INPUT_SYSTEM
        pressed = Keyboard.current != null && Keyboard.current[inputKey].isPressed;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        pressed = pressed || Input.GetKey(legacyKey);
#endif
        return pressed;
    }

    bool CanStandAfter(Vector2 offset)
    {
        if (walkableArea == null) return true;

        var b = playerCollider.bounds;
        float minX = b.min.x - edgePadding + offset.x;
        float maxX = b.max.x + edgePadding + offset.x;
        float minY = b.min.y - edgePadding + offset.y;
        float maxY = b.max.y + edgePadding + offset.y;

        bool ok = OnFloor(minX, minY) && OnFloor(maxX, minY) && OnFloor(minX, maxY) && OnFloor(maxX, maxY);

        //if we somehow start off the floor, don't trap the player there.
        if (!ok && offset != Vector2.zero && !CanStandAfter(Vector2.zero)) return true;
        return ok;
    }

    bool OnFloor(float x, float y)
    {
        return walkableArea.HasTile(walkableArea.WorldToCell(new Vector3(x, y, 0f)));
    }

    //animation movemnt

    void Animate()
    {
        if (animator == null) return;
        animator.SetFloat("Speed", moveInput.magnitude);

        //only update direction while moving, so idle keeps the last facing.
        if (moveInput.sqrMagnitude > 0.01f)
        {
            animator.SetFloat("MoveX", moveInput.x);
            animator.SetFloat("MoveY", moveInput.y);
        }
    }

    //players actions each key

    void PressE()
    {
        Interactable target = FindClosest();
        if (target != null) target.Interact(this);
        else Debug.Log("[Player] Nothing to interact with");
    }

    void PressQ()
    {
        bool cleaned = spawner != null && spawner.CleanTableNear(transform.position, radius);
        if (!cleaned) Debug.Log("[Table] No dirty table nearby");
    }

    void PressF()
    {
        if (RatAnomaly.Active != null && RatAnomaly.Active.TryKill(transform.position, radius)) return;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, radius))
        {
            CafeCustomer customer = hit.GetComponentInParent<CafeCustomer>();
            if (customer != null)
            {
                customer.Kill();   //the customer tells the GameManager what was killed
                return;
            }
        }
        Debug.Log("[ACTION: KILL] Nobody nearby");
    }

    //closest object in range that can be used right now.
    Interactable FindClosest()
    {
        Interactable closest = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, radius))
        {
            Interactable thing = hit.GetComponentInParent<Interactable>();
            if (thing == null || !thing.CanInteract(this)) continue;

            float distance = Vector2.Distance(hit.transform.position, transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = thing;
            }
        }
        return closest;
    }

    //reach circle in the Scene view when the Player is selected.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
