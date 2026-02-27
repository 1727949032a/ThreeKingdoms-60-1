using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.Bodyguard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.BodyGuard.MissionLogics;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard
{
	// Token: 0x0200026C RID: 620
	public class BodyGuardSubModule : ModuleBase
	{
		// Token: 0x06001427 RID: 5159 RVA: 0x000BEB80 File Offset: 0x000BCD80
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			TKLog.Instance.Debug("BodyGuardSubModule Initializing...");
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			this.AddBehaviors(campaignGameStarter);
			TKLog.Instance.Debug("BodyGuardSubModule Initialized.");
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x000BEBC8 File Offset: 0x000BCDC8
		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			bool flag = mission != null;
			if (flag)
			{
				base.OnMissionBehaviorInitialize(mission);
				mission.AddMissionBehavior(new AddBodyGuardsMissionLogic());
			}
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x000BEBF4 File Offset: 0x000BCDF4
		private void AddBehaviors(CampaignGameStarter campaignGameStarter)
		{
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new BodyguardCoreBehavior());
				campaignGameStarter.AddBehavior(new PlayerBodyguardBehavior());
			}
		}
	}
}
