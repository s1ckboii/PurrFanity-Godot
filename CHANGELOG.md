# Changelog

## [0.5.0] - 2026-12-30

### Changed
- The addon writes down which Core branch it downloaded and downloads again when that changes. For testing Core's `dev` there's **Editor Settings > PurrFanity > Core Branch**, `release` by default. Projects that already have Core keep it.

## [0.4.1] - 2026-12-28

### Added
- `[PurrFiltered]` for C# methods and their parameters, like in Unity, with `Profanity.onCallBlocked`. Calls from your C# code filter the text before the method runs. It needs one `<Import>` line in your `.csproj`, and the editor warns when it's missing. Calls Godot makes itself, like RPCs and calls from GDScript, aren't filtered.
- More for the GDScript autoload: a profile by name or as the resource, `GetDefaultProfile`, `SetDefaultProfile`, `RegisterProfile`, `UnregisterProfile`, and a `CallBlocked` signal for blocked `[PurrFiltered]` calls.
- Your own language folders in `res://purrfanity/WordLists`, in the same format as Core's. They show up in the language pickers and Add all, and the addon adds them to exports.

## [0.4.0] - 2026-12-28

### Added
- First release for Godot 4.3+ (.NET): the PurrFanity filter as an addon, on [PurrFanity Core](https://github.com/s1ckboii/PurrFanity-Core) 0.4.0, the same filter and word lists as the Unity package.
- The addon downloads Core when it's turned on, and a newer Core when an update needs one.
- Profiles and word lists as resources, made in `res://purrfanity` the first time the addon is on.
- `Profanity` for C#, with the same calls as in Unity: `Filter`, `TryFilter`, `Contains`, `Check`, `TryFilterNonAlloc`, `TryCheckNonAlloc`.
- A `PurrFanity` autoload for GDScript: `Filter`, `Contains` and `Check`, with the language and profile name optional.
- Try it and Add all in the profile's inspector.
- The word lists are packed into the addon's code, so they're in every export with no export filters to set.
