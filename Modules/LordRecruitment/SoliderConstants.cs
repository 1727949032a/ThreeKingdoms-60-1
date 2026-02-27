using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment
{
	// Token: 0x020001D8 RID: 472
	public static class SoliderConstants
	{
		// Token: 0x040006E1 RID: 1761
		public const int BaseMaxCount = 5;

		// Token: 0x040006E2 RID: 1762
		public const int ClanTierMultiplier = 5;

		// Token: 0x040006E3 RID: 1763
		public const int TownBonus = 2;

		// Token: 0x040006E4 RID: 1764
		public const int CastleBonus = 1;

		// Token: 0x040006E5 RID: 1765
		public const int LeadershipDivisor = 50;

		// Token: 0x040006E6 RID: 1766
		public const int OfficialLevelBonus = 2;

		// Token: 0x040006E7 RID: 1767
		public const int ClanLeaderBonus = 5;

		// Token: 0x040006E8 RID: 1768
		public const int KingdomLeaderBonus = 10;

		// Token: 0x040006E9 RID: 1769
		public const int MinPartySize = 40;

		// Token: 0x040006EA RID: 1770
		public const int DefaultMaxCount = 15;

		// Token: 0x040006EB RID: 1771
		public const string SoldierLevel3 = "soldier_level_3";

		// Token: 0x040006EC RID: 1772
		public const string SoldierLevel4 = "soldier_level_4";

		// Token: 0x040006ED RID: 1773
		public const string SoldierLevel5 = "soldier_level_5";

		// Token: 0x040006EE RID: 1774
		public const string SoldierLevel6 = "soldier_level_6";

		// Token: 0x040006EF RID: 1775
		public const string SoldierLevel7 = "soldier_level_7";

		// Token: 0x040006F0 RID: 1776
		public const string YouYunWuWanZaHuQiEliteId = "youyunwuwanzahuqi_elite";

		// Token: 0x040006F1 RID: 1777
		public static readonly List<string> SoliderListItemCategory = new List<string>
		{
			"soldier_level_3",
			"soldier_level_4",
			"soldier_level_5",
			"soldier_level_6",
			"soldier_level_7"
		};

		// Token: 0x040006F2 RID: 1778
		public static readonly List<CharacterObject> LordSpecialSoliderShiE = new List<CharacterObject>
		{
			CharacterObject.Find("wangyuedizi_001")
		};

		// Token: 0x040006F3 RID: 1779
		public static readonly List<CharacterObject> LordSpecialSoliderCaiWenJi = new List<CharacterObject>
		{
			CharacterObject.Find("sunce_sol_014")
		};

		// Token: 0x040006F4 RID: 1780
		public static readonly List<CharacterObject> LordSpecialSoliderGongSunZan = new List<CharacterObject>
		{
			CharacterObject.Find("baimayicong_elite")
		};

		// Token: 0x040006F5 RID: 1781
		public static readonly List<CharacterObject> LordSpecialSoliderLvBu = new List<CharacterObject>
		{
			CharacterObject.Find("bingzhoulangqi_elite")
		};

		// Token: 0x040006F6 RID: 1782
		public static readonly List<CharacterObject> LordSpecialSoliderGaoShun = new List<CharacterObject>
		{
			CharacterObject.Find("xianzhengying_elite")
		};

		// Token: 0x040006F7 RID: 1783
		public static readonly List<CharacterObject> LordSpecialSoliderLiuBei = new List<CharacterObject>
		{
			CharacterObject.Find("wudangfeijun_elite"),
			CharacterObject.Find("baierjun_elite")
		};

		// Token: 0x040006F8 RID: 1784
		public static readonly List<CharacterObject> LordSpecialSoliderMaChao = new List<CharacterObject>
		{
			CharacterObject.Find("xiliangtieqi_elite")
		};

		// Token: 0x040006F9 RID: 1785
		public static readonly List<CharacterObject> LordSpecialSoliderChenDao = new List<CharacterObject>
		{
			CharacterObject.Find("baierjun_elite")
		};

		// Token: 0x040006FA RID: 1786
		public static readonly List<CharacterObject> LordSpecialSoliderJuYi = new List<CharacterObject>
		{
			CharacterObject.Find("xiandengsishi_elite")
		};

		// Token: 0x040006FB RID: 1787
		public static readonly List<CharacterObject> LordSpecialSoliderZhangHe = new List<CharacterObject>
		{
			CharacterObject.Find("dajishi_elite")
		};

		// Token: 0x040006FC RID: 1788
		public static readonly List<CharacterObject> LordSpecialSoliderGanNing = new List<CharacterObject>
		{
			CharacterObject.Find("chexiahushi_elite")
		};

		// Token: 0x040006FD RID: 1789
		public static readonly List<CharacterObject> LordSpecialSoliderCaoCao = new List<CharacterObject>
		{
			CharacterObject.Find("hubaoqi_elite")
		};

		// Token: 0x040006FE RID: 1790
		public static readonly List<CharacterObject> LordSpecialSoliderGuanYu = new List<CharacterObject>
		{
			CharacterObject.Find("xiaodaoshou_elite")
		};

		// Token: 0x040006FF RID: 1791
		public static readonly List<CharacterObject> LordSpecialSoliderLiuXie = new List<CharacterObject>
		{
			CharacterObject.Find("sili_sol_7001")
		};

		// Token: 0x04000700 RID: 1792
		public static readonly List<CharacterObject> LordSpecialSoliderLiuChong = new List<CharacterObject>
		{
			CharacterObject.Find("sili_sol_7002")
		};

		// Token: 0x04000701 RID: 1793
		public static readonly List<CharacterObject> LordSpecialSoliderSuncekingdoms = new List<CharacterObject>();

		// Token: 0x04000702 RID: 1794
		public static readonly List<CharacterObject> LordSpecialsSolider001 = new List<CharacterObject>
		{
			CharacterObject.Find("bingzhoulangqi_elite"),
			CharacterObject.Find("xianzhengying_elite"),
			CharacterObject.Find("baierjun_elite"),
			CharacterObject.Find("wudangfeijun_elite"),
			CharacterObject.Find("xiliangtieqi_elite"),
			CharacterObject.Find("xiandengsishi_elite"),
			CharacterObject.Find("dajishi_elite"),
			CharacterObject.Find("chexiahushi_elite"),
			CharacterObject.Find("hubaoqi_elite"),
			CharacterObject.Find("youyunwuwanzahuqi_elite"),
			CharacterObject.Find("xiaodaoshou_elite"),
			CharacterObject.Find("baimayicong_elite"),
			CharacterObject.Find("wangyuedizi_001"),
			CharacterObject.Find("wangyuedizi_002")
		};
	}
}
