namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgLoading :Entity,IAwake,IUILogic
	{

		public DlgLoadingViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgLoadingViewComponent>();} 

		 

	}
}
