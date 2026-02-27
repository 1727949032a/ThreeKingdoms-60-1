using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x02000051 RID: 81
	public class TournamentMarriageSubModule : ModuleBase
	{
		// Token: 0x0600019A RID: 410 RVA: 0x0001547D File Offset: 0x0001367D
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00015480 File Offset: 0x00013680
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			if (campaignGameStarter != null)
			{
				campaignGameStarter.AddBehavior(new TournamentMarriageCampaignBehavior());
			}
		}
	}
}
