using System;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x02000144 RID: 324
	public struct OfficialPositionAward
	{
		// Token: 0x040003D2 RID: 978
		[SaveableField(1)]
		public OfficialPositionAwardCategory AwardCategory;

		// Token: 0x040003D3 RID: 979
		[SaveableField(2)]
		public int AwardValue;
	}
}
