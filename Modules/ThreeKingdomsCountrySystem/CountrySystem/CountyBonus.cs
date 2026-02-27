using System;
using System.Collections.Generic;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem
{
	// Token: 0x0200008F RID: 143
	public class CountyBonus
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00035A86 File Offset: 0x00033C86
		// (set) Token: 0x06000301 RID: 769 RVA: 0x00035A8E File Offset: 0x00033C8E
		public string CountyTag { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00035A97 File Offset: 0x00033C97
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00035A9F File Offset: 0x00033C9F
		public TextObject BonusName { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00035AA8 File Offset: 0x00033CA8
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00035AB0 File Offset: 0x00033CB0
		public TextObject Description { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00035AB9 File Offset: 0x00033CB9
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00035AC1 File Offset: 0x00033CC1
		public List<CountyEffect> Effects { get; set; } = new List<CountyEffect>();
	}
}
