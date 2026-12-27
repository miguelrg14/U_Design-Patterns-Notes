# 23 · Observer

A health bar, the music and a trophy react to the boss. The trophy is due at 25 or less.

**Problem.** Listeners that ask for the health twice a second read it even when nothing happens, and never see a drop that heals before the next question. The trophy is lost.

**Solution.** The boss raises an event on every change and each listener subscribes. The boss does not know them, and no change can slip between two reads. A C# event is this pattern.

**When not to use it.** If the order of the reactions matters, or there is one known receiver, call it directly. A forgotten unsubscription keeps the listener alive. Mediator also decouples, but its hub decides what happens next; a subject only announces.

Scene: `23_Observer.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Each listener polls the boss every 0.5 s.

![Without the pattern](../../../../docs/screenshots/23_Observer_without.jpg)

```csharp
// NaiveTrophyTracker, every 0.5 s
public void Poll(Boss boss)
    => Earned |=
    boss.Health <= TrophyTracker.Threshold;
```

```mermaid
classDiagram
    class Boss {
        <<polled>>
    }
    class NaiveHealthBar {
        <<poller>>
    }
    class NaiveMusicDirector {
        <<poller>>
    }
    class NaiveTrophyTracker {
        <<poller>>
    }
    NaiveHealthBar ..> Boss : poll
    NaiveMusicDirector ..> Boss : poll
    NaiveTrophyTracker ..> Boss : poll
```

## With the pattern

The boss announces; whoever subscribed reacts.

![With the pattern](../../../../docs/screenshots/23_Observer_with.jpg)

```csharp
// Boss
public event Action<HealthChange>
    HealthChanged;

if (Health != previous)
    HealthChanged?.Invoke(
        new HealthChange(previous, Health));

// TrophyTracker.Follow
boss.HealthChanged += OnHealthChanged;
```

```mermaid
classDiagram
    class Boss {
        <<subject>>
    }
    class HealthBar {
        <<observer>>
    }
    class MusicDirector {
        <<observer>>
    }
    class TrophyTracker {
        <<observer>>
    }
    HealthBar ..> Boss : subscribe
    MusicDirector ..> Boss : subscribe
    TrophyTracker ..> Boss : subscribe
```
