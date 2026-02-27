using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.model;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem
{
	// Token: 0x02000087 RID: 135
	public class ThreeKingdomsCountrySystemSubModule : ModuleBase
	{
		// Token: 0x060002DD RID: 733 RVA: 0x00029D63 File Offset: 0x00027F63
		public override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00029D6D File Offset: 0x00027F6D
		public override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00029D7C File Offset: 0x00027F7C
		public override void InitializeGameStarter(Game game, IGameStarter gameStarter)
		{
			base.InitializeGameStarter(game, gameStarter);
			CampaignGameStarter campaignGameStarter = gameStarter as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddModel(new CustomDefaultTargetScoreCalculatingModel());
				campaignGameStarter.AddBehavior(new ThreeKingdomsCountrySystemBehavior());
				campaignGameStarter.AddBehavior(new KingdomsScoreBehavior());
			}
		}
	}
}
