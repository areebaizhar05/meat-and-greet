# Unity steps for the GameManager / HUD / sanity update

The code is already in `Assets/Scripts`. These are the editor steps. Do them **in this order**, because part B removes components before part C deletes their scripts.

Open the project in Unity 6000.3.13f1 and wait for it to compile. The Console should have no red errors.

---

## What changed in code (quick map)

| File | What it does now |
|---|---|
| `GameManager.cs` (new) | Owns the round: coins, meat, sanity, 3:00 timer, game over, **R** to restart. All the numbers are in its Inspector. |
| `GameHUD.cs` (new) | Sits on the Canvas and only displays values. It has **no Update**. The GameManager calls it. |
| `PlayerController.cs` | Was `PlayerInteractor.cs`. Renamed with its `.meta`, so the Player prefab keeps the component and the held-plate link. It now also contains the old `TopDownPlayerMovement` and `PlayerSpriteAnimator` code, so the player has **one Update** and **one FixedUpdate**. |
| `CafeCustomer.cs` | Reports leave/kill to the GameManager. Walking is unchanged. Customers walking through the barista is fixed in the Inspector (part D). |
| `CafeCustomerSpawner.cs` | Remembers whether a dirty table belonged to a served anomaly, so cleaning gives +3 or −3. |
| `MeatPickup.cs` | Tells the GameManager +3 meat. |
| `Assets/Sprites/UI/coin.png` (new) | Coin icon for the HUD. |

Strikes are gone. Sanity replaces them as the lose condition.

---

## A. Player prefab (one script instead of three)

1. In the Project window, double-click `Assets/Prefabs/Player.prefab` to open it.
2. Select the root **Player**. You'll see **Player Controller**. That's the old Player Interactor, renamed, with the same Radius. On **Top Down Player Movement**, click the ⋮ menu and choose **Remove Component**.
3. Select the child **Visual**. Remove **Player Sprite Animator**. **Keep the Animator.** Player Controller finds it by itself.
4. Click **Save** at the top of the Scene view, then click the back arrow to leave prefab mode.
5. In the scene, select **Player** and look at **Player Controller → Held Plate Visual**. If it says *None*, drag the **HeldPlate** object (a child of Player in the Hierarchy) into it. The link is lost if the component was ever removed and added again.
6. Still on the scene's **Player**, set her physics in the Inspector. No script changes these, so what you set is what the game uses:
   - **Rigidbody 2D:** Body Type **Dynamic**, Gravity Scale **0**, Collision Detection **Continuous**, Interpolate **Interpolate**, Constraints → tick **Freeze Rotation Z**. These are already set; just check them.
   - **Box Collider 2D:** this is her solid body, and it should only cover her **feet**. Set Offset **X 0.02, Y 0.15** and Size **X 0.5, Y 0.3**. Then click **Edit Collider**: the green box should sit around her shoes. Drag its handles if it doesn't. A box covering her whole body (like the old 1 × 1.2) makes her snag on counters and tables.

The Player root should now have: Transform, Rigidbody 2D, Box Collider 2D, Player Controller, Sorting Group.

## B. Remove the sorting script from the 11 props

1. In the Hierarchy search box, type `t:LongPropSorting`. You should get 11 objects: the six `bar_counter_single_seat_*`, `Counter_Sort`, `Partition_Sort`, and three `wall2`.
2. Click the first one, then Shift-click the last one to select all 11.
3. In the Inspector, on **Long Prop Sorting**, click ⋮ and choose **Remove Component**. It removes the script from all 11 at once. **Keep their Sorting Group components.**
4. Clear the search box.

## C. Delete the old scripts

In the Project window under `Assets/Scripts`, select these three files, right-click and choose **Delete**:

- `LongPropSorting.cs`
- `TopDownPlayerMovement.cs`
- `PlayerSpriteAnimator.cs`

Wait for the recompile. The Console should still have no red errors. If it says "missing script" somewhere, you skipped A or B on that object. Select it and remove the missing component.

## D. Customers and the barista (Sorting Group + solid collider)

The barista already has a **Sorting Group**, so it sorts by its feet. Customers had none, so each one sorted by the middle of its sprite, which sits about 0.32 units higher. A customer standing slightly *behind* you was drawn *on top of* you.

