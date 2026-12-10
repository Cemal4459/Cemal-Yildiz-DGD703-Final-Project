# Mummy Maze

> Escape a pyramid maze, grabbing treasure before the mummy catches you.

**Name:** Cemal Yıldız · **Student No:** 240404008 · **GitHub:** [Cemal4459](https://github.com/Cemal4459)
**Unity version:** 6000.3.10f1
**Figma board:** [Mummy Maze UI Board](https://www.figma.com/design/wX6czvsDjL4eowLEEuhusc/Mummy-Maze-UI-Board)

## 1. Concept

Mummy Maze is a 2D top-down maze game set inside an Egyptian pyramid. The player is an explorer who collects golden scarabs and searches for three keys while a mummy wakes up and chases them. The goal is to unlock the exit and escape alive.

## 2. Core Mechanic

- **The player:** walks through the maze, collects scarabs (score) and keys, and stays away from the mummy, which gets faster over time.
- **Win when:** all 3 keys are collected and the player reaches the exit.
- **Lose when:** the mummy catches the player 3 times (lives reach 0).

## 3. Controls

| Key / Input | Action |
|---|---|
| W A S D / Arrow keys | Move |
| ESC | Pause |
| Mouse | Use menus |

## 4. UI Vision

- **Feel:** mysterious and a little tense, but friendly and cartoon-like. Menus look like broken sandstone blocks inside a torch-lit tomb, with a mummy waiting in the corner.
- **Inspirations:**
  - *Temple Run*: stone and gold buttons that instantly say "ancient temple".
  - *Pac-Man*: a very clear HUD, so the player never looks away from the chaser for long.
  - *Hades*: decorative titles combined with easy-to-read body text.
- **How it helps the player:** lives, keys (0/3), score and time are visible at a glance. The screen edges flash red when the mummy is close, so the player feels the danger without reading anything.

## 5. Style Guide

| Item | Choice |
|---|---|
| Fonts | Cinzel Decorative (titles), Nunito (body and buttons) |
| Colours | `#1C1410` background, `#E0B04A` gold (titles, borders), `#F3E3C3` sand (text), `#1F8A8A` teal (progress, highlights), `#B23A2E` red (danger) |
| Button style | Broken sandstone blocks with an Egyptian symbol and carved lettering; sinks when pressed (sprite swap) and punches on click |
| Reference resolution | 1920 × 1080, Match 0.5 |

## 6. Project Structure

```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/   ButtonPunch, TitleBreathe, MainMenu, SplashScreen, ReturnToMenu
  Art/UI/    stone buttons, panel, loading bar, tomb background
  Fonts/     font files and TMP font assets
  Prefabs/   StoneButton
  Audio/     sounds and music (not added yet)
```

- **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `ButtonPunch.cs`)
- DOTween stays in `Assets/Plugins/`, where it installs itself.

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo, loading bar | Main Menu (auto) | In Unity |
| 2 | Main Menu | Title, Play, Settings, Quit | Game, Settings | Done |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Wireframed |
| 4 | Game HUD | Score, time, lives, key counter, Pause button | Pause, Game Over / Win | Wireframed |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Wireframed |
| 6 | Game Over / Win | Result, score, time, Restart, Main Menu | Game, Main Menu | Wireframed |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | All buttons | Punch scale | Click | `DOPunchScale` | Done |
| 2 | Main Menu title | Breathing | Always (loop) | `DOScale` + Yoyo | Done |
| 3 | Splash bar | Fill, then punch | Scene start | `DOFillAmount`, `DOPunchScale` | Done |
| 4 | Score text | Pop | Scarab collected | `DOPunchScale` | Planned |
| 5 | Screen edges | Red pulse | Mummy is close | `DOFade` + Yoyo | Planned |
| 6 | Game Over / Win panel | Scale in + fade | Game ends | `DOScale`, `DOFade` | Planned |

## 9. Playtest

(Filled in class on 17 December.)

- **Tester:**
- **What confused them:**
- **What they liked:**
- **What I changed after the test:**

## 10. AI Use

Claude Code (Anthropic) was used to brainstorm the game idea, write the C# scripts, generate the UI images with code, set up the Unity scenes and draft this README.

## 11. Credits & Licences

| Asset | Source | Licence |
|---|---|---|
| Cinzel Decorative font | [Google Fonts](https://fonts.google.com/specimen/Cinzel+Decorative) | [SIL Open Font License](Assets/Fonts/OFL-CinzelDecorative.txt) |
| Nunito font | [Google Fonts](https://fonts.google.com/specimen/Nunito) | [SIL Open Font License](Assets/Fonts/OFL-Nunito.txt) |
| DOTween | [dotween.demigiant.com](https://dotween.demigiant.com/) | [DOTween licence](https://dotween.demigiant.com/license.php) |
| TextMesh Pro | Unity Technologies | Unity Companion License |

UI images in `Assets/Art/UI/` were generated for this project.

### Moodboard references (Figma only, not used in the game)

| Image | Source | Rights |
|---|---|---|
| Temple Run screenshot | [App Store](https://apps.apple.com/us/app/temple-run/id420009108) | © its publisher, reference only |
| Pac-Man Championship Edition DX+ cover | [Steam](https://store.steampowered.com/app/236450/) | © Bandai Namco, reference only |
| Hades cover | [Steam](https://store.steampowered.com/app/1145360/) | © Supergiant Games, reference only |
| Tomb of the Mask screenshot | [App Store](https://apps.apple.com/us/app/tomb-of-the-mask-pixel-maze/id1057889290) | © its publisher, reference only |
| Spelunky 2 cover | [Steam](https://store.steampowered.com/app/418530/) | © Mossmouth, reference only |
| Egyptian tomb wall painting | [Wikimedia Commons](https://commons.wikimedia.org/wiki/File:Egyptian_tomb_wall-painting_-_Egyptian_Collections,_Vol._XI_(1826-1838),_f.118_-_BL_Add_MS_29822.jpg) | CC0 |
