#!/usr/bin/env python3
"""Generate the initial Godot Control scenes for ET's windows and list items.

The scenes are committed; this script is kept so the widget names can be audited/regenerated.
"""
import os
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
UI_DLG = ROOT / "Assets" / "UI" / "Dlg"
UI_ITEMS = ROOT / "Assets" / "UI" / "Items"
SCENES = ROOT / "Assets" / "Scenes"
UNITS = ROOT / "Assets" / "Unit"
LIST_SCRIPT = "res://Client/UI/Components/UIList.cs"


def fmt_value(v):
    if isinstance(v, bool):
        return "true" if v else "false"
    if isinstance(v, (int, float)):
        return str(v)
    if isinstance(v, str):
        if v.startswith("__RAW__"):
            return v[7:]
        if v.startswith(("Vector2(", "Vector3(", "Color(", "Transform3D(")):
            return v
        return '"' + v.replace("\\", "\\\\").replace('"', '\\"') + '"'
    raise TypeError(v)


class Scene:
    def __init__(self):
        self.nodes = []
        self.containers = set()
        self.has_list = False

    def add(self, name, ntype, parent=None, **props):
        self.nodes.append((name, ntype, parent, props))
        if ntype in ("VBoxContainer", "HBoxContainer", "GridContainer", "PanelContainer", "MarginContainer", "ScrollContainer", "CenterContainer"):
            self.containers.add(name if parent is None else (name if parent == "." else parent + "/" + name))
        return name if parent is None else (name if parent == "." else parent + "/" + name)

    def list_node(self, name, parent, min_height=0, min_width=0, **props):
        self.has_list = True
        p = dict(props)
        if min_height:
            p["custom_minimum_size"] = f"Vector2({min_width}, {min_height})"
        p["size_flags_horizontal"] = 3
        p["size_flags_vertical"] = 3
        return self.add(name, "ScrollContainer", parent, **p)

    def write(self, path):
        lines = []
        ext = []
        if self.has_list:
            ext.append(("Script", LIST_SCRIPT, "1_list"))
        lines.append(f"[gd_scene load_steps={len(ext) + 1} format=3]")
        lines.append("")
        for et, ep, eid in ext:
            lines.append(f'[ext_resource type="{et}" path="{ep}" id="{eid}"]')
            lines.append("")
        for name, ntype, parent, props in self.nodes:
            if parent is None:
                lines.append(f'[node name="{name}" type="{ntype}"]')
                props = dict(props)
                if ntype == "Control":
                    props.setdefault("layout_mode", 3)
                    props.setdefault("anchors_preset", 15)
                    props.setdefault("anchor_right", 1.0)
                    props.setdefault("anchor_bottom", 1.0)
                    props.setdefault("grow_horizontal", 2)
                    props.setdefault("grow_vertical", 2)
            else:
                lines.append(f'[node name="{name}" type="{ntype}" parent="{parent}"]')
                props = dict(props)
                is_container_child = parent != "." and parent in self.containers
                if is_container_child:
                    props.setdefault("layout_mode", 2)
                else:
                    props.setdefault("layout_mode", 1)
            for k, v in props.items():
                if k == "script":
                    lines.append(f'script = ExtResource("{v}")')
                else:
                    lines.append(f"{k} = {fmt_value(v)}")
            lines.append("")
        path.parent.mkdir(parents=True, exist_ok=True)
        text = "\n".join(lines).replace("\r\n", "\n").replace("\n", "\r\n")
        path.write_bytes(text.encode("utf-8"))


def full_bg(s, color="Color(0.07, 0.09, 0.13, 0.94)"):
    s.add("Bg", "ColorRect", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, grow_horizontal=2, grow_vertical=2, color=color, mouse_filter=0)


def centered_panel(s, w, h, name="Panel"):
    s.add(name, "PanelContainer", ".", anchors_preset=8, anchor_left=0.5, anchor_top=0.5, anchor_right=0.5, anchor_bottom=0.5,
          offset_left=-w / 2, offset_top=-h / 2, offset_right=w / 2, offset_bottom=h / 2, grow_horizontal=2, grow_vertical=2)


def dialog_scene(name, w, h, build):
    s = Scene()
    s.add("Root", "Control", None)
    full_bg(s)
    centered_panel(s, w, h)
    v = s.add("VBox", "VBoxContainer", "Panel", separation=10)
    s.add("Title", "Label", "Panel/VBox", text=name, horizontal_alignment=1, **{"theme_override_font_sizes/font_size": 24})
    build(s, "Panel/VBox")
    return s


