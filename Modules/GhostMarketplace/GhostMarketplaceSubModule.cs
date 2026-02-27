using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.GhostMarketplace
{
	// Token: 0x02000224 RID: 548
	public class GhostMarketplaceSubModule : ModuleBase
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x000AEA98 File Offset: 0x000ACC98
		public override IEnumerable<CampaignBehaviorBase> CampaignBehaviors
		{
			get
			{
				return new List<CampaignBehaviorBase>
				{
					new GhostMarketplaceBehavior(),
					new GhostMarketplaceTownNpc()
				};
			}
		}
	}
}
