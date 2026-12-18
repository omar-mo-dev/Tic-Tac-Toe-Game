# Tic Tac Toe – C# Windows Forms

Tic Tac Toe is a desktop game developed using C# and Windows Forms. It supports both single-player and two-player modes, allowing users to play on a 3×3 board with turn management, winner detection, and game reset functionality.

## Features

- **Single-Player Mode:** Play against the computer, which selects a random available cell.
- **Two-Player Mode:** Supports two players taking turns on the same board.
- **Turn Management:** Tracks the current player and updates the turn display.
- **Winner Detection:** Checks all possible winning combinations and highlights the winning cells.
- **Draw Detection:** Identifies a draw when all nine cells are occupied without a winner.
- **Game Navigation:** Provides a main menu, game reset, return-to-menu, and quit options.

## Edge Cases & Validation

- **Occupied Cell Selection:** Prevents selecting an already occupied cell and displays a warning message.
- **Available Computer Moves:** Randomly selects an unoccupied cell for the computer's turn.
- **Draw Condition:** Checks the play count and winner status to identify a draw.
- **Game State Validation:** Prevents further moves after a winner has been determined.
- **Exit Confirmation:** Requests confirmation before quitting the application or returning to the main menu.

## Code Organization & Architecture

The application is organized around a single Windows Forms class that manages the game interface, state, and gameplay logic.

### Core Components

- **TicTacToeGame:**
  - Manages the main menu and game modes.
  - Tracks the current player, winner, and number of played cells.
  - Handles player and computer turns.
  - Validates moves and checks winning combinations.
  - Manages game reset and navigation between screens.
  - Draws the game board using the form's Paint event.

## Implementation Details

- **Game State Management:** Uses enumerations for player types, winner states, and game modes, along with a structure (`stGameStatus`) to maintain the current turn, winner, and play count.
- **Move Validation:** Uses the `Tag` property of buttons to identify available cells and distinguish between X, O, and unoccupied positions.
- **Computer Move Selection:** Uses the `Random` class to select an available cell from the nine board buttons.
- **Winner Detection:** Uses `CheckValues()` and `CheckWinningLine()` to evaluate horizontal, vertical, and diagonal winning combinations.
- **UI Rendering:** Uses Windows Forms controls, image resources, and the `Paint` event with `System.Drawing` to display the game board and winning-cell highlights.
- **Event Handling:** Uses button click events to process player moves, reset the game, switch game modes, and navigate the application.

## Technologies & Tools

- **Programming Language:** C#
- **Framework:** Windows Forms
- **Libraries:** System.Drawing, System.Windows.Forms


## Requirements

- Windows operating system.
- A compatible .NET environment with Windows Forms support.

## Installation & How to Run

1. Clone or download the repository from GitHub.
2. Open the solution or project in a compatible C# development environment.
3. Build the project.
4. Run the application.

**Note:** Windows Forms applications require a Windows environment.

## Usage

1. Launch the application to access the main menu.
2. Select a game mode:
   - **Single Player:** Play against the computer.
   - **Two Players:** Play against another player.
3. Click an available cell to place your mark.
4. Use the Reset button to start a new round.
5. Use the Exit button to return to the main menu or the Quit option to close the application.



---