def button(s, parent, name, text, **props):
    return s.add(name, "Button", parent, text=text, custom_minimum_size="Vector2(0, 40)", **props)


def label(s, parent, name, text="", **props):
    return s.add(name, "Label", parent, text=text, **props)


def line_edit(s, parent, name, placeholder="", secret=False):
    props = {"placeholder_text": placeholder, "custom_minimum_size": "Vector2(0, 40)"}
    if secret:
        props["secret"] = True
    return s.add(name, "LineEdit", parent, **props)


def hbox(s, parent, name, expand=True, **props):
    p = dict(props)
    if expand:
        p["size_flags_vertical"] = 3
        p["size_flags_horizontal"] = 3
    return s.add(name, "HBoxContainer", parent, **p)


def ui_list(s, parent, name, min_h=220, min_w=0):
    return s.list_node(name, parent, min_height=min_h, min_width=min_w, script="1_list")


def build_item_scene(name, width, height, build):
    s = Scene()
    # Root is a full-rect-ish Control; UIList applies CustomMinimumSize at runtime.
    s.add("Root", "Control", None)
    full_bg(s, "Color(0.12, 0.16, 0.22, 0.95)")
    build(s, ".")
    return s


# ---------------- Dialogs ----------------

def gen_login():
    def build(s, p):
        line_edit(s, p, "E_Account", "账号（字母数字）")
        line_edit(s, p, "E_Password", "密码（字母数字）", secret=True)
        button(s, p, "E_Login", "登录")
        label(s, p, "E_Status", "", horizontal_alignment=1)
    dialog_scene("DlgLogin", 480, 380, build).write(UI_DLG / "DlgLogin.tscn")


def gen_server():
    def build(s, p):
        ui_list(s, p, "ELoopScrollList_server", 240)
        label(s, p, "E_Status", "", horizontal_alignment=1)
        button(s, p, "E_EnterGame", "进入游戏")
    dialog_scene("DlgServer", 760, 480, build).write(UI_DLG / "DlgServer.tscn")


def gen_roles():
    def build(s, p):
        ui_list(s, p, "E_Roles", 150)
        line_edit(s, p, "E_InputRoleName", "角色名")
        row = hbox(s, p, "Buttons", expand=False)
        button(s, row, "E_CreateRole", "创建角色")
        button(s, row, "E_DeletRole", "删除角色")
        button(s, row, "E_StartGame", "进入游戏")
        label(s, p, "E_Status", "", horizontal_alignment=1)
    dialog_scene("DlgRoles", 760, 520, build).write(UI_DLG / "DlgRoles.tscn")


def gen_lobby():
    def build(s, p):
        label(s, p, "Tip", "已进入大厅", horizontal_alignment=1)
        button(s, p, "E_EnterMap", "进入地图")
    dialog_scene("DlgLobby", 420, 240, build).write(UI_DLG / "DlgLobby.tscn")


def gen_main():
    s = Scene()
    s.add("Root", "Control", None, mouse_filter=2)
    top = s.add("Top", "PanelContainer", ".", anchors_preset=10, anchor_right=1.0, offset_bottom=64.0, grow_horizontal=2)
    row = s.add("HBox", "HBoxContainer", "Top", separation=18)
    label(s, "Top/HBox", "E_lv", "LV.1")
    label(s, "Top/HBox", "E_gold", "0")
    label(s, "Top/HBox", "E_exp", "0")
    label(s, "Top/HBox", "Brand", "ET Godot 4.8", horizontal_alignment=2, size_flags_horizontal=3)
    bottom = s.add("Bottom", "PanelContainer", ".", anchors_preset=12, anchor_top=1.0, anchor_right=1.0, anchor_bottom=1.0, offset_top=-96.0, grow_horizontal=2, grow_vertical=0)
    brow = s.add("HBox", "HBoxContainer", "Bottom", alignment=1, separation=10)
    for name, text in [("E_role", "角色"), ("E_bag", "背包"), ("E_forge", "打造"), ("E_task", "任务"),
                       ("E_adventure", "冒险"), ("E_rank", "排行"), ("E_chat", "聊天")]:
        s.add(name, "Button", "Bottom/HBox", text=text, custom_minimum_size="Vector2(110, 48)")
    s.add("Hint", "Label", ".", text="右键点击地面移动，T 键切换地图", anchors_preset=12, anchor_top=1.0, anchor_right=1.0, anchor_bottom=1.0,
          offset_top=-128.0, offset_bottom=-100.0, grow_horizontal=2, grow_vertical=0, horizontal_alignment=1)
    s.write(UI_DLG / "DlgMain.tscn")


