using System;
using System.Collections.Generic;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.SaveSystem;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.model
{
	// Token: 0x0200008B RID: 139
	public class CustomDefaultTargetScoreCalculatingModel : DefaultTargetScoreCalculatingModel
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x0002A02C File Offset: 0x0002822C
		public override float GetTargetScoreForFaction(Settlement targetSettlement, Army.ArmyTypes missionType, MobileParty mobileParty, float ourStrength, int numberOfEnemyFactionSettlements = -1, float totalEnemyMobilePartyStrength = -1f)
		{
			float num = base.GetTargetScoreForFaction(targetSettlement, missionType, mobileParty, ourStrength, numberOfEnemyFactionSettlements, totalEnemyMobilePartyStrength);
			try
			{
				bool flag = targetSettlement == null || mobileParty == null;
				if (flag)
				{
					return num;
				}
				bool flag2;
				if (mobileParty != null)
				{
					if (mobileParty.IsBandit || mobileParty.IsCaravan || mobileParty.IsGarrison)
					{
						flag2 = true;
						goto IL_5C;
					}
				}
				flag2 = false;
				IL_5C:
				bool flag3 = flag2;
				if (flag3)
				{
					return num;
				}
				bool flag4 = mobileParty.MapFaction == null;
				if (flag4)
				{
					return num;
				}
				bool flag5 = !FactionManager.IsAtWarAgainstFaction(mobileParty.MapFaction, targetSettlement.MapFaction);
				if (flag5)
				{
					return num;
				}
				Hero leaderHero = mobileParty.LeaderHero;
				Kingdom kingdom;
				if (leaderHero == null)
				{
					kingdom = null;
				}
				else
				{
					Clan clan = leaderHero.Clan;
					kingdom = ((clan != null) ? clan.Kingdom : null);
				}
				Kingdom kingdom2 = kingdom;
				bool flag6 = kingdom2 == null;
				if (flag6)
				{
					return num;
				}
				KingdomsScoreBehavior behavior = Campaign.Current.CampaignBehaviorManager.GetBehavior<KingdomsScoreBehavior>();
				bool flag7 = behavior == null;
				if (flag7)
				{
					return num;
				}
				Dictionary<string, SettlementWeights> kingdomCity = behavior.KingdomCity;
				bool flag8 = kingdomCity == null || !kingdomCity.ContainsKey(kingdom2.StringId);
				if (flag8)
				{
					return num;
				}
				SettlementWeights settlementWeights = kingdomCity[kingdom2.StringId];
				bool flag9 = ((settlementWeights != null) ? settlementWeights.Weights : null) == null || !settlementWeights.Weights.ContainsKey(targetSettlement.StringId);
				if (flag9)
				{
					return num;
				}
				float num2 = settlementWeights.Weights[targetSettlement.StringId];
				float num3 = num;
				num = num3 * num2;
				num = Math.Max(0f, num);
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug(string.Format("[AI目标权重] {0} → {1} | ", kingdom2.Name, targetSettlement.Name) + string.Format("原始分数: {0:F2} | 倍率: {1:F2} | ", num3, num2) + string.Format("最终分数: {0:F2}", num));
				}
			}
			catch (Exception ex)
			{
				ILogger instance2 = TKLog.Instance;
				if (instance2 != null)
				{
					instance2.Error("目标分数异常: " + ex.Message + "\n" + ex.StackTrace);
				}
				return base.GetTargetScoreForFaction(targetSettlement, missionType, mobileParty, ourStrength, numberOfEnemyFactionSettlements, totalEnemyMobilePartyStrength);
			}
			return num;
		}

		// Token: 0x04000154 RID: 340
		private const float DistanceWeightFactor = 0.8f;

		// Token: 0x04000155 RID: 341
		private const float StrengthRatioThreshold = 1.2f;

		// Token: 0x04000156 RID: 342
		private const float StrengthAdvantageFactor = 1.5f;

		// Token: 0x04000157 RID: 343
		private const float StrengthDisadvantageFactor = 0.5f;

		// Token: 0x04000158 RID: 344
		private const float MaxDistanceThreshold = 5000f;

		// Token: 0x04000159 RID: 345
		private const float ArmyBonusFactor = 1.3f;

		// Token: 0x0400015A RID: 346
		private const float HasAttackingPartyPenaltyFactor = 0.7f;
	}
}
