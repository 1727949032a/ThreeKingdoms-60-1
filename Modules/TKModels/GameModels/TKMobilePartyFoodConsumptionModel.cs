using System;
using System.Linq;
using Helpers;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000067 RID: 103
	public class TKMobilePartyFoodConsumptionModel : DefaultMobilePartyFoodConsumptionModel
	{
		// Token: 0x06000236 RID: 566 RVA: 0x0001FB80 File Offset: 0x0001DD80
		public override ExplainedNumber CalculateDailyFoodConsumptionf(MobileParty party, ExplainedNumber baseConsumption)
		{
			this.CalculatePerkEffects(party, ref baseConsumption);
			baseConsumption.LimitMax(0f);
			ExplainedNumber result;
			try
			{
				bool flag = party == null;
				if (flag)
				{
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Warning("party为null，返回默认食物消耗0");
					}
					result = baseConsumption;
				}
				else
				{
					bool flag2 = party.MemberRoster == null;
					if (flag2)
					{
						ILogger instance2 = TKLog.Instance;
						if (instance2 != null)
						{
							instance2.Warning(string.Format("队伍{0}的MemberRoster为空，返回默认消耗0", party.Name));
						}
						result = baseConsumption;
					}
					else
					{
						PartyBase party2 = party.Party;
						bool flag3 = ((party2 != null) ? party2.Owner : null) == null;
						if (flag3)
						{
							result = baseConsumption;
						}
						else
						{
							bool flag4 = party == MobileParty.MainParty;
							if (flag4)
							{
								HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
								float num = (from op in heroActiveOfficialPosition.OfficialPositions
								where op != null
								select op.SupportFoodRatioFromForce).DefaultIfEmpty(0f).Max();
								bool flag5 = num > 0f;
								if (flag5)
								{
									bool flag6 = heroActiveOfficialPosition.GetHeroMilitaryOP() != null && heroActiveOfficialPosition.GetHeroMilitaryOP().IsLowLevelMilitaryOP();
									if (flag6)
									{
										baseConsumption.Add(Math.Abs(baseConsumption.ResultNumber) * num, OfficialPositionConstants.OPFoodSupportFromCamp, null);
									}
									else
									{
										baseConsumption.Add(Math.Abs(baseConsumption.ResultNumber) * num, OfficialPositionConstants.OPFoodSupportFromForce, null);
									}
								}
							}
							bool flag7 = party.Army != null;
							if (flag7)
							{
								int num2 = TKCampaign.Current.SpecialityEffect.Get_FriendshipWithMAN_Level(party.Army);
								bool flag8 = num2 > 0;
								if (flag8)
								{
									SpecialityHelper.AddPerkBonusBySpecialityLevel(SpecialityCollection.FriendshipWithMAN, num2, ref baseConsumption, 1);
								}
							}
							result = baseConsumption;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance3 = TKLog.Instance;
				if (instance3 != null)
				{
					string str = " party:";
					TextObject textObject = (party != null) ? party.Name : null;
					string str2 = (textObject != null) ? textObject.ToString() : null;
					string str3 = "has err:";
					Exception ex2 = ex;
					instance3.Error(str + str2 + str3 + ((ex2 != null) ? ex2.ToString() : null));
				}
				result = baseConsumption;
			}
			return result;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0001FDD0 File Offset: 0x0001DFD0
		private void CalculatePerkEffects(MobileParty party, ref ExplainedNumber result)
		{
			bool flag = party == null;
			if (!flag)
			{
				int num = 0;
				bool flag2 = party.MemberRoster != null && party.MemberRoster.Count > 0;
				if (flag2)
				{
					for (int i = 0; i < party.MemberRoster.Count; i++)
					{
						CharacterObject characterAtIndex = party.MemberRoster.GetCharacterAtIndex(i);
						CultureObject cultureObject = (characterAtIndex != null) ? characterAtIndex.Culture : null;
						bool flag3 = cultureObject != null && cultureObject.IsBandit;
						if (flag3)
						{
							num += party.MemberRoster.GetElementNumber(i);
						}
					}
				}
				bool flag4 = party.PrisonRoster != null && party.PrisonRoster.Count > 0;
				if (flag4)
				{
					for (int j = 0; j < party.PrisonRoster.Count; j++)
					{
						CharacterObject characterAtIndex2 = party.PrisonRoster.GetCharacterAtIndex(j);
						bool flag5 = ((characterAtIndex2 != null) ? characterAtIndex2.Culture : null) != null && characterAtIndex2.Culture.IsBandit;
						if (flag5)
						{
							num += party.PrisonRoster.GetElementNumber(j);
						}
					}
				}
				bool flag6 = party.LeaderHero != null && party.LeaderHero.GetPerkValue(DefaultPerks.Roguery.Promises) && num > 0 && party.MemberRoster != null && party.MemberRoster.TotalManCount > 0;
				if (flag6)
				{
					float num2 = (float)num / (float)party.MemberRoster.TotalManCount;
					float num3 = num2 * DefaultPerks.Roguery.Promises.PrimaryBonus;
					result.AddFactor(num3, DefaultPerks.Roguery.Promises.Name);
				}
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Athletics.Spartan, party, false, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Steward.WarriorsDiet, party, true, ref result);
				bool flag7 = party.EffectiveQuartermaster != null && party.EffectiveQuartermaster.CharacterObject != null;
				if (flag7)
				{
					PerkObject priceOfLoyalty = DefaultPerks.Steward.PriceOfLoyalty;
					CharacterObject characterObject = party.EffectiveQuartermaster.CharacterObject;
					SkillObject steward = DefaultSkills.Steward;
					bool flag8 = true;
					Campaign campaign = Campaign.Current;
					int? num4;
					if (campaign == null)
					{
						num4 = null;
					}
					else
					{
						GameModels models = campaign.Models;
						if (models == null)
						{
							num4 = null;
						}
						else
						{
							CharacterDevelopmentModel characterDevelopmentModel = models.CharacterDevelopmentModel;
							num4 = ((characterDevelopmentModel != null) ? new int?(characterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus) : null);
						}
					}
					int? num5 = num4;
					PerkHelper.AddEpicPerkBonusForCharacter(priceOfLoyalty, characterObject, steward, flag8, ref result, num5.GetValueOrDefault());
				}
				Campaign campaign2 = Campaign.Current;
				bool flag9 = ((campaign2 != null) ? campaign2.MapSceneWrapper : null) != null;
				if (flag9)
				{
					TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(party.CurrentNavigationFace);
					bool flag10 = faceTerrainType == 3 || faceTerrainType == 10;
					bool flag11 = flag10;
					if (flag11)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.Foragers, party, true, ref result);
					}
				}
				bool flag12;
				if (party.IsGarrison)
				{
					Settlement currentSettlement = party.CurrentSettlement;
					if (currentSettlement != null)
					{
						Town town = currentSettlement.Town;
						if (town != null)
						{
							flag12 = town.IsUnderSiege;
							goto IL_2DD;
						}
					}
					flag12 = false;
					IL_2DD:;
				}
				else
				{
					flag12 = false;
				}
				bool flag13 = flag12;
				if (flag13)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Athletics.StrongLegs, party.CurrentSettlement.Town, ref result);
				}
				bool flag14 = party.Army != null;
				if (flag14)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Steward.StiffUpperLip, party, true, ref result);
				}
				SiegeEvent siegeEvent = party.SiegeEvent;
				bool flag15 = ((siegeEvent != null) ? siegeEvent.BesiegerCamp : null) == null;
				if (!flag15)
				{
					bool flag16 = party.HasPerk(DefaultPerks.Steward.SoundReserves, true);
					if (flag16)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Steward.SoundReserves, party, false, ref result);
					}
					bool flag17 = party.SiegeEvent.BesiegerCamp.HasInvolvedPartyForEventType(party.Party, 5);
					bool flag18 = flag17 && party.HasPerk(DefaultPerks.Steward.MasterOfPlanning, false);
					if (flag18)
					{
						result.AddFactor(DefaultPerks.Steward.MasterOfPlanning.PrimaryBonus, DefaultPerks.Steward.MasterOfPlanning.Name);
					}
				}
			}
		}
	}
}
