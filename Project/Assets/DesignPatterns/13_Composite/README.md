# 13 · Composite

Order a soldier, a squad or the whole army to advance. Squads can contain squads.

**Problem.** The army keeps soldiers and squads apart and writes one loop per level. A squad inside a squad is deeper than the loops, so the medics stay behind.

**Solution.** Soldier and Squad share IArmyNode. A squad passes the order to its members without asking what they are, so any depth works and the caller treats one soldier like an army.

**When not to use it.** A flat list needs no tree. Neither does a tree where leaves and groups have no operation in common: the shared interface would be full of methods that do nothing.

Scene: `13_Composite.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Two lists and a loop for each of two levels.

![Without the pattern](../../../../docs/screenshots/13_Composite_without.jpg)

```csharp
// NaiveArmy
public void Advance(float metres)
{
    foreach (Soldier soldier in Soldiers)
        soldier.Advance(metres);
    foreach (NaiveSquad squad in Squads)
        AdvanceSquad(squad, metres);
}

public void AdvanceSquad(
    NaiveSquad squad, float metres)
{
    foreach (Soldier s in squad.Soldiers)
        s.Advance(metres);
}
```

```mermaid
classDiagram
    class NaiveArmy {
        <<loops by level>>
    }
    class NaiveSquad {
        <<group>>
    }
    class Soldier {
        <<unit>>
    }
    NaiveArmy --> NaiveSquad : holds
    NaiveArmy --> Soldier : holds
    NaiveSquad --> Soldier : holds
```

## With the pattern

One interface for a soldier and for any group.

![With the pattern](../../../../docs/screenshots/13_Composite_with.jpg)

```csharp
public interface IArmyNode
{
    int Count { get; }
    void Advance(float metres);
}

// Squad
private readonly List<IArmyNode> members;

public void Advance(float metres)
{
    foreach (IArmyNode member in members)
        member.Advance(metres);
}
```

```mermaid
classDiagram
    class IArmyNode {
        <<interface>>
    }
    class Soldier {
        <<leaf>>
    }
    class Squad {
        <<composite>>
    }
    Soldier --|> IArmyNode
    Squad --|> IArmyNode
    Squad --> IArmyNode : holds
```
