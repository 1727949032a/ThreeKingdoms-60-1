using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.Bank
{
	// Token: 0x0200028D RID: 653
	public class BankSubModule : ModuleBase
	{
		// Token: 0x0600150C RID: 5388 RVA: 0x000C4160 File Offset: 0x000C2360
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x000C4164 File Offset: 0x000C2364
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			if (campaignGameStarter != null)
			{
				campaignGameStarter.AddBehavior(new BankCampaignBehavior());
			}
		}
	}
}
