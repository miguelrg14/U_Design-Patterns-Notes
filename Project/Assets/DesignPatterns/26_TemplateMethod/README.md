# 26 · Template Method

Every boss attack must warn, strike and recover. The hero dodges a warning of 0.5 s or more.

**Problem.** Each attack writes the whole sequence itself. The breath was added later without the warning, and hits a player who had no time to react.

**Solution.** BossTurn writes the order once in Run(), which subclasses cannot override. They supply the strike and, if needed, the hook after it. The warning cannot be forgotten.

**When not to use it.** If variants must reorder the steps, or need many hooks, compose instead. Strategy replaces the whole algorithm through an object that can change at run time; here inheritance replaces single steps, fixed by the class.

Scene: `26_TemplateMethod.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Each attack repeats the sequence.

![Without the pattern](../../../../docs/screenshots/26_TemplateMethod_without.jpg)

```csharp
// NaiveBreathTurn
public IReadOnlyList<TurnStep> Run()
    => new List<TurnStep>
{
    new TurnStep("breath", 0.6f),
    new TurnStep("fire", 0.5f),
    new TurnStep(TurnStep.Recover, 0.6f)
};
```

```mermaid
classDiagram
    class NaiveSlamTurn {
        <<full sequence>>
    }
    class NaiveBreathTurn {
        <<full sequence>>
    }
```

## With the pattern

The base class owns the order.

![With the pattern](../../../../docs/screenshots/26_TemplateMethod_with.jpg)

```csharp
// BossTurn
public IReadOnlyList<TurnStep> Run()
{
    var steps = new List<TurnStep> {
        new TurnStep(TurnStep.Telegraph,
            WarningSeconds), Strike() };
    TurnStep after = AfterStrike();
    if (after != null) steps.Add(after);
    steps.Add(new TurnStep(
        TurnStep.Recover, 0.6f));
    return steps;
}
```

```mermaid
classDiagram
    class BossTurn {
        <<template>>
    }
    class SlamTurn {
        <<concrete>>
    }
    class BreathTurn {
        <<concrete>>
    }
    SlamTurn --|> BossTurn
    BreathTurn --|> BossTurn
```
