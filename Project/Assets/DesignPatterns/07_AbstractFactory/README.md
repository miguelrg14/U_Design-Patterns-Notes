# 07 · Abstract Factory

Assemble a room from a wall, a door and a guardian. All three must come from one biome, or the room does not hold.

**Problem.** Each create method switches on the current biome. The biome can change between two calls, and then a lava wall gets an ice door.

**Solution.** IRoomKit groups the three create methods. The assembler receives one kit and keeps it, so its pieces always match. Unlike Factory Method, which defers one product to a subclass, the point here is that several products stay consistent.

**When not to use it.** If the family often gains new product types: each one changes the interface and every kit.

Scene: `07_AbstractFactory.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

The biome is read again for every piece.

![Without the pattern](../../../../docs/screenshots/07_AbstractFactory_without.jpg)

```csharp
public Biome CurrentBiome { get; set; }

private IRoomPiece CreateDoor()
{
    switch (CurrentBiome)
    {
        case Biome.Lava:
            return new LavaDoor();
        default:
            return new IceDoor();
    }
}
// same switch in CreateWall, CreateGuardian
```

```mermaid
classDiagram
    class NaiveRoomAssembler {
        <<switches>>
    }
```

## With the pattern

One kit per room. A new biome applies to the next room.

![With the pattern](../../../../docs/screenshots/07_AbstractFactory_with.jpg)

```csharp
public interface IRoomKit
{
    IWall CreateWall();
    IDoor CreateDoor();
    IGuardian CreateGuardian();
}

public sealed class LavaKit : IRoomKit
{
    public IWall CreateWall()
        => new LavaWall();
    public IDoor CreateDoor()
        => new LavaDoor();
    public IGuardian CreateGuardian()
        => new LavaGuardian();
}
```

```mermaid
classDiagram
    class RoomAssembler {
        <<client>>
    }
    class IRoomKit {
        <<interface>>
    }
    class LavaKit {
        <<concrete factory>>
    }
    class IceKit {
        <<concrete factory>>
    }
    class IWall {
        <<interface>>
    }
    class IDoor {
        <<interface>>
    }
    class IGuardian {
        <<interface>>
    }
    RoomAssembler --> IRoomKit : holds
    LavaKit --|> IRoomKit
    IceKit --|> IRoomKit
    LavaKit ..> IWall : creates
    LavaKit ..> IDoor : creates
    LavaKit ..> IGuardian : creates
    IceKit ..> IWall : creates
    IceKit ..> IDoor : creates
    IceKit ..> IGuardian : creates
```
