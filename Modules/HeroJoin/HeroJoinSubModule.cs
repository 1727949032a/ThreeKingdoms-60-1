using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.HeroJoin.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.HeroJoin
{
	// Token: 0x0200021B RID: 539
	public class HeroJoinSubModule : ModuleBase
	{
		// Token: 0x060011D4 RID: 4564 RVA: 0x000AD293 File Offset: 0x000AB493
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x000AD298 File Offset: 0x000AB498
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			if (campaignGameStarter != null)
			{
				campaignGameStarter.AddBehavior(new RecruitHeroBehavior());
			}
		}
	}
}