def gen_bag():
    def build(s, p):
        top = hbox(s, p, "Tabs", expand=False)
        for name, text in [("E_Weapon", "武器"), ("E_Armor", "防具"), ("E_Ring", "戒指"), ("E_Prop", "道具")]:
            button(s, top, name, text)
        ui_list(s, p, "E_BagItems", 300)
        row = hbox(s, p, "Footer", expand=False)
        button(s, row, "E_Previious", "上一页")
        label(s, row, "E_Page", "1 / 1", horizontal_alignment=1, size_flags_horizontal=3)
        button(s, row, "E_Next", "下一页")
        button(s, p, "E_close", "关闭")
    dialog_scene("DlgBag", 900, 640, build).write(UI_DLG / "DlgBag.tscn")


def gen_forge():
    def build(s, p):
        row = hbox(s, p, "MaterialRow", expand=False)
        label(s, row, "Mat1Label", "铁:")
        label(s, row, "E_Mat1", "0")
        label(s, row, "Mat2Label", "皮毛:")
        label(s, row, "E_Mat2", "0")
        queues = hbox(s, p, "Queues", expand=False)
        for qname in ("ES_MakeQueue1", "ES_MakeQueue2"):
            q = s.add(qname, "PanelContainer", "Panel/VBox/Queues", custom_minimum_size="Vector2(0, 96)", size_flags_horizontal=3)
            qv = s.add("VBox", "VBoxContainer", f"Panel/VBox/Queues/{qname}", separation=4)
            s.add("E_EquipItem", "Label", f"Panel/VBox/Queues/{qname}/VBox", text="空")
            s.add("E_MakeTime", "ProgressBar", f"Panel/VBox/Queues/{qname}/VBox", min_value=0.0, max_value=1.0, step=0.001, value=0.0)
            s.add("E_LeftTime", "Label", f"Panel/VBox/Queues/{qname}/VBox", text="")
            s.add("E_Recive", "Button", f"Panel/VBox/Queues/{qname}/VBox", text="领取", custom_minimum_size="Vector2(0, 32)")
        ui_list(s, p, "E_Production", 260)
        button(s, p, "E_close", "关闭")
    dialog_scene("DlgForge", 920, 680, build).write(UI_DLG / "DlgForge.tscn")


def gen_task():
    def build(s, p):
        ui_list(s, p, "E_Tasks", 420)
        button(s, p, "E_close", "关闭")
    dialog_scene("DlgTask", 680, 600, build).write(UI_DLG / "DlgTask.tscn")


def gen_rank():
    def build(s, p):
        ui_list(s, p, "E_Rank", 440)
        button(s, p, "E_close", "关闭")
    dialog_scene("DlgRank", 600, 620, build).write(UI_DLG / "DlgRank.tscn")


def gen_chat():
    def build(s, p):
        ui_list(s, p, "E_Chat", 360)
        row = hbox(s, p, "InputRow", expand=False)
        line_edit(s, row, "E_Msg", "输入聊天内容")
        button(s, row, "E_Send", "发送")
        button(s, p, "E_close", "关闭")
    dialog_scene("DlgChat", 680, 640, build).write(UI_DLG / "DlgChat.tscn")


def gen_adventure():
    def build(s, p):
        ui_list(s, p, "E_Level", 420)
        button(s, p, "E_close", "关闭")
    dialog_scene("DlgAdventure", 680, 620, build).write(UI_DLG / "DlgAdventure.tscn")


