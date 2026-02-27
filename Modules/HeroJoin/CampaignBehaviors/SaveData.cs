using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.HeroJoin.CampaignBehaviors
{
	// Token: 0x0200021E RID: 542
	[Serializable]
	internal struct SaveData
	{
		// Token: 0x040007FE RID: 2046
		internal HashSet<Hero> cadidates;

		// Token: 0x040007FF RID: 2047
		internal HashSet<Hero> rejected;
	}
}
