# 36 · Service Locator

An inn at night. A door, a chest and a bell make sounds. Turn on quiet hours.

**Problem.** Each object creates its own speaker. Quiet hours mute only the speaker the menu knows, the one of the bell. The door and the chest still wake the guest.

**Solution.** Callers ask Services for the sound at the moment of use. One Provide call changes it for all of them, and no caller changes. A silent service replaces any null check.

**When not to use it.** It is global state: a constructor does not show what the class needs, and tests must set and reset it. If you can pass the service to the constructor, do that (see Dependency Inversion). Outside games it is often called an anti-pattern. Unlike Singleton, the service can be replaced and its class can have many instances.

Scene: `36_ServiceLocator.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Each object creates and keeps its own speaker.

![Without the pattern](../../../../docs/screenshots/36_ServiceLocator_without.jpg)

```csharp
// NaiveDoor
public SpeakerSound Speaker { get; }
    = new SpeakerSound();

public void Open()
    => Speaker.Play("door");

// quiet hours reach only the bell
naiveBell.Speaker.Muted = quiet;
```

```mermaid
classDiagram
    class NaiveDoor {
        <<own speaker>>
    }
    class NaiveChest {
        <<own speaker>>
    }
    class NaiveBell {
        <<own speaker>>
    }
    class SpeakerSound {
        <<three of them>>
    }
    NaiveDoor ..> SpeakerSound : creates
    NaiveChest ..> SpeakerSound : creates
    NaiveBell ..> SpeakerSound : creates
```

## With the pattern

Callers ask the locator when they need sound.

![With the pattern](../../../../docs/screenshots/36_ServiceLocator_with.jpg)

```csharp
// Services
public static ISoundService Sound => sound;

public static void Provide(
    ISoundService service)
    => sound = service ?? new SilentSound();

// Door
public void Open()
    => Services.Sound.Play("door");
```

```mermaid
classDiagram
    class Door {
        <<caller>>
    }
    class Chest {
        <<caller>>
    }
    class Bell {
        <<caller>>
    }
    class Services {
        <<locator>>
    }
    class ISoundService {
        <<service>>
    }
    class SpeakerSound {
        <<plays>>
    }
    class SilentSound {
        <<null object>>
    }
    class LoggedSound {
        <<wrapper>>
    }
    Door ..> Services : uses
    Chest ..> Services : ask
    Bell ..> Services : uses
    Services --> ISoundService : holds
    SpeakerSound --|> ISoundService
    SilentSound --|> ISoundService
    LoggedSound --|> ISoundService
```
