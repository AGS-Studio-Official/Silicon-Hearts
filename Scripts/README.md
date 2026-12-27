# C# Script Templates — Silicon Hearts: A Recipe for Tomorrow

This folder contains **beginner-friendly C# templates tailored to your GDD**.
Your game is a cozy restaurant management game about two robots (Samantha and Buddha)
regaining their sense of taste — there's no platforming or combat, so these templates
focus on restaurant systems, not player movement.

## Templates included

| File | What it does | GDD section |
|------|-------------|-------------|
| `FxpCalculator.cs` | Calculates Flavor EXP using the approved four-part formula | Taste (Flavor EXP) |
| `DayTimeManager.cs` | Tracks the 6-phase day loop (6 AM → night) | Core Gameplay Loop |
| `RestaurantRating.cs` | 5 weighted rating categories → overall rating (0–5★) | Restaurant Rating |
| `FinanceManager.cs` | Money, income, expenses, debt, game over at –$3,000 | Finance (Version 1) |
| `IngredientInventory.cs` | Tracks ingredient stock from farm / supermarket / specialty stores | Restaurant Management |
| `CustomerOrder.cs` | Customer group orders, waiting time, leaving if too long | Orders & Customer Groups |
| `Recipe.cs` | Recipe data: name, class, flavor tags, ingredients, draft/completed state | Recipe Creation |
| `FlavorTracker.cs` | 5 core tastes with levels, robot specializations, restoration 0–100% | Taste (Flavor EXP) |

## How to attach / use

1. **Node-based scripts** (`FxpCalculator`, `DayTimeManager`, `RestaurantRating`, `FinanceManager`, `IngredientInventory`, `FlavorTracker`):
   - Create an empty `Node` in your scene (or an Autoload singleton).
   - Attach the `.cs` script to it.
   - For Autoloads: **Project > Project Settings > Autoloads**, add the node, give it a name (e.g., `DayManager`), click Add.

2. **Data classes** (`Recipe`):
   - These are plain C# classes, not Godot Nodes.
   - Create them with `new Recipe(...)` in code — do not attach to a node.
   - Example:
     ```csharp
     var ramen = new Recipe("Spicy Ramen", Recipe.RecipeClass.Main,
         new List<Recipe.CoreTaste> { Recipe.CoreTaste.Salty, Recipe.CoreTaste.Spicy },
         new List<string> { "Noodles", "Pork", "Egg" },
         "A rich, spicy broth.");
     ```

3. **Scene-based scripts** (`CustomerOrder`):
   - Attach to a customer group node (e.g., an `Area2D` at a table) during lunch/dinner service.

## GDD values used (so you don't have to look them up)

- **Day phases:** Morning 6–8:30, Prep 8:30–10:30, Lunch 10:30–1:30 (rush 11:30–12:30), Prep 1:30–4:30, Dinner 4:30–7 (rush 5:30–6:30), Night 7 PM onward
- **FXP class base:** Snack 10 / Main 25 / Dessert 25 / Signature 40
- **Cooking quality:** Sloppy 0.5 / Poor 1.0 / Good 1.25 / Great 1.5 / Flawless 2.0
- **Taste grade:** S ×10 / A ×5 / B ×3 / C ×1 / D ×0.5 / F ×0.1
- **Rating weights:** Food 23% / Service 23% / Waiting 18% / Cleanliness 18% / Atmosphere 18%
- **Starting money:** $500,000 | **Game over debt:** –$3,000
- **Utilities:** Electricity $5/item, Gas $3/item, Water $4/gallon
- **Pricing:** (ingredient cost + skill level) × 1.5 markup
- **Tips:** 5–15% of dish total, scaled by service quality
- **Flavor tracker:** Samantha (Sweet, Umami, Spicy/Heat), Buddha (Spicy/Heat, Creamy, Sour, Simple) — only core tastes level up

## Beginner C# terms used

- **`[Export]`** — shows the variable in Godot's Inspector (change without editing code)
- **`[Signal]` / `EmitSignal()`** — one script announces something; others listen
- **`enum`** — a fixed list of named options (e.g., `RecipeClass.Snack`)
- **`Dictionary<string, int>`** — a lookup table (ingredient name → quantity)
- **`RefCounted`** — Godot's base class for plain data objects that aren't Nodes
- **`System.Math.Clamp()`** — keeps a value between a min and max
- **`_Process(delta)`** — runs every frame; good for timers and time-of-day
- **`_Ready()`** — runs once when the node enters the scene

## Suggested build order (from your GDD)

Your GDD says: "Build systems in manageable, testable pieces."

1. `DayTimeManager` — get the day loop working
2. `FinanceManager` — track money from day one
3. `IngredientInventory` + `Recipe` — let players cook something
4. `FxpCalculator` + `FlavorTracker` — taste returns as recipes are served
5. `RestaurantRating` + `CustomerOrder` — service phase with feedback
6. Wire them together: cooking a recipe consumes ingredients, serving earns money + FXP, rating changes, day advances

Each template is heavily commented so you can read through it, change numbers, and learn as you build.
