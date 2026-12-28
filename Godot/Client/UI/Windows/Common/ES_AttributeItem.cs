using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class ES_AttributeItem : Entity, IAwake<Control>, IDestroy
    {
        private Control root;

        public void Awake(Control control)
        {
            this.root = control;
        }

        public void Destroy()
        {
            this.root = null;
        }

        public void Refresh(string numericValue)
        {
            this.root?.Find<Label>("E_AttributeValue")?.SetText(numericValue);
        }

        public void RegisterEvent(int numericType)
        {
            this.root?.Find<BaseButton>("E_Add")?.AddListenerAsync(() => this.RequestAddAttribute(numericType));
        }

        private async UniTask RequestAddAttribute(int numericType)
        {
            try
            {
                int errorCode = await NumericHelper.RequestAddAttributePoint(this.Root(), numericType);
                if (errorCode == ErrorCode.ERR_Success)
                {
                    Log.Debug("加点成功");
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
            await UniTask.CompletedTask;
        }
    }
}
