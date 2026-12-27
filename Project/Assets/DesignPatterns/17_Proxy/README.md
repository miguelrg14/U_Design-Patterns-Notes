# 17 · Proxy

A world map of 12 regions. The player opens only a few, and each load costs 40 units.

**Problem.** The map creates every region at start so that any of them can be opened. That is 480 units of loading before the first click, most of it for places nobody visits.

**Solution.** LazyMapRegion has the same interface as MapRegion. It knows the name, creates the real region on the first Open and reuses it. A proxy decides if and when the subject runs; a decorator always forwards and adds something.

**When not to use it.** For cheap objects the extra class is pure cost. A virtual proxy also moves the wait to the first use, which can show up as a hitch in the middle of play.

Scene: `17_Proxy.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

All twelve regions are loaded before the player sees the map.

![Without the pattern](../../../../docs/screenshots/17_Proxy_without.jpg)

```csharp
public NaiveWorldMap(LoadMeter meter)
{
    for (int i = 0; i < regions.Length; i++)
        regions[i] = new MapRegion(
            WorldMap.Names[i], meter);
}

public RegionData Open(int index)
    => regions[index].Open();
```

```mermaid
classDiagram
    class NaiveWorldMap {
        <<client>>
    }
    class MapRegion {
        <<region>>
    }
    NaiveWorldMap ..> MapRegion : x12
```

## With the pattern

A stand-in per region; the real one is built on first Open.

![With the pattern](../../../../docs/screenshots/17_Proxy_with.jpg)

```csharp
// LazyMapRegion : IMapRegion
public RegionData Open()
{
    region ??= new MapRegion(Name, meter);
    return region.Open();
}

// WorldMap holds IMapRegion only
public RegionData Open(int index)
    => regions[index].Open();
```

```mermaid
classDiagram
    class WorldMap {
        <<client>>
    }
    class IMapRegion {
        <<interface>>
    }
    class LazyMapRegion {
        <<virtual proxy>>
    }
    class MapRegion {
        <<real subject>>
    }
    WorldMap --> IMapRegion : holds
    LazyMapRegion --|> IMapRegion
    MapRegion --|> IMapRegion
    LazyMapRegion ..> MapRegion : creates
```
