using System;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x02000140 RID: 320
	public class ItemModifierCSVWrapper
	{
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00054304 File Offset: 0x00052504
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x0005430C File Offset: 0x0005250C
		public string ID { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00054315 File Offset: 0x00052515
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x0005431D File Offset: 0x0005251D
		public ItemObject.ItemTypeEnum ModifierType { get; set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00054326 File Offset: 0x00052526
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x0005432E File Offset: 0x0005252E
		public string ItemModifierGroup { get; set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x00054337 File Offset: 0x00052537
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x0005433F File Offset: 0x0005253F
		public string Name { get; set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00054348 File Offset: 0x00052548
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x00054350 File Offset: 0x00052550
		public int Probability { get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00054359 File Offset: 0x00052559
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x00054361 File Offset: 0x00052561
		public string PriceMultiplier { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0005436A File Offset: 0x0005256A
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x00054372 File Offset: 0x00052572
		public string Damage { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x0005437B File Offset: 0x0005257B
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x00054383 File Offset: 0x00052583
		public string Speed { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0005438C File Offset: 0x0005258C
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x00054394 File Offset: 0x00052594
		public string MissileSpeed { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0005439D File Offset: 0x0005259D
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x000543A5 File Offset: 0x000525A5
		public string Armor { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x000543AE File Offset: 0x000525AE
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x000543B6 File Offset: 0x000525B6
		public string HorseSpeed { get; set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x000543BF File Offset: 0x000525BF
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x000543C7 File Offset: 0x000525C7
		public string Maneuver { get; set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x000543D0 File Offset: 0x000525D0
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x000543D8 File Offset: 0x000525D8
		public string ChargeDamage { get; set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x000543E1 File Offset: 0x000525E1
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x000543E9 File Offset: 0x000525E9
		public string MountHitPoints { get; set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x000543F2 File Offset: 0x000525F2
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x000543FA File Offset: 0x000525FA
		public string HitPoints { get; set; }
	}
}