def gen_roleinfo():
    def build(s, p):
        row = hbox(s, p, "Header", expand=False)
        label(s, row, "E_power", "战力值: 0", size_flags_horizontal=3)
        label(s, row, "E_attributePoint", "0")
        button(s, row, "E_UpLevel", "升级")
        content = hbox(s, p, "Content", expand=True)
        equip = s.add("Grid", "GridContainer", "Panel/VBox/Content", columns=2, size_flags_horizontal=3)
        for host in ("ES_EquipItem_Head", "ES_EquipItem_Clothes", "ES_EquipItem_Shoes", "ES_EquipItem_Ring", "ES_EquipItem_Weapon", "ES_EquipItem_Shield"):
            s.add(host, "HBoxContainer", "Panel/VBox/Content/Grid", size_flags_horizontal=3, separation=6)
            s.add("E_Icon", "Label", f"Panel/VBox/Content/Grid/{host}", text="空", size_flags_horizontal=3)
            s.add("E_Quality", "Button", f"Panel/VBox/Content/Grid/{host}", text="查看", custom_minimum_size="Vector2(64, 36)")
        attrs = s.add("AttrBox", "VBoxContainer", "Panel/VBox/Content", size_flags_horizontal=3)
        for host in ("ES_AttributeItem", "ES_AttributeItem1", "ES_AttributeItem2", "ES_AttributeItem3"):
            s.add(host, "HBoxContainer", "Panel/VBox/Content/AttrBox", size_flags_horizontal=3, separation=6)
            s.add("E_AttributeValue", "Label", f"Panel/VBox/Content/AttrBox/{host}", text="属性: 0", size_flags_horizontal=3)
            s.add("E_Add", "Button", f"Panel/VBox/Content/AttrBox/{host}", text="+", custom_minimum_size="Vector2(36, 36)")
        label(s, p, "AttrTitle", "详细属性")
        ui_list(s, p, "E_attrs", 150)
        button(s, p, "E_close", "关闭")
    dialog_scene("DlgRoleInfo", 920, 680, build).write(UI_DLG / "DlgRoleInfo.tscn")


def gen_itemprop():
    s = Scene()
    s.add("Root", "Control", None)
    full_bg(s, "Color(0.0, 0.0, 0.0, 0.45)")
    s.add("E_CloseMask", "Button", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, grow_horizontal=2, grow_vertical=2, flat=True)
    centered_panel(s, 640, 660)
    v = s.add("VBox", "VBoxContainer", "Panel", separation=8)
    s.add("Title", "Label", "Panel/VBox", text="物品详情", horizontal_alignment=1, **{"theme_override_font_sizes/font_size": 22})
    s.add("IconRow", "HBoxContainer", "Panel/VBox", separation=10)
    s.add("E_Icon", "Label", "Panel/VBox/IconRow", text="", custom_minimum_size="Vector2(120, 80)", horizontal_alignment=1, vertical_alignment=1)
    s.add("Info", "VBoxContainer", "Panel/VBox/IconRow", size_flags_horizontal=3)
    s.add("E_Name", "Label", "Panel/VBox/IconRow/Info", text="名称")
    s.add("E_Price", "Label", "Panel/VBox/IconRow/Info", text="售价: 0")
    s.add("E_Score", "Label", "Panel/VBox/IconRow/Info", text="")
    s.add("E_Des", "Label", "Panel/VBox", text="描述", autowrap_mode=3)
    s.add("AttrTitle", "Label", "Panel/VBox", text="属性")
    ui_list(s, "Panel/VBox", "E_Attrs", 180)
    row = s.add("Buttons", "HBoxContainer", "Panel/VBox", separation=10)
    for n, t in [("E_Equip", "装备"), ("E_UnEquip", "卸下"), ("E_Sell", "出售")]:
        s.add(n, "Button", "Panel/VBox/Buttons", text=t, custom_minimum_size="Vector2(120, 42)", size_flags_horizontal=3)
    s.write(UI_DLG / "DlgItemProp.tscn")


def gen_helper():
    def build(s, p):
        label(s, p, "E_Tip", "提示", horizontal_alignment=1, autowrap_mode=3)
    dialog_scene("DlgHelper", 460, 220, build).write(UI_DLG / "DlgHelper.tscn")


def gen_loading():
    def build(s, p):
        label(s, p, "Tip", "加载中…", horizontal_alignment=1)
        s.add("E_Progress", "ProgressBar", p, value=0.0, custom_minimum_size="Vector2(0, 24)")
    dialog_scene("DlgLoading", 380, 180, build).write(UI_DLG / "DlgLoading.tscn")


def gen_reddot():
    def build(s, p):
        button(s, p, "EButton_root", "Root")
        button(s, p, "EButton_Bag", "背包")
        row = hbox(s, p, "BagRow", expand=False)
        button(s, row, "EButton_BagNode1", "背包节点1")
        button(s, row, "EButton_BagNode2", "背包节点2")
        button(s, p, "EButton_Mail", "邮件")
        row2 = hbox(s, p, "MailRow", expand=False)
        button(s, row2, "EButton_MailNode1", "邮件节点1")
        button(s, row2, "EButton_MailNode2", "邮件节点2")
    dialog_scene("DlgRedDot", 600, 460, build).write(UI_DLG / "DlgRedDot.tscn")


