using System;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x02000142 RID: 322
	public class OfficialPositionCSVWrapper
	{
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00054D0F File Offset: 0x00052F0F
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x00054D17 File Offset: 0x00052F17
		public string ID { get; set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x00054D20 File Offset: 0x00052F20
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x00054D28 File Offset: 0x00052F28
		public uint Level { get; set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00054D31 File Offset: 0x00052F31
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x00054D39 File Offset: 0x00052F39
		public string AttachedTo { get; set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x00054D42 File Offset: 0x00052F42
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x00054D4A File Offset: 0x00052F4A
		public UnlockCondition UnlockCondition { get; set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x00054D53 File Offset: 0x00052F53
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x00054D5B File Offset: 0x00052F5B
		public OfficialPositionIndex Type { get; set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x00054D64 File Offset: 0x00052F64
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x00054D6C File Offset: 0x00052F6C
		public string Name { get; set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00054D75 File Offset: 0x00052F75
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x00054D7D File Offset: 0x00052F7D
		public int MeritNeeded { get; set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x00054D86 File Offset: 0x00052F86
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x00054D8E File Offset: 0x00052F8E
		public int PartySizeLimitBonus { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00054D97 File Offset: 0x00052F97
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x00054D9F File Offset: 0x00052F9F
		public int DailyWage { get; set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00054DA8 File Offset: 0x00052FA8
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x00054DB0 File Offset: 0x00052FB0
		public string SupportWageFromForce { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00054DB9 File Offset: 0x00052FB9
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x00054DC1 File Offset: 0x00052FC1
		public float SupportFoodRatioFromForce { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x00054DCA File Offset: 0x00052FCA
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x00054DD2 File Offset: 0x00052FD2
		public int CompanionNumberBonus { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00054DDB File Offset: 0x00052FDB
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x00054DE3 File Offset: 0x00052FE3
		public int ArmyNumberBonus { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00054DEC File Offset: 0x00052FEC
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x00054DF4 File Offset: 0x00052FF4
		public bool CanPlayerControlHimself { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00054DFD File Offset: 0x00052FFD
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x00054E05 File Offset: 0x00053005
		public bool CanPlayerInPolitics { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00054E0E File Offset: 0x0005300E
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x00054E16 File Offset: 0x00053016
		public string AvailableForces { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00054E1F File Offset: 0x0005301F
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x00054E27 File Offset: 0x00053027
		public string AwardsForPromotion { get; set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00054E30 File Offset: 0x00053030
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x00054E38 File Offset: 0x00053038
		public float InfluenceBuff { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x00054E41 File Offset: 0x00053041
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x00054E49 File Offset: 0x00053049
		public string BuffsOfThisPosition { get; set; }
	}
}
