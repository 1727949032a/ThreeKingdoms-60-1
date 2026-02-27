using System;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x02000145 RID: 325
	public struct OfficialPositionBuff
	{
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x00054E5B File Offset: 0x0005305B
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x00054E63 File Offset: 0x00053063
		public string BuffCategory { readonly get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00054E6C File Offset: 0x0005306C
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00054E74 File Offset: 0x00053074
		public string BuffSubCategory { readonly get; set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00054E7D File Offset: 0x0005307D
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x00054E85 File Offset: 0x00053085
		public object BuffValue { readonly get; set; }
	}
}
