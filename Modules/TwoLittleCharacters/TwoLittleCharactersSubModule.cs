using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.TwoLittleCharacters.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.TwoLittleCharacters
{
	// Token: 0x02000047 RID: 71
	public class TwoLittleCharactersSubModule : ModuleBase
	{
		// Token: 0x060000FE RID: 254 RVA: 0x00011E8C File Offset: 0x0001008C
		public override void InitializeGameStarter(Game game, IGameStarter starterObject)
		{
			base.InitializeGameStarter(game, starterObject);
			CampaignGameStarter campaignGameStarter = starterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new TwoLittleCharactersBehavior());
			}
		}
	}
}
