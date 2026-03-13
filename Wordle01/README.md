# Wordle Clone (C# WinForms Early Learning Project)

This is a Wordle-style desktop game built using **C# and Windows Forms**.  
I created this project while learning desktop application development and basic programming concepts before starting college.

The code is intentionally left mostly in its original form as an example of an **early learning project** and to demonstrate how my programming style and structure have evolved since then.

---

## Features

- Word list loaded from external text files
- Colored feedback for guesses
  - 🟩 Correct letter in the correct position
  - 🟧 Correct letter in the wrong position
  - ⬜ Letter not in the word
- Validation of guesses using a dictionary word list
- Win/loss detection
- Game statistics tracking
  - Games played
  - Win count
  - Current win streak
  - Maximum streak
  - Distribution of wins by guess number
- End-of-game statistics screen

---

## Technologies Used

- **C#**
- **.NET / Windows Forms**
- File I/O for loading word lists
- Event-driven UI programming

---

## How to Run

1. Clone the repository
2. Open `Wordle01.sln` in **Visual Studio**
3. Build and run the project

---

## What I Would Improve Today

If I were to rewrite this project now, I would likely:

- Separate game logic from the UI layer
- Create dedicated classes for game state and statistics
- Improve the structure of the guess evaluation logic
- Use more descriptive variable naming
- Add automated tests for the guess evaluation algorithm
- Refactor repeated logic into reusable methods

---

## Purpose of This Repository

This repository exists primarily as a **snapshot of an early programming project**.  
It shows how I approached building a complete application early in my programming journey and serves as a reference point for how my development practices have improved over time.

---

## Game Screenshots

<p align="center">
  <img src="screenshot1.png" width="45%">
  <img src="screenshot2.png" width="45%">
</p>