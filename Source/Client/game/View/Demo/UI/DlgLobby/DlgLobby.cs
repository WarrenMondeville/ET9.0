using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgLobby :Entity,IAwake,IDestroy,IUILogic
	{

		public DlgLobbyViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgLobbyViewComponent>();}

	

		public void RegisterUIEvent()
		{
		  this.View.E_EnterMapButton.AddListener(()=>
		  {
			  this.OnEnterMapClickHandler().NoContext();
		  });

		}

		public void ShowWindow(Entity contextData = null)
		{

		}

		public async ETTask OnEnterMapClickHandler()
		{
			await EnterMapHelper.EnterMapAsync(this.Root());
		}
	}
}
