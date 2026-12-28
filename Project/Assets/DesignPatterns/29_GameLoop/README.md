# 29 · Game Loop

The same cannon shot on a fast computer and two slow ones, shown at half speed.

**Problem.** If each frame is one step as long as the frame, the result depends on the computer. The shots end in different places, and a long step can jump over a thin wall.

**Solution.** Add the frame time to an accumulator and simulate in fixed steps of 1/60 s. Draw between the last two steps, so that movement stays smooth at any frame rate.

**When not to use it.** Unity already owns the loop: FixedUpdate is the fixed step and Rigidbody interpolation is the blend. Write your own only for a simulation outside of it. Update Method is different: the loop calling each object once per frame.

Scene: `29_GameLoop.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One step per frame, as long as the frame.

![Without the pattern](../../../../docs/screenshots/29_GameLoop_without.jpg)

```csharp
// NaiveLoop
public void Frame(float seconds)
{
    // a slow frame is one long step
    Shot.Step(seconds);
}
```

```mermaid
classDiagram
    class NaiveLoop {
        <<one step a frame>>
    }
    class Shot {
        <<simulation>>
    }
    NaiveLoop ..> Shot : step
```

## With the pattern

Fixed steps of 1/60 s; the drawing blends the last two.

![With the pattern](../../../../docs/screenshots/29_GameLoop_with.jpg)

```csharp
accumulator += seconds;
for (int i = 0; accumulator >= StepSeconds
    && i < MaxSteps; i++)
{
    previousX = Shot.X;
    previousY = Shot.Y;
    Shot.Step(StepSeconds);
    accumulator -= StepSeconds;
}
```

```mermaid
classDiagram
    class FixedLoop {
        <<accumulator>>
    }
    class Shot {
        <<simulation>>
    }
    FixedLoop ..> Shot : step
```
