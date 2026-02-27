using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.KingdomDecisionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.KingdomDecisionSystem
{
	// Token: 0x020001E9 RID: 489
	public class KingdomDecisionSubModule : ModuleBase
	{
		// Token: 0x06000F8F RID: 3983 RVA: 0x00099CE5 File Offset: 0x00097EE5
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00099CE8 File Offset: 0x00097EE8
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			TKLog.Instance.Debug("KingdomDecisionSubModule InitializeGameStarter");
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new ThreeKingdomsDecisionProposalBehavior());
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x00099D2C File Offset: 0x00097F2C
		public override void OnAfterGameInitializationFinished(Game game, object gameStarterObject)
		{
			base.OnAfterGameInitializationFinished(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				Campaign.Current.CampaignBehaviorManager.RemoveBehavior<KingdomDecisionProposalBehavior>();
			}
		}

		// Token: 0x04000737 RID: 1847
		public static readonly string ModuleName = "KingdomDecisionSystem";
	}
}
