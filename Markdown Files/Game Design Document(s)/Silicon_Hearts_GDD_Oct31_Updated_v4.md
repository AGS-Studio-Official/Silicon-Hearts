# Silicon Hearts: A Recipe for Tomorrow – GDD


# Silicon Hearts: A Recipe for Tomorrow – Game Design Document

*Title: Silicon Hearts: A Recipe for Tomorrow · Engine: Godot 4.7 (C#) · Status: planning*

## Concept

Two robots who were once human want to regain their sense of taste.

**Genre:** Narrative game leaning toward cozy management (reference: The Witch’s Bakery). No platformer or other skill-heavy action, so the game stays easy to playtest.

**Genre discussion preference (not yet approved):** Keep the everyday restaurant and customization gameplay cozy-ish while allowing the story to explore less-cozy themes and include a long, playable prologue.

## Pillars

**Primary pillar: Cozy Restaurant Management.** The management experience should feel relaxed and casual first, with a little strategy and detail. Culinary creativity, recipe experimentation, cooking, ingredient sourcing, restaurant operations, finances, customization, and growth all sit within this pillar.

**Character-driven Storytelling.** The protagonists’ friendship and personal journey should receive roughly equal emphasis to their restaurant journey. Their shared history, life as former humans, and experience as robots matter throughout the story.

**Exploration & Discovery.** Players discover cuisines, recipes, ingredients, and people through customers, markets and festivals, specialty stores, and vacations.

- Kinda realistic: the game should feel grounded (what that means exactly is still to be decided)

**Management tone:** Financial management should require some planning without becoming stressful. Customer expectations should gradually rise with the restaurant’s reputation, but remain forgiving enough to preserve the cozy experience.

## Your turn

Type your answer after each **Answer:**. Rough answers are fine.

- [ ] Three short sentences that every design choice should follow. **Answer:**


# Characters

## Protagonists

### Samantha Perth

- Grew up helping at a family-owned retail shop and is excellent with customers.
- Fell in love with food after trying wagyu katsu.
- Was a world-renowned taste judge before the experiment.
- Flavor specialties: sweet, umami, and spicy.
- Food preferences noted so far: enjoys wagyu, katsu, dumplings, and flavorful soups; dislikes overly plain, sour, and creamy foods.

### Buddha Johnson

- Comes from a family of chefs and has been a foodie from the beginning.
- Strong at knife skills, deep frying, and complex cooking.
- Was a ten-time world cooking champion before the experiment.
- Flavor specialties: spicy, creamy, sour, and simple flavors.
- Food preferences noted so far: enjoys sweet-and-sour soup, creamy dishes, and spicy wontons; dislikes overly sweet foods.

The two robots share Flavor EXP overall, but each specializes in different flavors (see the [Taste (Flavor EXP)](file/be9b0876-79d6) subtab under [Gameplay](file/015928a1-5411)).

Employees are special characters with their own stories who can work in the kitchen alongside the robots. They are postponed to a later update, along with the optional side story that requires them. Release 1 has the two robots running the whole restaurant.

## Your turn

Type your answer after each **Answer:**. Rough answers are fine.

- [ ] The two robots: names, who they were as humans, personalities, how they became robots. **Answer:**
- [ ] For the later update: the four employees' names, personalities, stories, and what each is good at. **Answer:**
- [ ] The neighbors: how many, who they are, which are early birds and which are night owls. **Answer:**


# Gameplay

Version 1 core: restaurant management and recipe creation, plus whatever the story needs. Details live in the subtabs.

## Core Gameplay Loop

One in-game day, from 6 AM to bedtime:

| Phase | Time | Restaurant | What happens |
| --- | --- | --- | --- |
| Morning | 6–8:30 AM | Closed | Visit the farm (it’s connected to your house and restaurant, which is why it’s open 24/7), collect ingredients (farm, supermarket open 7 AM–8 PM), talk to early-bird neighbors and build relationships |
| Prep for Service | 8:30–10:30 AM | Closed | Go to the restaurant and prep everything the day’s menu needs (the menu changes automatically each day, or manually in Settings). Finish collecting ingredients (farm, supermarket, specialty stores with varying hours) |
| Lunch Service | 10:30 AM–1:30 PM | Open | Regular 10:30–11:29 AM, rush hour 11:30 AM–12:30 PM, regular 12:30–1:30 PM |
| Prep for Dinner | 1:30–4:30 PM | Closed | Restock ingredients, tend the farm, upgrades, relationships, and more |
| Dinner Service | 4:30–7 PM | Open | Regular 4:30–5:29 PM, rush hour 5:30–6:30 PM, regular 6:30–7 PM |
| Night | 7 PM onward | Closed, or open until 8 PM with a late-night permit | Without a permit: restock, close sequence, prep for tomorrow (required overnight tasks), recipe creation, late-night bonding and chat with night-owl neighbors (until 9 PM), sleep. With a permit: finish service first, then the same steps |

Any time the restaurant is closed is the perfect time for relationships.

**Later-update construction discussion (not part of release 1):** If larger building expansions are developed later, construction could progress over in-game time and be managed through a menu, with occasional site visits or milestone decisions. The details remain undecided.

## Cooking: start/stop and cards

- Cooking has start/stop control, like Kitchen Sync: Aloha!
- Cards (like Slay the Spire 2) appear only in the optional roguelike mode, which is postponed to a later update so the first release can focus on the main restaurant game. See the [Roguelike Mode](file/2c9749e1-52ba) subtab.

* Stop pauses all time so the player can plan, then press play. The player can stop anytime, even during rush hour.

- While stopped, the player can plan the next steps for each dish, choose which robot does what, and check customer orders and timers.
- Tasting and adjusting seasoning stops time automatically. The player adjusts the seasoning, which is why time stops.
- Each robot can plan at most 3 steps ahead. A dish can have many more than 3 steps, as many as the player makes it.
- There is no option to cook without a timer, because time is the day progression.
- In release 1, the two robots move between stations, like Kitchen Sync: Aloha! Employee station movement can be added when employees arrive in a later update.

*Still to decide: what else the Restaurant Rating affects, what the stations are, and how the 3-step plan is shown.*


# Restaurant Management

*Restaurant Rating goes up and down and affects the restaurant. Employee hiring based on rating and money belongs to the later update that adds employees. The detailed rating model and its effects remain to be designed.*

## Orders, customer groups, and service (approved direction)

- Customers normally order from the restaurant's current menu.
- Special requests can become available once the restaurant reaches **Restaurant Level 4–5**. The exact unlock level within that range and the request rules remain to be defined.
- Customer groups can vary in size. A group can occupy a connected table group: tables placed directly next to one another can function together as a larger seating area. The maximum group size is limited by the number of seats available in the connected tables.
- The robots personally serve customers in Version 1. Employees can help with serving when they are introduced in a later update.
- Customers can leave if they have waited too long. Waiting behavior should feel as realistic as practical for the game, while remaining compatible with its cozy management tone.
- Dine-and-dash behavior is excluded.
- Restaurant performance is tracked through five separate rating categories, which combine into one overall Restaurant Rating.
- The five categories and their approved weights are:

  | Rating category | Weight |
  | --- | ---: |
  | Food quality | 23% |
  | Service quality | 23% |
  | Waiting time | 18% |
  | Cleanliness | 18% |
  | Atmosphere and comfort | 18% |
  | **Total** | **100%** |

- Food quality and Service quality have slightly more influence on the overall rating than each of the other categories. The other three categories have equal weighting.
- At the beginning of the game, the restaurant has **0/5 stars** because it has not yet received customer feedback or reviews.
- As individual customers visit and experience the restaurant, the category ratings can rise or fall. Changes are influenced by the restaurant's conditions and what each customer experiences during their visit.
- The overall Restaurant Rating is calculated from the five category ratings using the approved weights above.
- The exact rating-update timing, customer-feedback model, calculation details, rating limits, and gameplay effects remain to be designed.
- Rating categories should reflect realistic aspects of running a restaurant rather than arbitrary scores.
- If customer reviews are included, they must have a grounded, explainable basis rather than being randomly generated from the restaurant's current state.


## Agreed first-release building scope

- The overall restaurant building structure is fixed for release 1, but players can create and customize rooms within it.
- Larger building expansions and contractor-managed construction are outside the agreed first-release scope and can be considered for later updates.

## Customer progression and expectations (design direction)

- Customer types and reach expand as the restaurant becomes better known: begin with people from the local town/village; later attract people from nearby towns and travelers; then food enthusiasts and critics; eventually visitors from farther away, including international visitors and notable culinary guests.
- Restaurant reputation determines who hears about and visits the restaurant. Restaurant quality influences what those customers expect.
- Customer expectations rise gradually with reputation, creating more interesting challenges without becoming excessively demanding or stressful.
- Customers from different regions can introduce regional cuisines, recipes, and ingredients.

## Ingredient and recipe discovery

- Markets and festivals introduce seasonal and regional ingredients, recipes, and food-related events.
- Specialty stores provide access to distinctive, rare, or imported ingredients as they become available through progression.
- Vacations and exploration let the protagonists visit other regions, meet people, experience local food, and discover ingredients and recipes to bring home.
- Other discovery routes already in the design include customers, neighbors, story progression, and recipe experimentation.

## Vacations (Version 1)

- Player-planned vacations are intended for Version 1.
- Players choose a destination, departure timing, trip duration, and activities or places to visit. Trips consume in-game time.
- Vacations should use existing character, event, and discovery systems where possible rather than requiring a separate travel simulator.
- Before employees are available, the restaurant temporarily closes while the protagonists are away.
- When employees are introduced in a later update, they can run the restaurant while the protagonists are on vacation.
- Exact destinations, activity structure, trip costs, and detailed scheduling rules remain to be designed.

## Management feel

- The overall experience is relaxed and casual, with a little strategy and detail.
- Finances should require some planning, but should not become punishing or stressful.
- Customer expectations and customer variety expand with reputation, while preserving a cozy/relaxing tone.

## Your turn

Type your answer after each **Answer:**. Rough answers are fine.

- [ ] Who are the customers (townspeople, neighbors, critics, special guests)? **Answer:**
- [x] Orders normally come from the current menu; special requests unlock around Restaurant Level 4–5.
- [x] Customer groups can vary in size, limited by seats in connected table groups.
- [x] Robots serve customers in Version 1; employees can serve in a later update.
- [x] Customers may leave after waiting too long; no dine-and-dash behavior.
- [x] Restaurant Rating uses five categories: Food quality, Service quality, Waiting time, Cleanliness, and Atmosphere and comfort.
- [x] The approved weights are Food quality 23%, Service quality 23%, Waiting time 18%, Cleanliness 18%, and Atmosphere and comfort 18%.
- [x] The restaurant begins at 0/5 stars because it has no customer feedback or reviews yet.
- [x] Individual customers' visits and experiences can cause category ratings to rise or fall, influenced by restaurant conditions and what each customer experiences.
- [x] Rating categories should reflect realistic restaurant performance. If reviews exist, they must be grounded rather than randomly generated from current restaurant state.
- [ ] Exactly when and how are customer experiences applied to category ratings? **Answer:**
- [ ] What limits, calculation details, and rate of change should apply to category and overall ratings? **Answer:**
- [ ] What does the overall Restaurant Rating affect in Version 1? **Answer:**
- [ ] How does money work (dish prices, tips, expenses, hiring costs)? **Answer:**


# Recipe Creation

## Decided so far

- Recipes are created during the night cycle.
- A recipe is good through flavor balance (sweet, salty, sour...), ingredient quality or freshness, realistic combinations that make culinary sense, and matching what a customer craves.
- Release 1 starts with a smaller selection of ingredients and cooking techniques.
- Every cooking interaction has a minigame. Use a smaller set of reusable minigame types with variations rather than a unique minigame system for every ingredient.

* In the main game, recipe cards still exist but come from characters only. They aren’t a deck, just storage (or something else, still to decide). Decks and card play appear only in the optional roguelike mode (see the [Roguelike Mode](file/2c9749e1-52ba) subtab).

## Discussion preferences (not yet approved)

These are the preferences discussed so far. They are not finalized design decisions.

- Recipe creation should start from a blank cooking workspace rather than requiring a base dish. Optional base-dish examples may be used for tutorials.
- Recipe-creation actions should use interactions suited to the cooking step. For example, measuring ingredients involves choosing the amount, and frying has its own minigame. Reuse minigame types where possible, with variations suited to the ingredient or action; not every ingredient needs a unique minigame.
- Ingredient quantities should have realistic effects that depend on the ingredient. Some mainly affect flavor; others can also affect texture or cooking behavior.
- During recipe creation, players can choose any cooking action at any time. The simulation determines whether the resulting process and dish make sense.
- Once a recipe is created, the game should establish a realistic sequence of cooking steps for preparing it during restaurant service. Restaurant-service cooking should use simplified interactions to suit time constraints and reduce avoidable mistakes.
- The cooking simulation should be detailed but manageable and readable: ingredient and technique properties can interact, while the underlying model stays understandable to players.
- Evaluation should adapt to the actual ingredients, quantities, preparation, techniques, and cooking process rather than relying mainly on rigid predefined recipe targets.
- The simulation should have a menu UI. Its normal view should stay simple, with detailed inspection available for individual properties, interactions, and likely causes.
- Cooking-quality bottlenecks should reflect realistic culinary consequences rather than arbitrary penalties. The severity of an issue should depend on what happened and its actual effect on the dish.
- Cooking quality, customer taste grade, and recipe-creation skill should remain separate factors in the FXP calculation.
- Recipe-creation experimentation by itself should not award FXP; rewards should come from completed dishes and relevant recipe, execution, skill, and customer factors.
- Culinary validity, dish quality, whether the player marks a recipe complete, goal results, customer taste grade, and recipe-creation skill should remain distinct concepts.
- Players should be able to save recipe drafts before deciding they are complete, including valid but poor-quality recipes. Only valid recipes that the player marks as completed should be available for restaurant service.
- Completed recipes should have version history so players can preserve earlier versions and return to them.
- Players should be able to set or change their own recipe goals at any time, including before experimentation, during experimentation, or while refining a draft. Goals should provide feedback rather than act as mandatory pass conditions.
- Goal feedback should be progressively more detailed as the player gains experience: beginning with a simple met / partially met / not met status, with deeper explanations and evidence available as experience grows. Detailed inspection of properties and interactions should remain available.
- Culinary performance goals (such as flavor, texture, doneness, or execution goals) should affect FXP indirectly through the dish's quality evaluation, rather than automatically granting a separate goal-completion bonus. Optional recipe challenges may provide additional progression rewards when completed.
- Robot specialties should improve execution and unlock capabilities, but should not provide a direct specialty FXP bonus. Skill progression preferences include gradual growth, diminishing returns, milestone rewards, and a combination of individual robot skills/specialties with some shared benefits.
- Specialty- or milestone-gated advanced techniques may be available. Cooperative recipe creation may combine the robots' strengths to enable combined techniques, better execution, and more recipe possibilities, but should not guarantee a better dish.
- The timing of when recipe changes affect the restaurant menu should be context-dependent; exact rules remain undecided.

## Still to define

*The exact creation flow, how each quality is scored, how the game turns experimental actions into a realistic service sequence, how simulation details are shown in the UI, and how recipe creation connects to the Taste levels. These are discussion preferences, not finalized design decisions.*

## Your turn

Type your answer after each **Answer:**. Rough answers are fine.

- [ ] What are the exact steps of creating a recipe at night? **Answer:**
- [ ] How is a recipe scored (flavor balance, ingredient quality or freshness, realistic combinations, matching a craving)? **Answer:**
- [ ] Can recipes be named and saved, and is there a limit on how many are on the menu? **Answer:**
- [ ] How are recipe cards from characters earned, and what unlocks editing them? **Answer:**


# Taste (Flavor EXP)

- The robots start the game with no taste at all.
- Taste comes back through Flavor EXP (FXP), earned from recipes and from the story. FXP earnings vary for each item.
- As taste returns, dishes score higher with customers, new recipes and ingredients unlock, and a new mechanic unlocks (such as tasting while cooking).

* Each flavor (sweet, salty, sour...) has its own level.
* FXP is shared overall between the two robots, but each robot specializes in different flavors.
* Tasting while cooking lets the player adjust seasoning like a real chef, match a dish to what a customer craves, and taste ingredients to discover their flavors.

## Flavors and FXP

- Flavors: all of the flavors that exist in the real world.

## Agreed FXP formula

- **FXP = category base × recipe-skill multiplier × cooking-quality multiplier × customer taste-grade multiplier.**
- The recipe category sets the base FXP. The formula has four parts; separate recipe-complexity scoring and complexity-specific weights are removed from the design.
- Customer taste grade, graded by the first customer served, remains the final multiplier: S ×10, A ×5, B ×3, C ×1, D ×0.5, F ×0.1.
- The formula structure stays fixed; numerical values can be tuned during balancing.
- The previously discussed 10–100 base-FXP range is a working range, not a finalized value.

## Additional FXP preferences (not yet finalized)

- The recipe-skill multiplier may reflect developed recipe-creation skill. Skill growth could depend on successful completion, execution quality, and customer reaction, with gradual progression, diminishing returns, and milestone rewards.
- The cooking-quality multiplier may reflect cooking execution, ingredient handling, and finished-dish culinary quality. Detailed rules for this multiplier remain to be defined.
- Culinary performance goals may affect FXP indirectly through the cooking-quality evaluation. Optional recipe challenges may award additional progression rewards; the exact challenge types and reward rules remain undecided.
- Do not award FXP merely for experimenting with combinations. Do not add a direct FXP bonus for robot specialties.
- The two robots may have individual skills and specialties alongside some shared progression benefits. Specialties may improve execution and unlock unique capabilities, including access to advanced techniques, but do not directly increase FXP.
- Cooperative recipe creation may combine both robots' strengths, enabling combined techniques, better execution, and more recipe possibilities; it does not guarantee a better dish.

## Still to define

*How many levels each flavor has; the numerical values for the category base and the recipe-skill, cooking-quality, and customer-grade multipliers; example FXP rewards; which flavors each robot specializes in; and the detailed rules for recipe skill and cooking quality.*

To be added once Claude come's back online \[Claude, check off the items added\]:

- [x] Flavors are all of the flavors in the world IRL
- [x] FXP uses a four-part formula: category base, recipe-skill multiplier, cooking-quality multiplier, and customer taste-grade multiplier.
  - [x] Recipe Taste Grade (Graded by 1st customer served, LAST Mult)
    - [x] S (x10) - A (x5) - B (x3) - C (x1) - D (x0.5) - F (x0.1)

## Your turn

Type your answer after each **Answer:**. Rough answers are fine.

- [ ] How many levels does each flavor have, and how much FXP does each level need? **Answer:**
- [ ] How much base FXP do a few example items give? **Answer:**
- [ ] Which flavors does each robot specialize in? **Answer:**


# Roguelike Mode (Optional)

- Planned for a later update; it is not part of release 1, so the first release can focus on the main restaurant game.
- An optional mode, so the main game can stay chill and non-panicky.
- Cards appear only in this mode.
- It unlocks after something else is unlocked (to be decided).

* It should feel like a roguelike, but not an exact one.

## Cards (Slay the Spire 2 style)

- Time is the cost: each card costs kitchen time instead of energy.
- Card types: ingredients and techniques. Technique cards are used for recipe building only, which happens at night.
- The pantry is the deck.
- Maybe: neighbors give cards as recipes. These recipes can’t be edited until specific requirements are unlocked (deck, FXP, or another EXP system).
- No extra Slay the Spire 2-style mechanic for now.

## Still to decide

*What unlocks the mode, what a run looks like, what the cards do during service and cooking, and how start/stop works here.*

## Your turn

Type your answer after each **Answer:**. Rough answers are fine.

- [ ] What unlocks it? **Answer:**
- [ ] What is one run (how it starts, how it ends, win or lose)? **Answer:**
- [ ] What carries over between runs? **Answer:**


# Story

*To be decided – beginning, middle, end; how taste comes back.*

## Prologue: before the humans became robots

*Multi-chapter, kind of like Persona 5.*

- As humans, the two characters were friends. They did everything together and seemed like family, never apart.
- They were huge foodies who loved to eat and taste food everywhere they went.
- One day, **\[reason still to decide\]**, they were separated for quite some time and were constantly checking up on one another.
- Once they came back together, they were inseparable again, but stronger.
- They also had a dream of opening the best restaurant in the world, with flavors from countries all around the world together in one place, the restaurant everyone wanted to go to.
- They saw an ad saying some scientists needed multiple people to help test their experiment, and it paid highly. They signed up immediately: they would be together and would have enough money to start their dream restaurant ($12.5M total, split per person).
- Too many people signed up, so many had to be tested. The group was cut down to 50 people for the experiment, leaving $250,000 per person, so $500,000 total for the two of them.
- The experiment is supposed to last 1 year. **\[Details still to decide; make it as realistic as possible.\]**
- The experiment failed, and they are now permanently robots. Being big foodies, they still kept their dream but miss tasting things. They still received their $500,000 total. The optional side story about why their transfer back into humans failed is postponed to a later update; it is not part of the main story and requires the four employees.
- The main story is the two of them trying to make their own restaurant with foods and flavors from all around the world.

## Your turn

Type your answer after each **Answer:**. Rough answers are fine.

- [ ] Beginning, middle, and end of the main story. **Answer:**
- [ ] Which story moments happen at which FXP or rating milestones? **Answer:**
- [ ] What happens when all taste is back? **Answer:**


# World, Art and Audio

## Art

- **Approved direction:** Medium-resolution pixel art with clearly visible, relatively fine pixels. Pixels should be individually readable when zoomed in, without the extremely chunky look of very low-resolution art or the nearly hand-drawn appearance of high-definition pixel art.
- The art should be achievable for a first-time game artist who is learning pixel art and currently works with a mouse/trackpad.
- Piskel is the current sprite-art tool.
- Use a consistent pixel scale and manageable complexity. Food and environments can have more detail where useful; characters and everyday assets should remain readable and practical to produce.
- Use reusable assets and modular environment construction. Backgrounds should be built from reusable tiles and objects in Godot rather than requiring every room to be drawn as one large image.
- Godot's TileMapLayer/tile-based workflow is intended for constructing environments. Individual tile dimensions are not yet decided.

### Initial canvas target (to be tested)

- **240 × 135 pixels**, exactly 16:9, is the current initial target resolution for the game canvas.
- The canvas can be scaled up using integer multiples where suitable (for example, 480 × 270, 960 × 540, or 1920 × 1080) while preserving the aspect ratio.
- This is an initial target, not yet a final technical lock. Test it in-game with a room, character, and food sprite before finalizing.
- The earlier 960 × 540 high-definition art direction is superseded.

### Art workflow notes

- Work at pixel level in Piskel; zoom in to place and edit individual pixels.
- Prefer tile-based floors, walls, corners, doors, windows, and modular decorations to reduce the workload of drawing backgrounds.
- Tile dimensions and character sprite dimensions are still undecided and should be tested before being added as specifications.

## World and Audio

*To be decided.*

## Your turn

Type your answer after each **Answer:**. Rough answers are fine.

- [ ] A small color palette (5 to 8 colors) and a line style. **Answer:**


# Scope (MVP)

## Version 1 (decided)

- A restaurant sim with recipe creation as the core, plus whatever the main story needs.
- The full day loop: morning, prep for service, lunch service, prep for dinner, dinner service, and night (see the [Gameplay](file/015928a1-5411) tab).
- Recipe creation with a smaller initial selection of ingredients and cooking techniques.
- Cooking minigames for every cooking interaction, using a smaller set of reusable minigame types with variations.
- A fixed restaurant building structure, with player-created and customized rooms.
- The Flavor EXP taste system (see the [Taste (Flavor EXP)](file/be9b0876-79d6) subtab), using the agreed four-part formula.
- Start/stop cooking: pause all time to plan, anytime.
- Restaurant Rating.
- Version 1 player-planned vacations and regional exploration, with the restaurant temporarily closing during trips because employees are not yet available.
- The full planned main story.

## Later updates

- The four employees and their gameplay systems.
- The optional side story about why everyone else's robots successfully transferred back into humans but the protagonists' did not; this side story requires the employees and is not part of the main story.
- Optional Roguelike Mode.
- Additional ingredients and cooking techniques beyond the initial selection.
- Larger building expansions and contractor-managed construction, if developed.

## Art

- Medium-resolution pixel art with clearly visible, relatively fine pixels. The initial canvas target is 240 × 135 (16:9), to be tested before finalizing. Environments use reusable tiles and modular assets (see the [World, Art and Audio](file/492c56e1-d1c3) tab).

## Schedule

- Finish planning by Halloween (Sat, Oct 31).
- Start the Godot templates and Godot planning on Sun, Nov 1.
- Finish the Godot templates and Godot planning by Sat, Nov 7.
- Start coding the game by Sun, Nov 8, with help when needed. By then, the designer shouldn’t have to rely on help much.

**Planning days (approved):**

- Mon–Tue (Oct 26–27): Restaurant Management
- Wed (Oct 28): Recipe creation and flavor numbers
- Thu (Oct 29): Characters and story
- Fri (Oct 30): Roguelike mode, Pillars, art style guide
- Sat (Oct 31): Review the whole GDD


# Technical Plan (Godot + C#)

Engine: Godot 4.7 with C#.

## Current editor and renderer setup

- The project is being set up in Godot 4.7.
- The Markdown Docs Viewer plugin was installed through Godot's Asset Library. Its Docs tab appears in the editor and is working.
- **Renderer recommendation:** Compatibility (OpenGL 3 backend), because the game is primarily 2D pixel art and the development computer is older. This is the current recommendation; confirm the renderer in Project Settings before treating it as a locked technical decision.
- Target release path: an initial itch.io release, with a possible Steam release later. Desktop export builds will be needed for both storefronts.

## Solo-development and learning preferences (discussion preference)

- The game is being developed by one person, who will adapt coding templates provided by ChatGPT and use them to learn Godot and C# while building the game.
- Templates should be beginner-friendly, clearly commented, and practical to adapt—not unexplained code dumps.
- Build systems in manageable, testable pieces. Start with a working core, then expand it as the developer learns and the game needs it.
- Preserve the game's intended identity and ambition while avoiding unnecessary implementation complexity. Prefer a simpler implementation when it achieves the intended gameplay without compromising the vision.
- Keep design goals separate from implementation detail: plan the intended player experience first, then choose an achievable implementation path.
- Adaptive systems are allowed where they meaningfully improve gameplay, but should not become dynamically complicated without a clear benefit.
- These are development preferences, not a commitment to reduce the game's intended scope or a finalized technical architecture.

*Still to decide: scene structure, script responsibilities, data storage, and the implementation order.*


# Godot C# Templates

Templates will be provided as small, understandable starting points that the developer can adapt and learn from. The first requested template is the FXP calculator. Its current code is a starting implementation of the proposed formula, not the complete recipe simulation or final balancing.


# C# Learning Log

*Concepts learned along the way.*


# Official GDD (Public Version)

*Silicon Hearts: A Recipe for Tomorrow · Studio: AGS Studio · Engine: Godot 4.7 (C#)*

This is the short, shareable version of the design. It only includes what is decided. The other tabs hold the full details and open questions.

## Concept

Two robots who were once human want to regain their sense of taste. Before they became robots, they dreamed of opening the best restaurant in the world, with flavors from countries all around the world in one place.

## Genre

A narrative game leaning toward cozy restaurant management (reference: The Witch’s Bakery). No platformer or other skill-heavy action.

## How it plays

- **A day has six phases:** morning, prep for service, lunch service, prep for dinner, dinner service, and night. Lunch and dinner each have a rush hour.
- **Restaurant management:** gather ingredients from the farm, the supermarket, and specialty stores, run the services, and build relationships with neighbors. The building structure is fixed in release 1, but players can create and customize rooms.
- **Recipe creation:** the player creates recipes at night.
- **Start/stop cooking:** stop pauses all time so the player can plan, then press play. Tasting and adjusting seasoning also stops time.
- **Flavor EXP (taste system):** the robots start with no taste at all. Each flavor has its own level, and taste comes back through Flavor EXP earned from recipes and the story. Regaining taste makes dishes score higher, unlocks new recipes and ingredients, and unlocks new mechanics such as tasting while cooking.
- **Restaurant Rating:** five weighted categories (Food 23%, Service 23%, Waiting time 18%, Cleanliness 18%, Atmosphere and comfort 18%) combine into an overall rating. The restaurant begins at 0/5 stars before customer feedback; individual customer visits can move category ratings up or down based on restaurant conditions and customer experiences. Employee hiring is planned for a later update.
- **Later updates:** the four employees and the optional mystery about why everyone else's robots successfully transferred back into humans but the protagonists' did not; the mystery requires the employees. Roguelike Mode is also planned for a later update.

## Look

Medium-resolution pixel art with clearly visible, relatively fine pixels. The initial target canvas is 240 × 135 (exactly 16:9), to be tested before finalizing. Environments will use reusable tiles and modular assets.

## Version 1 scope

- A restaurant sim with recipe creation as the core, plus whatever the story needs.
- The full day loop, the Flavor EXP taste system with the simplified four-part formula, start/stop cooking, Restaurant Rating, recipe creation with a smaller initial ingredient/technique selection, reusable cooking minigames for all cooking interactions, and the full planned main story.
- Later updates: the four employees and their gameplay systems, the optional mystery about why everyone else's robots successfully transferred back into humans but the protagonists' did not (which requires the employees), Roguelike Mode, additional ingredients and techniques, and larger building expansions.

## Status

In planning. Coding starts by Sun, Nov 8, 2026.


# Credits

- **Studio:** AGS Studio
- **Game design, art, and programming:** Joshua
- **Engine:** Godot 4.7 (C#)

*To be added: music and sound, tools, special thanks.*


# Version History

What changed and when. Newest first.

## Oct 31, 2026 — Restaurant orders, seating, serving, and customer behavior

- Confirmed that customers normally order from the current menu; special requests unlock around Restaurant Level 4–5.
- Confirmed that customer groups can vary in size, with connected tables allowing larger groups up to the available combined seating capacity.
- Confirmed that the robots serve customers in Version 1; employees can help serve in a later update.
- Confirmed that customers may leave after waiting too long, with realistic waiting behavior as a design goal. Dine-and-dash behavior is excluded.
- Confirmed that Restaurant Rating should be based on realistic restaurant performance. If reviews are included, they must be grounded and explainable, not randomly generated from the restaurant's current state.
- Corrected the initial canvas target to **240 × 135 (exactly 16:9)**. Removed unapproved tile and character sprite dimensions; both remain undecided.


## Oct 30, 2026 — Planning Day 4: pillars, discovery, vacations, and art direction

- Confirmed the title **Silicon Hearts: A Recipe for Tomorrow**.
- Established three design pillars: Cozy Restaurant Management (primary), Character-driven Storytelling, and Exploration & Discovery. Management should be relaxed and casual with some strategy and detail; finances require planning without becoming stressful.
- Defined customer progression direction: begin with local town/village customers, then gradually attract visitors from farther away as reputation grows. Reputation affects who visits; restaurant quality affects expectations. Expectations rise gently to preserve the cozy tone.
- Added regional discovery through customers, markets and festivals, specialty stores, and vacations/exploration.
- Confirmed player-planned vacations as a Version 1 feature. Players choose destination, departure timing, duration, and activities; trips consume in-game time. The restaurant closes during vacations before employees exist; employees can operate it in the later update that introduces them.
- Recorded Samantha Perth and Buddha Johnson's character concepts and food/flavor preferences.
- Approved the art direction as medium-resolution pixel art with clearly visible, relatively fine pixels, manageable for a beginner working in Piskel with a mouse/trackpad. Use reusable modular assets and tile-based environments in Godot.
- Set **240 × 135 (exactly 16:9)** as the initial canvas target to test, superseding the previous 960 × 540 high-definition art direction. Tile dimensions and character sprite dimensions remain undecided.
- Retained Roguelike Mode as a later update with the existing time-cost/pantry-deck concept; it was not moved into Version 1.

## Oct 29, 2026 — Godot setup and naming status

- Updated the engine version to Godot 4.7.
- Recorded that Markdown Docs Viewer was installed through the Godot Asset Library and that its Docs tab is visible in the editor.
- Added Compatibility (OpenGL 3 backend) as the current renderer recommendation for the 2D game and older development computer. The renderer remains to be confirmed in Project Settings.
- The title was subsequently confirmed as **Silicon Hearts: A Recipe for Tomorrow** on Oct 30, 2026.

## Oct 29, 2026

- Updated the agreed first-release scope: keep the full main story and core restaurant game; start with fewer ingredients and techniques; use reusable cooking-minigame types for all cooking interactions; keep the restaurant building structure fixed while allowing players to create and customize rooms; and use the simplified four-part FXP formula without complexity scoring or complexity-specific weights.
- Moved the four employees, the optional transfer-mystery side story that requires them, Roguelike Mode, additional ingredients/techniques beyond the initial selection, and larger building expansions to later updates.

- Added the discussed but not-yet-approved recipe-creation, ingredient interaction, realistic cooking, restaurant building/expansion, construction scheduling, and cozy-ish tone preferences to the relevant sections. These remain discussion preferences, not finalized design decisions.
- Expanded the Recipe Creation and Taste (Flavor EXP) discussion sections with the current simulation-depth and menu-UI preferences, adaptive culinary evaluation, realistic quality bottlenecks, conceptual FXP factor separation, skill progression, robot specialties, cooperative recipe creation, and the no-FXP-for-experimentation preference. These are discussion preferences only; the formula and balancing remain open.
- Added recipe draft/completion distinctions, recipe version history, player-defined goals, progressive goal feedback, and the distinction between culinary performance goals and optional recipe challenges. These remain discussion preferences, not finalized design decisions.
- Added FXP reward priorities to the open design questions.
- Added an earlier discussion-only FXP complexity proposal: category-based weighted complexity, simulation adjustments, and continuous internal scoring. This proposal was superseded by the approved simplified four-part formula above; complexity scoring and complexity-specific weights are not part of the current design.
- Added the solo-development and learning preference to the Technical Plan: the game will be built by one person using adaptable, beginner-friendly templates, in manageable pieces, while preserving the game's intended ambition. Added the first FXP calculator template as a separate code file; it is a starting point, not a complete system.

## Oct 28, 2026

- Removed the `<!-- tab: ... -->` comments from the Markdown file.

## Oct 27, 2026

- Added the Official GDD, Credits, and Version History tabs.
- Approved the planning day order (now in Scope (MVP)). Removed the Solo Planning tab; its questions now sit inside the tabs they belong to.
- Gameplay: the farm is connected to the house and restaurant (why it’s open 24/7); any time the restaurant is closed is the perfect time for relationships; the player adjusts the seasoning, which is why time stops.
- Tab references now use real links.

## Before Oct 27

This tab started on Oct 27, so earlier changes weren’t logged by date. Decided before then: the concept and genre, the day loop, the Flavor EXP taste system, start/stop cooking, Restaurant Rating and employees, the optional roguelike mode with cards, the art look and sprite sizes, and the schedule.


# Planning for Claude to Write

Hello Claude! Please check off every item you write, and link where it is (if you can, if not, tell me where they are). Thanks!

| Tab/Subtab | Actions | Claude's Notes | Joshua's Notes |
| --- | --- | --- | --- |
| [NEW TAB] Credits | ☑ Add a tab for credits | Done: [Credits](file/5305a85b-fe1b). It lists the studio, you, and the engine. Music, tools, and special thanks are left for you to add. |  |
| [NEW TAB] Official GDD | ☑ Create an official GDD for other people & creators whenever I want to push my game and make it popular ig? | Done: [Official GDD](file/c410dc5b-927e). A short public version with only decided content. It needs updating as we decide more. |  |
| [NEW TAB] Version History | ☑ Create a Version History tab to see what happened when. | Done: [Version History](file/cf81b258-7906). It starts Oct 27, because earlier changes weren’t dated. |  |
| Overall (Whole Doc) | ☑ ALL links to tabs should match. | Done: tab references in Scope, Characters, Recipe Creation, and Gameplay are now real links. A few page titles differ from their tab names (Later Ideas, Tech, Roguelike Mode, Planning for Claude); tell me if you want them matched. |  |
| Scope (MVP) | ☐ Update this tab to what we currently have planned (after everything else is checked off) | Not done yet: you asked for this after everything else is checked off, and Story is still open. |  |
| Solo Planning | ☑ Approve day order (I approve it!)<br>☑ Remove Solo Planning (move day order somewhere else) and leave little prompts INSIDE THE TABS for me to ADD INTO HERE. | Day order approved and moved to the Schedule in [Scope (MVP)](file/0b9d9c69-bea7). Solo Planning is removed, and each tab now has a “Your turn” section with its questions. |  |
| Story | ☐ Help me finish/improve my story.<br>☐ Prologue - Before the Humans (Characters) Turned Robots<br>  ☑ Multi-chapter (kinda like Persona 5)<br>  ☑ As humans, the characters were friends. They did everything together, and to both of them, they seemed like family, never apart.<br>  ☑ They were huge foodies; loved to eat food and taste every food everywhere they went.<br>  ☐ One day, [insert reason here], they were separated for quite some time and were constantly checking up on one another.<br>  ☑ Once they came back together, they were yet again inseparable, but stronger.<br>  ☑ They also had a dream of opening the best restaurant in the world from flavors & countries all around the world together in one place - the best restaurant everyone wanted to go to.<br>  ☑ They saw an ad that said that some scientists needed multiple people to help test their experiment, and it paid highly. They immediately signed up - they would be together and would have enough money to start their dream restaurant ($12.5 M TOTAL, split per person)<br>  ☑ Because of the ad, many people had to be tested because too many people signed up. They eventually lowered the people just enough to 50 for their experiment, leaving $250,000 per person, making their total $500,000<br>  ☐ The experiment is supposed to last 1 year - [Help pls, make it as realistic as possible]<br>  ☑ The experiment failed, and they are now permanently robots. Being big foodies, they still kept their dream but missed tasting things, and they still received their $500,000 total. The optional side story about why everyone else's robots transferred back into humans but theirs did not is postponed to a later update and requires the four employees. The main story is about the two of them building their restaurant. | In progress: your prologue is now in [Story](file/09bb1b39-c2da). Two gaps need your decision: why they were separated, and the experiment details. | Remember, Claude, that main story IS the people trying to make their own restaurant with foods and flavors from all around the world. |
| Gameplay | ☑ Add that the farm is actually connected to your house/restaurant, that's how it's open 24/7<br>☑ Any time the restaurant is closed is the perfect time for relationships<br>☑ "Tasting and adjusting seasoning stops time automatically." Also state that it is adjusted BY THE PLAYER, which is why time stops. | Done in [Gameplay](file/015928a1-5411): the farm connection, closed time for relationships, and the player adjusting the seasoning. |  |