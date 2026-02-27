using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment
{
	// Token: 0x020001D5 RID: 469
	public static class TrainingStrategySystem
	{
		// Token: 0x06000EF1 RID: 3825 RVA: 0x0008BCBC File Offset: 0x00089EBC
		private static float EvaluateEconomicStrength(Hero lord)
		{
			bool flag = lord == null;
			float result;
			if (flag)
			{
				result = 0.5f;
			}
			else
			{
				float num = TrainingStrategySystem.CalculateWealthIndex(lord.Gold);
				float num2 = MathF.Clamp(TrainingStrategySystem.CalculateIncomeFactor(lord), 0f, 1f);
				float num3 = num * 0.8f + num2 * 0.2f;
				result = (float)Math.Round((double)MathF.Clamp(num3, 0f, 1f), 2);
			}
			return result;
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0008BD2C File Offset: 0x00089F2C
		private static float CalculateWealthIndex(int gold)
		{
			bool flag = gold <= 5000;
			float result;
			if (flag)
			{
				result = 0.15f;
			}
			else
			{
				bool flag2 = gold <= 50000;
				if (flag2)
				{
					float num = (float)Math.Log10((double)(gold + 1));
					result = MathF.Clamp(num / 6f, 0.15f, 1f);
				}
				else
				{
					result = 1f;
				}
			}
			return result;
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0008BD90 File Offset: 0x00089F90
		private static float CalculateIncomeFactor(Hero lord)
		{
			float num = 0f;
			Clan clan = lord.Clan;
			bool flag = ((clan != null) ? clan.Settlements : null) != null;
			if (flag)
			{
				num += (float)lord.Clan.Settlements.Count((Settlement s) => s.Town != null && s.Town.Governor == lord) * 0.15f;
			}
			bool flag2 = lord.OwnedCaravans != null;
			if (flag2)
			{
				num += (float)lord.OwnedCaravans.Count * 0.1f;
			}
			bool flag3 = lord.OwnedWorkshops != null;
			if (flag3)
			{
				num += (float)lord.OwnedWorkshops.Count * 0.05f;
			}
			return num;
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0008BE64 File Offset: 0x0008A064
		private static float EvaluateTroopQuality(MobileParty party)
		{
			bool flag = party == null || party.MemberRoster.TotalManCount == 0;
			float result;
			if (flag)
			{
				result = 0.3f;
			}
			else
			{
				int totalManCount = party.MemberRoster.TotalManCount;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster())
				{
					int tier = troopRosterElement.Character.Tier;
					bool flag2 = tier >= 5;
					if (flag2)
					{
						num += troopRosterElement.Number;
					}
					else
					{
						bool flag3 = tier >= 3;
						if (flag3)
						{
							num2 += troopRosterElement.Number;
						}
						else
						{
							num3 += troopRosterElement.Number;
						}
					}
				}
				float num4 = ((float)num * 0.7f + (float)num2 * 0.3f - (float)num3 * 0.2f) / (float)totalManCount;
				result = (float)Math.Round((double)MathF.Clamp(num4, 0f, 1f), 2);
			}
			return result;
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0008BF80 File Offset: 0x0008A180
		public static HeroTrainStrategyManager.TrainingStrategy DetermineTrainingStrategy(Hero lord)
		{
			bool flag = ((lord != null) ? lord.PartyBelongedTo : null) == null;
			HeroTrainStrategyManager.TrainingStrategy result;
			if (flag)
			{
				result = HeroTrainStrategyManager.TrainingStrategy.MediumScale;
			}
			else
			{
				float num = TrainingStrategySystem.EvaluateEconomicStrength(lord);
				float num2 = TrainingStrategySystem.EvaluateTroopQuality(lord.PartyBelongedTo);
				float num3 = num * 0.65f + num2 * 0.35f;
				num3 *= 0.95f + 0.1f * MBRandom.RandomFloat;
				num3 = MathF.Clamp(num3, 0f, 1f);
				if (!true)
				{
				}
				HeroTrainStrategyManager.TrainingStrategy trainingStrategy;
				if (num3 >= 0.35f)
				{
					if (num3 >= 0.65f)
					{
						trainingStrategy = HeroTrainStrategyManager.TrainingStrategy.LargeScale;
					}
					else
					{
						trainingStrategy = HeroTrainStrategyManager.TrainingStrategy.MediumScale;
					}
				}
				else
				{
					trainingStrategy = HeroTrainStrategyManager.TrainingStrategy.SmallScale;
				}
				if (!true)
				{
				}
				result = trainingStrategy;
			}
			return result;
		}

		// Token: 0x040006CC RID: 1740
		private const float WealthWeight = 0.65f;

		// Token: 0x040006CD RID: 1741
		private const float TroopQualityWeight = 0.35f;

		// Token: 0x040006CE RID: 1742
		private const int LowWealthThreshold = 5000;

		// Token: 0x040006CF RID: 1743
		private const int HighWealthThreshold = 50000;

		// Token: 0x040006D0 RID: 1744
		private const float LowWealthIndex = 0.15f;

		// Token: 0x040006D1 RID: 1745
		private const float WealthLogScaleDivisor = 6f;

		// Token: 0x040006D2 RID: 1746
		private const float WealthIndexWeight = 0.8f;

		// Token: 0x040006D3 RID: 1747
		private const float IncomeFactorWeight = 0.2f;

		// Token: 0x040006D4 RID: 1748
		private const float TownGovernorIncomeBonus = 0.15f;

		// Token: 0x040006D5 RID: 1749
		private const float CaravanIncomeBonusPerUnit = 0.1f;

		// Token: 0x040006D6 RID: 1750
		private const float WorkshopIncomeBonusPerUnit = 0.05f;

		// Token: 0x040006D7 RID: 1751
		private const float DefaultTroopQuality = 0.3f;

		// Token: 0x040006D8 RID: 1752
		private const int EliteTroopTierThreshold = 5;

		// Token: 0x040006D9 RID: 1753
		private const int VeteranTroopTierThreshold = 3;

		// Token: 0x040006DA RID: 1754
		private const float EliteTroopWeight = 0.7f;

		// Token: 0x040006DB RID: 1755
		private const float VeteranTroopWeight = 0.3f;

		// Token: 0x040006DC RID: 1756
		private const float RecruitTroopPenalty = 0.2f;

		// Token: 0x040006DD RID: 1757
		private const float SmallScaleThreshold = 0.35f;

		// Token: 0x040006DE RID: 1758
		private const float MediumScaleThreshold = 0.65f;

		// Token: 0x040006DF RID: 1759
		private const float RandomFactorMin = 0.95f;

		// Token: 0x040006E0 RID: 1760
		private const float RandomFactorRange = 0.1f;
	}
}
