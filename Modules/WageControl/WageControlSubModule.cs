using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.WageControl.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.WageControl
{
	// Token: 0x02000045 RID: 69
	public class WageControlSubModule : ModuleBase
	{
		// Token: 0x060000EF RID: 239 RVA: 0x000119C5 File Offset: 0x0000FBC5
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000119C8 File Offset: 0x0000FBC8
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			TKLog.Instance.Debug("WageControlSubModule InitializeGameStarter");
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new MobilePartyAiBehavior());
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00011A0C File Offset: 0x0000FC0C
		public override void OnAfterGameInitializationFinished(Game game, object gameStarterObject)
		{
			base.OnAfterGameInitializationFinished(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
			}
		}
	}
}
