using System;
using SandBox.View.Map;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.ScreenSystem;

namespace YiGu.ThreeKingdoms.Modules.Popup.Map
{
	// Token: 0x020000EB RID: 235
	public class GauntletMapPopupView : MapView
	{
		// Token: 0x060005D7 RID: 1495 RVA: 0x00049BB9 File Offset: 0x00047DB9
		public GauntletMapPopupView()
		{
			this.CreateLayout();
			MapScreen.Instance.AddLayer(base.Layer);
			ScreenManager.TrySetFocus(base.Layer);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00049BE8 File Offset: 0x00047DE8
		protected override void CreateLayout()
		{
			base.CreateLayout();
			base.Layer = new GauntletLayer(10000, "GauntletLayer", false);
			GameNotificationVM gameNotificationVM = new GameNotificationVM();
			(base.Layer as GauntletLayer).LoadMovie("MapPopupView", null);
			bool flag = base.MapScreen != null;
			if (flag)
			{
				base.MapScreen.AddLayer(base.Layer);
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00049C52 File Offset: 0x00047E52
		public void CloseUi()
		{
			MapScreen.Instance.RemoveLayer(base.Layer);
		}
	}
}
