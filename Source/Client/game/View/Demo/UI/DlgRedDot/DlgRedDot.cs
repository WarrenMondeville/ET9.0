using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgRedDot :Entity,IAwake,IUILogic
	{

		public DlgRedDotViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgRedDotViewComponent>();}

		public int RedDotBagCount1 = 0;
		public int RedDotBagCount2 = 0;
		public int RedDotMailCount1 = 0;
		public int RedDotMailCount2 = 0;

		public void RegisterUIEvent()
		{


		}

		public void ShowWindow(Entity contextData = null)
		{

		}

		public void OnBagNode1ClickHandler()
		{
			this.RedDotBagCount1 += 1;

		}

		public void OnBagNode2ClickHandler()
		{
			this.RedDotBagCount2 += 1;

		}

		public void OnMailNode1ClickHandler()
		{
			this.RedDotMailCount1 += 1;

		}

		public void OnMailNode2ClickHandler()
		{
			this.RedDotMailCount2 += 1;

		}
	}
}
