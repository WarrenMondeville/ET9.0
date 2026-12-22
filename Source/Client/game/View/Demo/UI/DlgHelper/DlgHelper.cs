using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgHelper :Entity,IAwake,IUILogic
	{

		public DlgHelperViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgHelperViewComponent>();} 

		 

		public void RegisterUIEvent()
		{

		}

		public void ShowWindow(Entity contextData = null)
		{
		}
	}
}
