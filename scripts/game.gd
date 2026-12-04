extends Control

const SAVE_PATH := "user://lifeverse_save.json"
const EVENTS := {
	"child": [
		{"title":"اولین روز مدرسه","body":"امروز وارد مدرسه شدی. معلمت از تو خواست در فعالیت گروهی شرکت کنی.","choices":[{"text":"با همه همکاری کن","stats":{"social":5,"happiness":4},"trait":"اجتماعی"},{"text":"با دقت درس را دنبال کن","stats":{"smarts":5,"happiness":1},"trait":"کنجکاو"}]},
		{"title":"یک سرگرمی تازه","body":"خانواده پیشنهاد داده‌اند یک سرگرمی جدید را امتحان کنی.","choices":[{"text":"نقاشی","stats":{"happiness":5,"creativity":5},"trait":"خلاق"},{"text":"ورزش گروهی","stats":{"health":4,"social":4},"trait":"پرتلاش"}]}
	],
	"teen": [
		{"title":"انتخاب فعالیت مدرسه","body":"مدرسه برای فعالیت‌های فوق برنامه ثبت‌نام می‌کند.","choices":[{"text":"گروه علمی","stats":{"smarts":6,"creativity":2},"trait":"باهوش"},{"text":"گروه هنری","stats":{"creativity":6,"happiness":3},"trait":"هنرمند"},{"text":"تیم ورزشی","stats":{"health":5,"social":3},"trait":"پرتلاش"}]},
		{"title":"یک فرصت دوستی","body":"چند نفر از هم‌کلاسی‌ها دعوتت کرده‌اند به جمعشان بپیوندی.","choices":[{"text":"دعوت را قبول کن","stats":{"social":6,"happiness":4},"trait":"دوستانه"},{"text":"روی هدف‌هایت تمرکز کن","stats":{"smarts":4,"happiness":-1},"trait":"منظم"}]}
	],
	"adult": [
		{"title":"فرصت تازه","body":"یک دوره آموزشی کوتاه می‌تواند مسیر آینده‌ات را تغییر دهد.","choices":[{"text":"در دوره شرکت کن","stats":{"smarts":5,"money":-300},"trait":"یادگیرنده"},{"text":"فعلاً پس‌انداز کن","stats":{"money":250,"happiness":1},"trait":"محتاط"}]},
		{"title":"دعوت دوستان","body":"دوستانت برای یک دورهمی دعوتت کرده‌اند.","choices":[{"text":"برو و ارتباطت را حفظ کن","stats":{"social":5,"money":-100,"happiness":4},"trait":"اجتماعی"},{"text":"استراحت کن","stats":{"health":3,"happiness":2},"trait":"آرام"}]}
	]
}

var data := {
	"name":"مسافر زندگی", "age":0, "year":1405, "money":1000,
	"health":80, "happiness":75, "smarts":50, "social":50, "creativity":50,
	"trait":"در حال شکل‌گیری", "history":[], "country":"ایران"
}
var current_event: Dictionary = {}
var rng := RandomNumberGenerator.new()
var root_box: VBoxContainer
var event_box: VBoxContainer

func _ready() -> void:
	layout_direction = Control.LAYOUT_DIRECTION_RTL
	var persian_font = load("res://assets/fonts/NotoSansArabic.ttf")
	if persian_font:
		var ui_theme := Theme.new()
		ui_theme.default_font = persian_font
		theme = ui_theme
	rng.randomize()
	_load_game()
	_build_ui()

func _build_ui() -> void:
	for child in get_children():
		child.queue_free()
	var bg := ColorRect.new()
	bg.color = Color("#0b1020")
	bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(bg)
	var scroll := ScrollContainer.new()
	scroll.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	scroll.offset_bottom = -18
	add_child(scroll)
	root_box = VBoxContainer.new()
	root_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	root_box.add_theme_constant_override("separation", 14)
	root_box.add_theme_constant_override("margin_left", 24)
	root_box.add_theme_constant_override("margin_right", 24)
	root_box.add_theme_constant_override("margin_top", 28)
	scroll.add_child(root_box)
	_label("LIFEVERSE", 34, "#8bd5ff", HORIZONTAL_ALIGNMENT_CENTER)
	_label("داستان زندگی تو، از امروز آغاز می‌شود", 17, "#dce6ff", HORIZONTAL_ALIGNMENT_CENTER)
	_card("پروفایل شخصیت")
	_label("👤  " + str(data.name) + "     •     " + str(data.age) + " ساله", 22)
	_label("📍 " + str(data.country) + "     |     سال " + str(data.year), 16)
	_label("💰 موجودی: " + str(data.money) + " سکه", 18, "#f5d77a")
	_card("وضعیت زندگی")
	_stat("سلامت", "health")
	_stat("خوشحالی", "happiness")
	_stat("هوش", "smarts")
	_stat("روابط اجتماعی", "social")
	_stat("خلاقیت", "creativity")
	_label("ویژگی شخصیتی: " + str(data.trait), 16, "#b8c7ff")
	var advance := _button("⏩  رفتن به سال بعد", "#2475c7")
	advance.pressed.connect(_next_year)
	var profile := _button("✏️  تغییر نام شخصیت", "#39445f")
	profile.pressed.connect(_change_name)
	var save := _button("💾  ذخیره بازی", "#236b57")
	save.pressed.connect(_save_game)
	_card("رویداد سال جاری")
	event_box = VBoxContainer.new()
	root_box.add_child(event_box)
	if current_event.is_empty():
		_label("برای دیدن اتفاقات سال، دکمه رفتن به سال بعد را بزن.", 16)
	else:
		_show_event(current_event)
	_label("LIFEVERSE • نسخه آزمایشی ۰.۱", 12, "#8793ad", HORIZONTAL_ALIGNMENT_CENTER)

