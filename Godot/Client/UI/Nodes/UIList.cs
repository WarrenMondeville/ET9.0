using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    /// <summary>
    /// Godot 版列表容器：按 count 重建 item 并回调刷新，替代 Unity 的 LoopScrollRect 绑定。
    /// 在窗口 RegisterUIEvent 中先 Configure，再 AddItemRefreshListener，最后在 ShowWindow 中 SetVisible(true, count)。
    /// </summary>
    public partial class UIList : ScrollContainer
    {
        private string itemScenePath = "";
        private bool horizontal;
        private int columns;
        private float itemWidth;
        private float itemHeight;
        private Container container;
        private Action<Control, int> refreshListener;
        private PackedScene itemScene;
        private int totalCount;

        public int TotalCount => this.totalCount;

        public void Configure(string path, bool isHorizontal = false, int gridColumns = 0, float minWidth = 0, float minHeight = 0)
        {
            this.itemScenePath = path;
            this.horizontal = isHorizontal;
            this.columns = gridColumns;
            this.itemWidth = minWidth;
            this.itemHeight = minHeight;
            this.itemScene = null;
            this.EnsureContainer();
        }

        public void AddItemRefreshListener(Action<Control, int> listener)
        {
            this.refreshListener = listener;
        }

        public void SetVisible(bool visible, int count)
        {
            this.Visible = visible;
            this.totalCount = count;
            this.RefillCells();
        }

        public void RefillCells()
        {
            this.EnsureContainer();
            if (this.container == null)
            {
                return;
            }

            foreach (Node child in this.container.GetChildren())
            {
                this.container.RemoveChild(child);
                child.QueueFree();
            }

            if (!this.Visible || this.totalCount <= 0)
            {
                return;
            }

            if (this.itemScene == null && !string.IsNullOrEmpty(this.itemScenePath) && ResourceLoader.Exists(this.itemScenePath))
            {
                this.itemScene = GD.Load<PackedScene>(this.itemScenePath);
            }

            for (int i = 0; i < this.totalCount; i++)
            {
                Control item;
                if (this.itemScene != null)
                {
                    item = this.itemScene.Instantiate<Control>();
                }
                else
                {
                    item = new Label { Text = $"[missing item: {this.itemScenePath}]" };
                }
                if (item == null)
                {
                    Log.Error($"UIList item scene invalid: {this.itemScenePath}");
                    continue;
                }
                if (this.itemWidth > 0 || this.itemHeight > 0)
                {
                    item.CustomMinimumSize = new Vector2(this.itemWidth, this.itemHeight);
                }
                this.container.AddChild(item);
                this.refreshListener?.Invoke(item, i);
            }
        }

        private void EnsureContainer()
        {
            if (this.container != null && GodotObject.IsInstanceValid(this.container))
            {
                return;
            }

            Container next;
            if (this.columns > 0)
            {
                next = new GridContainer { Columns = this.columns };
            }
            else if (this.horizontal)
            {
                next = new HBoxContainer();
            }
            else
            {
                next = new VBoxContainer();
            }
            next.Name = "Container";
            next.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            next.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
            this.AddChild(next);
            this.container = next;
        }
    }
}
