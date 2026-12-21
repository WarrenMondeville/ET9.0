using System;

namespace ET.Client
{
    public static class ES_AttributeItemSystem
    {
        public static void Refresh(this ES_AttributeItem self, string numbericValue)
        {
            self.E_AttributeValueText.text = numbericValue;
        }
        
        public static void RegisterEvent(this ES_AttributeItem self, int numbericType)
        {
            self.E_AddButton.AddListenerAsync(() => { return self.RequestAddAttribute(numbericType); });
        }

        private static async ETTask RequestAddAttribute(this ES_AttributeItem self, int numbericType)
        {
            try
            {
                int errorCode = await NumericHelper.RequestAddAttributePoint(self.Root(),numbericType);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    return;
                }
                Log.Debug("加点成功");
                //self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgRoleInfo>()?.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }

            await ETTask.CompletedTask;
        }
    }
}