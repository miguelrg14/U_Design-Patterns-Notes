# 21 · Mediator

A vault with a lever, a gate, a lamp and a siren. While the siren sounds, the gate stays shut.

**Problem.** The devices call each other. The siren was added later and shuts the gate, but the lever has never heard of it: pull it during the alarm and the gate opens.

**Solution.** Devices only report to the director. It decides and commands the others, so the alarm rule is written once. In Observer the subject announces and neither knows nor cares who reacts; here one object is in charge of the reaction.

**When not to use it.** Two objects that talk do not need a third. Watch that the director does not turn into the class that does everything.

Scene: `21_Mediator.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Each device calls the ones it knows about.

![Without the pattern](../../../../docs/screenshots/21_Mediator_without.jpg)

```csharp
// NaiveLever
public void Pull()
{
    IsDown = !IsDown;
    Changed?.Invoke();
    gate.Set(!gate.IsOpen);
    lamp.Set(gate.IsOpen);
}

// NaiveSiren
if (sounding) gate.Set(false);
```

```mermaid
classDiagram
    class NaiveLever {
        <<device>>
    }
    class NaiveSiren {
        <<added later>>
    }
    class NaiveLamp {
        <<device>>
    }
    class NaiveGate {
        <<device>>
    }
    NaiveLever --> NaiveGate : holds
    NaiveLever --> NaiveLamp : holds
    NaiveSiren --> NaiveGate : holds
```

## With the pattern

Devices report; the director decides.

![With the pattern](../../../../docs/screenshots/21_Mediator_with.jpg)

```csharp
// VaultDirector.Notify(sender, signal)
switch (signal)
{
    case DeviceSignal.Pulled:
        if (!Siren.IsSounding)
            SetGate(!Gate.IsOpen);
        break;
    case DeviceSignal.SirenStarted:
        SetGate(false);
        break;
}
```

```mermaid
classDiagram
    class IRoomDirector {
        <<interface>>
    }
    class VaultDirector {
        <<mediator>>
    }
    class Lever {
        <<colleague>>
    }
    class Gate {
        <<colleague>>
    }
    class Lamp {
        <<colleague>>
    }
    class Siren {
        <<colleague>>
    }
    VaultDirector --|> IRoomDirector
    VaultDirector --> Lever : holds
    VaultDirector --> Gate : holds
    VaultDirector --> Lamp : holds
    VaultDirector --> Siren : holds
    Lever ..> IRoomDirector : notifies
```