func _label(text_value: String, size: int = 18, color: String = "#ffffff", align: int = HORIZONTAL_ALIGNMENT_RIGHT) -> Label:
	var l := Label.new()
	l.text = text_value
	l.horizontal_alignment = align
	l.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	l.add_theme_font_size_override("font_size", size)
	l.add_theme_color_override("font_color", Color(color))
	l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	l.layout_direction = Control.LAYOUT_DIRECTION_RTL
	root_box.add_child(l)
	return l

func _card(title: String) -> void:
	var panel := PanelContainer.new()
	var style := StyleBoxFlat.new()
	style.bg_color = Color("#18233b")
	style.set_corner_radius_all(16)
	style.content_margin_left = 16
	style.content_margin_right = 16
	style.content_margin_top = 12
	style.content_margin_bottom = 12
	panel.add_theme_stylebox_override("panel", style)
	panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	root_box.add_child(panel)
	var l := Label.new()
	l.text = title
	l.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	l.add_theme_font_size_override("font_size", 20)
	l.add_theme_color_override("font_color", Color("#8bd5ff"))
	panel.add_child(l)

func _stat(title: String, key: String) -> void:
	var row := HBoxContainer.new()
	root_box.add_child(row)
	var title_label := Label.new()
	title_label.text = title
	title_label.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	title_label.add_theme_color_override("font_color", Color("#e5eaff"))
	row.add_child(title_label)
	var bar := ProgressBar.new()
	bar.custom_minimum_size = Vector2(150, 18)
	bar.max_value = 100
	bar.value = int(data[key])
	bar.show_percentage = true
	row.add_child(bar)

func _button(caption: String, color: String) -> Button:
	var b := Button.new()
	b.text = caption
	b.custom_minimum_size = Vector2(0, 58)
	b.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	b.add_theme_font_size_override("font_size", 19)
	var normal := StyleBoxFlat.new()
	normal.bg_color = Color(color)
	normal.set_corner_radius_all(14)
	normal.content_margin_top = 10
	normal.content_margin_bottom = 10
	b.add_theme_stylebox_override("normal", normal)
	b.add_theme_stylebox_override("hover", normal)
	root_box.add_child(b)
	return b

func _next_year() -> void:
	if int(data.age) >= 100:
		_popup("پایان یک زندگی", "شخصیت تو به ۱۰۰ سالگی رسیده است. می‌توانی تاریخچه‌اش را مرور کنی.")
		return
	data.age = int(data.age) + 1
	data.year = int(data.year) + 1
	data.money = int(data.money) + (120 if int(data.age) >= 18 else 20)
	var group := "child" if int(data.age) <= 12 else ("teen" if int(data.age) <= 17 else "adult")
	var pool: Array = EVENTS[group]
	current_event = pool[rng.randi_range(0, pool.size() - 1)].duplicate(true)
	data.history.append("سن " + str(data.age) + ": " + str(current_event.title))
	_save_game()
	_build_ui()

func _show_event(ev: Dictionary) -> void:
	_label(str(ev.title), 21, "#f5d77a")
	_label(str(ev.body), 16)
	for choice in ev.choices:
		var b := _button(str(choice.text), "#46577e")
		b.pressed.connect(_choose.bind(choice))

func _choose(choice: Dictionary) -> void:
	var changes: Dictionary = choice.get("stats", {})
	for key in changes:
		if key == "money":
			data.money = max(0, int(data.money) + int(changes[key]))
		elif data.has(key):
			data[key] = clampi(int(data[key]) + int(changes[key]), 0, 100)
	data.trait = str(choice.get("trait", data.trait))
	data.history.append("انتخاب: " + str(choice.text) + " — ویژگی: " + str(data.trait))
	current_event = {}
	_save_game()
	_build_ui()

func _change_name() -> void:
	var dialog := AcceptDialog.new()
	dialog.title = "نام شخصیت"
	var input := LineEdit.new()
	input.text = str(data.name)
	input.placeholder_text = "نام جدید"
	input.custom_minimum_size = Vector2(300, 50)
	dialog.add_child(input)
	dialog.confirmed.connect(func():
		if not input.text.strip_edges().is_empty():
			data.name = input.text.strip_edges()
			_save_game()
			_build_ui()
	)
	add_child(dialog)
	dialog.popup_centered()

func _popup(title: String, message: String) -> void:
	var d := AcceptDialog.new()
	d.title = title
	d.dialog_text = message
	add_child(d)
	d.popup_centered()

func _save_game() -> void:
	var f := FileAccess.open(SAVE_PATH, FileAccess.WRITE)
	if f:
		f.store_string(JSON.stringify(data))
		f.close()

func _load_game() -> void:
	if not FileAccess.file_exists(SAVE_PATH):
		return
	var f := FileAccess.open(SAVE_PATH, FileAccess.READ)
	if f:
		var parsed = JSON.parse_string(f.get_as_text())
		if parsed is Dictionary:
			for k in parsed:
				data[k] = parsed[k]
		f.close()
