# Fortune Reels — 3-Reel Slot Machine

A 3-reel slot machine game built in **Unity 6.7 LTS (URP 2D)** for the internship assignment. It uses the provided slot machine art pack, rolls weighted random outcomes before the reels move, and ships with a ready-to-run WebGL build in `Build/WebGL/`.

## Game Overview

You spin three independent reels with three visible rows each. The **middle row** is the payline — matching all three symbols on that line wins a payout based on your current bet, with **WILD** stars substituting for any symbol.

### How to Play
- You start with **1,000 demo credits** (saved between sessions using `PlayerPrefs`).
- Adjust your bet between **10 / 25 / 50 / 100** using **−**, **+**, or **MAX BET**.
- Click **SPIN** or pull the **red lever** on the side of the machine to spin.
- Click **PAYS** at any time to check symbol payouts and Wild rules (the balance, bet, and win displays stay visible while it's open).
- If your balance drops below **10 credits**, a **+1000 DEMO CREDITS** button appears so you can keep playing without getting stuck.

### Symbols, Weights & Payouts

| Symbol | Weight | Payout (3 on payline) | Notes |
| --- | ---: | ---: | --- |
| Cherry | 34 | 4× bet | Most frequent win |
| Bell | 28 | 8× bet | |
| BAR | 22 | 20× bet | |
| Seven | 9 | 80× bet | Jackpot |
| Wild (star) | 3 | Substitutes any symbol | 3× Wild pays as Seven |

The weights add up to **96** (`34 + 28 + 22 + 9 + 3`), and the RNG normalizes against the actual total instead of hardcoding 100. Across all 125 possible 3-symbol outcomes, that gives:
- **Cherry 3-of-a-kind (including Wilds):** ~5.72%
- **Any winning spin:** ~11.04% (about 1 in 9 spins)
- **Demo RTP:** ~100.69%

*(Since all weights and multipliers live in ScriptableObjects, tweaking Cherry's weight to 38 brings the total to 100 and lowers RTP to ~96.39% without changing any code.)*

## Instructions to Run the WebGL Build

The compiled WebGL build is included in [`Build/WebGL/`](Build/WebGL/) (~15.75 MB total).

Because browsers block WebAssembly loading over `file://`, **don't double-click `index.html` directly**. Serve the folder from a local static server instead:

```bash
python -m http.server 8080 --directory Build/WebGL
```

Then open **http://localhost:8080** in Chrome, Edge, or Firefox.

*(Or with Node: `npx serve Build/WebGL`.)*

**WebGL build note:** It's exported with **Gzip compression + Decompression Fallback** enabled and multithreading turned off, so it runs on plain static hosts (like `python -m http.server`, GitHub Pages, or itch.io) without needing special server headers.

### Opening in Unity
1. Open the project folder in **Unity 6.7 LTS (`6000.7.1f1`)**.
2. Open `Assets/Scenes/Main.unity` and press **Play**.
3. To run the unit tests, open **Window → General → Test Runner → EditMode → Run All**.

## Bonus Features

- **Wild Star Symbol** — substitutes for any matching symbol on the payline (for example, `Cherry, Wild, Cherry` pays Cherry, `Wild, Wild, Bell` pays Bell, and `Wild, Wild, Wild` pays the Seven jackpot). `Cherry, Wild, Bell` does not win.
- **Anticipation Moment** — when reels 1 and 2 can already form a win (including a Wild), reel 3 spins longer, pulses gold, and plays accelerating rising-pitch ticks once the first two reels stop.
- **Clickable Lever Animation** — clicking the actual lever art pulls it smoothly down behind the machine housing and springs it back up.
- **Data-Generated Paytable Popup** — rows are built at runtime from `SlotConfig` / `SymbolData`, so editing a payout in the Inspector updates the popup automatically.
- **Audio & Win Juice** — round-robin pooled `AudioManager` with 6 lightweight mono WAV SFX clips (synthesized specifically for the game), staggered stop pitches, a subtle window scale punch on each reel stop, payline arrow flashes, and a pooled 20-coin burst on wins.
- **Persistent Balance + Rescue Flow** — credits persist across browser reloads/sessions via `PlayerPrefs`, with a safety top-up button when funds drop below the minimum bet.

## My Thought Process & Approach

- **Decide the outcome before animating:** A common trap with slot games is letting the animation spin freely and then reading whatever symbol happens to stop on the line. I rolled the outcome first in `WeightedRng`, then spun each reel directly to that target symbol so the visuals and payout can never disagree. `ReelController` even runs a `Debug.Assert` at every stop to verify the centre symbol matches the pre-rolled result.
- **Keep money and game logic separate from UI:** `WeightedRng`, `PayoutEvaluator`, and `SpinResult` live in their own `Logic` assembly with no `MonoBehaviour` or scene references, backed by 10 EditMode unit tests in `Assets/Tests/LogicTests.cs`. `Wallet` is the only class allowed to touch credits or `PlayerPrefs`, and `SlotUIController` only displays values and forwards clicks.
- **Recycled 24-cell strip instead of Animator or UV scrolling:** Using Animator clips makes it awkward to guarantee an arbitrary pre-rolled stop, and scrolling a single texture gets in the way of per-symbol glow. Instead, each reel moves 24 real `SymbolCell` instances behind a `RectMask2D`, recycles the bottom cell back to the top, eases with `SmoothStep`, and re-snaps every cell to exact integer multiples of the cell height on stop — so there's zero half-cell misalignment or float drift even after hundreds of spins.
- **Real measurements and WebGL details:** Measuring the transparent cutouts in `slot-machine4.png` showed the reel openings are actually `y = 246–455` (`140×270` in canvas space, giving exact `90px` cells), so I tucked the masked windows behind the bezel frame and placed the lever rod behind the housing socket. I also converted the fonts to static TextMeshPro Font Assets and used an embedded star sprite for Wild instead of a Unicode `★` character — neither Bungee nor Montserrat includes that glyph, and relying on an OS fallback font breaks in WebGL.
- **Lightweight juice:** Rather than pulling in UI ParticleSystems (which can be clunky to mask and heavier on WebGL), the win coin burst uses 20 pre-allocated `Image` objects with simple gravity/fade updates. Sound effects use a pool of 8 `AudioSource`s with `playOnAwake = false` to respect browser autoplay rules.

## Project Structure

```text
Assets/
  Art/
    Fonts/          # Bungee & Montserrat ExtraBold TTFs + static TMP SDF assets
    Sprites/        # Provided assignment art, wild star, reel vignette, gold coin
  Data/             # Symbol_*.asset and SlotConfig.asset ScriptableObjects
  Prefabs/          # SymbolCell.prefab, PaytableRow.prefab
  Scenes/           # Main.unity
  Scripts/
    Core/           # SlotMachineController, Wallet, AudioManager
    Data/           # SymbolId, SymbolData, SlotConfig (+ assembly def)
    Logic/          # WeightedRng, PayoutEvaluator, SpinResult (+ assembly def)
    Reel/           # ReelController, SymbolCellView
    UI/             # SlotUIController, CoinBurstFX
  Settings/         # URP 2D pipeline & renderer assets
  Sounds/           # 6 mono WAV SFX clips (click, spinStart, stop, anticipation, win, deny)
  Tests/            # LogicTests.cs EditMode unit tests (+ assembly def)
Build/
  WebGL/            # Ready-to-serve WebGL release build
```

## Notes & Credits

- **Engine:** Unity 6.7 LTS (`6000.7.1f1`), URP 2D, TextMeshPro.
- **Art:** Provided assignment slot machine asset pack, plus a small generated Wild star sprite, reel drum vignette, and gold coin sprite.
- **Fonts:** Bungee and Montserrat ExtraBold (Google Fonts).
- **Audio:** Original synthesized mono WAV effects created for this project (CC0).
- Made as a demo for the internship evaluation — demo credits only, no real money involved.
