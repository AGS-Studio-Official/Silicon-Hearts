
@tool
extends EditorPlugin
## Adds the Markdown Docs Viewer as a dock instead of a main screen.

const DocsPanel := preload("md_panel.gd")

var _panel: Control


func _enter_tree() -> void:
	_panel = DocsPanel.new()
	add_control_to_dock(EditorPlugin.DOCK_SLOT_RIGHT_UL, _panel)


func _exit_tree() -> void:
	if is_instance_valid(_panel):
		remove_control_from_docks(_panel)
		_panel.queue_free()


func _has_main_screen() -> bool:
	return false
