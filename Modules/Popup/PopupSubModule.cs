using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.Popup.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.Popup
{
	// Token: 0x020000E0 RID: 224
	public class PopupSubModule : ModuleBase
	{
		// Token: 0x0600052A RID: 1322 RVA: 0x000474B0 File Offset: 0x000456B0
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000474B4 File Offset: 0x000456B4
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				this.AddBehaviors(campaignGameStarter);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000474DB File Offset: 0x000456DB
		private void AddBehaviors(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddBehavior(new PopupTesterBehavior());
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000474EA File Offset: 0x000456EA
		public override void OnBeforeInitialModuleScreenSetAsRoot()
		{
		}

		// Token: 0x04000270 RID: 624
		public static readonly string ModuleName = "Popup";
	}
}
