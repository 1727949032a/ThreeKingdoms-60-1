using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.KingdomHeroAndClanSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.KingdomHeroAndClanSystem
{
	// Token: 0x020001E5 RID: 485
	public class KingdomHeroAndClanSystemSubModule : ModuleBase
	{
		// Token: 0x06000F7A RID: 3962 RVA: 0x00093152 File Offset: 0x00091352
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00093158 File Offset: 0x00091358
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			if (campaignGameStarter != null)
			{
				campaignGameStarter.AddBehavior(new KingdomHeroAndClanSystemBehavior());
			}
		}
	}
}