# ---------------- Items ----------------

def gen_items():
    def server_item(s, p):
        s.add("EI_serverTest", "ColorRect", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, color="Color(0.2, 0.5, 0.5, 0.5)")
        s.add("EButton_select", "Button", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, text="")
        s.add("Toggle", "Label", "EButton_select", text="选择区服", horizontal_alignment=1, vertical_alignment=1, anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0)
        s.add("E_serverTestTip", "Label", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, text="区服", horizontal_alignment=1, vertical_alignment=0, mouse_filter=2)
    item = build_item_scene("Item_serverTest", 220, 96, server_item)
    item.write(UI_ITEMS / "Item_serverTest.tscn")

    def role_item(s, p):
        s.add("E_roleBg", "ColorRect", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, color="Color(0.3, 0.3, 0.3, 1)")
        s.add("E_select", "Button", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, text="")
        s.add("E_rolename", "Label", "E_select", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, text="角色", horizontal_alignment=1, vertical_alignment=1)
    item = build_item_scene("Item_role", 220, 96, role_item)
    item.write(UI_ITEMS / "Item_role.tscn")

    def bag_item(s, p):
        s.add("E_Select", "ColorRect", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, color="Color(0.17, 0.25, 0.36, 1)")
        s.add("E_Quality", "Button", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, text="", tooltip_text="查看物品")
        s.add("E_Icon", "Label", "E_Quality", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, text="", horizontal_alignment=1, vertical_alignment=1, autowrap_mode=3, mouse_filter=2)
    item = build_item_scene("Item_bagItem", 120, 112, bag_item)
    item.write(UI_ITEMS / "Item_bagItem.tscn")

    def level_item(s, p):
        s.add("Row", "HBoxContainer", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, separation=10)
        s.add("E_LevelName", "Label", "Row", text="关卡", size_flags_horizontal=3)
        s.add("E_LevelDes", "Label", "Row", text="Lv.1--Lv.9", size_flags_horizontal=3)
        s.add("E_Enter", "Button", "Row", text="前往", custom_minimum_size="Vector2(110, 40)")
    item = build_item_scene("Item_Level", 560, 78, level_item)
    item.write(UI_ITEMS / "Item_Level.tscn")

    def production_item(s, p):
        s.add("Row", "HBoxContainer", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, separation=10)
        s.add("E_Icon", "Label", "Row", text="装备", custom_minimum_size="Vector2(100, 60)", horizontal_alignment=1, vertical_alignment=1)
        s.add("Info", "VBoxContainer", "Row", size_flags_horizontal=3)
        s.add("E_Name", "Label", "Row/Info", text="名称")
        s.add("MatRow", "HBoxContainer", "Row/Info")
        s.add("Mat1Label", "Label", "Row/Info/MatRow", text="材料1: ")
        s.add("E_Mat1", "Label", "Row/Info/MatRow", text="")
        s.add("Mat2Label", "Label", "Row/Info/MatRow", text="  材料2: ")
        s.add("E_Mat2", "Label", "Row/Info/MatRow", text="")
        s.add("E_Make", "Button", "Row", text="打造", custom_minimum_size="Vector2(110, 44)")
    item = build_item_scene("Item_Production", 620, 90, production_item)
    item.write(UI_ITEMS / "Item_Production.tscn")

    def task_item(s, p):
        s.add("VBox", "VBoxContainer", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, separation=4)
        row = s.add("HBox", "HBoxContainer", "VBox")
        s.add("E_TaskName", "Label", "VBox/HBox", text="任务", size_flags_horizontal=3)
        s.add("E_Progress", "Label", "VBox/HBox", text="0/1")
        s.add("E_Reward", "Label", "VBox/HBox", text="0", size_flags_horizontal=3, horizontal_alignment=2)
        s.add("E_Des", "Label", "VBox", text="描述", autowrap_mode=3)
        s.add("E_Recive", "Button", "VBox", text="领取奖励", custom_minimum_size="Vector2(0, 36)")
    item = build_item_scene("Item_Task", 560, 110, task_item)
    item.write(UI_ITEMS / "Item_Task.tscn")

    def simple_item(s, p, name, child_name, label_text):
        s.add(child_name, "Label", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, text=label_text, vertical_alignment=1)
    item = build_item_scene("Item_attr", 400, 32, lambda s, p: simple_item(s, p, "Item_attr", "E_attrdes", "属性: 0"))
    item.write(UI_ITEMS / "Item_attr.tscn")
    item = build_item_scene("Item_propAttr", 380, 32, lambda s, p: simple_item(s, p, "Item_propAttr", "E_Des", "属性: 0"))
    item.write(UI_ITEMS / "Item_propAttr.tscn")

    def chat_item(s, p):
        s.add("Row", "HBoxContainer", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, separation=6)
        s.add("E_Name", "Label", "Row", text="玩家:")
        s.add("E_Content", "Label", "Row", text="消息", size_flags_horizontal=3, autowrap_mode=3)
    item = build_item_scene("Item_chat", 560, 44, chat_item)
    item.write(UI_ITEMS / "Item_chat.tscn")

    def rank_item(s, p):
        s.add("Row", "HBoxContainer", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, separation=12)
        s.add("E_RankOrder", "Label", "Row", text="1", custom_minimum_size="Vector2(40, 0)")
        s.add("E_Name", "Label", "Row", text="角色", size_flags_horizontal=3)
        s.add("E_Level", "Label", "Row", text="LV.1")
    item = build_item_scene("Item_rank", 480, 44, rank_item)
    item.write(UI_ITEMS / "Item_rank.tscn")

    def test_item(s, p):
        s.add("E_Test", "Label", ".", anchors_preset=15, anchor_right=1.0, anchor_bottom=1.0, text="Test")
    item = build_item_scene("Item_test", 120, 60, test_item)
    item.write(UI_ITEMS / "Item_test.tscn")


