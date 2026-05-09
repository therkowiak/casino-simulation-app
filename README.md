#  CasinoApp

A web-based virtual casino application built with ASP.NET Core MVC, Entity Framework Core, and SQLite.

##  Features

* **User Authentication & Authorization**: Secure login and registration using ASP.NET Core Identity. Passwords require a minimum of 4 characters and do not require digits.
* **Virtual Wallet**: Players have a balance they can top up to play games.
* **Three Casino Games**:
    *  **Dice**: Bet on whether the roll of a 6-sided die will be lower (1-3) or higher (4-6). Payout: 2x.
    *  **Slots 3x3**: A classic 3x3 grid slot machine with 8 winning lines. Includes standard symbols (1-9) and a rare Joker (0) for massive multipliers.
    *  **Roulette**: Bet on a specific number (0-36) for a 36x payout or a color (Red/Black) for a 2x payout.
* **Betting History**: View your last 20 bets and their outcomes.
* **Admin Role**: Built-in Admin role initialization. If a user is registered with the email `admin@kasyno.pl`, they will automatically be assigned the Admin role.
* **Custom Validations**: Strict betting rules, such as a minimum bet of 10 PLN enforced by a custom `[CustomMinBet]` attribute.

##  Tech Stack

* **Framework**: ASP.NET Core MVC
* **Language**: C#
* **Database**: SQLite
* **ORM**: Entity Framework Core
* **Authentication**: ASP.NET Core Identity

##  Getting Started

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download) (or compatible version)
* IDE like Visual Studio, JetBrains Rider, or VS Code

### Installation

1. Clone the repository:




```bash
   git clone [https://github.com/yourusername/CasinoApp.git](https://github.com/yourusername/CasinoApp.git)
   cd CasinoApp

```

2. Restore NuGet packages:
```bash
dotnet restore

```


3. Apply database migrations:
```bash
dotnet ef database update

```


4. Run the application:
```bash
dotnet run

```


5. Open your browser and navigate to the local URL provided in the console output (typically `https://localhost:5001` or `http://localhost:5000`).

### Default Admin Setup

The application automatically ensures the `Admin` role exists on startup. To gain admin rights, simply register an account using the email address `admin@kasyno.pl`.

## Game Rules & Payouts

* **Minimum Bet**: All games require a minimum bet of **10**.
* **Dice**:
* Win condition: Guessing "lower" (1, 2, 3) or "higher" (4, 5, 6).
* Multiplier: **2.0x**


* **Slots (3x3)**:
* 8 Paylines (3 Rows, 3 Columns, 2 Diagonals).
* Symbols must match entirely across a line to win.
* **Joker (0)**: 5% drop chance. Payout: **20.0x**
* **Lucky 7**: Payout: **15.0x**
* **Other Digits (1-9)**: Multiplier formula: `1.5 + (symbol * 0.5)`


* **Roulette**:
* **Color Bet**: Guess Red or Black. Payout: **2.0x**
* **Number Bet**: Guess the exact number (0-36). Payout: **36.0x**



## Key Project Structure

* `Controllers/GameController.cs`: Handles all betting, random generation, and payouts for Dice, Slots, and Roulette.
* `Models/Player.cs` & `Bet.cs`: Define the core data relationships.
* `Program.cs`: Setup for Dependency Injection, SQLite `casino.db`, and basic role management.
