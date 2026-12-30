# PurrFanity for Godot

A free, easy to use profanity filter for Godot 4.3+ (.NET), made for [PurrNet](https://purrnet.dev/) and usable in any project. Also for Unity: [PurrFanity-Unity](https://github.com/s1ckboii/PurrFanity-Unity), and Unreal: [PurrFanity-Unreal](https://github.com/s1ckboii/PurrFanity-Unreal).

```csharp
using PurrFanity;

string clean = Profanity.Filter("what the hell");   // "what the ****"
```

```gdscript
var clean = PurrFanity.Filter("what the hell")   # "what the ****"
```

- **Pick what gets filtered.** Words are split into categories: mild swearing, strong swearing, sexual, insults, racism, phobic and ableism. A game for a younger audience ticks everything, another only ticks the slurs.
- **Pick what happens.** Mask with asterisks, swap for a similar clean word, swap for a silly word, or block the whole message. Each category can have its own action.
- **One attribute.** Put `[PurrFiltered]` on a string parameter and calls from your C# code filter it before the method runs.
- **Hard to dodge.** Sees through `sh1t`, `$hit`, `fvck`, `shìt`, `shiit`, `fa4g`, `fu|ck`, `f|_|ck`, `ꜰᴜᴄᴋ`, `btch`, `s h i t`, `fu ck` and `5_h1__t`, without flagging `class`, `assassin` or `Scunthorpe`.
- **Several languages at once.** Mixed messages just work, and a word that's fine in one language but filtered in another is read in the language of the words around it.
- **Your own words**, and your own languages, as plain text.
- **Works anywhere.** The filter needs no networking library. Use it for chat, player names and lobby titles, with Godot's multiplayer, [PurrNet Cheetah](#purrnet-cheetah) or anything else.
- **No garbage on clean text.** Most messages are clean, and checking them allocates nothing.

It's the same filter and word lists as the Unity package and the Unreal plugin, from [PurrFanity Core](https://github.com/s1ckboii/PurrFanity-Core).

## Languages

| Language | Code | Regions |
|---|---|---|
| English | `en` | `en-US`, `en-GB`, `en-AU` |
| Hungarian | `hu` | - |
| German | `de` | - |
| Spanish | `es` | `es-ES` |
| Finnish (in progress) | `fi` | - |

New profiles load all of them except Finnish. Some words depend on where the player is from: `bloody` is swearing in the UK and Australia but ordinary in the US. A region also loads the words its whole language shares, so `en-US` still filters all English swearing and only leaves out words that are fine there.

Anywhere else a language is asked for (sender language, Fallback Language, Custom Silly Words, Word Lists), a region counts as its language: `en-GB` reads as `en`.

## Installation

Needs the .NET build of Godot, 4.3 or newer, also for games written only in GDScript.

1. Copy `addons/purrfanity` into your project's `addons` folder.
2. If your project has no C# yet: **Project > Tools > C# > Create C# solution**.
3. Turn it on in **Project > Project Settings > Plugins**. It downloads [PurrFanity Core](https://github.com/s1ckboii/PurrFanity-Core), the filter and the word lists, into `addons/purrfanity/Core`.
4. Click **Build** at the top right.

Then it makes `res://purrfanity/default.tres` (the default profile) and `res://purrfanity/custom_words.tres` (your own words), and adds the `PurrFanity` autoload.

When an update of the addon needs a newer Core, it downloads that the next time the editor opens, then asks you to Build again. Core is part of your project from then on, so exports and other people working on the project don't download anything.

## Filtering text

```csharp
// filtered text, empty if the message is blocked
string clean = Profanity.Filter(message);

// false if the message is blocked
if (!Profanity.TryFilter(message, out string filtered))
    ShowWarning("Please keep it friendly.");

// just checking, for example a player name field
bool bad = Profanity.Contains(playerName);
bool bad2 = Profanity.Contains(playerName, out ProfanityCategory categories);

// everything: filtered text, blocked or not, and each match with its position and category
ProfanityResult result = Profanity.Check(message);
```

Two versions reuse buffers you keep, for code that runs often:

```csharp
// into a StringBuilder you keep, false if blocked
if (Profanity.TryFilterNonAlloc(message, _chat))
    label.Text = _chat.ToString();

// the same, plus the matches in a list you keep
if (Profanity.TryCheckNonAlloc(message, _chat, _matches))
    label.Text = _chat.ToString();
```

From GDScript, through the `PurrFanity` autoload:

```gdscript
var clean = PurrFanity.Filter(message)          # empty if blocked
var bad = PurrFanity.Contains(player_name)

var result = PurrFanity.Check(message)
if result.blocked:
    show_warning("Please keep it friendly.")
```

`Check` returns `filtered`, `blocked`, `categories`, and `matches` with `word`, `index`, `length`, `category` and `language` for each.

Every call takes an optional profile and the sender's language. Without a profile, the default one is used. The language only matters with more than one loaded, see [Several languages](#several-languages). In GDScript they come after the text, the profile by name or as the resource: `PurrFanity.Filter(message, "hu", "streamer")`.

## Profiles

A profile decides what is filtered and how. The first time the addon is on it makes `res://purrfanity/default.tres`. More can be made with **New Resource > ProfanityProfile**.

| Setting | What it does |
|---|---|
| Enabled | Off lets all text through unchanged |
| Languages | Which languages to load. A region also loads the words its language shares. **Add all languages**, above the list, adds every language and region in the project |
| Fallback Language | Settles a word that's fine in one loaded language and filtered in another when nothing else does, see [Several languages](#several-languages) |
| Categories | Which kinds of words are filtered |
| Action | What happens to a filtered word |
| Category Actions | A different action for some categories, for example mask swearing but block slurs |
| Mask Style | How masked words look, see below |
| Mask Character | The character used by Mask |
| Mask Symbols | The characters the Symbols style cycles through |
| Custom Silly Words | Your own words for Replace Silly, for every language or for one |
| Detect Evasion | See through the tricks in [What gets caught](#what-gets-caught) |
| Custom Lists | Your own word lists |
| Allowed Words | Words that are always fine, and phrases that are fine together |

The inspector has a **Try it** box at the bottom to test the profile on any text. With more than one language loaded, its Sender Language picks which language the text is sent in.

The default profile is `res://purrfanity/default.tres`, else a built-in one that masks every category in the default languages. Code can set it too:

```csharp
Profanity.defaultProfile = myProfile;
```

```gdscript
PurrFanity.SetDefaultProfile("streamer")   # by name or as the resource
```

Other profiles are found by name: `Profanity.GetProfile("streamer")` (`PurrFanity.GetProfile` in GDScript) returns one registered with `RegisterProfile("streamer", profile)`, or `res://purrfanity/streamer.tres`.

A profile loads its word lists the first time it's used, and again after a setting other than Enabled changes. To load ahead of time, for example on a loading screen, call `profile.Rebuild()`.

### Actions

| Action | `what the hell` becomes |
|---|---|
| `Mask` | `what the ****` |
| `ReplaceSimilar` | `what the heck` |
| `ReplaceSilly` | `what the meow` |
| `Block` | the message is rejected |

`ReplaceSimilar` uses the replacements written in the word list, and a silly word for words that have none. Give a category its own action if you'd rather mask those. Replacements keep the casing of what the player typed: `DAMNED` becomes `DARNED`.

### Mask styles

| Mask Style | `fuck` becomes |
|---|---|
| `All` | `****` |
| `Vowels` | `f*ck` |
| `KeepFirst` | `f***` |
| `KeepEnds` | `f**k` |
| `Symbols` | `@#$%` |

`Vowels` also hides digits and symbols standing in for letters: `sh1t` becomes `sh*t`. A word with nothing left to hide, like `fvck`, falls back to `KeepEnds`.

### Silly words

Silly words are picked in the filtered word's language: `what the meow`, `qué minino`, `ezt a cica`. Each built-in language has its own in `silly.txt`. Your own go in the profile's Custom Silly Words, or from code:

```csharp
profile.SillyWords = new[] { "bonk", "beep" };           // every language
profile.SetSillyWords("es", "miau", "minino", "gatito");  // only Spanish words
```

For a word, its language's own silly words come first, then the ones for every language, then its `silly.txt`.

## The [PurrFiltered] attribute

Put `[PurrFiltered]` on a string parameter and calls to the method filter it first:

```csharp
public void ShowChat(string sender, [PurrFiltered] string message)
{
    // message is already filtered here
}
```

On a method it filters every string parameter:

```csharp
[PurrFiltered]
public void SetProfile(string name, string bio) { ... }
```

Options, on either:

```csharp
// force an action, whatever the profile says
[PurrFiltered(action: ProfanityActionOverride.Block)]

// use a profile by name, see Profiles
[PurrFiltered(profile: "strict")]
```

A parameter's own `[PurrFiltered]` wins over the method's.

When the text is blocked the method doesn't run, and `Profanity.onCallBlocked` is raised so you can tell the player. GDScript gets the autoload's `CallBlocked` signal:

```csharp
Profanity.onCallBlocked += call =>
{
    GD.Print($"{call.method} was blocked: {call.result.categories}");
};
```

```gdscript
PurrFanity.CallBlocked.connect(func(target, method, result): print(method, " was blocked"))
```

A blocked method that returns a value returns `default`, a blocked `Task` or `Task<T>` an already completed task. `call.result.matches` is reused by the next blocked call, so copy what you need to keep.

It needs one line in your game's `.csproj`, just before `</Project>`:

```xml
<Import Project="addons/purrfanity/PurrFanity.targets" />
```

The next build downloads Microsoft's compiler package and builds the addon's generator from source, which redirects every call to a `[PurrFiltered]` method through the filter. Without the line, the editor says so when it opens.

Calls from your own C# code are filtered. Calls Godot makes itself aren't, like an incoming RPC, a signal, or a call from GDScript: filter those with `Profanity.Filter`, see [Multiplayer](#multiplayer).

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

Chat works the same way: filter each line where the chat box shows it. `[PurrFiltered]` doesn't work on Cheetah commands, Cheetah handles calls to them itself.

### Streamer mode

Filtering only some players want, like a streamer mode, happens on each player's own machine. Make a profile for it, say `res://purrfanity/streamer.tres`, filter where messages arrive with it, and switch it with the player's setting:

```csharp
Profanity.GetProfile("streamer").Enabled = settings.StreamerMode;
```

```gdscript
PurrFanity.GetProfile("streamer").Enabled = settings.streamer_mode
```

A profile that's turned off lets text through unchanged, and flipping it costs nothing. Rules every player should get, like blocking slurs, still belong where the message is received.

## Your own words

Make a **ProfanityWordList** resource, type one entry per line in its Words, and add it to a profile's Custom Lists. A list can have a language, empty filters its words in every message.

```
# comments start with a hash
noob
noob => newcomer, beginner
smurf*
*hax
*cheat*
git gud
```

| Entry | Matches |
|---|---|
| `word` | that whole word only |
| `word => a, b` | same, with replacements for Replace Similar |
| `word*` | words starting with it |
| `*word` | words ending with it |
| `*word*` | words containing it |
| `two words` | the words in sequence |

Write each word once, in plain lowercase. Case, accents, `1337` spelling and stretched letters are handled by the filter.

A whole language of your own goes in `res://purrfanity/WordLists/<code>/`, as `.txt` files in [the word list format](https://github.com/s1ckboii/PurrFanity-Core/blob/release/Documentation~/WordLists.md) with Core's file names (`strong.txt`, `insults.txt`, `allow.txt`...). It shows up in the Languages list like a built-in one, and the addon adds the files to your exports. A file with the same path as a built-in one replaces it.

### Words that depend on context

Some listed words are fine in the right company. An allowed entry with several words only lets them through together, in that order:

```
moby dick
homo sapiens
tit for tat
```

`I read Moby Dick` is left alone, `you dick` is still filtered. The built-in English `allow.txt` has a set of these, and a profile's Allowed Words takes them too:

```csharp
profile.AllowWord("hell yeah");
```

Allowed phrases ignore case, accents and punctuation between the words, but not other spellings: `moby d1ck` is still filtered.

## Several languages

Every loaded language is checked on every message, so mixed messages work as they are:

```
ez egy fucking jó game     ->  ez egy ******* jó game
this game is kurva jó      ->  this game is ***** jó
```

Some words are fine in one language and filtered in another. `asz` is the Hungarian `ász` (ace) typed without its accent, and an English way to dodge `ass`. Those are read in the language of the message:

```
van egy asz a kezemben     ->  van egy asz a kezemben
nice asz lol               ->  nice *** lol
kiss my ász                ->  kiss my ász
```

When the message doesn't tell, like a lone `asz`, the sender's language decides, then the profile's Fallback Language (English by default). Set to None, the word is filtered. Pass the sender's language when you have it, for example the language their game is set to:

```csharp
string clean = Profanity.Filter(message, language: sender.Language);   // "en", "hu", "en-US" reads as en
```

```gdscript
var clean = PurrFanity.Filter(message, sender.language)
```

A word listed in more than one language takes Replace Similar's replacement from the language it's used in, then the sender's, then English, then the first language loaded:

```
eres una idiota            ->  eres una papanatas
idióta vagy                ->  buta vagy
```

How it decides is in [WordLists.md](https://github.com/s1ckboii/PurrFanity-Core/blob/release/Documentation~/WordLists.md#several-languages).

## What gets caught

- **Whole words.** A listed word matches on its own, which keeps `class`, `assassin` and `Scunthorpe` clean. Wildcards (`word*`) match inside other words, so they're for stems that don't show up in ordinary words.
- **Look-alikes.** Digits and symbols (`sh1t`, `$hit`, `a$$`), letters from other alphabets (`ꜰᴜᴄᴋ`, `ƒuck`), accents (`shìt`), symbols drawn as a letter (`f|_|ck`) or stuck in between (`fu|ck`), and letters typed three or more times (`shiiit`).
- **Left out vowels**, on words of five letters or more with at least four typed: `btch` is caught, `cnt` isn't, it's short for count.
- **Split words.** `s h i t` and `s.h.i.t` are caught. A word split into pieces (`fu ck`, `f u ck`) is caught when no piece is a common or filtered word on its own, so `pen is` stays clean. Up to four pieces join, three or four only with a piece of one or two letters.
- **Glued words**, like player names. Strong words are caught anywhere (`xXbitchXx`, `ShitLord99`), words that are also part of ordinary words only on their own: `dick` in `Dickens`, `ass` in `class`. So `BigDick420` gets through.
- **Real words that look stretched**, like `Shiite` or `assess`, are in `allow.txt`.

With Detect Evasion off, only words typed as listed are caught, case and accents aside. The built-in lists are a starting point: some entries are ordinary words somewhere, which Allowed Words lets through. The filter reads words, not intent, so it can't tell an insult from the same word used innocently beyond allowed phrases.

## Adding a language

The built-in lists live in [PurrFanity Core](https://github.com/s1ckboii/PurrFanity-Core), so a language added there works in every engine. Copy the `en` folder in `Runtime/Resources/PurrFanity/WordLists/`, rename it to the language code, delete its `regions.txt`, replace the words, try them with a [language folder of your own](#your-own-words) and a profile's Try it, and open a pull request against Core's `dev`. The files are described in [WordLists.md](https://github.com/s1ckboii/PurrFanity-Core/blob/release/Documentation~/WordLists.md), regions in [Regions](https://github.com/s1ckboii/PurrFanity-Core/blob/release/Documentation~/WordLists.md#regions).

## Performance

Clean text allocates nothing on any C# call: buffers are reused and the original string is returned as is. Text with a match allocates only what the call hands back.

| Call | Clean | `BITCH` | 3 matches | Blocked |
|---|---|---|---|---|
| `Filter`, `TryFilter` | 0 B | 32 B | 120 B | 0 B |
| `TryFilterNonAlloc` | 0 B | 0 B | 0 B | 0 B |
| `Contains`, `Contains(out categories)` | 0 B | 0 B | 0 B | 0 B |
| `Check` | 0 B | 80 B | 216 B | 96 B |
| `TryCheckNonAlloc` | 0 B | 0 B | 0 B | 0 B |

3 matches is `this fucking game is shit and you are a bitch lol`. Measured per call in Godot 4.3 (.NET 8) with every built-in language loaded. GDScript calls go through the autoload, which makes the string or `Dictionary` it hands back.

- Loading every built-in language allocates about 490 KB once. The words are kept in a few flat arrays, and the lists are read in place.
- After loading, filtering is safe from any thread.

## Working on the addon

`addons/purrfanity/Core` is downloaded by the plugin and not in the repository. It comes from Core's `release` branch. To test Core's `dev`, set **Editor Settings > PurrFanity > Core Branch** to `dev`: it's a setting of your machine's editor, so it's in no project and players never get it. Core is downloaded again when the branch changes or when `CORE_REQUIRED` in `plugin.gd`, the oldest Core version this addon works with, goes up, the next time the editor opens or the plugin is turned off and on. Turn the plugin off and on to download it again anyway.

## Changelog

What changed in each version is in [CHANGELOG.md](CHANGELOG.md).

## Credits

The word list contributors are in [Core's credits](https://github.com/s1ckboii/PurrFanity-Core/blob/release/CREDITS.md).

## License

MIT, see [LICENSE.md](LICENSE.md).
