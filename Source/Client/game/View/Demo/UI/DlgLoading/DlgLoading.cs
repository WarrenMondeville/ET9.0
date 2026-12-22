using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgLoading :Entity,IAwake,IUILogic
	{

		public DlgLoadingViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgLoadingViewComponent>();} 

		 

		public void RegisterUIEvent()
		{

		}

		public void ShowWindow(Entity contextData = null)
		{
		}
	}
}
