using Cysharp.Threading.Tasks;
using System;
using Godot;

namespace Lemon.Client
{
    public static class UIHelper
    {
        public static T Find<T>(this Node root, string name) where T : Node
        {
            if (root == null)
            {
                return null;
            }
            return root.FindChild(name, true, false) as T;
        }

        public static Control FindControl(this Node root, string name)
        {
            return root.Find<Control>(name);
        }

        public static void SetText(this Label label, string content)
        {
            if (label == null)
            {
                return;
            }
            label.Text = content ?? "";
        }

        public static void SetText(this BaseButton button, string content)
        {
            if (button is Button textButton)
            {
                textButton.Text = content ?? "";
            }
        }

        public static void SetText(this RichTextLabel label, string content)
        {
            if (label == null)
            {
                return;
            }
            label.Text = content ?? "";
        }

        public static void SetVisible(this CanvasItem item, bool visible)
        {
            if (item == null)
            {
                return;
            }
            item.Visible = visible;
        }

        public static void AddListener(this BaseButton button, Action action)
        {
            if (button == null)
            {
                return;
            }
            button.Pressed += () => action();
        }

        public static void AddListenerWithId(this BaseButton button, Action<int> action, int id)
        {
            button.AddListener(() => action(id));
        }

        public static void AddListenerWithId(this BaseButton button, Action<long> action, long id)
        {
            button.AddListener(() => action(id));
        }

        public static void AddListenerWithParam<T>(this BaseButton button, Action<T> action, T param)
        {
            button.AddListener(() => action(param));
        }

        public static void AddListenerAsync(this BaseButton button, Func<UniTask> action)
        {
            if (button == null)
            {
                return;
            }
            button.Pressed += () =>
            {
                if (UIEventNode.Instance != null && UIEventNode.Instance.IsClicked)
                {
                    return;
                }
                RunClickAsync(action).Forget();
            };
        }

        private static async UniTask RunClickAsync(Func<UniTask> action)
        {
            UIEventNode.Instance?.SetUIClicked(true);
            try
            {
                await action();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
            UIEventNode.Instance?.SetUIClicked(false);
        }

        public static void RegisterCloseEvent<T>(this Entity self, BaseButton closeButton) where T : Entity, IUILogic
        {
            if (closeButton == null)
            {
                return;
            }
            closeButton.AddListener(() =>
            {
                self.Root().GetNode<UINode>().HideWindow(self.GetParent<UIBaseWindow>().WindowID);
            });
        }

        public static void RemoveUIScrollItems<K, T>(this K self, System.Collections.Generic.Dictionary<int, T> dictionary)
            where K : Entity, IUILogic where T : Entity, IUIScrollItem
        {
            if (dictionary == null)
            {
                return;
            }
            foreach (var item in dictionary)
            {
                item.Value.Dispose();
            }
            dictionary.Clear();
        }

        public static ToggleButtonState SetPressed(this BaseButton button, bool pressed)
        {
            if (button == null)
            {
                return new ToggleButtonState(null);
            }
            button.ButtonPressed = pressed;
            return new ToggleButtonState(button);
        }

        public struct ToggleButtonState
        {
            public readonly BaseButton Button;

            public ToggleButtonState(BaseButton button)
            {
                this.Button = button;
            }
        }
    }
}