1. Open `Assets/Prefabs/Customer.prefab`. Select the root **Customer** and click **Add Component → Sorting Group**. Leave the defaults (Default layer, order 0). Save.
2. Do the same for `Assets/Prefabs/Anomaly.prefab`.

The Customer root sits at the feet, so with the group on the root, customers now sort by their feet too.

**Stop customers walking through the barista (physics settings, no code)**

Right now each customer only has a *trigger* collider. That's how E and F find them, but a trigger never blocks anything, so customers walk straight through the barista. Give each customer a second, solid collider and a Kinematic Rigidbody:

3. Open `Assets/Prefabs/Customer.prefab` and select the root **Customer**.
4. **Add Component → Rigidbody 2D**. Set **Body Type = Kinematic**. Kinematic means the customer's script still moves it, and physics won't push it around or make it fall.
5. **Add Component → Circle Collider 2D**. This is a second one. **Untick Is Trigger**, set Radius **0.2** and Offset **0, 0**.
6. Leave the first Circle Collider 2D (Radius 0.4, Is Trigger ticked) as it is. E and F still use it.
7. Save. Do steps 3–6 on `Assets/Prefabs/Anomaly.prefab` too.

Now the barista can't walk through customers, and a customer walking into the barista nudges them aside instead of passing through. Customers still pass through each other and follow the same paths as before.

If the barista gets pushed too far, or snags on seated customers, make the solid collider's Radius smaller (for example 0.15).

## E. Prepare: TextMeshPro and the coin icon

1. **Import TextMeshPro's resources.** Menu bar: **Window → TextMeshPro → Import TMP Essential Resources**. In the window that opens, click **Import**. This adds an `Assets/TextMesh Pro` folder with the default font. Every TextMeshPro text needs it.
2. **Make the coin usable in UI.** In the Project window, select `Assets/Sprites/UI/coin.png`. In the Inspector, set **Texture Type = Sprite (2D and UI)** and **Sprite Mode = Single**, then click **Apply**. It was imported as *Multiple*, and a UI Image can't use that.

## F. Build the HUD

The whole HUD is one Canvas. Tip for every anchor below: click the anchor square in the Rect Transform and **hold Shift + Alt** while picking the preset. That sets the pivot and position too.

The Canvas looks huge in the Scene view. That's normal for UI. Check the layout in the **Game** view.

**F1. Canvas**

1. Hierarchy → right-click → **UI → Canvas**. Rename it `HUD`.
2. On **Canvas Scaler**: UI Scale Mode = **Scale With Screen Size**, Reference Resolution = **1920 × 1080**, Match = **0.5**.
3. Unity also adds an **EventSystem**. If its Inspector shows a warning about the input module, click **Replace with InputSystemUIInputModule**. The HUD has no buttons, so deleting the EventSystem is also fine.
4. Select `HUD` → **Add Component → Game HUD**. You'll fill in its fields in F6.

**F2. Coins and meat (top right)**

1. Right-click `HUD` → **Create Empty**. Name it `Resources`. Anchor **top-right** (Shift+Alt). Pos X **−30**, Pos Y **−30**, Width **350**, Height **72**.
2. Optional dark background behind the numbers: **Add Component → Image**, Color black with **A = 115**.
3. **Add Component → Horizontal Layout Group**:
   - Padding: Left **16**, Right **16**, Top **8**, Bottom **8**
   - Spacing **10**
   - Child Alignment **Middle Right**
   - **Untick** Control Child Size (Width and Height) and Child Force Expand (Width and Height)
4. Right-click `Resources` and add these four children, **in this order**:
   - **UI → Image**, named `CoinIcon`. Source Image = `coin.png`. Width **52**, Height **52**. Tick **Preserve Aspect**.
   - **UI → Text - TextMeshPro**, named `CoinText`. Text `0`, Font Size **44**, Bold (the **B** button), Alignment **Left** + **Middle**. Width **90**, Height **60**.
   - **UI → Image**, named `MeatIcon`. Source Image = `Assets/Free Meat and Skin Icons/PNG/without_shadow/1.png` (the same picture the Meat prefab uses). **52 × 52**, Preserve Aspect.
   - **UI → Text - TextMeshPro**, named `MeatText`. Same settings as CoinText.