def gen_world():
    # Real map/unit scenes with primitives; art conversion can replace them without touching code.
    for name, ground_color in [("Map1", "Color(0.28, 0.42, 0.3, 1)"), ("Map2", "Color(0.36, 0.33, 0.42, 1)")]:
        text = f'''[gd_scene load_steps=4 format=3]

[sub_resource type="PlaneMesh" id="PlaneMesh_1"]
size = Vector2(60, 60)

[sub_resource type="StandardMaterial3D" id="Mat_1"]
albedo_color = {ground_color}

[sub_resource type="StandardMaterial3D" id="Mat_2"]
albedo_color = Color(0.18, 0.2, 0.26, 1)

[node name="{name}" type="Node3D"]

[node name="Ground" type="MeshInstance3D" parent="."]
mesh = SubResource("PlaneMesh_1")
surface_material_override/0 = SubResource("Mat_1")

[node name="Block1" type="MeshInstance3D" parent="."]
transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 8, 1.5, 8)
mesh = SubResource("PlaneMesh_1")
surface_material_override/0 = SubResource("Mat_2")

[node name="MainCamera" type="Camera3D" parent="."]
position = Vector3(0, 16, 16)
rotation = Vector3(-0.7853982, 0, 0)
current = true

[node name="Sun" type="DirectionalLight3D" parent="."]
rotation_degrees = Vector3(-55, -35, 0)
shadow_enabled = true
'''
        (SCENES / f"{name}.tscn").parent.mkdir(parents=True, exist_ok=True)
        (SCENES / f"{name}.tscn").write_bytes(text.replace("\n", "\r\n").encode("utf-8"))

    unit_text = '''[gd_scene load_steps=4 format=3]

[sub_resource type="CapsuleMesh" id="CapsuleMesh_1"]
radius = 0.45
height = 1.8

[sub_resource type="StandardMaterial3D" id="Mat_1"]
albedo_color = Color(0.24, 0.56, 0.95, 1)

[node name="Unit" type="Node3D"]

[node name="Body" type="MeshInstance3D" parent="."]
transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0.9, 0)
mesh = SubResource("CapsuleMesh_1")
surface_material_override/0 = SubResource("Mat_1")
'''
    (UNITS / "Unit.tscn").parent.mkdir(parents=True, exist_ok=True)
    (UNITS / "Unit.tscn").write_bytes(unit_text.replace("\n", "\r\n").encode("utf-8"))


def main():
    gen_login()
    gen_server()
    gen_roles()
    gen_lobby()
    gen_main()
    gen_bag()
    gen_forge()
    gen_task()
    gen_rank()
    gen_chat()
    gen_adventure()
    gen_roleinfo()
    gen_itemprop()
    gen_helper()
    gen_loading()
    gen_reddot()
    gen_items()
    gen_world()
    print("generated UI and world scenes")


if __name__ == "__main__":
    main()
