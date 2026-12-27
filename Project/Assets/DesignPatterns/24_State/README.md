# 24 · State

A guard patrols, chases the thief on sight, searches when he is lost, then goes back.

**Problem.** One flag per behaviour allows combinations that mean nothing. Seeing the thief again during a search leaves chasing and searching both on, and the guard is pulled two ways.

**Solution.** Each behaviour is a class that decides the next one. The guard holds exactly one state, so two at once cannot happen. The states change the guard; the client never picks one.

**When not to use it.** With two states and one transition, a bool or an enum is clearer. Strategy has the same shape, but there the client chooses, and strategies do not know each other.

Scene: `24_State.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Three booleans, updated by hand.

![Without the pattern](../../../../docs/screenshots/24_State_without.jpg)

```csharp
if (seesThief)
{
    IsPatrolling = false;
    IsChasing = true;
    // IsSearching is never cleared here
}
else if (IsChasing)
{
    IsChasing = false;
    IsSearching = true;
    searchLeft = Searching.Seconds;
}
```

```mermaid
classDiagram
    class NaiveGuard {
        <<three flags>>
    }
```

## With the pattern

One state object at a time; it picks the next.

![With the pattern](../../../../docs/screenshots/24_State_with.jpg)

```csharp
// Guard
public void Tick(float dt, bool seesThief)
    => State.Tick(this, dt, seesThief);

// Searching
left -= dt;
if (seesThief)
    guard.ChangeState(new Chasing());
else if (left <= 0f)
    guard.ChangeState(new Patrolling());
```

```mermaid
classDiagram
    class Guard {
        <<context>>
    }
    class GuardState {
        <<state>>
    }
    class Patrolling {
        <<concrete state>>
    }
    class Chasing {
        <<concrete state>>
    }
    class Searching {
        <<concrete state>>
    }
    Guard --> GuardState : holds
    Patrolling --|> GuardState
    Chasing --|> GuardState
    Searching --|> GuardState
```
