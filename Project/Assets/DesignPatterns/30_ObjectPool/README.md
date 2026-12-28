# 30 · Object Pool

A spinning turret fires bullets without pause.

**Problem.** Every shot creates a bullet, and every dead bullet becomes waste. The garbage collector must remove it later, and that work can cause a pause in the middle of play.

**Solution.** BulletPool creates a fixed number of bullets up front. The gun rents one, and returns it when it dies. Unity has UnityEngine.Pool.ObjectPool for this.

**When not to use it.** For small or rare objects the garbage collector is fine. A returned object may keep old state or still be used. Pooled memory is not freed. Flyweight shares one object with many users at once; a pool lends it to one at a time.

Scene: `30_ObjectPool.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

A new bullet for every shot; dead ones are waste.

![Without the pattern](../../../../docs/screenshots/30_ObjectPool_without.jpg)

```csharp
// NaiveGun
protected override bool TryTake(
    out Bullet bullet)
{
    bullet = new Bullet();
    Created++;
    return true;
}
```

```mermaid
classDiagram
    class Gun {
        <<shared flight>>
    }
    class NaiveGun {
        <<creates>>
    }
    class Bullet {
        <<one per shot>>
    }
    NaiveGun --|> Gun
    NaiveGun ..> Bullet : creates
```

## With the pattern

The same few bullets are rented and returned.

![With the pattern](../../../../docs/screenshots/30_ObjectPool_with.jpg)

```csharp
// BulletPool.Return
if (!rented.Remove(bullet))
    throw new InvalidOperationException(
        "This bullet is not rented.");
free.Push(bullet);

// PooledGun
protected override void Retire(
    Bullet bullet) => Pool.Return(bullet);
```

```mermaid
classDiagram
    class Gun {
        <<shared flight>>
    }
    class PooledGun {
        <<client>>
    }
    class BulletPool {
        <<pool>>
    }
    class Bullet {
        <<reused object>>
    }
    PooledGun --|> Gun
    PooledGun ..> BulletPool : rent
    BulletPool ..> Bullet : creates
```
