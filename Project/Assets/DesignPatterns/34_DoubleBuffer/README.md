# 34 · Double Buffer

Each step, a burning cell lights its four neighbours and turns to ash.

**Problem.** With one array, the step reads cells it has just written. A new flame spreads in the same step, so the fire races to the right and down, far faster than left or up.

**Solution.** Read the current array, write the next one, then swap the two references. Nothing is copied. The graphics card shows pictures this way: draw in the back buffer, then swap.

**When not to use it.** It costs twice the memory. Skip it if order does not matter or nobody reads half-made state. The next array holds old data, so write every cell. A snapshot is a copy to keep; these two take turns.

Scene: `34_DoubleBuffer.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One array: read and write mixed.

![Without the pattern](../../../../docs/screenshots/34_DoubleBuffer_without.jpg)

```csharp
// NaiveFireField.Step
for (int i = 0; i < cells.Length; i++)
    cells[i] =
        FireRules.Next(cells, size, i);

// FireRules.Next
if (cell == Cell.Burning) return Cell.Ash;
```

```mermaid
classDiagram
    class DoubleBufferDemo {
        <<steps, clicks>>
    }
    class NaiveFireField {
        <<one array>>
    }
    class FireRules {
        <<shared rule>>
    }
    class Cell {
        <<cell state>>
    }
    DoubleBufferDemo ..> NaiveFireField : Step
    NaiveFireField ..> FireRules : Next
    NaiveFireField --> Cell : cells
```

## With the pattern

Read current, write next, swap.

![With the pattern](../../../../docs/screenshots/34_DoubleBuffer_with.jpg)

```csharp
// FireField.Step
for (int i = 0; i < next.Length; i++)
    next[i] =
        FireRules.Next(current, size, i);
(current, next) = (next, current);

// FireRules.Next
if (cell == Cell.Burning) return Cell.Ash;
```

```mermaid
classDiagram
    class DoubleBufferDemo {
        <<steps, clicks>>
    }
    class FireField {
        <<two arrays>>
    }
    class FireRules {
        <<shared rule>>
    }
    class Cell {
        <<cell state>>
    }
    DoubleBufferDemo ..> FireField : Step
    FireField ..> FireRules : Next
    FireField --> Cell : cells
```
