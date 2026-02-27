using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200005D RID: 93
	public class TKBuildingConstructionModel : DefaultBuildingConstructionModel
	{
		// Token: 0x060001F1 RID: 497 RVA: 0x0001C084 File Offset: 0x0001A284
		public override ExplainedNumber CalculateDailyConstructionPower(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			try
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, includeDescriptions, null);
				this.CalculateDailyConstructionPowerInternal(town, ref explainedNumber, false);
				result = explainedNumber;
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = base.CalculateDailyConstructionPower(town, includeDescriptions);
			}
			return result;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0001C0E0 File Offset: 0x0001A2E0
		public override int CalculateDailyConstructionPowerWithoutBoost(Town town)
		{
			int result;
			try
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, false, null);
				result = this.CalculateDailyConstructionPowerInternal(town, ref explainedNumber, true);
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = base.CalculateDailyConstructionPowerWithoutBoost(town);
			}
			return result;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0001C13C File Offset: 0x0001A33C
		private int CalculateDailyConstructionPowerInternal(Town town, ref ExplainedNumber result, bool omitBoost = false)
		{
			float num = town.Prosperity * 0.01f;
			result.Add(num, GameTexts.FindText("str_prosperity", null), null);
			bool flag = !omitBoost && town.BoostBuildingProcess > 0;
			if (flag)
			{
				int num2 = town.IsCastle ? this.CastleBoostCost : this.TownBoostCost;
				int num3 = this.GetBoostAmount(town);
				float num4 = MathF.Min(1f, (float)town.BoostBuildingProcess / (float)num2);
				float num5 = 0f;
				bool flag2 = town.IsTown && town.Governor != null && town.Governor.GetPerkValue(DefaultPerks.Engineering.Clockwork);
				if (flag2)
				{
					num5 += DefaultPerks.Engineering.Clockwork.SecondaryBonus;
				}
				num3 += MathF.Round((float)num3 * num5);
				result.Add((float)num3 * num4, TKBuildingConstructionModel.BoostText, null);
			}
			bool flag3 = town.Governor != null;
			if (flag3)
			{
				Settlement currentSettlement = town.Governor.CurrentSettlement;
				bool flag4 = ((currentSettlement != null) ? currentSettlement.Town : null) == town;
				if (flag4)
				{
					SkillHelper.AddSkillBonusForTown(DefaultSkills.Engineering, DefaultSkillEffects.TownProjectBuildingBonus, town, ref result);
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.ForcedLabor, town, ref result);
				}
			}
			bool flag5 = town.Governor != null;
			if (flag5)
			{
				Settlement currentSettlement2 = town.Governor.CurrentSettlement;
				bool flag6 = ((currentSettlement2 != null) ? currentSettlement2.Town : null) == town && !Extensions.IsEmpty<Building>(town.BuildingsInProgress);
				if (flag6)
				{
					bool flag7 = town.Governor.GetPerkValue(DefaultPerks.Steward.ForcedLabor) && town.Settlement.Party.PrisonRoster.TotalManCount > 0;
					if (flag7)
					{
						float num6 = MathF.Min(0.3f, (float)(town.Settlement.Party.PrisonRoster.TotalManCount / 3) * DefaultPerks.Steward.ForcedLabor.SecondaryBonus);
						result.AddFactor(num6, DefaultPerks.Steward.ForcedLabor.Name);
					}
					bool flag8 = town.IsCastle && town.Governor.GetPerkValue(DefaultPerks.Engineering.MilitaryPlanner);
					if (flag8)
					{
						result.AddFactor(DefaultPerks.Engineering.MilitaryPlanner.SecondaryBonus, DefaultPerks.Engineering.MilitaryPlanner.Name);
					}
					else
					{
						bool flag9 = town.IsTown && town.Governor.GetPerkValue(DefaultPerks.Engineering.Carpenters);
						if (flag9)
						{
							result.AddFactor(DefaultPerks.Engineering.Carpenters.SecondaryBonus, DefaultPerks.Engineering.Carpenters.Name);
						}
					}
					Building building = town.BuildingsInProgress.Peek();
					bool flag10 = (building.BuildingType == DefaultBuildingTypes.Fortifications || building.BuildingType == DefaultBuildingTypes.CastleBarracks || building.BuildingType == DefaultBuildingTypes.CastleMilitiaBarracks || building.BuildingType == DefaultBuildingTypes.SettlementGarrisonBarracks || building.BuildingType == DefaultBuildingTypes.SettlementMilitiaBarracks || building.BuildingType == DefaultBuildingTypes.SettlementAquaducts) && town.Governor.GetPerkValue(DefaultPerks.Engineering.Stonecutters);
					if (flag10)
					{
						result.AddFactor(DefaultPerks.Engineering.Stonecutters.PrimaryBonus, DefaultPerks.Engineering.Stonecutters.Name);
					}
				}
			}
			SettlementLoyaltyModel settlementLoyaltyModel = Campaign.Current.Models.SettlementLoyaltyModel;
			int num7 = town.SoldItems.Sum((Town.SellLog x) => (x.Category.Properties != 1) ? 0 : x.Number);
			bool flag11 = num7 > 0;
			if (flag11)
			{
				result.Add(0.25f * (float)num7, TKBuildingConstructionModel.ProductionFromMarketText, null);
			}
			BuildingType buildingType = Extensions.IsEmpty<Building>(town.BuildingsInProgress) ? null : town.BuildingsInProgress.Peek().BuildingType;
			bool flag12 = DefaultBuildingTypes.MilitaryBuildings.Contains(buildingType);
			if (flag12)
			{
				PerkHelper.AddPerkBonusForTown(DefaultPerks.TwoHanded.Confidence, town, ref result);
			}
			bool flag13 = buildingType == DefaultBuildingTypes.SettlementMarketplace || buildingType == DefaultBuildingTypes.SettlementAquaducts || buildingType == DefaultBuildingTypes.SettlementLimeKilns;
			if (flag13)
			{
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Trade.SelfMadeMan, town, ref result);
			}
			float effectOfBuildings = town.GetEffectOfBuildings(6);
			bool flag14 = effectOfBuildings > 0f;
			if (flag14)
			{
				result.Add(effectOfBuildings, GameTexts.FindText("str_building_bonus", null), null);
			}
			bool flag15 = town.Loyalty >= 75f;
			if (flag15)
			{
				float num8 = MBMath.Map(town.Loyalty, 75f, 100f, 0f, 20f);
				float num9 = result.ResultNumber * (num8 / 100f);
				result.Add(num9, TKBuildingConstructionModel.HighLoyaltyBonusText, null);
			}
			else
			{
				float loyalty = town.Loyalty;
				bool flag16 = loyalty > 25f && loyalty <= 50f;
				if (flag16)
				{
					float num10 = MBMath.Map(town.Loyalty, 25f, 50f, 50f, 0f);
					float num11 = result.ResultNumber * (num10 / 100f);
					result.Add(-num11, TKBuildingConstructionModel.LowLoyaltyPenaltyText, null);
				}
				else
				{
					bool flag17 = town.Loyalty <= 25f;
					if (flag17)
					{
						result.Add(-result.ResultNumber, TKBuildingConstructionModel.VeryLowLoyaltyPenaltyText, null);
						result.LimitMax(0f);
					}
				}
			}
			bool flag18 = town.Loyalty > 25f && town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.JingzhouConstructionPenaltyFeat);
			if (flag18)
			{
				result.AddFactor(YiguCulturalFeats.JingzhouConstructionPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
			}
			bool flag19 = town.Loyalty > 25f && town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YizhouConstructionPenaltyFeat);
			if (flag19)
			{
				result.AddFactor(YiguCulturalFeats.JingzhouConstructionPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
			}
			result.LimitMin(0f);
			return (int)result.ResultNumber;
		}

		// Token: 0x040000ED RID: 237
		private static readonly TextObject ProductionFromMarketText = new TextObject("{=vaZDJGMx}Construction from Market", null);

		// Token: 0x040000EE RID: 238
		private static readonly TextObject BoostText = new TextObject("{=yX1RycON}Boost from Reserve", null);

		// Token: 0x040000EF RID: 239
		private static readonly TextObject HighLoyaltyBonusText = new TextObject("{=aSniKUJv}High Loyalty", null);

		// Token: 0x040000F0 RID: 240
		private static readonly TextObject LowLoyaltyPenaltyText = new TextObject("{=SJ2qsRdF}Low Loyalty", null);

		// Token: 0x040000F1 RID: 241
		private static readonly TextObject VeryLowLoyaltyPenaltyText = new TextObject("{=CcQzFnpN}Very Low Loyalty", null);
	}
}
