@tool
extends EditorPlugin

# GDScript, so it runs before the C# side can build: pulls PurrFanity Core when it's missing,
# older than this version needs or from another branch, then hands over to the C# editor code once it's built.

const Core = preload("core.gd")

const CORE_REQUIRED := "0.4.0"
# Editor Settings > PurrFanity > Core Branch, release unless you test Core's dev on your machine
const BRANCH_SETTING := "purrfanity/core_branch"
const CORE_ZIP := "https://github.com/s1ckboii/PurrFanity-Core/archive/refs/heads/%s.zip"
const DOWNLOAD := "user://purrfanity_core.zip"

const AUTOLOAD := "PurrFanity"
const AUTOLOAD_SCRIPT := "res://addons/purrfanity/PurrFanityNode.cs"
const EDITOR_SCRIPT := "res://addons/purrfanity/Editor/PurrFanityEditor.cs"

var _branch: String
var _http: HTTPRequest
var _wait: Timer
var _inspector: EditorInspectorPlugin
var _export := ListsExport.new()


# Your own language folders are .txt files, which Godot leaves out of exports by itself
class ListsExport extends EditorExportPlugin:
	const FOLDER := "res://purrfanity/WordLists"

	func _get_name() -> String:
		return "PurrFanity"

	func _export_begin(_features: PackedStringArray, _is_debug: bool, _path: String, _flags: int) -> void:
		_add(FOLDER)

	func _add(path: String) -> void:
		var dir := DirAccess.open(path)
		if dir == null:
			return
		for sub in dir.get_directories():
			_add(path + "/" + sub)
		for name in dir.get_files():
			if name.ends_with(".txt"):
				var file := path + "/" + name
				add_file(file, FileAccess.get_file_as_bytes(file), false)


func _enter_tree() -> void:
	add_export_plugin(_export)
	var version := Core.installed_version()
	_branch = _core_branch()

	if version == "" or Core.older(version, CORE_REQUIRED) or Core.installed_branch() != _branch:
		_download()
	else:
		_wait_for_build()


func _core_branch() -> String:
	var settings := EditorInterface.get_editor_settings()
	if not settings.has_setting(BRANCH_SETTING):
		settings.set_setting(BRANCH_SETTING, "release")
	settings.set_initial_value(BRANCH_SETTING, "release", false)
	settings.add_property_info({ "name": BRANCH_SETTING, "type": TYPE_STRING, "hint": PROPERTY_HINT_ENUM, "hint_string": "release,dev" })
	return settings.get_setting(BRANCH_SETTING)


func _exit_tree() -> void:
	remove_export_plugin(_export)
	if _inspector:
		remove_inspector_plugin(_inspector)
		_inspector = null
	if _http:
		_http.queue_free()
		_http = null
	if _wait:
		_wait.queue_free()
		_wait = null


func _disable_plugin() -> void:
	if ProjectSettings.has_setting("autoload/" + AUTOLOAD):
		remove_autoload_singleton(AUTOLOAD)


func _download() -> void:
	var url := CORE_ZIP % _branch
	print("[PurrFanity] Downloading PurrFanity Core from %s" % url)

	_http = HTTPRequest.new()
	_http.download_file = DOWNLOAD
	_http.request_completed.connect(_downloaded)
	add_child(_http)

	if _http.request(url) != OK:
		_failed("couldn't start the download")


func _downloaded(result: int, code: int, _headers: PackedStringArray, _body: PackedByteArray) -> void:
	_http.queue_free()
	_http = null

	if result != HTTPRequest.RESULT_SUCCESS or code != 200:
		_failed("the download failed (result %d, HTTP %d)" % [result, code])
		return

	var version := Core.install(DOWNLOAD, _branch)
	DirAccess.remove_absolute(DOWNLOAD)

	if version == "":
		_failed("the download wasn't PurrFanity Core")
		return

	if Core.older(version, CORE_REQUIRED):
		push_warning("[PurrFanity] Got PurrFanity Core %s, this version of the addon needs %s or newer." % [version, CORE_REQUIRED])

	if not EditorInterface.get_resource_filesystem().is_scanning():
		EditorInterface.get_resource_filesystem().scan()
	print("[PurrFanity] PurrFanity Core %s is in addons/purrfanity/Core. Click Build at the top right to finish." % version)
	_wait_for_build()


func _failed(why: String) -> void:
	push_error("[PurrFanity] Couldn't get PurrFanity Core: %s. Download %s, then turn the plugin off and on to try again." % [why, CORE_ZIP % _branch])


# The C# editor code only exists once the project is built
func _wait_for_build() -> void:
	if _ready_to_finish():
		_finish()
		return

	_wait = Timer.new()
	_wait.wait_time = 1.0
	_wait.timeout.connect(_check_build)
	add_child(_wait)
	_wait.start()


func _check_build() -> void:
	if not _ready_to_finish():
		return

	_wait.queue_free()
	_wait = null
	_finish()


func _ready_to_finish() -> bool:
	if not ResourceLoader.exists(EDITOR_SCRIPT):
		return false
	var script := load(EDITOR_SCRIPT) as Script
	return script != null and script.can_instantiate()


func _finish() -> void:
	var editor = load(EDITOR_SCRIPT).new()
	_inspector = editor.MakeInspector(get_undo_redo())
	add_inspector_plugin(_inspector)
	editor.Setup()
	editor.CheckFiltered()

	if not ProjectSettings.has_setting("autoload/" + AUTOLOAD):
		add_autoload_singleton(AUTOLOAD, AUTOLOAD_SCRIPT)
