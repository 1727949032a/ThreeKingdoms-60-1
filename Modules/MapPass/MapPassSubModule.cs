using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.MapPass
{
	// Token: 0x020001D0 RID: 464
	public class MapPassSubModule : ModuleBase
	{
		// Token: 0x06000EE0 RID: 3808 RVA: 0x0008AB93 File Offset: 0x00088D93
		public override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0008AB98 File Offset: 0x00088D98
		public override void InitializeGameStarter(Game game, IGameStarter gameStarter)
		{
			CampaignGameStarter campaignGameStarter = gameStarter as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new MapPassCampaignBehavior());
			}
		}
	}
}
