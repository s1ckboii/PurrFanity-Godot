# PurrFanity for Godot

A free, easy to use profanity filter for Godot 4.3+ (.NET). Mask, swap or block words in chat, player names and lobby titles, in several languages. Also for Unity: [PurrFanity-Unity](https://github.com/s1ckboii/PurrFanity-Unity).

```csharp
string clean = Profanity.Filter("what the hell");   // "what the ****"
```

```gdscript
var clean = PurrFanity.Filter("what the hell")   # "what the ****"
```

It's the same filter and word lists as the Unity package, from [PurrFanity Core](https://github.com/s1ckboii/PurrFanity-Core): categories, mask styles, Replace Similar and Replace Silly, blocking, evasion like `sh1t` and `f u c k`, and several languages at once.

## Languages

| Language | Code | Regions |
|---|---|---|
| English | `en` | `en-US`, `en-GB`, `en-AU` |
| Hungarian | `hu` | - |
| German | `de` | - |
| Spanish | `es` | `es-ES` |
| Finnish (in progress) | `fi` | - |

New profiles load all of them except Finnish. A region also loads the words its whole language shares, so `en-US` still filters all English swearing and only leaves out words that are fine there, like `bloody`.

## Installation

Needs the .NET build of Godot, 4.3 or newer.

1. Copy `addons/purrfanity` into your project, or get it from the Asset Library.
2. If your project has no C# yet: **Project > Tools > C# > Create C# solution**.
3. Turn it on in **Project > Project Settings > Plugins**. It downloads [PurrFanity Core](https://github.com/s1ckboii/PurrFanity-Core), the filter and the word lists, into `addons/purrfanity/Core`.
4. Click **Build** at the top right.

Then it makes `res://purrfanity/default.tres` (the default profile) and `res://purrfanity/custom_words.tres` (your own words), and adds the `PurrFanity` autoload.

When an update of the addon needs a newer Core, it downloads that the next time the editor opens, then asks you to Build again. Core is part of your project from then on, so exports and other people working on the project don't download anything.

## C#

```csharp
// filtered text, empty if the message is blocked
string clean = Profanity.Filter(message);

// false if the message is blocked
if (!Profanity.TryFilter(message, out string filtered))
    ShowWarning("Please keep it friendly.");

// just checking, for example a player name field
bool bad = Profanity.Contains(playerName);

// everything: filtered text, blocked or not, and each match
ProfanityResult result = Profanity.Check(message);
```

`TryFilterNonAlloc` and `TryCheckNonAlloc` write into a `StringBuilder` and a list you keep, allocating nothing. Every call takes an optional profile and the sender's language.

## GDScript

```gdscript
var clean = PurrFanity.Filter(message)          # empty if blocked
var bad = PurrFanity.Contains(player_name)

var result = PurrFanity.Check(message)
if result.blocked:
    show_warning("Please keep it friendly.")
```

Each takes the sender's language and a profile name after the text: `PurrFanity.Filter(message, "hu", "streamer")`. `Check` returns `filtered`, `blocked`, `categories`, and `matches` with `word`, `index`, `length`, `category` and `language` for each.

GDScript talks to the addon's C#, so it needs the .NET build of Godot too for now.

## Profiles

A profile decides what is filtered and how, with the same settings as in Unity: Enabled, Languages, Fallback Language, Categories, Action, Category Actions, Mask Style, Mask Character, Mask Symbols, Custom Silly Words, Detect Evasion, Custom Lists and Allowed Words.

- More profiles go in `res://purrfanity` as well, and are found by their file name: `Profanity.GetProfile("streamer")` (`PurrFanity.GetProfile` in GDScript) loads `res://purrfanity/streamer.tres`.
- The inspector has **Add all languages** above the Languages list, and a **Try it** box at the bottom to test the profile on any text.
- A profile loads its word lists the first time it's used. To load ahead of time, for example on a loading screen, call `profile.Rebuild()`.

Your own words go in a **ProfanityWordList** resource, one entry per line in the [word list format](https://github.com/s1ckboii/PurrFanity-Core/blob/release/Documentation~/WordLists.md), added to a profile's Custom Lists.

## Multiplayer

Filter where a message is received, so a modified client can't skip it:

```csharp
[Rpc(MultiplayerApi.RpcMode.AnyPeer)]
private void SendChat(string message)
{
    if (!Profanity.TryFilter(message, out message))
        return; // blocked
}
```

### PurrNet Cheetah

With [PurrNet Cheetah](https://github.com/PurrNet/Cheetah-Godot), text reaches the match through a [command](https://purrnet.dev/docs/cheetah/simulated-code/commands), and every machine keeps the same text in the match. Call PurrFanity from your plain scripts (the HUD, a label, the chat box), not from simulated code:

- **When showing it.** Each machine filters what it shows, so text from a modified client is filtered too, and each player's own profile applies.
- **When sending it**, optionally, so the sender sees right away what others will see. A blocked text comes back empty, and the command below refuses empty names.

The racer from Cheetah's docs, with a name players can change:

```gdscript
class_name Racer
extends SimulatedIdentity

var display_name := "Player"


func _ready() -> void:
	Simulated.command(rename).with_ownership()


func rename(new_name: String) -> void:
	if new_name.length() == 0 or new_name.length() > 16:
		return
	display_name = new_name
```

A label that shows it filtered, and sends a new name:

```gdscript
extends Label

@export var racer: Racer
var _shown := ""


func _process(_delta: float) -> void:
	if racer.display_name == _shown:
		return
	_shown = racer.display_name
	var clean: String = PurrFanity.Filter(_shown)
	text = clean if clean != "" else "Player"


func send_name(new_name: String) -> void:
	Simulated.send_command(racer.rename, [PurrFanity.Filter(new_name)])
```

The same in C#:

```csharp
public partial class Racer : SimulatedIdentity
{
    public string DisplayName = "Player";

    [Command, WithOwnership]
    public void Rename(string newName)
    {
        if (newName.Length == 0 || newName.Length > 16) return;
        DisplayName = newName;
    }
}

public partial class RacerName : Label
{
    [Export] public Racer Racer;
    private string _shown;

    public override void _Process(double delta)
    {
        if (Racer.DisplayName == _shown) return;
        _shown = Racer.DisplayName;
        var clean = Profanity.Filter(_shown);
        Text = clean.Length > 0 ? clean : "Player";
    }

    public void SendName(string newName) => Racer.Rename(Profanity.Filter(newName));
}
```

Chat works the same way: filter each line where the chat box shows it.

Cheetah also runs in the standard build of Godot, but PurrFanity needs the .NET build for now, even for a game written only in GDScript.

## Not yet

- The `[PurrFiltered]` attribute from Unity. Filter inside the method for now, like above.
- The standard (non .NET) build of Godot, and web exports. Both need a native version of the filter, which is planned.
- Your own language folders. Add words with word list resources instead, or add a language to [PurrFanity Core](https://github.com/s1ckboii/PurrFanity-Core).

## Working on the addon

This repository is also a Godot project for developing the addon. `addons/purrfanity/Core` is downloaded by the plugin and not in the repository. Turn the plugin off and on to download Core again, for example after changing it. `CORE_BRANCH` in `plugin.gd` picks Core's branch, `CORE_REQUIRED` the oldest Core version this addon works with.

## License

MIT, see [LICENSE.md](LICENSE.md).