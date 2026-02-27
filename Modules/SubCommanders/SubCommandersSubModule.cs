using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.SubCommanders
{
	// Token: 0x020000B3 RID: 179
	public class SubCommandersSubModule : ModuleBase
	{
		// Token: 0x060003DE RID: 990 RVA: 0x0003CCA1 File Offset: 0x0003AEA1
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0003CCA4 File Offset: 0x0003AEA4
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			if (campaignGameStarter != null)
			{
				campaignGameStarter.AddBehavior(new SubCommandersCampaignBehavior());
			}
		}
	}
}
