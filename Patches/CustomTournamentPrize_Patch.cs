using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200001B RID: 27
	[HarmonyPatch(typeof(FightTournamentGame), "GetTournamentPrize")]
	public class CustomTournamentPrize_Patch
	{
		// Token: 0x0600008C RID: 140 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
		private static void Postfix(FightTournamentGame __instance, bool includePlayer, int lastRecordedLordCountForTournamentPrize, ref ItemObject __result)
		{
			try
			{
				int num = __instance.GetParticipantCharacters(__instance.Town.Settlement, includePlayer).Count((CharacterObject p) => p.IsHero);
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug(string.Format("[竞技场奖品] 领主数量: {0}", num));
				}
				bool flag = num >= 10;
				List<string> list;
				if (flag)
				{
					list = CustomTournamentPrize_Patch.CustomPrizesByLordCount[10];
				}
				else
				{
					bool flag2 = num >= 4;
					if (flag2)
					{
						list = CustomTournamentPrize_Patch.CustomPrizesByLordCount[4];
					}
					else
					{
						list = CustomTournamentPrize_Patch.CustomPrizesByLordCount[0];
					}
				}
				bool flag3 = list != null && list.Count > 0;
				if (flag3)
				{
					string selectedPrizeId = list[MBRandom.RandomInt(list.Count)];
					ItemObject itemObject = Items.All.FirstOrDefault((ItemObject i) => i.StringId == selectedPrizeId);
					bool flag4 = itemObject != null;
					if (flag4)
					{
						__result = itemObject;
						ILogger instance2 = TKLog.Instance;
						if (instance2 != null)
						{
							instance2.Debug(string.Format("[竞技场奖品] 替换为自定义奖品: {0}", itemObject.Name));
						}
					}
					else
					{
						ILogger instance3 = TKLog.Instance;
						if (instance3 != null)
						{
							instance3.Warning("[竞技场奖品] 未找到物品: " + selectedPrizeId + ", 使用原版奖品");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance4 = TKLog.Instance;
				if (instance4 != null)
				{
					instance4.Error("[竞技场奖品] 异常: " + ex.Message);
				}
			}
		}

		// Token: 0x04000090 RID: 144
		public static readonly Dictionary<int, List<string>> CustomPrizesByLordCount = new Dictionary<int, List<string>>
		{
			{
				0,
				new List<string>
				{
					"sg_t1_axe_001",
					"sg_t1_ht_axe_002",
					"sg_t1_ht_axe_003",
					"sg_t1_ht_axe_004",
					"sg_t1_ht_mace_001",
					"sg_t1_ht_mace_002",
					"sg_t1_ht_spear_001",
					"sg_t1_ht_axe2_001",
					"sg_t1_ht_axe2_002",
					"sg_t1_ht_axe2_003",
					"sg_t1_ht_axe2_004",
					"sg_t1_ht_mace2_001",
					"sg_t1_ht_mace2_002",
					"sg_t1_ht_spear2_001",
					"sg_t1_ht_spear2_002",
					"sg_t2_ht_mace_001",
					"sg_t2_ht_mace_002",
					"sg_t2_ht_axe_002",
					"sg_t2_ht_axe_003",
					"sg_t2_ht_axe_004",
					"sg_t2_ht_spear_001",
					"sg_t2_ht_axe2_002",
					"sg_t2_ht_axe2_003",
					"sg_t2_ht_axe2_004",
					"sg_t2_ht_mace2_001",
					"sg_t2_ht_mace2_002",
					"sg_t2_ht_spear2_001",
					"sg_t2_ht_spear2_002",
					"sg_t1_shortaxe_001",
					"sg_t2_shortaxe_001",
					"sg_t3_shortaxe_001",
					"sg_t4_shortaxe_001",
					"sg_t5_shortaxe_001",
					"sg_t4_ht_axe_001",
					"sg_ar_c01_s007_body",
					"lz_yizhou_yi_01",
					"sg_ar_c01_s011_body",
					"sg_ar_c01_s013_body",
					"sg_ar_c01_s015_body",
					"sg_ar_c05_s2001_body",
					"sg_ar_c05_s3001_body",
					"sg_ar_c02_s2001_body",
					"sg_ar_c02_s4001_body",
					"sg_ar_c02_s4002_body",
					"sg_ar_c04_s4001_body",
					"sg_ar_c04_s4002_body",
					"sg_ar_c06_s2001_body",
					"sg_ar_c06_s3002_body",
					"sg_ar_c03_s4001_body",
					"sg_ar_c03_s5003_body",
					"sg_ar_c08_s3001_body",
					"sg_ar_c08_s4001_body",
					"sg_ar_c08_s4002_body",
					"sg_ar_c07_s2001_body",
					"sg_ar_c07_s3001_body",
					"sg_cl_c10_s3001_body",
					"sg_cl_c10_s4001_body",
					"sg_ar_c10_s5002_body",
					"sg_ar_c10_s5002_head",
					"sg_ar_c07_s6001_head",
					"sg_ar_c07_s5003_head",
					"sg_ar_c08_s5003_head",
					"sg_ar_c08_s5002_head",
					"sg_ar_c03_s7001_head",
					"sg_ar_c03_s7002_head",
					"sg_ar_c04_s5004_head",
					"sg_ar_c04_s5002_head",
					"sg_ar_c04_s7001_head",
					"sg_ar_c04_s7002_head",
					"sg_ar_c08_s7001_head",
					"sg_ar_c07_s7001_head",
					"sg_ar_c10_s6002_head",
					"sg_ar_c10_s6005_head",
					"sg_flag_01",
					"sg_flag_04",
					"sg_flag_07",
					"sg_flag_10",
					"sg_flag_13",
					"sg_flag_16",
					"sg_flag_19"
				}
			},
			{
				4,
				new List<string>
				{
					"sg_ar_c01_s018_body",
					"sg_ar_c01_s019_body",
					"sg_ar_c05_s7001_body",
					"sg_ar_c02_s6002_body",
					"sg_ar_c02_s7001_body",
					"sg_ar_c02_s7002_body",
					"sg_ar_c04_s6001_body",
					"sg_ar_c04_s7001_body",
					"sg_ar_c04_s7002_body",
					"sg_ar_c04_s8001_body_converted",
					"sg_ar_c06_s6001_body",
					"sg_ar_c06_s7001_body",
					"sg_ar_c06_s8001_body",
					"sg_ar_c03_s5004_body",
					"sg_ar_c03_s6001_body",
					"sg_ar_c03_s6002_body",
					"sg_ar_c03_s7001_body",
					"sg_ar_c03_s7002_body",
					"sg_ar_c03_s8001_body",
					"sg_ar_c08_s7001_body",
					"sg_ar_c08_s7002_body",
					"sg_ar_c07_s6001_body",
					"sg_ar_c07_s7001_body",
					"sg_ar_c10_s5006_body",
					"sg_ar_c01_s018_head",
					"sg_ar_c01_s019_head",
					"sg_ar_c05_s5001_head",
					"sg_ar_c05_s5003_head",
					"sg_ar_c05_s6001_head",
					"sg_ar_c05_s7001_head",
					"sg_ar_c05_s7002_head",
					"sg_ar_c02_s6002_head",
					"sg_ar_c02_s7001_head",
					"sg_ar_c02_s7002_head",
					"sg_ar_c06_s7001_head",
					"sg_ar_c04_s5003_head",
					"sg_ar_c04_s6002_head",
					"sg_ar_c04_s7001_head",
					"sg_ar_c04_s7002_head",
					"sg_ar_c08_s7001_head",
					"sg_ar_c07_s7001_head",
					"sg_ar_c10_s6002_head",
					"sg_ar_c10_s6005_head",
					"sg_flag_02",
					"sg_flag_05",
					"sg_flag_08",
					"sg_flag_11",
					"sg_flag_14",
					"sg_flag_17",
					"sg_flag_20"
				}
			},
			{
				10,
				new List<string>
				{
					"lz_body_wujiang_01",
					"lz_body_wujiang_02",
					"lz_body_wujiang_03",
					"lz_body_wujiang_04",
					"lz_body_wujiang_05",
					"lz_body_wujiang_06",
					"lz_body_wujiang_07",
					"lz_body_wujiang_08",
					"lz_body_wujiang_09",
					"lz_body_wujiang_10",
					"lz_body_wujiang_11",
					"lz_body_wujiang_12",
					"lz_head_01",
					"lz_head_02",
					"lz_head_03",
					"lz_head_04",
					"lz_shoulder_01",
					"lz_shoulder_02",
					"lz_shoulder_03",
					"lz_shoulder_04",
					"lz_shoulder_05",
					"lz_xbow_han_04",
					"lz_xbow_han_05",
					"lz_xbow_yanzhou_03",
					"lz_xbow_jizhou_04",
					"lz_bow_youzhou_04",
					"lz_xbow_yizhou_04",
					"lz_arrow_jiaozhou_02",
					"sg_flag_03",
					"sg_flag_06",
					"sg_flag_09",
					"sg_flag_12",
					"sg_flag_15",
					"sg_flag_18",
					"sg_flag_21"
				}
			}
		};
	}
}
