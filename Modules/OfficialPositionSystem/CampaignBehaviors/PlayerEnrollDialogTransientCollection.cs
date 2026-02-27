using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001BF RID: 447
	public struct PlayerEnrollDialogTransientCollection
	{
		// Token: 0x0400068D RID: 1677
		public KeyValuePair<SkillObject, int> PlayerTopSkill;

		// Token: 0x0400068E RID: 1678
		public OfficialPosition CachedInitMilitaryOP;

		// Token: 0x0400068F RID: 1679
		public OfficialPosition CachedReEnrollMilitaryOP;

		// Token: 0x04000690 RID: 1680
		public PlayerReEnrollState PlayerReEnrollState;

		// Token: 0x04000691 RID: 1681
		public int MoneyAward;

		// Token: 0x04000692 RID: 1682
		public Dictionary<ItemObject, int> ItemsAward;
	}
}
