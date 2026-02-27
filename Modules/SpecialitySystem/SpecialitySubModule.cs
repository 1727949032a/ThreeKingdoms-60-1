using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem
{
	// Token: 0x020000B6 RID: 182
	public class SpecialitySubModule : ModuleBase
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x0003E6CA File Offset: 0x0003C8CA
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0003E6D0 File Offset: 0x0003C8D0
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			TKLog.Instance.Debug("SpecialitySubModule InitializeGameStarter");
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new SpecialityCoreBehavior());
				campaignGameStarter.AddBehavior(new SpecialityAiBehavior());
				campaignGameStarter.AddBehavior(new PersuageSpecialityBehavior());
				campaignGameStarter.AddBehavior(new TKTariffsBehavior());
				campaignGameStarter.AddBehavior(new TKVillagerCampaignBehavior());
				campaignGameStarter.AddBehavior(new SpecialityEffectBehavior());
				campaignGameStarter.AddBehavior(new SpecialityImpartBehavior());
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0003E75C File Offset: 0x0003C95C
		public override void OnAfterGameInitializationFinished(Game game, object initializerObject)
		{
			TKLog.Speciality.Debug("【特性系统 | SpecialitySubModule】 OnAfterGameInitializationFinished");
		}

		// Token: 0x040001AD RID: 429
		public static readonly string ModuleName = "SpecialitySystem";
	}
}
