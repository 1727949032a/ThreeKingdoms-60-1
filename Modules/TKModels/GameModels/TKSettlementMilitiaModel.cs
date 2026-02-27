using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000071 RID: 113
	public class TKSettlementMilitiaModel : DefaultSettlementMilitiaModel
	{
		// Token: 0x06000282 RID: 642 RVA: 0x00024C98 File Offset: 0x00022E98
		public override ExplainedNumber CalculateMilitiaChange(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			try
			{
				result = TKSettlementMilitiaModel.CalculateMilitiaChangeInternal(settlement, includeDescriptions);
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = base.CalculateMilitiaChange(settlement, includeDescriptions);
			}
			return result;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00024CE4 File Offset: 0x00022EE4
		private static ExplainedNumber CalculateMilitiaChangeInternal(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(0f, includeDescriptions, null);
			float militia = settlement.Militia;
			bool isFortification = settlement.IsFortification;
			if (isFortification)
			{
				result.Add(2f, TKSettlementMilitiaModel.BaseText, null);
			}
			float num = -militia * 0.025f;
			result.Add(num, TKSettlementMilitiaModel.RetiredText, null);
			bool isVillage = settlement.IsVillage;
			if (isVillage)
			{
				float num2 = settlement.Village.Hearth / 400f;
				result.Add(num2, TKSettlementMilitiaModel.FromHearthsText, null);
			}
			else
			{
				bool isFortification2 = settlement.IsFortification;
				if (isFortification2)
				{
					float num3 = settlement.Town.Prosperity / 1000f;
					result.Add(num3, TKSettlementMilitiaModel.FromProsperityText, null);
					bool inRebelliousState = settlement.Town.InRebelliousState;
					if (inRebelliousState)
					{
						float num4 = MBMath.Map(settlement.Town.Loyalty, 0f, (float)Campaign.Current.Models.SettlementLoyaltyModel.RebelliousStateStartLoyaltyThreshold, (float)Campaign.Current.Models.SettlementLoyaltyModel.MilitiaBoostPercentage, 0f);
						float num5 = MathF.Abs(num3 * (num4 * 0.01f));
						result.Add(num5, TKSettlementMilitiaModel.LowLoyaltyText, null);
					}
				}
			}
			bool isTown = settlement.IsTown;
			if (isTown)
			{
				int num6 = settlement.Town.SoldItems.Sum((Town.SellLog x) => (x.Category.Properties != 5) ? 0 : x.Number);
				bool flag = num6 > 0;
				if (flag)
				{
					result.Add(0.2f * (float)num6, TKSettlementMilitiaModel.MilitiaFromMarketText, null);
				}
				bool flag2 = settlement.OwnerClan.Kingdom != null;
				if (flag2)
				{
					bool flag3 = settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Serfdom) && settlement.IsTown;
					if (flag3)
					{
						result.Add(-1f, DefaultPolicies.Serfdom.Name, null);
					}
					bool flag4 = settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Cantons);
					if (flag4)
					{
						result.Add(1f, DefaultPolicies.Cantons.Name, null);
					}
				}
				bool flag5 = settlement.IsTown && settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YizhouMilitiaProductionFeat);
				if (flag5)
				{
					result.Add(YiguCulturalFeats.YizhouMilitiaProductionFeat.EffectBonus, GameTexts.FindText("str_culture", null), null);
				}
			}
			bool flag6 = settlement.IsCastle || settlement.IsTown;
			if (flag6)
			{
				bool flag7 = Extensions.IsEmpty<Building>(settlement.Town.BuildingsInProgress);
				if (flag7)
				{
					BuildingHelper.AddDefaultDailyBonus(settlement.Town, 15, ref result);
				}
				foreach (Building building in settlement.Town.Buildings)
				{
					bool flag8 = !building.BuildingType.IsDefaultProject;
					if (flag8)
					{
						float buildingEffectAmount = building.GetBuildingEffectAmount(7);
						bool flag9 = buildingEffectAmount > 0f;
						if (flag9)
						{
							result.Add(buildingEffectAmount, building.Name, null);
						}
					}
				}
				bool flag10 = settlement.IsCastle && settlement.Town.InRebelliousState;
				if (flag10)
				{
					float resultNumber = result.ResultNumber;
					float num7 = 0f;
					foreach (Building building2 in settlement.Town.Buildings)
					{
						bool flag11 = num7 < 1f && (!building2.BuildingType.IsDefaultProject || settlement.Town.CurrentBuilding == building2);
						if (flag11)
						{
							float buildingEffectAmount2 = building2.GetBuildingEffectAmount(10);
							bool flag12 = buildingEffectAmount2 > 0f;
							if (flag12)
							{
								float num8 = buildingEffectAmount2 * 0.01f;
								num7 += num8;
								bool flag13 = num7 > 1f;
								if (flag13)
								{
									num8 -= num7 - 1f;
								}
								float num9 = resultNumber * -num8;
								result.Add(num9, building2.Name, null);
							}
						}
					}
				}
				TKSettlementMilitiaModel.GetSettlementMilitiaChangeDueToPolicies(settlement, ref result);
				TKSettlementMilitiaModel.GetSettlementMilitiaChangeDueToPerks(settlement, ref result);
				TKSettlementMilitiaModel.GetSettlementMilitiaChangeDueToIssues(settlement, ref result);
			}
			bool flag14 = settlement != null && settlement.IsTown && settlement.Town.Governor != null;
			if (flag14)
			{
				float num10 = 0f;
				SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.Population, settlement.Town.Governor, ref num10, 1);
				bool flag15 = num10 > 0f;
				if (flag15)
				{
					HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(settlement.Town.Governor, SpecialityCollection.Population);
					result.Add(num10, new TextObject(string.Format("太守特性：{0}", heroSpecialityReadOnly.Speciality.Name), null), null);
				}
			}
			return result;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00025204 File Offset: 0x00023404
		private static void GetSettlementMilitiaChangeDueToPolicies(Settlement settlement, ref ExplainedNumber result)
		{
			Kingdom kingdom = settlement.OwnerClan.Kingdom;
			bool flag = kingdom != null && kingdom.ActivePolicies.Contains(DefaultPolicies.Citizenship);
			if (flag)
			{
				result.Add(1f, DefaultPolicies.Citizenship.Name, null);
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00025250 File Offset: 0x00023450
		private static void GetSettlementMilitiaChangeDueToPerks(Settlement settlement, ref ExplainedNumber result)
		{
			bool flag = settlement.Town != null && settlement.Town.Governor != null;
			if (flag)
			{
				PerkHelper.AddPerkBonusForTown(DefaultPerks.OneHanded.SwiftStrike, settlement.Town, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Polearm.KeepAtBay, settlement.Town, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Polearm.Drills, settlement.Town, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Bow.MerryMen, settlement.Town, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Crossbow.LongShots, settlement.Town, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Throwing.ThrowingCompetitions, settlement.Town, ref result);
				bool isUnderSiege = settlement.IsUnderSiege;
				if (isUnderSiege)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Roguery.ArmsDealer, settlement.Town, ref result);
				}
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.SevenVeterans, settlement.Town, ref result);
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0002531C File Offset: 0x0002351C
		private static void GetSettlementMilitiaChangeDueToIssues(Settlement settlement, ref ExplainedNumber result)
		{
			Campaign.Current.Models.IssueModel.GetIssueEffectsOfSettlement(DefaultIssueEffects.SettlementMilitia, settlement, ref result);
		}

		// Token: 0x04000130 RID: 304
		private static readonly TextObject BaseText = new TextObject("{=militarybase}Base", null);

		// Token: 0x04000131 RID: 305
		private static readonly TextObject FromHearthsText = new TextObject("{=ecdZglky}From Hearths", null);

		// Token: 0x04000132 RID: 306
		private static readonly TextObject FromProsperityText = new TextObject("{=cTmiNAlI}From Prosperity", null);

		// Token: 0x04000133 RID: 307
		private static readonly TextObject RetiredText = new TextObject("{=gHnfFi1s}Retired", null);

		// Token: 0x04000134 RID: 308
		private static readonly TextObject MilitiaFromMarketText = new TextObject("{=7ve3bQxg}Weapons From Market", null);

		// Token: 0x04000135 RID: 309
		private static readonly TextObject LowLoyaltyText = new TextObject("{=SJ2qsRdF}Low Loyalty", null);
	}
}
