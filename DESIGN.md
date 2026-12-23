# Fortune Reels — Design Lock

3-reel × 3-visible-rows slot machine, centre-row payline. Unity 6.7 LTS, URP 2D, WebGL.
Locked before CP3 scene build (guide Ch. 4) — numbers below do not change mid-build.

## Symbols (guide Ch. 3)

| Symbol | Sprite | Weight | Pays (3 of a kind) |
|---|---|---|---|
| Cherry | `slot-symbol2.png` | 34 | 4× bet |
| Bell | `slot-symbol3.png` | 28 | 8× bet |
| BAR | `slot-symbol4.png` | 22 | 20× bet |
| Seven | `slot-symbol1.png` | 9 | 80× bet |
| Wild (★, TMP cell — no sprite asset) | — | 3 | substitutes any symbol; 3× Wild pays as Seven |

- Weights sum to 100. Win rate ≈ 10% of spins; Cherry three-of-a-kind ≈ (37/100)³ ≈ 5.1%.
- Demo RTP ≈ 89%.
- Wild rules: any non-Wild symbol not matching the target symbol breaks the win;
  `Wild, Wild, Wild` pays as Seven; `Cherry, Wild, Bell` does not win.

## Economy

- Starting balance: **1000** demo credits, persisted (`PlayerPrefs`, key `Slot_Balance`).
- Bets: **10 / 25 / 50 / 100** (`−` / value / `MAX` / `+`).
- Spin refused when balance < bet. Balance < 10 → `+1000 DEMO CREDITS` rescue button
  appears, so the evaluator can never get stuck.

## Reels & timing (guide Ch. 9–10)

- 3 independent reels, recycled strip of **24** cells each; centre index 12.
- Spin durations: reel 1 = 1.15s, reel 2 = 1.75s, reel 3 = 2.35s (loops 1 / 2 / 2).
- Lead-in: 6 cells. Outcome is rolled **before** animation, then dressed onto the strip.
- **Anticipation bonus:** if reels 1–2 match (Wild counts as a match), reel 3 runs
  3.3s with glow + rising ticks.

## Layout (guide Ch. 4 & 6, reference 1920×1080)

- CanvasScaler: Scale With Screen Size, 1920×1080, Match 0.5.
- Machine backdrop `slot-machine4.png` 1040×795 centred at (−330, 0).
- Measured reel windows (816×624 source): x = 229–336, 359–466, 489–596; y = 283–418.
  In canvas: 136×172 windows (3 cells × 57px), centres (−490,−49), (−324,−49), (−159,−49).
- WIN banner `slot_machine_Middle_box.png` (9-slice ≈40px) top-right;
  control panel `popup.png` below it; `slot-machine1.png` is reference only
  (opaque windows — never place over reels).
- Lever: `slot-machine2.png`, pulls down ≈130px.

## Palette

DeepPurple `#251B4D→#171733` · Orange/Gold `#F5A623` / `#FF7B2F` · WindowCream `#DCEEF2`
· LeverRed `#D92B2B` · White `#FFFFFF` / Lavender `#C8C3E6`.

Fonts: Bungee / Luckiest Guy (display) + Montserrat ExtraBold (numbers, from Google Fonts),
converted via *Window → TextMeshPro → Font Asset Creator* into `Assets/Art/Fonts/`
(never reference raw `.ttf` in TMP).

## Checkpoints

CP1 project+folders → CP2 art import/slicing → CP3 scene → CP4a data →
CP4 pure logic → CP5 reels → CP6 wallet/flow → CP7 audio/juice →
CP8 WebGL build (`Build/WebGL`, Gzip + decompression fallback) → CP9 README + `v1.0`.
