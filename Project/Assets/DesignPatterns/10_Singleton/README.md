# 10 · Singleton

Four emitters play sounds. The audio device mixes eight voices at most.

**Problem.** Every emitter creates its own pool. Each pool respects the limit, and together they can start 32 voices on a device that mixes 8.

**Solution.** A private constructor and a static Instance leave one VoicePool, so the limit covers every caller. It also outlives everything: Reset does not free its voices until you drop the instance. Creation is lazy and not thread safe.

**When not to use it.** For easy access alone. If one instance is enough, create one and pass it in. A singleton hides dependencies and leaks state between tests.

Scene: `10_Singleton.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One pool per emitter: each counts only its own voices.

![Without the pattern](../../../../docs/screenshots/10_Singleton_without.jpg)

```csharp
public sealed class NaiveEmitter
{
    private readonly NaiveVoicePool pool =
        new NaiveVoicePool();

    public bool Play()
        => pool.TryPlay(Clip);
}
```

```mermaid
classDiagram
    class NaiveEmitter {
        <<client>>
    }
    class NaiveVoicePool {
        <<one per emitter>>
    }
    NaiveEmitter ..> NaiveVoicePool : creates
```

## With the pattern

One global pool. Try Reset after playing.

![With the pattern](../../../../docs/screenshots/10_Singleton_with.jpg)

```csharp
private static VoicePool instance;

private VoicePool() { }

public static VoicePool Instance =>
    instance ?? (instance = new VoicePool());

internal static void Drop()
    => instance = null;

// Emitter
public bool Play()
    => VoicePool.Instance.TryPlay(Clip);
```

```mermaid
classDiagram
    class Emitter {
        <<client>>
    }
    class VoicePool {
        <<singleton>>
    }
    Emitter ..> VoicePool : uses
    VoicePool --> VoicePool : holds
```
