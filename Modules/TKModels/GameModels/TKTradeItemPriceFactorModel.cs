using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000076 RID: 118
	public class TKTradeItemPriceFactorModel : DefaultTradeItemPriceFactorModel
	{
		// Token: 0x0600029D RID: 669 RVA: 0x00026E14 File Offset: 0x00025014
		public override float GetTradePenalty(ItemObject item, MobileParty clientParty, PartyBase merchant, bool isSelling, float inStore, float supply, float demand)
		{
			float result;
			try
			{
				Settlement settlement = (merchant != null) ? merchant.Settlement : null;
				float num = 0.06f;
				bool flag = clientParty != null && clientParty.IsCaravan;
				bool flag2 = merchant == null;
				bool flag3;
				if (flag2)
				{
					flag3 = false;
				}
				else
				{
					MobileParty mobileParty = merchant.MobileParty;
					flag3 = (((mobileParty != null) ? new bool?(mobileParty.IsCaravan) : null) == true);
				}
				bool flag4 = clientParty != null && merchant != null && clientParty.MapFaction.IsAtWarWith(merchant.MapFaction);
				if (flag4)
				{
					num += 0.5f;
				}
				bool flag5 = !item.IsTradeGood && !item.IsAnimal && !item.HasHorseComponent && !flag && isSelling;
				if (flag5)
				{
					ExplainedNumber explainedNumber;
					explainedNumber..ctor(1.5f + Math.Max(0f, item.Tierf - 1f) * 0.25f, false, null);
					bool flag6 = item.IsCraftedWeapon && item.IsCraftedByPlayer && clientParty != null && clientParty.HasPerk(DefaultPerks.Crafting.ArtisanSmith, false);
					if (flag6)
					{
						explainedNumber.AddFactor(DefaultPerks.Crafting.ArtisanSmith.PrimaryBonus, null);
					}
					num += explainedNumber.ResultNumber;
				}
				bool flag7 = item.HasHorseComponent && item.HorseComponent.IsPackAnimal && !flag && isSelling;
				if (flag7)
				{
					num += 0.8f;
				}
				bool flag8 = item.HasHorseComponent && item.HorseComponent.IsMount && !flag && isSelling;
				if (flag8)
				{
					num += 0.8f;
				}
				bool flag9 = settlement != null && settlement.IsVillage;
				if (flag9)
				{
					num += (isSelling ? 1f : 0.1f);
				}
				bool flag10 = flag3;
				if (flag10)
				{
					bool flag11 = item.ItemCategory == DefaultItemCategories.PackAnimal && !isSelling;
					if (flag11)
					{
						num += 2f;
					}
					num += (isSelling ? 1f : 0.1f);
				}
				bool flag12 = clientParty == null;
				bool flag13 = flag;
				if (flag13)
				{
					num *= 0.5f;
				}
				else
				{
					bool flag14 = flag12;
					if (flag14)
					{
						num *= 0.2f;
					}
				}
				float num2 = (clientParty != null) ? Campaign.Current.Models.PartyTradeModel.GetTradePenaltyFactor(clientParty) : 1f;
				num *= num2;
				ExplainedNumber explainedNumber2;
				explainedNumber2..ctor(num, false, null);
				bool flag15 = clientParty != null;
				if (flag15)
				{
					bool flag16 = settlement != null && clientParty.MapFaction == settlement.MapFaction;
					if (flag16)
					{
						bool isVillage = settlement.IsVillage;
						if (isVillage)
						{
							PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.VillageNetwork, clientParty, true, ref explainedNumber2);
						}
						else
						{
							bool isTown = settlement.IsTown;
							if (isTown)
							{
								PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.RumourNetwork, clientParty, true, ref explainedNumber2);
							}
						}
					}
					bool isTradeGood = item.IsTradeGood;
					if (isTradeGood)
					{
						bool flag17 = clientParty.HasPerk(DefaultPerks.Trade.WholeSeller, false) && isSelling;
						if (flag17)
						{
							PerkHelper.AddPerkBonusForParty(DefaultPerks.Trade.WholeSeller, clientParty, true, ref explainedNumber2);
						}
						bool flag18 = isSelling && item.IsFood && clientParty.LeaderHero != null;
						if (flag18)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Trade.GranaryAccountant, clientParty.LeaderHero.CharacterObject, true, ref explainedNumber2);
						}
					}
					else
					{
						bool flag19 = !item.IsTradeGood && clientParty.HasPerk(DefaultPerks.Trade.Appraiser, false) && isSelling;
						if (flag19)
						{
							PerkHelper.AddPerkBonusForParty(DefaultPerks.Trade.Appraiser, clientParty, true, ref explainedNumber2);
						}
					}
					bool flag20 = PartyBaseHelper.HasFeat(clientParty.Party, YiguCulturalFeats.JizhouTradePenaltyFeat);
					if (flag20)
					{
						explainedNumber2.AddFactor(YiguCulturalFeats.JizhouTradePenaltyFeat.EffectBonus, null);
					}
					bool flag21 = item.WeaponComponent != null && isSelling;
					if (flag21)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Roguery.ArmsDealer, clientParty, true, ref explainedNumber2);
					}
					bool flag22 = !isSelling && item.IsFood;
					if (flag22)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Trade.InsurancePlans, clientParty, false, ref explainedNumber2);
					}
					bool flag23 = item.HorseComponent != null && item.HorseComponent.IsPackAnimal && clientParty.HasPerk(DefaultPerks.Steward.ArenicosMules, true);
					if (flag23)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Steward.ArenicosMules, clientParty, false, ref explainedNumber2);
					}
					bool isMountable = item.IsMountable;
					if (isMountable)
					{
						bool flag24 = clientParty.HasPerk(DefaultPerks.Riding.DeeperSacks, true);
						if (flag24)
						{
							explainedNumber2.AddFactor(DefaultPerks.Riding.DeeperSacks.SecondaryBonus, DefaultPerks.Riding.DeeperSacks.Name);
						}
						bool flag25 = clientParty.LeaderHero != null && clientParty.LeaderHero.GetPerkValue(DefaultPerks.Steward.ArenicosHorses);
						if (flag25)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Steward.ArenicosHorses, clientParty.LeaderHero.CharacterObject, false, ref explainedNumber2);
						}
					}
					bool flag26 = clientParty.IsMainParty && Hero.MainHero.GetPerkValue(DefaultPerks.Roguery.SmugglerConnections) && ((merchant != null) ? merchant.MapFaction : null) != null && merchant.MapFaction.MainHeroCrimeRating > 0f;
					if (flag26)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Roguery.SmugglerConnections, clientParty, false, ref explainedNumber2);
					}
					bool flag27 = !isSelling && merchant != null && merchant.IsSettlement && merchant.Settlement.IsVillage && clientParty.HasPerk(DefaultPerks.Trade.DistributedGoods, true);
					if (flag27)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Trade.DistributedGoods, clientParty, false, ref explainedNumber2);
					}
					bool flag28 = isSelling && item.HasHorseComponent && clientParty.HasPerk(DefaultPerks.Trade.LocalConnection, true);
					if (flag28)
					{
						explainedNumber2.AddFactor(DefaultPerks.Trade.LocalConnection.SecondaryBonus, DefaultPerks.Trade.LocalConnection.Name);
					}
					bool flag29 = isSelling && (item.ItemCategory == DefaultItemCategories.Pottery || item.ItemCategory == DefaultItemCategories.Tools || item.ItemCategory == DefaultItemCategories.Jewelry || item.ItemCategory == DefaultItemCategories.Cotton) && clientParty.LeaderHero != null;
					if (flag29)
					{
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Trade.TradeyardForeman, clientParty.LeaderHero.CharacterObject, true, ref explainedNumber2);
					}
					bool flag30 = !isSelling && (item.ItemCategory == DefaultItemCategories.Clay || item.ItemCategory == DefaultItemCategories.Iron || item.ItemCategory == DefaultItemCategories.Silver || item.ItemCategory == DefaultItemCategories.Cotton) && clientParty.HasPerk(DefaultPerks.Trade.RapidDevelopment, false);
					if (flag30)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Trade.RapidDevelopment, clientParty, false, ref explainedNumber2);
					}
				}
				result = explainedNumber2.ResultNumber;
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = base.GetTradePenalty(item, clientParty, merchant, isSelling, inStore, supply, demand);
			}
			return result;
		}
	}
}
