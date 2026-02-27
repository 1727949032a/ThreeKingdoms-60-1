using System;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.HarmonyPatches
{
	// Token: 0x020000C1 RID: 193
	[HarmonyPatch(typeof(Town))]
	public class TownRepairWallsOfSettlementDaily
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x0003FA10 File Offset: 0x0003DC10
		[HarmonyPrefix]
		[HarmonyPatch("RepairWallsOfSettlementDaily")]
		public static bool Prefix(Town __instance)
		{
			Settlement settlement = __instance.Owner.Settlement;
			float maxWallHitPoints = settlement.MaxWallHitPoints;
			bool flag = settlement.SettlementWallSectionHitPointsRatioList.Any((float sectionHealthRatio) => sectionHealthRatio < 1f) && !settlement.IsUnderSiege;
			if (flag)
			{
				float num = 0f;
				bool flag2 = !settlement.IsUnderSiege;
				if (flag2)
				{
					num = 0.02f;
					bool flag3 = __instance.Governor != null;
					if (flag3)
					{
						TKLog.Speciality.Debug(string.Format("太守特性：固城。城墙日修复速率（修正前）：{0}", num));
						SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.CityDefender, __instance.Governor, ref num, 2);
						TKLog.Speciality.Debug(string.Format("太守特性：固城。城墙日修复速率（修正后）：{0}", num));
					}
				}
				else
				{
					bool flag4 = settlement.IsUnderSiege && __instance.Governor != null;
					if (flag4)
					{
						num = 0f;
						HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(__instance.Governor, SpecialityCollection.CityDefender);
						bool flag5 = heroSpecialityReadOnly != null;
						if (flag5)
						{
							num = 0.008f;
							TKLog.Speciality.Debug(string.Format("太守特性：固城。城墙日修复速率（修正前，被围城）：{0}", num));
							SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.CityDefender, __instance.Governor, ref num, 2);
							TKLog.Speciality.Debug(string.Format("太守特性：固城。城墙日修复速率（修正后，被围城）：{0}", num));
						}
					}
				}
				float num2 = maxWallHitPoints * num;
				float effectOfBuildings = __instance.GetEffectOfBuildings(8);
				bool flag6 = effectOfBuildings > 0f;
				if (flag6)
				{
					num2 += num2 * effectOfBuildings * 0.01f;
				}
				float num3 = num2 / settlement.MaxHitPointsOfOneWallSection;
				for (int i = 0; i < settlement.SettlementWallSectionHitPointsRatioList.Count; i++)
				{
					float num4 = settlement.SettlementWallSectionHitPointsRatioList[i];
					float num5 = MathF.Min(1f - num4, num3);
					settlement.SetWallSectionHitPointsRatioAtIndex(i, num4 + num5);
					num3 -= num5;
					bool flag7 = num3 <= 0f;
					if (flag7)
					{
						break;
					}
				}
			}
			return false;
		}
	}
}
