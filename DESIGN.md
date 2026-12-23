# Fortune Reels — Design Lock

3-reel × 3-visible-rows slot machine, centre-row payline. Unity 6.7 LTS, URP 2D, WebGL.
Reference for the scene build — numbers below do not change mid-build.

## Symbols

| Symbol | Sprite | Weight | Pays (3 of a kind) |
|---|---|---|---|
| Cherry | `slot-symbol2.png` | 34 | 4× bet |
| Bell | `slot-symbol3.png` | 28 | 8× bet |
| BAR | `slot-symbol4.png` | 22 | 20× bet |
| Seven | `slot-symbol1.png` | 9 | 80× bet |
| Wild (★, TMP cell — no sprite asset) | — | 3 | substitutes any symbol; 3× Wild pays as Seven |

- Weights sum to **96** (`34+28+22+9+3`; `WeightedRng` normalizes by the actual total). Exact Cherry (incl. Wild) = **5.72%**; any win = **11.04%** (~1 in 9.1 spins).
- Exact Demo RTP = **100.69%** (computed over all 125 3-reel outcomes with Wild rules).
- Wild rules: any non-Wild symbol not matching the target symbol breaks the win;
  `Wild, Wild, Wild` pays as Seven; `Cherry, Wild, Bell` does not win.

## Economy

- Starting balance: **1000** demo credits, persisted (`PlayerPrefs`, key `Slot_Balance`).
- Bets: **10 / 25 / 50 / 100** (`−` / value / `MAX` / `+`).
- Spin refused when balance < bet. Balance < 10 → `+1000 DEMO CREDITS` rescue button
  appears, so the evaluator can never get stuck.

## Reels & timing

- 3 independent reels, recycled strip of **24** cells each; centre index 12.
- Spin durations: reel 1 = 1.15s, reel 2 = 1.75s, reel 3 = 2.35s (loops 1 / 2 / 2).
- Lead-in: 6 cells. Outcome is rolled **before** animation, then dressed onto the strip.
- **Anticipation bonus:** if reels 1–2 match (Wild counts as a match), reel 3 runs
  3.3s with glow + rising ticks.

## Layout (reference 1920×1080)

- CanvasScaler: Scale With Screen Size, 1920×1080, Match 0.5.
- Machine backdrop `slot-machine4.png` 1040×795 centred at (−345, 0) (transparent window cutouts + lever rod behind bezel).
- Measured reel windows (816×624 source, verified from `slot-machine4.png` alpha & `slot-machine5.png`): x = 229–336, 359–466, 489–596 (108px wide); y = 246–455 (210px tall).
  In canvas (tucked 1px behind bezel frame): **140×270** windows (3 cells × **90px** exact integer height), centres inside `MachinePanel` (−160.0, −49.1), (+5.7, −49.1), (+171.4, −49.1).
- Window backing `#DDF6F7` (sampled from `slot-machine5.png`) with subtle top/bottom drum vignette (`reel_vignette.png`).
- Wild star icon `symbol_wild_star.png` (embedded sprite — avoids missing `★` glyph on WebGL because Bungee/Montserrat lack U+2605).
- WIN banner `slot_machine_Middle_box.png` (9-slice ≈40px) top-right at (550, 290);
  control panel `popup.png` below it at (550, −145); `slot-machine1.png` is reference only
  (opaque windows — never place over reels).
- Lever: `slot-machine2.png` (1040×795, centred at (0, 0) inside `MachinePanel`, ordered **behind** `MachineImage` so the rod plunges inside the housing socket), pulls down ≈130px.

## Palette

DeepPurple `#251B4D→#171733` · Orange/Gold `#F5A623` / `#FF7B2F` · WindowCream `#DCEEF2`
· LeverRed `#D92B2B` · White `#FFFFFF` / Lavender `#C8C3E6`.

Fonts: Bungee / Luckiest Guy (display) + Montserrat ExtraBold (numbers, from Google Fonts),
converted via *Window → TextMeshPro → Font Asset Creator* into `Assets/Art/Fonts/`
(never reference raw `.ttf` in TMP).

## Delivery

WebGL build output: `Build/WebGL` (Gzip compression with decompression fallback, for any static host).
