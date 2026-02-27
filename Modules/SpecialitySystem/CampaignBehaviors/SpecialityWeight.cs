using System;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000CB RID: 203
	internal struct SpecialityWeight
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x00043A5A File Offset: 0x00041C5A
		public SpecialityWeight(SpecialityClass specialityClass, int weight)
		{
			this.Class = specialityClass;
			this.Weight = ((weight <= 0) ? 1 : weight);
		}

		// Token: 0x04000231 RID: 561
		public SpecialityClass Class;

		// Token: 0x04000232 RID: 562
		public int Weight;
	}
}
