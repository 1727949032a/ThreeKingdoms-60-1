using System;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.Models
{
	// Token: 0x0200022E RID: 558
	public class ElitePartySpecialityCSVWrapper
	{
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x000AF751 File Offset: 0x000AD951
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x000AF759 File Offset: 0x000AD959
		public string ID { get; set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x000AF762 File Offset: 0x000AD962
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x000AF76A File Offset: 0x000AD96A
		public string Name { get; set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x000AF773 File Offset: 0x000AD973
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x000AF77B File Offset: 0x000AD97B
		public string SpecialityID { get; set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x000AF784 File Offset: 0x000AD984
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x000AF78C File Offset: 0x000AD98C
		public OfficialPositionSpecialityEffectType EffectType { get; set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x000AF795 File Offset: 0x000AD995
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x000AF79D File Offset: 0x000AD99D
		public float EffectBaseValue { get; set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x000AF7A6 File Offset: 0x000AD9A6
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x000AF7AE File Offset: 0x000AD9AE
		public float EffectGrowthValue { get; set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x000AF7B7 File Offset: 0x000AD9B7
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x000AF7BF File Offset: 0x000AD9BF
		public string EffectDescription { get; set; }
	}
}
