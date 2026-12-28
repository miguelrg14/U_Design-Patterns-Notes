# 32 · Event Queue

A chain of 12 mines explodes and each one asks for a sound. The costs are simulated.

**Problem.** Play does the work inside the call: 4 simulated ms per sound. Eight explosions in one frame add 32 ms to it, and one sound starts many times at once, too loud.

**Solution.** Post only stores the request in a ring. Once per frame, Pump joins equal requests and plays what fits in the budget; the rest wait. Unity's Input System queues events too.

**When not to use it.** Not if the caller needs the answer now. The world may have changed when an event is handled, and feedback loops can fill the queue. Observer says who hears, but at once; a queue also separates when. Commands can travel in it.

Scene: `32_EventQueue.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Each mine plays its sound inside the call. Costs are simulated.

![Without the pattern](../../../../docs/screenshots/32_EventQueue_without.jpg)

```csharp
// NaiveAudio
public void Play(SoundRequest request)
    => card.Start(request);

// SoundCard: simulated cost
public int FrameCost
    => started.Count * LoadMilliseconds;
```

```mermaid
classDiagram
    class MineChain {
        <<sender>>
    }
    class NaiveAudio {
        <<plays at once>>
    }
    class SoundCard {
        <<slow work>>
    }
    MineChain ..> NaiveAudio : Play
    NaiveAudio ..> SoundCard : Start
```

## With the pattern

Mines only post. The queue plays within a budget of simulated ms.

![With the pattern](../../../../docs/screenshots/32_EventQueue_with.jpg)

```csharp
// Post: only store
ring[(head + Count) % ring.Length]
    = request;
Count++;

// Pump: once per frame
for (int left = budgetMilliseconds;
    Count > 0 && left >= 4; left -= 4)
    card.Start(TakeJoined());
```

```mermaid
classDiagram
    class MineChain {
        <<sender>>
    }
    class AudioQueue {
        <<ring buffer>>
    }
    class SoundRequest {
        <<message>>
    }
    class SoundCard {
        <<slow work>>
    }
    MineChain ..> AudioQueue : Post
    AudioQueue --> SoundRequest : holds
    AudioQueue ..> SoundCard : Pump
```
