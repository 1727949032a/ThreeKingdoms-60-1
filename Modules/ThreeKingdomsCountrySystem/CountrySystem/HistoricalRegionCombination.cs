using System;
using System.Collections.Generic;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem
{
	// Token: 0x02000090 RID: 144
	public class HistoricalRegionCombination
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00035ADE File Offset: 0x00033CDE
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00035AE6 File Offset: 0x00033CE6
		public string CombinationId { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00035AEF File Offset: 0x00033CEF
		// (set) Token: 0x0600030C RID: 780 RVA: 0x00035AF7 File Offset: 0x00033CF7
		public TextObject CombinationName { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00035B00 File Offset: 0x00033D00
		// (set) Token: 0x0600030E RID: 782 RVA: 0x00035B08 File Offset: 0x00033D08
		public List<string> RequiredCounties { get; set; } = new List<string>();

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00035B11 File Offset: 0x00033D11
		// (set) Token: 0x06000310 RID: 784 RVA: 0x00035B19 File Offset: 0x00033D19
		public CountyBonus SpecialBonus { get; set; }
	}
}
