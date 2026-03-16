# Solus Prime

## Overview

**Solus Prime** is a first-person escape-room puzzle experience set
inside a mysterious mansion composed of a sequence of interconnected
rooms. The player awakens in this unfamiliar environment and must
explore their surroundings, interact with objects, and interpret
environmental clues in order to progress.

Throughout the journey, an NPC named **Brutus** appears periodically and
addresses the player. Each room introduces a new puzzle that challenges
the player's observation, reasoning, and interpretation skills.

The experience emphasizes environmental storytelling, symbolic design,
and careful observation. Every puzzle is built around the idea that the
solution already exists within the room --- waiting to be noticed.

------------------------------------------------------------------------

# Design Themes

## Cliché

One of the guiding design ideas behind *Solus Prime* is the deliberate
use of familiar puzzle-game conventions. Classic escape-room elements
such as hidden doors, symbolic clues, cipher puzzles, and environmental
storytelling are intentionally incorporated into the experience.

Rather than avoiding these clichés, the game embraces them and reframes
them in subtle ways. Players are encouraged to question expectations and
examine details more carefully than they might normally do in familiar
puzzle scenarios.

## Only One

Another central theme of the game is **"Only One."**

Every puzzle in *Solus Prime* has **one precise interpretation and one
correct solution**. Players must identify the single meaningful clue
among multiple visual elements present in the environment.

Players who wish to understand this design philosophy further can
explore the **Puzzle Rooms: Behind the Curtain** section later in this
document after completing the game, where the puzzle inspirations and
solutions are explained.

------------------------------------------------------------------------

# Gameplay

Players navigate a series of enclosed puzzle environments. Within each
room, they must observe their surroundings, interact with objects, and
interpret environmental clues in order to unlock the next area.

The puzzles are designed to reward attentive observation and logical
deduction.

Core gameplay elements include:

-   Exploration of contained puzzle environments\
-   Environmental storytelling\
-   Object interaction\
-   Observation-driven puzzle solving\
-   Narrative encounters with an NPC guide

### Game Levels

The game consists of four puzzle rooms:

1.  **Cipher Puzzle**\
2.  **Caricature Puzzle**\
3.  **Maze Puzzle**\
4.  **Final Cipher Puzzle**

------------------------------------------------------------------------

# Puzzle Rooms: Behind the Curtain

*(Hints, Inspirations, and Easter Eggs)*

**Note:**\
This section reveals the inspirations, puzzle logic, and symbolic
references embedded in the game design. It is recommended to read this
section **after completing the game**, as it explains puzzle solutions.

The **Only One** theme also represents **the one and only Julius
Caesar**, whose story and legacy inspired many of the symbolic elements
used throughout the puzzles.

The title **Solus Prime** roughly translates to *"the singular and
foremost one,"* reinforcing the idea of a single ruler and a single
correct path.

------------------------------------------------------------------------

## Level 1 --- Cipher Puzzle

The first room introduces the cipher mechanic. A note placed on a table
contains an encrypted message, while the cipher reference appears on a
**portrait of Caesar** within the room.

The note contains the line:

*"Heed my warning: meaning is born at the center and flows to the
edge."*

This clue describes how the cipher should be interpreted.

The encrypted message lies **in the center**, while the **outer ring of
the cipher wheel contains the correct answer**. By interpreting the
cipher correctly, the player discovers the password required to open the
door.

------------------------------------------------------------------------

## Level 2 --- Caricature Puzzle

The second room contains several paintings but no visible exit.

One of these paintings is a **caricature** version of an artwork
previously seen by the player. The exaggerated nature of the image is
the key clue that this particular painting hides a **secret door**
behind it.

The puzzle encourages the player to identify the single visual detail
that differs from the rest, reinforcing the **Only One** design
principle.

------------------------------------------------------------------------

## Level 3 --- Maze Puzzle

The third puzzle involves navigating a maze.

A nearby calendar provides the key clue. The calendar displays the month
of **July**, with several dates crossed out in a particular pattern.
When interpreted visually, the remaining dates correspond to the correct
route through the maze.

The reference to **July** subtly connects the puzzle to **Julius**,
continuing the symbolic theme used throughout the game.

------------------------------------------------------------------------

## Level 4 --- Final Cipher Puzzle

The final puzzle returns to the cipher mechanic introduced in the first
room, creating a circular structure where the game ends with the same
idea with which it began.

The cipher once again appears on a **portrait of Caesar**.

This time, however, the logic of the cipher is reversed from the first
puzzle:

-   The **outer circle contains the encrypted text**
-   The **inner portion reveals the correct phrase**

After solving the cipher, a cutscene is triggered. The screen fades to
**black**, and the sound of a dagger striking is heard as **Brutus
betrays Caesar**, referencing the historical moment that inspired the
game's narrative.

### Historical Inspiration

The phrase **"Et tu, Brute?"** is historically associated with the
assassination of **Julius Caesar in 44 BCE**.

According to historical accounts and later literary interpretations,
Caesar uttered these words when he realized that **Brutus --- someone he
trusted --- was among the conspirators who attacked him**.

The phrase translates roughly to:

**"You too, Brutus?"**

It represents one of the most famous moments of betrayal in history.

------------------------------------------------------------------------

# Controls

  Key / Input   Action
  ------------- ----------------------------
  W             Move Forward
  A             Move Left
  S             Move Backward
  D             Move Right
  Mouse         Look Around
  E             Interact / Pick Up Objects
  F             Stash / Hide Clues

------------------------------------------------------------------------

# Technologies Used

## Game Engine

**Unity**

## Programming Language

**C#**

## 3D Asset Generation

Several environmental elements within the mansion were generated using
**Tripo AI**, an advanced AI-based 3D model generation tool.

The statues placed throughout the four puzzle rooms were created using
Tripo AI and integrated into the environment to enhance the atmosphere.
The **Brutus character model** was also generated using Tripo AI,
demonstrating the tool's ability to rapidly produce usable 3D assets
that can be refined and incorporated into interactive environments.

The use of Tripo AI significantly accelerated asset creation during
development.

## Development Assistance

**Codex** was used to assist with programming tasks, debugging gameplay
logic, and accelerating the development of certain scripts and systems
within the project.

## Voice Generation

NPC dialogue was generated using **ElevenLabs Text-to-Speech**, allowing
the character Brutus to deliver voice lines without requiring recorded
voice acting.

## Background Music

Background music used in the game is sourced from the **God of War
(2018) soundtrack**.

Main Menu\
Ashes --- 0:00--2:00\
https://downloads.khinsider.com/game-soundtracks/album/god-of-war-playstation-soundtrack

Level 1\
The Reach of Your Godhood --- 0:00--1:25

Level 2\
The Healing --- 0:00--0:47

Level 3\
Witch of the Woods --- 0:00--1:20

Level 4\
Salvation --- 0:00--0:39

Post-Cutscene\
Memories of Mother --- 0:00--0:48

------------------------------------------------------------------------

# Installation / Running the Game

1.  Download or clone the project repository\
2.  Open the project in **Unity**\
3.  Load the main scene\
4.  Press **Play** to start the game

Alternatively, run the compiled executable if a build version is
provided.

------------------------------------------------------------------------

# Credits

Anshit Goyal\
Harsh Kashyap\
Parth Kothavade\
Lalith Reddy\
Samiksha Giri
