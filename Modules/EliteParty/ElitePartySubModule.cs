using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.EliteParty.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.EliteParty
{
	// Token: 0x02000229 RID: 553
	public class ElitePartySubModule : ModuleBase
	{
		// Token: 0x0600121B RID: 4635 RVA: 0x000AF365 File Offset: 0x000AD565
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x000AF368 File Offset: 0x000AD568
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			TKLog.Instance.Debug("ElitePartySubModule InitializeGameStarter");
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new ElitePartyCoreBehavior());
			}
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x000AF3AC File Offset: 0x000AD5AC
		public override void OnNewGameCreated(Game game, object initializerObject)
		{
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x000AF3AF File Offset: 0x000AD5AF
		public override void OnAfterGameInitializationFinished(Game game, object initializerObject)
		{
		}

		// Token: 0x04000823 RID: 2083
		public static readonly string ModuleName = "EliteParty";
	}
}
