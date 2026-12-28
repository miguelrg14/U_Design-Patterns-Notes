# 35 · Spatial Partition

Each firefly lights up when another is close. Lines show who the pink one is compared with.

**Problem.** Comparing every pair grows with the square of the number: 600 fireflies are 179,700 checks per pass, and twice as many fireflies are about four times as many checks.

**Solution.** Put each one in a grid cell as large as the radius. A close one can only be in the same cell or a neighbouring one, so only those 9 cells are checked. The result is the same.

**When not to use it.** For few objects, or objects of very different sizes. If almost all are in one cell it is the naive search again, and objects that move must be filed again. Quadtree, octree and BVH are the same idea with cells that adapt. Unity's physics queries, such as Physics.OverlapSphere, already do it.

Scene: `35_SpatialPartition.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Every pair is checked. At 1200, only 10 times a second.

![Without the pattern](../../../../docs/screenshots/35_SpatialPartition_without.jpg)

```csharp
// NaiveSearch.Search
for (int i = 0; i < movers.Count; i++)
for (int j = i + 1; j < movers.Count; j++)
    Check(movers[i], movers[j]);
```

```mermaid
classDiagram
    class Meadow {
        <<moves them>>
    }
    class NeighbourSearch {
        <<counts checks>>
    }
    class NaiveSearch {
        <<all pairs>>
    }
    class Mover {
        <<firefly>>
    }
    Meadow --> Mover : holds
    NaiveSearch --|> NeighbourSearch
    NaiveSearch ..> Mover : compare
```

## With the pattern

Only the 3x3 cells around each one are checked.

![With the pattern](../../../../docs/screenshots/35_SpatialPartition_with.jpg)

```csharp
// GridSearch.Search, rebuilt each pass
int cell = CellOf(movers[i].Z) * Cells
    + CellOf(movers[i].X);
next[i] = first[cell];
first[cell] = i;

// then, for each of the 9 cells
for (int j = first[z * Cells + x];
    j >= 0; j = next[j])
    if (j > i) Check(movers[i], movers[j]);
```

```mermaid
classDiagram
    class Meadow {
        <<moves them>>
    }
    class NeighbourSearch {
        <<counts checks>>
    }
    class GridSearch {
        <<the partition>>
    }
    class Mover {
        <<firefly>>
    }
    Meadow --> Mover : holds
    GridSearch --|> NeighbourSearch
    GridSearch ..> Mover : file, compare
```
