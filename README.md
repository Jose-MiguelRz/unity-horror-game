# Unity Horror Game

A short first-person horror prototype set in an abandoned house. You start in the dark, find a candle, burn your way through a spider web and keep going, even though the house clearly doesn't want you to.

Made with Unity 2022.3 and C#.

![A creature standing past an open metal door](docs/images/hero-creature.jpg)

## How it plays

1. Explore the first rooms and find the candle. It spawns in one of three places, so it moves between runs.
2. Pick it up. It lights the way and lets you burn things.
3. Burn the spider web that blocks the hallway.
4. Open the metal door and see what is on the other side.

There are scares along the way, and some of them are listed below. Skip that section if you'd rather find them yourself.

## Controls

| Key | Action |
|---|---|
| `W` `A` `S` `D` | Walk |
| Mouse | Look around |
| `Left Shift` | Run |
| `Space` | Jump |
| `E` | Pick up, open or burn |

## Mechanics

### The candle

![Prompt to pick up the candle on a table](docs/images/pick-up-candle.jpg)

`CandleRandom` turns on one of three candles when the game starts. When you take it, `CandlePickUp` hides the one on the table, puts one in your hand and enables the spider web event. Without the candle you can't burn the web, so the light is also the key to the next area.

### Burning the spider web

| Before | After pressing `E` |
|---|---|
| ![Spider web blocking the hallway](docs/images/spider-web.jpg) | ![The web on fire](docs/images/burning-web.jpg) |

`WebBurn` switches to a fixed camera for three seconds, plays the fire, removes the web and gives control back with a fade.

### Interaction prompts

`PlayerCasting` measures the distance to whatever you are looking at. If an object can be used and is less than 5 units away, `UIController` shows its name and the action next to the crosshair.

### Doors

![Metal door at the end of a room](docs/images/metal-door.jpg)

Some doors open. One is locked: it cuts to a close-up, plays the lock sound and tells you so.

## Scares (spoilers)

<details>
<summary>Show them</summary>

<br>

**Falling chandelier.** Crossing an invisible trigger releases a chandelier from the ceiling. Its Rigidbody stays kinematic until then, and physics does the rest.

![The chandelier on the floor after falling](docs/images/fallen-chandelier.jpg)

**Slamming door.** Another trigger plays the door animation with a metal bang and a high piano note. It only happens once.

</details>

## More screenshots

| | |
|---|---|
| ![Room with a long table, armchair and wall clock](docs/images/living-room.jpg) | ![Bedroom with armchairs lit by the candle](docs/images/bedroom.jpg) |

## Run it

1. Clone this repository or download it as a ZIP.
2. Open the folder from Unity Hub with **Unity 2022.3 LTS** (last saved with 2022.3.62f3).
3. Open `Assets/Scenes/SampleScene.unity`. The `Playground` scenes come with Unity's Starter Assets and are not part of the game.
4. Press Play.

## Scripts

All in [`Assets/Scripts`](Assets/Scripts).

| Script | What it does |
|---|---|
| `PlayerCasting` | Distance to the object in front of the player |
| `UIController` | Interaction prompts and crosshair |
| `CandleRandom` | Picks where the candle spawns |
| `CandlePickUp` | Takes the candle and unlocks the web event |
| `WebBurn` | Burning cutscene and path unlock |
| `OpenDoor` | Doors that open |
| `MetalDoor` | The locked door |
| `DoorJumpscare` | Slamming door scare |
| `BoxScare` | Falling chandelier scare |

## Next steps

- Enemy AI for the creature, which only stands there for now
- Inventory and objectives
- More sound, starting with the chandelier hitting the floor

## Credits

Game design, level and gameplay scripts by **José Miguel Ruiz Márquez** ([@Jose-MiguelRz](https://github.com/Jose-MiguelRz)).

- First-person controller: Unity Starter Assets
- Floor, wall and ceiling textures, chandelier, wall clock, picture frame and cat statue: [Poly Haven](https://polyhaven.com) (CC0)
- Other models and sounds are third-party assets
