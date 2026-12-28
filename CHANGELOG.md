# Changelog

## [0.4.0] - 2026-12-28

### Added
- First release for Godot 4.3+ (.NET): the PurrFanity filter as an addon, on [PurrFanity Core](https://github.com/s1ckboii/PurrFanity-Core) 0.4.0, the same filter and word lists as the Unity package.
- The addon downloads Core when it's turned on, and a newer Core when an update needs one.
- Profiles and word lists as resources, made in `res://purrfanity` the first time the addon is on.
- `Profanity` for C#, with the same calls as in Unity: `Filter`, `TryFilter`, `Contains`, `Check`, `TryFilterNonAlloc`, `TryCheckNonAlloc`.
- A `PurrFanity` autoload for GDScript: `Filter`, `Contains` and `Check`, with the language and profile name optional.
- Try it and Add all in the profile's inspector.
- The word lists are packed into the addon's code, so they're in every export with no export filters to set.
