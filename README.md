# Shadow Hop

> Guide a color-changing ball across a field of islands before your moves run out.

**Name:** Cemal Yıldız · **Student No:** 240404008 · **GitHub:** [Cemal4459](https://github.com/Cemal4459)
**Unity version:** 6000.3.10f1
**Figma board:** [Shadow Hop UI Board](https://www.figma.com/design/ctPcwIq4bpsQng6DmVCdhN/Shadow-Hop-UI-Board) (page "Board" has the moodboard, style guide, wireframes and screen flow, page "UI Kit" has the sprites that are used in the game)
**Gameplay video:** [Video/Cemal-Yildiz-Gameplay.mp4](Video/Cemal-Yildiz-Gameplay.mp4)

## 1. Concept

Shadow Hop is a single-player PC puzzle game. A round ball starts every board as white and has to hop from START to FINISH across scattered islands. The islands are not laid out as a tidy grid: each one is an irregular shape, either white, black or a mint FLIP island. The player reads the distances, plans a route and clicks.

## 2. Core Mechanic

- **Hop:** click an island with the mouse and the ball jumps to it. It can only land on an island of **its own color** that is within jumping range. A soft ring around the ball shows that range. A click during a hop is queued and played as soon as the ball lands.
- **FLIP island:** accepts either color and switches the ball from white to black (or back) when it lands. Once black, the ball can walk across the black islands.
- **Moves:** every successful jump costs one move (shown as dots in the HUD). Clicking an illegal island costs nothing and shows a hint.
- **Win:** reach FINISH. **Lose:** run out of moves, or have no legal island left in range.
- **Stars and score:** +10 per jump, a bonus for finishing, and 1 to 3 stars (3 stars = the shortest possible route). Best score and stars are saved.
- **Helpers:** Undo takes back a jump for free. Hint shows the next island of the shortest route and costs 15 points. Board 1 also shows a glowing guide ring, so it works as the tutorial.
- **Levels:** 5 boards with budgets of 6, 7, 9, 8 and 10 moves. Every board was checked with a breadth-first search (the same search powers the hint). The shortest solutions take 5, 6, 8, 7 and 9 moves, so each board can be won.

## 3. Controls

| Input | Action |
|---|---|
| Left mouse button | Jump to an outlined island, or press a button |
| Esc | Pause |
| R | Restart the board |
| U | Undo the last jump |
| H | Hint |

## 4. UI Vision

The two colors of the ball are the two colors of the game: ivory and ink-black on a deep slate background. Mint outlines mark the islands the ball can legally reach and a trail of dots shows the jump. The HUD keeps the board name, the moves left (one dot per move, they turn red when only two are left) and the score at the top, so the player never has to look away from the board. Every screen uses the same rounded buttons, panels, sliders and icons, which were designed in Figma and exported as one sprite sheet.

**Inspiration**

- **Monument Valley:** a calm screen with very little text and a decorative title font.
- **Two Dots:** simple round shapes, a small flat palette and a limited number of moves that is always visible.
- **Ikaruga:** two opposite colors that decide what the player can touch. In Shadow Hop, the ball can only land on its own color.

## 5. Style Guide

| Item | Choice |
|---|---|
| Fonts | Cinzel Decorative (titles), Nunito (HUD, buttons and body text) |
| Colors | `#161B28` ink, `#F5F1DF` ivory, `#76E8C2` mint, `#6C7C8F` muted, `#25364A` slate, `#F6C453` star gold, `#FF7676` danger |
| Buttons | Rounded 9-slice buttons with a thick bottom lip: mint (main action), ivory (secondary), ink (leave / quit) |
| Panels | Dark rounded panel with a soft shadow, used for Settings, Pause and Result |
| Reference resolution | 1920 x 1080, Scale With Screen Size (match 0.5). The playfield scales to fit any window |

## 6. Project Structure

```
Assets/
  Scenes/     Splash, MainMenu, Game
  Scripts/    SplashScreen, MainMenu, MenuSettings, MenuHero, ShadowHop, IslandShape,
              ButtonPunch, PointerHover, TitleBreathe,
              UiKit, Fx, Sfx, SceneFader
  Editor/     UiKitImporter (slices the Figma sprite sheet), ShadowHopSceneBuilder (applies the kit to the scenes)
  Art/UI/     UI_Background_Shadow.png and Resources/UI_Kit.png (sprite sheet with all
              buttons, panels and icons), both exported from Figma
  Prefabs/    MenuButton (every text button), IconButton (round HUD buttons)
  Fonts/      font files and TMP font assets
  Audio/      ShadowTheme.wav (menu and game loop)
Video/        Cemal-Yildiz-Gameplay.mp4
```

- **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game. All five boards live inside the Game scene.
- **Naming:** PascalCase, no spaces, no Turkish characters. Sprites are named by type and purpose, for example `UI_Button_Mint` or `UI_Icon_Pause`.
- `UI_Kit.png` sits in a `Resources` folder because the game loads its sprites by name while it runs.
- DOTween stays in `Assets/Plugins/`, where it installs itself.

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo with a bouncing ball, loading bar | Main Menu (automatic) | Done |
| 2 | Main Menu | Title, hopping ball, Play, Settings, Quit | Game, Settings | Done |
| 3 | Settings | Volume slider, music toggle, quality dropdown (Low, Medium and High change the amount of particles and background dots), Back | Main Menu / Pause | Done |
| 4 | Game | Islands, ball, level, moves, score, Restart, Undo, Hint, Pause | Pause, Result | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Done |
| 6 | Game Over / Win (Result) | Stars, score, best score, Next level / Try again, Replay, Main Menu | Game, Main Menu | Done |

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | All buttons | Grow on hover, sink on press, punch on click, click and hover sounds | Mouse | `DOScale`, `DOPunchScale` | Done |
| 2 | Main Menu title | Breathing | Always (loop) | `DOScale` + Yoyo | Done |
| 3 | Main Menu | A ball hops across three islands and flips color | Always (loop) | `DOVirtual.Float` | Done |
| 4 | Splash logo | Scale up and fade in | Scene start | `DOScale`, `DOFade` | Done |
| 5 | Splash ball and bar | Ball bounces while the bar fills, then both punch | Loading | `DOAnchorPosY`, `DOFillAmount`, `DOPunchScale` | Done |
| 6 | Splash screen | Fade out, then the Main Menu opens | Bar full | `DOFade` | Done |
| 7 | Settings panel | Scale and fade in, faster on close, slider ticks and toggle sounds | Open / Back | `DOScale`, `DOFade` | Done |
| 8 | Scene changes | Fade to black and back | Play, Main Menu | `DOFade` | Done |
| 9 | Board start | Big level number, islands pop in one by one, ball drops and bounces | Board starts | `DOScale`, `DOAnchorPos` | Done |
| 10 | Ball | Squash before the hop, stretch in the air, squash on landing, shadow shrinks with height, dot trail | Legal island clicked | `DOVirtual.Float`, `DOScale` | Done |
| 11 | Landing | Ripple ring, dot burst, island pop, score count-up | Ball lands | `DOScale`, `DOPunchScale` | Done |
| 12 | FLIP island | Ball spins, mint burst, sound | Ball lands on FLIP | `DORotate` | Done |
| 13 | Illegal click | Island shakes and flashes red, a red label floats up next to it, hint text turns red, error sound | Wrong island clicked | `DOShakeAnchorPos`, `DOAnchorPosY`, `DOVirtual.Float` | Done |
| 14 | Reachable islands | Mint outline breathes, hovered island grows, a soft ring shows the jump range | Always / mouse over | `DOVirtual.Float`, `DOScale`, `DOFade` | Done |
| 15 | Moves | A dot pops when a move is spent, the bar pulses when 2 are left | Every jump | `DOPunchScale` | Done |
| 16 | Hint and tutorial | Pulsing guide ring on the next island | Hint / board 1 | `DOScale`, `DOFade` | Done |
| 17 | Win | Confetti, burst at FINISH, jingle, stars pop in one after another | Board cleared | `DOScale`, `DOAnchorPos` | Done |
| 18 | Lose | Board shakes, ball fades, sad sound | Out of moves | `DOShakeAnchorPos`, `DOFade` | Done |
| 19 | Pause / Result dialog | Dim fades in, panel scales in with a bounce | Pause, win or lose | `DOScale`, `DOFade` | Done |
| 20 | Background | Soft dots drift slowly | Always | `DOAnchorPos` + Yoyo | Done |

All sound effects (click, hop, land, flip, error, undo, hint, star, win jingle) are synthesized in code.

## 9. Playtest

Class playtest on 17 December. About 10 classmates played the game, and 3 to 5 of them gave comments.

- **Tester:** Mustafa, Zeynep, Kerem and Akış.
- **What confused them:**
  - Mustafa could not see how far the ball can jump, so he could not tell which islands to aim for.
  - Akış said the error message for a wrong or too-far island appears at the bottom and disappears within seconds. They were looking at the islands, so they never saw it.
  - Mustafa said the game cannot be played fast: no matter how quickly he clicked, the game waited for the hop animation to finish.
- **What they liked:**
  - Zeynep found the game cute and liked it.
  - Kerem said it hooked him because it feels like solving a puzzle.
- **What I changed after the test:**
  - A soft mint ring now surrounds the ball and shows its jump range. It moves with the ball and hides while the ball is in the air.
  - The error now also pops up as a short red label ("TOO FAR" or "WRONG COLOR") right next to the clicked island. The bottom message stays red for 2.2 seconds instead of 0.9.
  - A hop is shorter (0.27 s instead of 0.38 s, with a shorter squash before and after). A click during a hop is remembered and played as soon as the ball lands, so fast clicking no longer gets ignored.

I also fixed a few things I found myself while reviewing the code, not from the playtest: the lose screen no longer tells the player to undo, a plain restart keeps the hint cost, Esc during an animation opens the pause menu afterwards, and a red "Dead end" message appears when the goal can no longer be reached.

## 10. AI Use

Claude Code was used to write C# scripts, generate initial user interface visuals via code, implement OpenAI Codex, create splash screen transitions for Milestone 2, develop settings controls, compose menu music, and produce island graphics. Subsequently, Claude Code wrote the "juice" (polish/feedback) code, added undo and hint features, and verified the solvability of every board. Before the final submission it reviewed the project against the brief, added the three quality levels and the button prefabs, renamed the sprites, fixed the layout for narrow windows, drew the screen flow on the Figma board, collected the moodboard images and suggested the inspiration games in section 4.

## 11. Credits & Licences

| Asset | Source | Licence |
|---|---|---|
| Cinzel Decorative font | [Google Fonts](https://fonts.google.com/specimen/Cinzel+Decorative) | [SIL Open Font License](Assets/Fonts/OFL-CinzelDecorative.txt) |
| Nunito font | [Google Fonts](https://fonts.google.com/specimen/Nunito) | [SIL Open Font License](Assets/Fonts/OFL-Nunito.txt) |
| DOTween | [dotween.demigiant.com](https://dotween.demigiant.com/) | [DOTween licence](https://dotween.demigiant.com/license.php) |
| TextMesh Pro | Unity Technologies | Unity Companion License |
| Moodboard: Monument Valley screenshots | [Steam page](https://store.steampowered.com/app/1927720/), ustwo games | © the publisher, reference only, not used in the game |
| Moodboard: Two Dots screenshots | [App Store page](https://apps.apple.com/us/app/two-dots-connect-the-colors/id880178264), Playdots | © the publisher, reference only, not used in the game |
| Moodboard: Ikaruga screenshot | [Steam page](https://store.steampowered.com/app/253750/), Treasure | © the publisher, reference only, not used in the game |
| Moodboard: Hitman GO screenshot | [Steam page](https://store.steampowered.com/app/427820/), Crystal Dynamics | © the publisher, reference only, not used in the game |

The menu loop `Assets/Audio/ShadowTheme.wav` and all sound effects were synthesized for this project. The UI sprite sheet and the background were drawn in Figma for this project.
