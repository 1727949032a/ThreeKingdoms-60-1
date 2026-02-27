using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.BaigongForgingRecordSystem
{
	// Token: 0x02000290 RID: 656
	public class BaigongForgingRecordSystemSubModule : ModuleBase
	{
		// Token: 0x06001518 RID: 5400 RVA: 0x000C512C File Offset: 0x000C332C
		public override void InitializeGameStarter(Game game, IGameStarter gameStarter)
		{
			CampaignGameStarter campaignGameStarter = gameStarter as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new BaigongForgingRecordBehavior());
			}
		}
	}
}
