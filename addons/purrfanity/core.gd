@tool
extends RefCounted

# Puts PurrFanity Core into the addon: the engine's C# code, and the word lists packed into
# BuiltInLists.g.cs, so they end up in every export without export filters.

const DIR := "res://addons/purrfanity/Core"
const VERSION_FILE := DIR + "/version.txt"
const BRANCH_FILE := DIR + "/branch.txt"
const TYPES := ["ProfanityResult.cs", "ProfanityAction.cs", "ProfanityCategory.cs"]
const LISTS := "Resources/PurrFanity/WordLists/"


static func installed_version() -> String:
	if not FileAccess.file_exists(VERSION_FILE):
		return ""
	return FileAccess.get_file_as_string(VERSION_FILE).strip_edges()


# Installed before branches were written down, so release
static func installed_branch() -> String:
	if not FileAccess.file_exists(BRANCH_FILE):
		return "release"
	return FileAccess.get_file_as_string(BRANCH_FILE).strip_edges()


static func older(version: String, required: String) -> bool:
	var a := version.get_slice("-", 0).split(".")
	var b := required.split(".")
	for i in 3:
		var x := int(a[i]) if i < a.size() else 0
		var y := int(b[i]) if i < b.size() else 0
		if x != y:
			return x < y
	return false


# Takes a GitHub zip of the Core repository, returns the Core version or "" on failure
static func install(zip_path: String, from_branch: String) -> String:
	var zip := ZIPReader.new()
	if zip.open(zip_path) != OK:
		push_error("[PurrFanity] Couldn't open %s." % zip_path)
		return ""

	var paths := zip.get_files()
	if paths.is_empty():
		zip.close()
		return ""

	# GitHub zips have everything in one folder, like PurrFanity-Core-release/
	var root := paths[0].get_slice("/", 0) + "/"
	var package = JSON.parse_string(zip.read_file(root + "package.json").get_string_from_utf8())
	if not package is Dictionary or not package.has("version"):
		push_error("[PurrFanity] %s isn't PurrFanity Core." % zip_path)
		zip.close()
		return ""

	var version: String = package.version
	var runtime := root + "Runtime/"
	var code := {}
	var lists := {}

	for path in paths:
		if not path.begins_with(runtime) or path.ends_with("/"):
			continue

		var rel := path.substr(runtime.length())

		if rel.begins_with("Engine/") and rel.ends_with(".cs") and rel.count("/") == 1:
			code[rel] = zip.read_file(path)
		elif rel in TYPES:
			code[rel] = zip.read_file(path)
		elif rel.begins_with(LISTS) and rel.ends_with(".txt"):
			var key := rel.substr(LISTS.length()).trim_suffix(".txt")
			if key.count("/") == 1:
				lists[key] = zip.read_file(path).get_string_from_utf8().replace("\r\n", "\n")

	zip.close()

	if code.is_empty() or lists.is_empty():
		push_error("[PurrFanity] %s has no Core files." % zip_path)
		return ""

	_clear(DIR)
	DirAccess.make_dir_recursive_absolute(DIR + "/Engine")

	for rel in code:
		var file := FileAccess.open(DIR + "/" + rel, FileAccess.WRITE)
		file.store_buffer(code[rel])
		file.close()

	_write(DIR + "/BuiltInLists.g.cs", _lists_code(version, lists))
	_write(VERSION_FILE, version + "\n")
	_write(BRANCH_FILE, from_branch + "\n")
	return version


static func _lists_code(version: String, lists: Dictionary) -> String:
	var folders := []
	for key in lists:
		var folder: String = key.get_slice("/", 0)
		if not folder in folders:
			folders.append(folder)
	folders.sort()

	var regions := []
	var languages := []
	for folder in folders:
		if not _has_regions(folder, folders):
			regions.append(folder)
		var language: String = folder.get_slice("-", 0)
		if not language in languages:
			languages.append(language)
	languages.sort()

	var quoted := []
	for folder in folders:
		quoted.append('"%s"' % folder)

	var lines := [
		"// Made by the PurrFanity plugin from PurrFanity Core %s, don't edit" % version,
		"using System.Collections.Generic;",
		"",
		"namespace PurrFanity",
		"{",
		"    internal static partial class BuiltInLists",
		"    {",
		'        internal const string CoreVersion = "%s";' % version,
		"",
		"        // String arrays picking from the regions, and strings picking from the languages",
		'        internal const string RegionHint = "4/2:%s";' % ",".join(regions),
		'        internal const string LanguageHint = "%s";' % ",".join(languages),
		"",
		"        internal static readonly string[] Folders = { %s };" % ", ".join(quoted),
		"",
		"        private static readonly Dictionary<string, string> _files = new Dictionary<string, string>",
		"        {",
	]

	for folder in folders:
		var names := []
		for key in lists:
			if key.get_slice("/", 0) == folder:
				names.append(key)
		names.sort()
		for key in names:
			lines.append('            ["%s"] = @"%s",' % [key, lists[key].replace('"', '""')])

	lines.append_array(["        };", "    }", "}", ""])
	return "\n".join(lines)


static func _has_regions(code: String, folders: Array) -> bool:
	if "-" in code:
		return false
	for folder in folders:
		if folder.begins_with(code + "-"):
			return true
	return false


static func _write(path: String, text: String) -> void:
	var file := FileAccess.open(path, FileAccess.WRITE)
	file.store_string(text)
	file.close()


static func _clear(path: String) -> void:
	var dir := DirAccess.open(path)
	if dir == null:
		return
	for sub in dir.get_directories():
		_clear(path + "/" + sub)
	for name in dir.get_files():
		dir.remove(name)
	DirAccess.remove_absolute(path)
