using System;
using CsvHelper.Configuration.Attributes;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x0200013C RID: 316
	public class HeroInitOfficialPosition
	{
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00053566 File Offset: 0x00051766
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x0005356E File Offset: 0x0005176E
		public string HeroID { get; set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00053577 File Offset: 0x00051777
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x0005357F File Offset: 0x0005177F
		public string OfficialPositionID { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00053588 File Offset: 0x00051788
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x00053590 File Offset: 0x00051790
		[Optional]
		public string Fief { get; set; }
	}
}
