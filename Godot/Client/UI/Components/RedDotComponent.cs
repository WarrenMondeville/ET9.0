using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public sealed class RedDotViewHandle
    {
        public Control Host;
        public Control Target;
        public Control Overlay;
        public ColorRect Box;
        public Label CountLabel;
        public bool ShowNum;
        public bool IsActive;

        public void Show(Control target, bool showNum)
        {
            if (this.Overlay == null || !GodotObject.IsInstanceValid(this.Overlay))
            {
                this.CreateOverlay(target, showNum);
            }
            this.IsActive = true;
            this.Overlay.Visible = true;
        }

        public void Hide()
        {
            this.IsActive = false;
            if (this.Overlay != null && GodotObject.IsInstanceValid(this.Overlay))
            {
                this.Overlay.Visible = false;
            }
            if (this.Target != null && GodotObject.IsInstanceValid(this.Target))
            {
                this.Target.Visible = true;
            }
        }

        public void RefreshCount(int count)
        {
            if (this.CountLabel == null || !GodotObject.IsInstanceValid(this.CountLabel))
            {
                return;
            }
            this.CountLabel.Text = count <= 0 ? "" : count.ToString();
        }

        private void CreateOverlay(Control target, bool showNum)
        {
            this.Target = target;
            this.ShowNum = showNum;
            Control overlay = new Control
            {
                Name = "RedDotOverlay",
                MouseFilter = Control.MouseFilterEnum.Ignore,
                CustomMinimumSize = new Vector2(18, 18),
            };
            this.Overlay = overlay;
            target.AddChild(overlay);
            overlay.SetAnchorsPreset(Control.LayoutPreset.TopRight);
            overlay.OffsetLeft = -18;
            overlay.OffsetTop = 0;
            overlay.OffsetRight = 0;
            overlay.OffsetBottom = 18;

            ColorRect box = new ColorRect
            {
                Color = new Color(0.92f, 0.2f, 0.2f, 1f),
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            box.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            overlay.AddChild(box);
            this.Box = box;

            Label label = new Label
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Modulate = new Color(1, 1, 1, 1),
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            label.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            overlay.AddChild(label);
            this.CountLabel = label;
            overlay.Visible = false;
        }
    }

    public partial class RedDotComponent : Entity, IAwake, IDestroy
    {
        public Dictionary<string, ListComponent<string>> RedDotNodeParentsDict = new Dictionary<string, ListComponent<string>>();
        public HashSet<string> RedDotNodeNeedShowSet = new HashSet<string>();
        public Dictionary<string, int> RetainViewCount = new Dictionary<string, int>();
        public Dictionary<string, string> ToParentDict = new Dictionary<string, string>();
        public Dictionary<string, int> RedDotNodeRetainCount = new Dictionary<string, int>();
        public Dictionary<string, RedDotViewHandle> RedDotViews = new Dictionary<string, RedDotViewHandle>();

        public void Awake()
        {
        }

        public void Destroy()
        {
            foreach (var list in this.RedDotNodeParentsDict.Values)
            {
                list.Dispose();
            }
            this.RedDotNodeParentsDict.Clear();
            this.ToParentDict.Clear();
            this.RedDotNodeRetainCount.Clear();
            this.RedDotViews.Clear();
            this.RedDotNodeNeedShowSet.Clear();
            this.RetainViewCount.Clear();
        }

        public void AddRedDotNode(string parent, string target, bool isNeedShowNum)
        {
            if (string.IsNullOrEmpty(target) || string.IsNullOrEmpty(parent))
            {
                Log.Error("red dot target/parent is null");
                return;
            }
            if (this.ToParentDict.ContainsKey(target))
            {
                Log.Error($"{target} is already exist!");
                return;
            }

            this.ToParentDict.Add(target, parent);
            if (!this.RedDotNodeRetainCount.ContainsKey(target))
            {
                this.RedDotNodeRetainCount.Add(target, 0);
            }
            if (!this.RedDotNodeNeedShowSet.Contains(parent) && isNeedShowNum)
            {
                this.RedDotNodeNeedShowSet.Add(parent);
            }
            if (!this.RetainViewCount.ContainsKey(target))
            {
                this.RetainViewCount.Add(target, 0);
            }
            if (!this.RedDotNodeRetainCount.ContainsKey(parent))
            {
                this.RedDotNodeRetainCount.Add(parent, 0);
            }

            if (this.RedDotNodeParentsDict.TryGetValue(parent, out ListComponent<string> list))
            {
                list.Add(target);
                return;
            }
            ListComponent<string> listComponent = ListComponent<string>.Create();
            listComponent.Add(target);
            this.RedDotNodeParentsDict.Add(parent, listComponent);
        }

        public void RemoveRedDotNode(string target)
        {
            if (!this.ToParentDict.TryGetValue(target, out string parent))
            {
                return;
            }
            if (!this.IsLeafNode(target))
            {
                Log.Error("can not remove parent node!");
                return;
            }
            this.UpdateLogicNodeRetainCount(target, false);
            this.ToParentDict.Remove(target);
            if (!string.IsNullOrEmpty(parent) && this.RedDotNodeParentsDict.TryGetValue(parent, out ListComponent<string> list))
            {
                list.Remove(target);
                if (list.Count <= 0)
                {
                    list.Dispose();
                    this.RedDotNodeParentsDict.Remove(parent);
                    this.RedDotNodeNeedShowSet.Remove(parent);
                }
            }
            this.RedDotNodeRetainCount.Remove(target);
        }

        public void AddRedDotView(string target, Control host, bool showNum = false)
        {
            if (!this.RedDotNodeRetainCount.TryGetValue(target, out int retainCount))
            {
                Log.Error("redDot Node never added :" + target);
                return;
            }
            RedDotViewHandle handle = new RedDotViewHandle { Host = host, ShowNum = showNum };
            this.RedDotViews[target] = handle;
            if (retainCount > 0)
            {
                handle.Show(host, showNum);
            }
        }

        public void RemoveRedDotView(string target)
        {
            if (this.RedDotViews.TryGetValue(target, out RedDotViewHandle handle))
            {
                this.RedDotViews.Remove(target);
                if (handle.IsActive)
                {
                    handle.Hide();
                }
                if (handle.Overlay != null && GodotObject.IsInstanceValid(handle.Overlay))
                {
                    handle.Overlay.QueueFree();
                }
            }
        }

        public bool IsLeafNode(string target)
        {
            return !this.RedDotNodeParentsDict.ContainsKey(target);
        }

        public bool HideRedDotNode(string target)
        {
            if (!this.IsLeafNode(target))
            {
                Log.Error("can not hide parent node!" + target);
                return false;
            }
            this.UpdateLogicNodeRetainCount(target, false);
            return true;
        }

        public bool ShowRedDotNode(string target)
        {
            if (!this.IsLeafNode(target))
            {
                Log.Error("can not show parent node : " + target);
                return false;
            }
            this.UpdateLogicNodeRetainCount(target);
            return true;
        }

        private void UpdateLogicNodeRetainCount(string target, bool isRaiseRetainCount = true)
        {
            if (!this.RedDotNodeRetainCount.ContainsKey(target) || !this.IsLeafNode(target))
            {
                Log.Error($"redDot logic node {target} is not exist or not leaf");
                return;
            }

            if (isRaiseRetainCount)
            {
                if (this.RedDotNodeRetainCount[target] == 1)
                {
                    return;
                }
                this.RedDotNodeRetainCount[target] = 1;
            }
            else
            {
                if (this.RedDotNodeRetainCount[target] != 1)
                {
                    return;
                }
                this.RedDotNodeRetainCount[target] = 0;
            }

            if (this.RedDotViews.TryGetValue(target, out RedDotViewHandle handle))
            {
                if (isRaiseRetainCount)
                {
                    handle.Show(handle.Host, handle.ShowNum);
                }
                else
                {
                    handle.Hide();
                }
            }

            bool isParentExist = this.ToParentDict.TryGetValue(target, out string parent);
            while (isParentExist)
            {
                if (!this.RedDotNodeRetainCount.ContainsKey(parent))
                {
                    break;
                }
                this.RedDotNodeRetainCount[parent] += isRaiseRetainCount ? 1 : -1;
                if (this.RedDotNodeRetainCount[parent] >= 1 && isRaiseRetainCount)
                {
                    if (this.RedDotViews.TryGetValue(parent, out handle) && !handle.IsActive)
                    {
                        handle.Show(handle.Host, handle.ShowNum);
                    }
                }
                else if (this.RedDotNodeRetainCount[parent] == 0 && !isRaiseRetainCount)
                {
                    if (this.RedDotViews.TryGetValue(parent, out handle))
                    {
                        handle.Hide();
                    }
                }
                isParentExist = this.ToParentDict.TryGetValue(parent, out parent);
            }
        }

        public void RefreshRedDotViewCount(string target, int count)
        {
            if (!this.IsLeafNode(target))
            {
                Log.Error("can not refresh parent node view count");
                return;
            }
            this.RedDotViews.TryGetValue(target, out RedDotViewHandle handle);
            this.RetainViewCount[target] = count;
            if (this.RedDotNodeNeedShowSet.Contains(target) && handle != null)
            {
                handle.RefreshCount(count);
            }

            bool isParentExist = this.ToParentDict.TryGetValue(target, out string parent);
            while (isParentExist)
            {
                int viewCount = 0;
                if (this.RedDotNodeParentsDict.TryGetValue(parent, out ListComponent<string> children))
                {
                    foreach (string childNode in children)
                    {
                        viewCount += this.RetainViewCount.TryGetValue(childNode, out int childCount) ? childCount : 0;
                    }
                }
                this.RetainViewCount[parent] = viewCount;
                if (this.RedDotViews.TryGetValue(parent, out handle) && this.RedDotNodeNeedShowSet.Contains(parent))
                {
                    handle.RefreshCount(viewCount);
                }
                isParentExist = this.ToParentDict.TryGetValue(parent, out parent);
            }
        }
    }

    public static class RedDotHelper
    {
        public static void AddRedDotNode(Scene zoneScene, string parent, string target, bool isNeedShowNum)
        {
            RedDotComponent redDot = zoneScene.GetComponent<RedDotComponent>();
            redDot?.AddRedDotNode(parent, target, isNeedShowNum);
        }

        public static void RemoveRedDotNode(Scene zoneScene, string target, bool isRemoveView = true)
        {
            RedDotComponent redDot = zoneScene.GetComponent<RedDotComponent>();
            if (redDot == null)
            {
                return;
            }
            redDot.RemoveRedDotNode(target);
            if (isRemoveView)
            {
                redDot.RemoveRedDotView(target);
            }
        }

        public static void AddRedDotNodeView(Scene zoneScene, string target, Control host, bool showNum = false)
        {
            RedDotComponent redDot = zoneScene.GetComponent<RedDotComponent>();
            redDot?.AddRedDotView(target, host, showNum);
        }

        public static void RemoveRedDotView(Scene zoneScene, string target)
        {
            zoneScene?.GetComponent<RedDotComponent>()?.RemoveRedDotView(target);
        }

        public static bool HideRedDotNode(Scene zoneScene, string target)
        {
            RedDotComponent redDot = zoneScene.GetComponent<RedDotComponent>();
            return redDot != null && redDot.HideRedDotNode(target);
        }

        public static bool ShowRedDotNode(Scene zoneScene, string target)
        {
            RedDotComponent redDot = zoneScene.GetComponent<RedDotComponent>();
            return redDot != null && redDot.ShowRedDotNode(target);
        }

        public static bool IsLogicAlreadyShow(Scene zoneScene, string target)
        {
            RedDotComponent redDot = zoneScene?.GetComponent<RedDotComponent>();
            return redDot != null && redDot.RedDotNodeRetainCount.TryGetValue(target, out int retain) && retain >= 1;
        }

        public static void RefreshRedDotViewCount(Scene zoneScene, string target, int count)
        {
            zoneScene?.GetComponent<RedDotComponent>()?.RefreshRedDotViewCount(target, count);
        }
    }
}