Why images instead of 🪙 🍖 emoji: TextMeshPro's default font has no emoji glyphs, so the emoji would show up as empty boxes. The icons do the same job and match the game's art.

**F3. Timer (top middle)**

1. Right-click `HUD` → **UI → Text - TextMeshPro**. Name it `TimerText`.
2. Anchor **top-center** (Shift+Alt). Pos Y **−30**, Width **200**, Height **72**.
3. Text `3:00`, Font Size **52**, Bold, Alignment **Center** + **Middle**.

**F4. Sanity bar (bottom)**

1. Right-click `HUD` → **UI → Slider**. Name it `SanityBar`.
2. Anchor **bottom-center** (Shift+Alt). Pos Y **40**, Width **600**, Height **28**.
3. On the **Slider** component: untick **Interactable**. Transition **None**. Navigation **None**. Min Value **0**, Max Value **1**, Value **1**.
4. Delete its child **Handle Slide Area**. It's the draggable knob, which you don't need.
5. Select **Fill Area** and set Left **0**, Right **0**. Then select **Fill Area → Fill** and set Left **0**, Right **0**. Without this, a small stub of the bar still shows at 0.
6. Colours: **Background** dark grey (e.g. R 30, G 30, B 30). **Fill** green. The code turns it red as sanity drops.
7. Label: right-click `SanityBar` → **UI → Text - TextMeshPro**, named `SanityLabel`. Text `SANITY`, size **26**, Bold, Alignment **Center** + **Middle**. Anchor **top-center** (Shift+Alt). Pos Y **42**, Width **300**, Height **36**. That puts it just above the bar.

**F5. Game over panel**

1. Right-click `HUD` → **UI → Image**. Name it `GameOverPanel`. Anchor **stretch-stretch** (the bottom-right preset, Shift+Alt) so it covers the screen. Color black with **A = 200**.
2. Make sure `GameOverPanel` is the **last child** of `HUD` (drag it to the bottom), so it draws on top of everything.
3. Right-click `GameOverPanel` → **UI → Text - TextMeshPro**, four times. Give every one Alignment **Center** + **Middle** and Width **1200**, and leave the anchor in the middle:

| Name | Text | Font size | Height | Pos Y |
|---|---|---|---|---|
| `GameOverTitle` | GAME OVER (colour red) | 110, Bold | 140 | 150 |
| `ReasonText` | Time's up! | 44 | 60 | 50 |
| `SummaryText` | Coins collected: 0 *(Enter)* Meat collected: 0 | 40 | 120 | −60 |
| `RestartText` | Press R to restart | 36, Italic | 60 | −190 |

The code replaces the Reason and Summary text at game over. The text above is only so you can see the layout.

4. Untick the checkbox next to `GameOverPanel`'s name in the Inspector so it isn't covering the screen while you work. The game turns it on at game over.

**F6. Hook up Game HUD**

Select `HUD`. On **Game HUD**, drag these in from the Hierarchy:

| Field | Drag in |
|---|---|
| Coin Text | `CoinText` |
| Meat Text | `MeatText` |
| Timer Text | `TimerText` |
| Sanity Bar | `SanityBar` |
| Sanity Fill | `SanityBar → Fill Area → Fill` |
| Game Over Panel | `GameOverPanel` |
| Game Over Reason Text | `ReasonText` |
| Summary Text | `SummaryText` |

On the same component, **Timer Warning Seconds** (30) is when the timer turns red. **Sanity Full** and **Sanity Empty** are the bar colours.

**F7. GameManager**

1. Hierarchy → right-click → **Create Empty**. Name it `GameManager`.
2. **Add Component → Game Manager**.
3. Drag `HUD` from the Hierarchy into its **Hud** field.

The game rules are its Inspector values. Change them to rebalance; no code needed:

| Field | Default | Meaning |
|---|---|---|
| Round Seconds | 180 | 3 minutes. Set it to 15 while testing the game-over screen. |
| Coins For Clean Table | 3 | cleaned a normal customer's table |
| Coins Served Anomaly | −3 | cleaned the table of an anomaly you served |
| Coins Unserved Left | −1 | normal customer walked out hungry |
| Sanity Kill Customer | 0.333 | lost for killing a normal customer (3 kills = game over) |
| Sanity Anomaly Escaped | 0.167 | lost when an anomaly walks out unserved (6 = game over) |
| Sanity Served Anomaly | 0 | lost when a *served* anomaly walks out (0 = coins only, as specified) |
| Sanity Kill Anomaly | 0.125 | gained for killing an anomaly |

**F8.** Save the scene (Ctrl+S). Press Play: you should see 0 coins, 0 meat, 3:00 counting down and a full green bar.

## G. Sorting without a script (the professor's point)

Your 2D Renderer (`Assets/Settings/Renderer2D.asset`) already has **Transparency Sort Mode = Custom Axis (0, 1, 0)**. Unity draws whatever is lower on screen in front. That's why a sorting script isn't needed. Changing **z values** does nothing in this setup, because this axis only looks at Y. The inspector tools are:

1. **Sorting Group on anything made of several sprites** (player, customers, props). The whole group sorts by **its own transform position**, so that position must be at the object's **feet / front-bottom edge**.
2. **Sprite Sort Point = Pivot** on single-sprite objects, with the sprite's pivot set to **Bottom** in the Sprite Editor.
3. **Order in Layer** for things that are always behind. Within one sorting layer, Order in Layer is compared before Y position. Your floor tilemaps are on Default at **−100** and **−90**, and everything else is at **0**. So for a wall that **nothing can ever stand behind**, set its Sorting Group **Order in Layer = −50**. It then always draws above the floor and behind people. Don't put walls on a separate sorting layer *behind* Default, because the floor would cover them.

How to check each of the 11 props from step B:

1. Set the Scene view toolbar handle position to **Pivot** (not Center) and select the prop. The move gizmo shows where it sorts.
2. If the gizmo is in the middle of the art, the barista will pop in front of or behind it at the wrong moment. Fix it: create an empty parent at the front-bottom edge of the prop, drag the prop under it, and move the Sorting Group onto the parent. Or, if it's a single sprite, use option 2 above.
3. Long diagonal pieces can't sort right from a single point. That's why the counter is already split into `bar_counter_single_seat_0..5`. If `Counter_Sort` or `Partition_Sort` still looks wrong at one end, split it into 2–3 pieces the same way.
4. Press Play and walk all the way around each prop: in front, behind, and both ends.

What to tell the professor: the player has one Update; sorting is done with Sorting Groups, pivots and Sorting Layers in the Inspector; there's no sorting script.

## H. Test checklist (Play mode)

- [ ] HUD shows coin 0, meat 0, **3:00** counting down, and a full green sanity bar.
- [ ] Serve a normal customer, let them leave, press **Q** at the table: **+3 coins**.
- [ ] Let a normal customer wait out the 20 s: **−1 coin** when they stand up. Coins can go negative.
- [ ] Kill a normal customer (**F**): the bar drops **1/3**.
- [ ] Kill an anomaly: the bar rises **1/8** (unless it's full) and meat drops. Walk over it: **+3 meat**.
- [ ] Serve an anomaly, let it leave, press **Q** at its table: **−3 coins**.
- [ ] Ignore an anomaly until it reaches the door: bar drops **1/6**. Killing it on its way out still counts as a kill.
- [ ] Stand in a customer's path: they bump into you and nudge you aside instead of walking through you. You can't walk through them either.
- [ ] Customers standing just behind you are drawn **behind** you.
- [ ] Set **Round Seconds = 15**: at 0:00 the game freezes and shows **GAME OVER**, "Time's up!", the coin/meat summary and **Press R to restart**. **R** restarts with everything reset. Set it back to 180.
- [ ] Kill 3 normal customers: game over with "You lost your mind...".

## Analytics

No new events, so nothing to register in the Event Manager. `strikeAdded` (reason) now fires for every sanity loss, and `gameOver` sends the number of sanity hits as `strikes`. `roundStarted` now fires from the GameManager instead of the player.
