# 11 · Adapter

A kart is driven by a gamepad and by an old wheel whose driver cannot be changed.

**Problem.** The kart checks which device it has and converts the units inside its own code. The wheel conversion forgets that straight ahead is 450, so a centred wheel turns right.

**Solution.** WheelAdapter implements the interface the kart wants and translates the wheel in one tested place. Adapter gives an object a different interface. Decorator keeps the interface and adds behaviour, Proxy keeps it and controls access, and Facade puts a simpler one over several objects.

**When not to use it.** When you own both sides: change the interface instead of wrapping it.

Scene: `11_Adapter.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

The kart converts raw units itself.

![Without the pattern](../../../../docs/screenshots/11_Adapter_without.jpg)

```csharp
if (device is PadInput pad)
{
    turn = pad.StickX;
    throttle = pad.Trigger;
}
else if (device is RetroWheel wheel)
{
    // Straight ahead is 450, not 0
    turn = wheel.Angle / 900f;
    throttle = (255 - wheel.Pedal) / 255f;
}
```

```mermaid
classDiagram
    class NaiveKart {
        <<client>>
    }
    class PadInput {
        <<device>>
    }
    class RetroWheel {
        <<device>>
    }
    NaiveKart ..> PadInput : uses
    NaiveKart ..> RetroWheel : uses
```

## With the pattern

The adapter translates; the kart knows one interface.

![With the pattern](../../../../docs/screenshots/11_Adapter_with.jpg)

```csharp
public sealed class WheelAdapter
    : ISteeringInput
{
    private readonly RetroWheel wheel;

    public Steering Read() => new Steering(
        (wheel.Angle - 450) / 450f,
        (255 - wheel.Pedal) / 255f);
}

// Kart
Steering steering = input.Read();
```

```mermaid
classDiagram
    class Kart {
        <<client>>
    }
    class ISteeringInput {
        <<interface>>
    }
    class PadInput {
        <<implementation>>
    }
    class WheelAdapter {
        <<adapter>>
    }
    class RetroWheel {
        <<adaptee>>
    }
    Kart ..> ISteeringInput : uses
    PadInput --|> ISteeringInput
    WheelAdapter --|> ISteeringInput
    WheelAdapter --> RetroWheel : holds
```
