using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.History.MissionBehaviors;

namespace YiGu.ThreeKingdoms.Modules.HistoryKingdoms
{
	// Token: 0x02000216 RID: 534
	public class HistoryKingdomsSubModule : ModuleBase
	{
		// Token: 0x060011A4 RID: 4516 RVA: 0x000A9B28 File Offset: 0x000A7D28
		public override void InitializeGameStarter(Game game, IGameStarter gameStarter)
		{
			CampaignGameStarter campaignGameStarter = gameStarter as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new HistoryKingdomsBehavior());
				campaignGameStarter.AddBehavior(new TkRebellionsCampaignBehavior());
			}
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x000A9B60 File Offset: 0x000A7D60
		public override void OnAfterGameInitializationFinished(Game game, object gameStarterObject)
		{
			base.OnAfterGameInitializationFinished(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				Campaign.Current.CampaignBehaviorManager.RemoveBehavior<RebellionsCampaignBehavior>();
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x000A9B98 File Offset: 0x000A7D98
		public override IEnumerable<MissionBehavior> MissionBehaviors
		{
			get
			{
				return new List<MissionBehavior>
				{
					new NpcWuJiangMissionLogic(),
					new ResponsiveSoldiersMBehavior()
				};
			}
		}
	}
}
