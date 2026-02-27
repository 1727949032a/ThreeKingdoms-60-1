using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment
{
	// Token: 0x020001D7 RID: 471
	public class LordRecruitmentSubModule : ModuleBase
	{
		// Token: 0x06000EF9 RID: 3833 RVA: 0x0008C045 File Offset: 0x0008A245
		public override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x0008C048 File Offset: 0x0008A248
		public override void InitializeGameStarter(Game game, IGameStarter gameStarter)
		{
			CampaignGameStarter campaignGameStarter = gameStarter as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new LordRecruitmentBehavior());
			}
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0008C073 File Offset: 0x0008A273
		public void ShowCharacterUI()
		{
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0008C076 File Offset: 0x0008A276
		public override void OnApplicationTick(float dt)
		{
			base.OnApplicationTick(dt);
		}
	}
}
