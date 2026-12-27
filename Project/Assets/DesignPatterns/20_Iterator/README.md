# 20 · Iterator

Two scouts explore the same nine rooms at the same time, each in its own order.

**Problem.** The map keeps the position of the walk inside itself. Two scouts move the same cursor, so each one only sees the rooms the other did not take.

**Solution.** Every walk is an object with its own position and visited set. The map hands out as many as asked, in either order, and keeps its rooms private. The walks are written by hand here to be seen; yield return makes the compiler write such classes.

**When not to use it.** For a plain list, foreach already is this pattern. Do not write an enumerator when yield return or the collection you have does the job.

Scene: `20_Iterator.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One cursor inside the map, shared by both scouts.

![Without the pattern](../../../../docs/screenshots/20_Iterator_without.jpg)

```csharp
public sealed class NaiveDungeonMap
{
    private readonly List<Room> order;
    private int cursor;

    public Room Next() =>
        cursor < order.Count
            ? order[cursor++]
            : null;
}
```

```mermaid
classDiagram
    class NaiveDungeonMap {
        <<map and cursor>>
    }
    class Room {
        <<element>>
    }
    NaiveDungeonMap --> Room : holds
```

## With the pattern

Each scout gets its own walk over the same map.

![With the pattern](../../../../docs/screenshots/20_Iterator_with.jpg)

```csharp
// NearestFirstWalk : IEnumerator<Room>
public bool MoveNext()
{
    if (pending.Count == 0) return false;
    Current = pending.Dequeue();
    foreach (Room exit
        in exits[Current.Index])
        if (visited.Add(exit))
            pending.Enqueue(exit);
    return true;
}

// DungeonMap
public IEnumerable<Room> NearestFirst()
```

```mermaid
classDiagram
    class DungeonMap {
        <<aggregate>>
    }
    class NearestFirstWalk {
        <<iterator>>
    }
    class DeepestFirstWalk {
        <<iterator>>
    }
    class Room {
        <<element>>
    }
    DungeonMap ..> NearestFirstWalk : creates
    DungeonMap ..> DeepestFirstWalk : creates
    DungeonMap --> Room : holds
    NearestFirstWalk ..> Room : uses
    DeepestFirstWalk ..> Room : uses
```
