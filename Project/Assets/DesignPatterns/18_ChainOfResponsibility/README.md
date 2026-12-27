# 18 · Chain of Responsibility

A pause menu, a dialogue box and the game all want the E key. Only the top open layer should take it.

**Problem.** Every open layer receives the key. One press of E resumes from the menu, dismisses the dialogue behind it and opens a door behind both.

**Solution.** Each InputLayer either takes the key or hands it to the next one. The sender talks only to the first link and does not know who will answer. The order of the chain is the priority.

**When not to use it.** If one fixed object always takes the request, call it. If every listener must react, that is Observer. Remember that a request can reach the end without anybody taking it.

Scene: `18_ChainOfResponsibility.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

The router hands each key to every layer.

![Without the pattern](../../../../docs/screenshots/18_ChainOfResponsibility_without.jpg)

```csharp
public IReadOnlyList<InputLayer> Send(
    GameKey key)
{
    var reacted = new List<InputLayer>();
    foreach (InputLayer layer in layers)
        if (layer.Handle(key)
                .HandledBy != null)
            reacted.Add(layer);
    return reacted;
}
```

```mermaid
classDiagram
    class NaiveKeyRouter {
        <<broadcasts>>
    }
    class PauseMenu {
        <<layer>>
    }
    class DialogueBox {
        <<layer>>
    }
    class Gameplay {
        <<layer>>
    }
    NaiveKeyRouter --> PauseMenu : holds
    NaiveKeyRouter --> DialogueBox : holds
    NaiveKeyRouter --> Gameplay : holds
```

## With the pattern

The first layer willing to take the key ends the chain.

![With the pattern](../../../../docs/screenshots/18_ChainOfResponsibility_with.jpg)

```csharp
// InputLayer
private void Handle(GameKey key,
    KeyResult result)
{
    result.Seen.Add(this);
    if (TryHandle(key))
        result.HandledBy = this;
    else next?.Handle(key, result);
}

// set up once
menu.SetNext(dialogue).SetNext(gameplay);
```

```mermaid
classDiagram
    class InputLayer {
        <<handler>>
    }
    class PauseMenu {
        <<concrete handler>>
    }
    class DialogueBox {
        <<concrete handler>>
    }
    class Gameplay {
        <<concrete handler>>
    }
    InputLayer --> InputLayer : next
    PauseMenu --|> InputLayer
    DialogueBox --|> InputLayer
    Gameplay --|> InputLayer
```
