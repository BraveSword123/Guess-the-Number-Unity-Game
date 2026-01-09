# Guess the Number (1–1000) — Unity Mini Game

A simple **number-guessing game built in Unity** (my first Unity project) where the player tries to guess a randomly generated number between **1 and 1000** within a limited number of attempts. This project focuses on **clean UI interaction**, **input validation**, and **clear user feedback**—skills directly relevant to roles involving **UI/UX design & development**, rapid prototyping, and interactive experiences (like the Immersive Software Development Student Assistant position).

---

## Why I built this
I wanted a small but complete Unity project that demonstrates:
- **UI/UX fundamentals** (clear layout, readable feedback, button + keyboard submission flow)
- **Reliable gameplay logic** (guardrails for edge cases and user mistakes)
- **Iteration + polish** (audio feedback, restart flow, “near miss” messaging)

---

## Photos 
<img width="3000" height="2000" alt="image" src="https://github.com/user-attachments/assets/8943beb2-d50d-4f68-951a-93344e1e9628" />
<img width="3000" height="1902" alt="image" src="https://github.com/user-attachments/assets/3525c9c2-e041-41a5-87df-1bd58196b30a" />
<img width="3000" height="1906" alt="image" src="https://github.com/user-attachments/assets/e1ba2e47-240a-4a73-a703-fe7e825949b4" />

---

## Gameplay
1. Enter a number between **1 and 1000**
2. Press **Enter/Submit**
3. The game responds with:
   - **Too high / too low**
   - Or **You win**
4. After the maximum attempts, the game ends and reveals the answer (and how close you were).

---

## Features
- ✅ **First Unity game**
- ✅ Guess a number between **1 and 1000**
- ✅ Built with **Legacy Unity UI**:
  - `InputField` (On Submit for submitting guesses + sound)
  - `Text` (feedback output)
  - `Buttons` (On Click for submitting guesses + sound)
- ✅ Input safeguards:
  - Prevents **non-number** input
  - Prevents **repeat guesses in a row**
  - Enforces **1–1000** range
- ✅ “Near miss” feedback on loss:
  - Tells you if you were **5, 4, 3, 2, or 1** away
- ✅ **Audio feedback** when submitting a guess
- ✅ **Scene Management** restart button to play again after the game ends

---

## Tech Stack
- **Unity**
- **C#**
- Unity **Legacy UI** (`UnityEngine.UI`)
- `UnityEngine.SceneManagement` for restarting

---

## How to Run (Windows Build)
If you’re interested in playing the game without opening Unity:

1. On this GitHub repo, click the green **Code** button  
2. Click **Download ZIP**  
3. Extract/unzip the files  
4. Open the **Final Build** folder  
5. Run **Guess the Number.exe**

> Note: If Windows SmartScreen appears, you may need to click **More info → Run anyway** (common for unsigned student builds).

---

## Controls
- Type a number into the input field
- Submit using:
  - **Enter key** (InputField submit)
  - **Submit button** (OnClick)

---

## Code Overview

### `GameLogicScript.cs` responsibilities
- Generates a random number at start:
  - `Random.Range(1, 1001)`
- Validates player input:
  - Must be numeric
  - Must be within range
  - Must not repeat the previous guess
- Tracks attempts and ends the game after the limit
- Produces user feedback:
  - high/low/win
  - “you were X away” on loss
- Restarts the scene:
  - `SceneManager.LoadScene(SceneManager.GetActiveScene().name);`

### UI/UX notes
- Feedback is returned immediately through a dedicated UI `Text` element
- Input rules are explained through error messages (instead of silently failing)
- Audio reinforces interaction (button press / submit)

---

## Testing Notes (what I checked manually)
- Non-numeric input (letters, empty string)
- Out-of-range values (0, 1001, negatives)
- Duplicate guesses
- Win condition on correct guess
- Loss condition at max attempts + “distance” messaging
- Restart button resets state correctly

---

## Accessibility & Usability (what I focused on)
- Clear, single-purpose UI: input → submit → feedback
- Immediate error messaging for invalid inputs
- Keyboard-friendly submission (Enter key support)

---

## Credits / Audio
- Submit/click audio sourced from: **https://pixabay.com/sound-effects/game-show-correct-tick-sound-416167/**

---

## Roadmap (next improvements aligned with immersive / UI/UX work)
- Replace Legacy UI `InputField`/`Text` with **TextMeshPro** (cleaner UI + better readability)
- Fixing Any Remaining Errors 

---

