using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200005C RID: 92
	public class TKBattleRewardModel : DefaultBattleRewardModel
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0001B8FC File Offset: 0x00019AFC
		public override float DestroyHideoutBannerLootChance
		{
			get
			{
				return 0.1f;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0001B914 File Offset: 0x00019B14
		public override float CaptureSettlementBannerLootChance
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0001B92C File Offset: 0x00019B2C
		public override float DefeatRegularHeroBannerLootChance
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0001B944 File Offset: 0x00019B44
		public override float DefeatClanLeaderBannerLootChance
		{
			get
			{
				return 0.25f;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0001B95C File Offset: 0x00019B5C
		public override float DefeatKingdomRulerBannerLootChance
		{
			get
			{
				return 0.1f;
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0001B974 File Offset: 0x00019B74
		public override int GetPlayerGainedRelationAmount(MapEvent mapEvent, Hero hero)
		{
			MapEventSide mapEventSide = mapEvent.AttackerSide.IsMainPartyAmongParties() ? mapEvent.AttackerSide : mapEvent.DefenderSide;
			float playerPartyContributionRate = mapEventSide.GetPlayerPartyContributionRate();
			float num = (mapEvent.StrengthOfSide[PartyBase.MainParty.Side] - PlayerEncounter.Current.PlayerPartyInitialStrength) / (mapEvent.StrengthOfSide[PartyBase.MainParty.OpponentSide] + 1f);
			float num2 = (num < 1f) ? (1f + (1f - num)) : ((num < 3f) ? (0.5f * (3f - num)) : 0f);
			float renownValueAtMapEventEnd = mapEvent.GetRenownValueAtMapEventEnd((mapEventSide == mapEvent.AttackerSide) ? 1 : 0);
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(0.75f + MathF.Pow(playerPartyContributionRate * 1.3f * (num2 + renownValueAtMapEventEnd), 0.67f), false, null);
			bool perkValue = Hero.MainHero.GetPerkValue(DefaultPerks.Charm.Camaraderie);
			if (perkValue)
			{
				explainedNumber.AddFactor(DefaultPerks.Charm.Camaraderie.PrimaryBonus, DefaultPerks.Charm.Camaraderie.Name);
			}
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0001BA8C File Offset: 0x00019C8C
		public override ExplainedNumber CalculateRenownGain(PartyBase party, float renownValueOfBattle, float contributionShare)
		{
			ExplainedNumber result;
			result..ctor(renownValueOfBattle * contributionShare, true, null);
			bool isMobile = party.IsMobile;
			if (isMobile)
			{
				bool flag = party.MobileParty.HasPerk(DefaultPerks.Throwing.LongReach, true);
				if (flag)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Throwing.LongReach, party.MobileParty, false, ref result);
				}
				bool flag2 = party.MobileParty.HasPerk(DefaultPerks.Charm.PublicSpeaker, false);
				if (flag2)
				{
					result.AddFactor(DefaultPerks.Charm.PublicSpeaker.PrimaryBonus, DefaultPerks.Charm.PublicSpeaker.Name);
				}
				bool flag3 = party.LeaderHero != null;
				if (flag3)
				{
					PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Leadership.FamousCommander, party.LeaderHero.CharacterObject, true, ref result);
				}
				bool flag4 = PartyBaseHelper.HasFeat(party, DefaultCulturalFeats.VlandianRenownMercenaryFeat);
				if (flag4)
				{
					result.AddFactor(DefaultCulturalFeats.VlandianRenownMercenaryFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
			}
			return result;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0001BB74 File Offset: 0x00019D74
		public override ExplainedNumber CalculateInfluenceGain(PartyBase party, float influenceValueOfBattle, float contributionShare)
		{
			ExplainedNumber result;
			result..ctor(party.MapFaction.IsKingdomFaction ? (influenceValueOfBattle * contributionShare) : 0f, true, null);
			Hero leaderHero = party.LeaderHero;
			bool flag = leaderHero != null && leaderHero.GetPerkValue(DefaultPerks.Charm.Warlord);
			if (flag)
			{
				result.AddFactor(DefaultPerks.Charm.Warlord.PrimaryBonus, DefaultPerks.Charm.Warlord.Name);
			}
			return result;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0001BBE4 File Offset: 0x00019DE4
		public override ExplainedNumber CalculateMoraleGainVictory(PartyBase party, float renownValueOfBattle, float contributionShare)
		{
			ExplainedNumber result;
			result..ctor(0.5f + renownValueOfBattle * contributionShare * 0.5f, true, null);
			bool flag = party.IsMobile && party.MobileParty.HasPerk(DefaultPerks.Throwing.LongReach, true);
			if (flag)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Throwing.LongReach, party.MobileParty, false, ref result);
			}
			bool flag2 = party.IsMobile && party.MobileParty.HasPerk(DefaultPerks.Leadership.CitizenMilitia, true);
			if (flag2)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.CitizenMilitia, party.MobileParty, false, ref result);
			}
			return result;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0001BC7C File Offset: 0x00019E7C
		public override int CalculateGoldLossAfterDefeat(Hero partyLeaderHero)
		{
			bool flag = partyLeaderHero == Hero.MainHero;
			int result;
			if (flag)
			{
				float num = (float)partyLeaderHero.Gold * 0.2f;
				result = (int)num;
			}
			else
			{
				result = (int)Math.Min((float)partyLeaderHero.Gold * 0.05f, 10000f);
			}
			return result;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0001BCCC File Offset: 0x00019ECC
		public override EquipmentElement GetLootedItemFromTroop(CharacterObject character, float targetValue)
		{
			bool flag = MobileParty.MainParty.HasPerk(DefaultPerks.Engineering.Metallurgy, false);
			Equipment randomElement = Extensions.GetRandomElement<Equipment>(character.AllEquipments);
			EquipmentElement randomItem = this.GetRandomItem(randomElement, targetValue);
			bool flag2 = flag && randomItem.ItemModifier != null && randomItem.ItemModifier.PriceMultiplier < 1f && MBRandom.RandomFloat < DefaultPerks.Engineering.Metallurgy.PrimaryBonus;
			if (flag2)
			{
				randomItem..ctor(randomItem.Item, null, null, false);
			}
			return randomItem;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0001BD54 File Offset: 0x00019F54
		private EquipmentElement GetRandomItem(Equipment equipment, float targetValue = 0f)
		{
			int num = 0;
			for (int i = 0; i < 12; i++)
			{
				bool flag = equipment[i].Item != null && !equipment[i].Item.NotMerchandise;
				if (flag)
				{
					TKBattleRewardModel._indices[num] = i;
					num++;
				}
			}
			for (int j = 0; j < num - 1; j++)
			{
				int num2 = j;
				int value = equipment[TKBattleRewardModel._indices[j]].Item.Value;
				for (int k = j + 1; k < num; k++)
				{
					bool flag2 = equipment[TKBattleRewardModel._indices[k]].Item.Value > value;
					if (flag2)
					{
						num2 = k;
						value = equipment[TKBattleRewardModel._indices[k]].Item.Value;
					}
				}
				int num3 = TKBattleRewardModel._indices[j];
				TKBattleRewardModel._indices[j] = TKBattleRewardModel._indices[num2];
				TKBattleRewardModel._indices[num2] = num3;
			}
			bool flag3 = num > 0;
			if (flag3)
			{
				for (int l = 0; l < num; l++)
				{
					int num4 = TKBattleRewardModel._indices[l];
					EquipmentElement result = equipment[num4];
					bool flag4 = result.Item != null && !equipment[num4].Item.NotMerchandise;
					if (flag4)
					{
						float num5 = (float)result.Item.Value + 0.1f;
						float num6 = 0.6f * (targetValue / (MathF.Max(targetValue, num5) * (float)(num - l)));
						bool flag5 = MBRandom.RandomFloat < num6;
						if (flag5)
						{
							ItemComponent itemComponent = result.Item.ItemComponent;
							bool flag6 = itemComponent == null;
							ItemModifier itemModifier;
							if (flag6)
							{
								itemModifier = null;
							}
							else
							{
								ItemModifierGroup itemModifierGroup = itemComponent.ItemModifierGroup;
								itemModifier = ((itemModifierGroup != null) ? itemModifierGroup.GetRandomItemModifierLootScoreBased() : null);
							}
							ItemModifier itemModifier2 = itemModifier;
							bool flag7 = itemModifier2 != null;
							if (flag7)
							{
								result..ctor(result.Item, itemModifier2, null, false);
							}
							return result;
						}
					}
				}
			}
			return default(EquipmentElement);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0001BFA0 File Offset: 0x0001A1A0
		public override float GetExpectedLootedItemValue(CharacterObject character)
		{
			return 6f * (float)(character.Level * character.Level);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0001BFC8 File Offset: 0x0001A1C8
		public override float GetPartySavePrisonerAsMemberShareProbability(PartyBase winnerParty, float lootAmount)
		{
			bool flag = winnerParty.IsMobile && (winnerParty.MobileParty.IsVillager || winnerParty.MobileParty.IsCaravan || winnerParty.MobileParty.IsMilitia || (winnerParty.MobileParty.IsBandit && winnerParty.MobileParty.CurrentSettlement != null && winnerParty.MobileParty.CurrentSettlement.IsHideout));
			if (flag)
			{
			}
			return 0.2f;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0001C054 File Offset: 0x0001A254
		public override float GetAITradePenalty()
		{
			return 0.018181818f;
		}

		// Token: 0x040000EC RID: 236
		private static readonly int[] _indices = new int[12];
	}
}
