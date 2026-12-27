# 28 · Lantern Keep

A small tower defence: keep the lantern lit for five waves. Click a cell, build, upgrade, then start the wave. Undo is free until the wave starts.

**Problem.** A game needs several things at once: rules that change with the moment, purchases that can be undone, upgrades that stack, towers that aim differently, a HUD that keeps up and a way to try a lost wave again. Written into one class, each feature breaks the others.

**Solution.** Seven patterns, each for one of those needs.

Facade: LanternGame is all the view calls.  
State: the phase decides what is allowed.  
Command: each purchase can undo itself.  
Decorator: upgrades wrap the shot in any order.  
Strategy: targeting is swapped on a live tower.  
Observer: events tell the view what happened.  
Memento: a checkpoint brings back a lost wave.

Told apart: Command undoes one purchase by running it backwards. Memento restores a saved snapshot, because no command exists for "a wave happened". Decorator adds layers to a shot; Strategy replaces a whole decision.

**When not to use it.** A pattern with no problem to solve is cost only. Left out on purpose:

Singleton: the scene creates one game and passes it on.  
Factories: enemy kinds differ only in numbers, so shared data is enough.  
Flyweight: about twenty enemies save nothing worth claiming.  
Mediator, Visitor, Chain, Composite, Bridge, Prototype, Proxy, Builder: nothing here asks for them.

There is no "without" version of this scene: the other 27 show that side one pattern at a time.

Scene: `28_LanternKeep.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## How it is built

Seven patterns working in one game.

![How it is built](../../../../docs/screenshots/28_LanternKeep_with.jpg)

```csharp
// LanternGame (facade)
public bool StartWave() =>
    Phase.StartWave(this);

// BuildPhase (state)
game.Checkpoint = WaveCheckpoint.Of(game);
game.History.Clear();
game.Enter(new WavePhase());

// UpgradeTower (command + decorator)
previous = tower.Shot;
tower.Shot = upgrade == UpgradeKind.Power
    ? new PowerShot(previous)
    : (IShot)new FrostShot(previous);

tower.Shot = previous; // Undo()
```

```mermaid
classDiagram
    class LanternGame {
        <<facade>>
    }
    class GamePhase {
        <<state>>
    }
    class BuildHistory {
        <<command history>>
    }
    class WaveCheckpoint {
        <<memento>>
    }
    class Tower {
        <<context>>
    }
    class IShot {
        <<decorator>>
    }
    class ITargeting {
        <<strategy>>
    }
    LanternGame --> GamePhase : holds
    LanternGame --> BuildHistory : holds
    LanternGame --> WaveCheckpoint : holds
    LanternGame --> Tower : holds
    Tower --> IShot : holds
    Tower --> ITargeting : holds
```
