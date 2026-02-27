using System;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x0200013A RID: 314
	public struct BattleRemit
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00053544 File Offset: 0x00051744
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x0005354C File Offset: 0x0005174C
		public BattleRemitType RemitType { readonly get; set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00053555 File Offset: 0x00051755
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x0005355D File Offset: 0x0005175D
		public int RemitReward { readonly get; set; }
	}
}
