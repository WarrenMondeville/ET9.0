namespace ET.Client
{
	[ComponentOf(typeof(UIBaseWindow))]
	public  class DlgHelper :Entity,IAwake,IUILogic
	{

		public DlgHelperViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgHelperViewComponent>();} 

		 

	}
}
