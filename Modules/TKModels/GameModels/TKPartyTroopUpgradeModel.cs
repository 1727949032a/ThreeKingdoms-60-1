using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.LordRecruitment;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200006C RID: 108
	public class TKPartyTroopUpgradeModel : DefaultPartyTroopUpgradeModel
	{
		// Token: 0x06000251 RID: 593 RVA: 0x00021F24 File Offset: 0x00020124
		public override int GetXpCostForUpgrade(PartyBase party, CharacterObject characterObject, CharacterObject upgradeTarget)
		{
			int num = base.GetXpCostForUpgrade(party, characterObject, upgradeTarget);
			bool flag = party != null && party != PartyBase.MainParty;
			if (flag)
			{
				num = (int)((float)num * 0.5f);
			}
			return num;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00021F64 File Offset: 0x00020164
		public override int GetGoldCostForUpgrade(PartyBase party, CharacterObject characterObject, CharacterObject upgradeTarget)
		{
			int result;
			try
			{
				PartyWageModel partyWageModel = Campaign.Current.Models.PartyWageModel;
				int troopRecruitmentCost = partyWageModel.GetTroopRecruitmentCost(upgradeTarget, null, true);
				int troopRecruitmentCost2 = partyWageModel.GetTroopRecruitmentCost(characterObject, null, true);
				Occupation occupation = characterObject.Occupation;
				bool flag = occupation == 2 || occupation == 27;
				bool flag2 = flag;
				ExplainedNumber explainedNumber;
				explainedNumber..ctor((float)(troopRecruitmentCost - troopRecruitmentCost2) / ((!flag2) ? 2f : 3f), false, null);
				bool flag3 = party.MobileParty.HasPerk(DefaultPerks.Steward.SoundReserves, false);
				if (flag3)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Steward.SoundReserves, party.MobileParty, true, ref explainedNumber);
				}
				bool flag4 = characterObject.IsRanged && party.MobileParty.HasPerk(DefaultPerks.Bow.RenownedArcher, true);
				if (flag4)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Bow.RenownedArcher, party.MobileParty, false, ref explainedNumber);
				}
				bool flag5 = characterObject.IsInfantry && party.MobileParty.HasPerk(DefaultPerks.Throwing.ThrowingCompetitions, false);
				if (flag5)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Throwing.ThrowingCompetitions, party.MobileParty, true, ref explainedNumber);
				}
				bool flag6 = characterObject.IsInfantry && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.YanzhouInfantryCostFeat);
				if (flag6)
				{
					explainedNumber.AddFactor(YiguCulturalFeats.YanzhouInfantryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				else
				{
					bool flag7 = characterObject.IsInfantry && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.YizhouInfantryCostFeat);
					if (flag7)
					{
						explainedNumber.AddFactor(YiguCulturalFeats.YizhouInfantryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
					}
					else
					{
						bool flag8 = characterObject.IsMounted && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.YouzhouCavalryCostFeat);
						if (flag8)
						{
							explainedNumber.AddFactor(YiguCulturalFeats.YouzhouCavalryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
						}
						else
						{
							bool flag9 = characterObject.IsCrossbowman() && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.YouzhouCavalryCostFeat);
							if (flag9)
							{
								explainedNumber.AddFactor(YiguCulturalFeats.YouzhouCavalryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
							}
							else
							{
								bool flag10 = characterObject.IsMounted && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.YongliangCavalryCostFeat);
								if (flag10)
								{
									explainedNumber.AddFactor(YiguCulturalFeats.YongliangCavalryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
								}
								else
								{
									bool flag11 = characterObject.IsCrossbowman() && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.YongliangCavalryCostFeat);
									if (flag11)
									{
										explainedNumber.AddFactor(YiguCulturalFeats.YongliangCavalryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
									}
									else
									{
										bool flag12 = characterObject.IsArcher() && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.JingzhouArcherCostFeat);
										if (flag12)
										{
											explainedNumber.AddFactor(YiguCulturalFeats.JingzhouArcherCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
										}
										else
										{
											bool flag13 = characterObject.IsArcher() && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.YangzhouArcherCostFeat);
											if (flag13)
											{
												explainedNumber.AddFactor(YiguCulturalFeats.YangzhouArcherCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
											}
											else
											{
												bool flag14 = characterObject.IsMounted && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.JiaozhouCavalryCostFeat);
												if (flag14)
												{
													explainedNumber.AddFactor(YiguCulturalFeats.JiaozhouCavalryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
												}
											}
										}
									}
								}
							}
						}
					}
				}
				bool flag15 = characterObject.IsInfantry && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.XuzhouInfantryCostFeat);
				if (flag15)
				{
					explainedNumber.AddFactor(YiguCulturalFeats.XuzhouInfantryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag16 = characterObject.IsMounted && PartyBaseHelper.HasFeat(party, YiguCulturalFeats.BingzhougCavalryCostFeat);
				if (flag16)
				{
					explainedNumber.AddFactor(YiguCulturalFeats.BingzhougCavalryCostFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag17 = flag2 && party.MobileParty.HasPerk(DefaultPerks.Steward.Contractors, false);
				if (flag17)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Steward.Contractors, party.MobileParty, true, ref explainedNumber);
				}
				bool flag18 = party != PartyBase.MainParty;
				if (flag18)
				{
					result = (int)((double)explainedNumber.ResultNumber * 0.5);
				}
				else
				{
					result = (int)explainedNumber.ResultNumber;
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = base.GetGoldCostForUpgrade(party, characterObject, upgradeTarget);
			}
			return result;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000223C8 File Offset: 0x000205C8
		private int GetHeroSpecialityLevel(Hero hero, string specialityKey)
		{
			TKCampaign tkcampaign = TKCampaign.Current;
			HeroSpeciality heroSpeciality = (tkcampaign != null) ? tkcampaign.SpecialitySystem.GetHeroSpecialityReadOnly(hero, specialityKey) : null;
			return (heroSpeciality != null) ? heroSpeciality.Level : 0;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00022400 File Offset: 0x00020600
		public override bool IsTroopUpgradeable(PartyBase party, CharacterObject character)
		{
			bool flag = base.IsTroopUpgradeable(party, character);
			bool flag2 = !flag;
			bool result;
			if (flag2)
			{
				TKLog.Instance.Debug(string.Format("[升级判定] 原生逻辑禁止升级 | 兵种={0}", (character != null) ? character.Name : null));
				result = false;
			}
			else
			{
				Hero partyLeader = this.GetPartyLeader(party);
				bool flag3 = partyLeader == null || character == null;
				if (flag3)
				{
					TKLog.Instance.Debug(string.Format("[升级判定] 领袖/兵种为空，沿用原生判定 | 领袖={0} | 兵种={1}", (partyLeader != null) ? partyLeader.Name : null, (character != null) ? character.Name : null));
					result = true;
				}
				else
				{
					bool flag4 = this.IsTier6HanSpecialTroop(character) && !this.IsAllowedToUpgradeTier6HanTroop(partyLeader, character);
					if (flag4)
					{
						result = false;
					}
					else
					{
						bool flag5 = this.IsSpecialTier5Troop(character) || character.Tier == 7;
						result = (!flag5 || this.CheckSpecialTroopUpgradeLimit(party, partyLeader, character));
					}
				}
			}
			return result;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x000224E4 File Offset: 0x000206E4
		public override bool CanPartyUpgradeTroopToTarget(PartyBase upgradingParty, CharacterObject upgradeableCharacter, CharacterObject upgradeTarget)
		{
			bool flag = base.CanPartyUpgradeTroopToTarget(upgradingParty, upgradeableCharacter, upgradeTarget);
			bool flag2 = !flag;
			bool result;
			if (flag2)
			{
				TKLog.Instance.Debug(string.Format("[目标升级判定] 原生逻辑禁止升级 | 源兵种={0} | 目标={1}", (upgradeableCharacter != null) ? upgradeableCharacter.Name : null, (upgradeTarget != null) ? upgradeTarget.Name : null));
				result = false;
			}
			else
			{
				Hero partyLeader = this.GetPartyLeader(upgradingParty);
				bool flag3 = partyLeader == null || upgradeableCharacter == null || upgradeTarget == null;
				if (flag3)
				{
					TKLog.Instance.Debug(string.Format("[目标升级判定] 领袖/兵种为空，沿用原生判定 | 领袖={0}", (partyLeader != null) ? partyLeader.Name : null));
					result = true;
				}
				else
				{
					bool flag4 = this.IsTier6HanSpecialTroop(upgradeableCharacter) && !this.IsAllowedToUpgradeTier6HanTroop(partyLeader, upgradeableCharacter);
					if (flag4)
					{
						result = false;
					}
					else
					{
						bool flag5 = this.IsSpecialTier5Troop(upgradeableCharacter) || (upgradeableCharacter.Tier == 7 && upgradeTarget.Tier == 8);
						result = (!flag5 || this.CheckSpecialTroopTargetUpgradeLimit(upgradingParty, partyLeader, upgradeableCharacter, upgradeTarget));
					}
				}
			}
			return result;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000225D8 File Offset: 0x000207D8
		private Hero GetPartyLeader(PartyBase party)
		{
			MobileParty mobileParty = party.MobileParty;
			bool flag = mobileParty != null && !mobileParty.IsGarrison;
			Hero result;
			if (flag)
			{
				result = party.LeaderHero;
			}
			else
			{
				MobileParty mobileParty2 = party.MobileParty;
				bool flag2 = mobileParty2 != null && mobileParty2.IsGarrison;
				if (flag2)
				{
					GarrisonPartyComponent garrisonPartyComponent = party.MobileParty.PartyComponent as GarrisonPartyComponent;
					Hero hero;
					if (garrisonPartyComponent == null)
					{
						hero = null;
					}
					else
					{
						Settlement settlement = garrisonPartyComponent.Settlement;
						if (settlement == null)
						{
							hero = null;
						}
						else
						{
							Clan ownerClan = settlement.OwnerClan;
							hero = ((ownerClan != null) ? ownerClan.Leader : null);
						}
					}
					result = hero;
				}
				else
				{
					result = party.LeaderHero;
				}
			}
			return result;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00022668 File Offset: 0x00020868
		private bool IsTier6HanSpecialTroop(CharacterObject character)
		{
			if (character != null)
			{
				int tier = character.Tier;
				if (tier == 6)
				{
					string stringId = character.StringId;
					if (stringId == "sili_sol_6005" || stringId == "sili_sol_6004")
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000226B4 File Offset: 0x000208B4
		private bool IsSpecialTier5Troop(CharacterObject character)
		{
			return character != null && character.Tier == 5 && character.StringId == "caocao_sol_013";
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000226E8 File Offset: 0x000208E8
		private int Calculate8TierTroopCount(PartyBase party)
		{
			int num = 0;
			TroopRoster troopRoster;
			if (party == null)
			{
				troopRoster = null;
			}
			else
			{
				MobileParty mobileParty = party.MobileParty;
				troopRoster = ((mobileParty != null) ? mobileParty.MemberRoster : null);
			}
			bool flag = troopRoster == null;
			int result;
			if (flag)
			{
				TKLog.Instance.Warning("[8级兵种升级判定] 部队名册为空，统计结果为0");
				result = num;
			}
			else
			{
				MobileParty mobileParty2 = party.MobileParty;
				bool flag2 = ((mobileParty2 != null) ? mobileParty2.MemberRoster : null) != null;
				if (flag2)
				{
					for (int i = 0; i < party.MobileParty.MemberRoster.Count; i++)
					{
						TroopRosterElement elementCopyAtIndex = party.MobileParty.MemberRoster.GetElementCopyAtIndex(i);
						CharacterObject character = elementCopyAtIndex.Character;
						bool flag3 = character != null && !character.IsHero && character.Tier == 8;
						if (flag3)
						{
							num += elementCopyAtIndex.Number;
						}
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000227C8 File Offset: 0x000209C8
		private LordRecruitmentBehavior GetLordRecruitmentBehavior()
		{
			Campaign campaign = Campaign.Current;
			LordRecruitmentBehavior lordRecruitmentBehavior;
			if (campaign == null)
			{
				lordRecruitmentBehavior = null;
			}
			else
			{
				ICampaignBehaviorManager campaignBehaviorManager = campaign.CampaignBehaviorManager;
				lordRecruitmentBehavior = ((campaignBehaviorManager != null) ? campaignBehaviorManager.GetBehavior<LordRecruitmentBehavior>() : null);
			}
			LordRecruitmentBehavior lordRecruitmentBehavior2 = lordRecruitmentBehavior;
			bool flag = lordRecruitmentBehavior2 == null;
			if (flag)
			{
				TKLog.Instance.Warning("LordRecruitmentBehavior 未找到");
			}
			return lordRecruitmentBehavior2;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00022814 File Offset: 0x00020A14
		private bool IsAllowedToUpgradeTier6HanTroop(Hero leader, CharacterObject character)
		{
			bool result;
			try
			{
				Kingdom kingdom = leader.Clan.Kingdom;
				string text = (kingdom != null) ? kingdom.StringId : null;
				bool flag = text == null;
				if (flag)
				{
					TKLog.Instance.Debug(string.Format("[Tier6校验] 领袖{0}无所属王国，禁止升级大汉兵种", leader.Name));
					result = false;
				}
				else
				{
					TKLog.Instance.Debug(string.Format("[Tier6校验] 领袖={0} | 王国={1} | 兵种={2}", leader.Name, text, character.Name));
					bool flag2 = text == "liuxie" || text == "liuchong";
					bool flag3 = flag2;
					if (flag3)
					{
						bool flag4 = (text == "liuxie" && character.StringId == "sili_sol_6005") || (text == "liuchong" && character.StringId == "sili_sol_6004");
						bool flag5 = flag4;
						if (flag5)
						{
							TKLog.Instance.Debug(string.Format("[Tier6校验] 领袖{0}（{1}）禁止升级{2}", leader.Name, text, character.Name));
							result = false;
						}
						else
						{
							result = true;
						}
					}
					else
					{
						TKLog.Instance.Debug(string.Format("[Tier6校验] 领袖{0}（{1}）禁止升级所有大汉Tier6兵种", leader.Name, text));
						result = false;
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("[Tier6校验异常] 领袖={0} | 错误：{1}\n堆栈：{2}", leader.Name, ex.Message, ex.StackTrace));
				result = false;
			}
			return result;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00022998 File Offset: 0x00020B98
		private bool CheckSpecialTroopUpgradeLimit(PartyBase party, Hero leader, CharacterObject character)
		{
			bool result;
			try
			{
				LordRecruitmentBehavior lordRecruitmentBehavior = this.GetLordRecruitmentBehavior();
				bool flag = lordRecruitmentBehavior == null;
				if (flag)
				{
					TKLog.Instance.Debug(string.Format("[数量限制] 无Behavior实例，禁止{0}升级", character.Name));
					result = false;
				}
				else
				{
					List<CharacterObject> leaderSpecialCharacter = lordRecruitmentBehavior.GetHeroSpecialSoliderObjects(leader.StringId);
					bool flag2 = leaderSpecialCharacter.Count == 0;
					if (flag2)
					{
						TKLog.Instance.Debug(string.Format("[数量限制] 领袖{0}无专属8级兵种配置，禁止升级", leader.Name));
						result = false;
					}
					else
					{
						CharacterObject[] upgradeTargets = character.UpgradeTargets;
						bool flag3 = upgradeTargets != null && upgradeTargets.Any((CharacterObject target) => target != null && leaderSpecialCharacter.Contains(target));
						bool flag4 = !flag3;
						if (flag4)
						{
							TKLog.Instance.Debug(string.Format("[数量限制] {0}的升级目标不在领袖{1}专属列表中，禁止升级", character.Name, leader.Name));
							result = false;
						}
						else
						{
							result = this.CheckTroopUpgradeNumberLimit(leader, party, character);
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("[数量限制异常] 领袖={0} | 兵种={1} | 错误：{2}\n堆栈：{3}", new object[]
				{
					leader.Name,
					character.Name,
					ex.Message,
					ex.StackTrace
				}));
				result = true;
			}
			return result;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00022AE4 File Offset: 0x00020CE4
		private bool CheckSpecialTroopTargetUpgradeLimit(PartyBase party, Hero leader, CharacterObject upgradeableCharacter, CharacterObject upgradeTarget)
		{
			bool result;
			try
			{
				LordRecruitmentBehavior lordRecruitmentBehavior = this.GetLordRecruitmentBehavior();
				bool flag = lordRecruitmentBehavior == null;
				if (flag)
				{
					TKLog.Instance.Debug(string.Format("[目标限制] 无Behavior实例，禁止{0}升级到{1}", upgradeableCharacter.Name, upgradeTarget.Name));
					result = false;
				}
				else
				{
					List<string> heroSpecialSoliders = lordRecruitmentBehavior.GetHeroSpecialSoliders(leader.StringId);
					bool flag2 = heroSpecialSoliders.Count == 0;
					if (flag2)
					{
						TKLog.Instance.Debug(string.Format("[目标限制] 领袖{0}无专属兵种配置，禁止升级到{1}", leader.Name, upgradeTarget.Name));
						result = false;
					}
					else
					{
						bool flag3 = !heroSpecialSoliders.Contains(upgradeTarget.StringId);
						if (flag3)
						{
							TKLog.Instance.Debug(string.Format("[目标限制] 领袖{0}不允许升级到{1}", leader.Name, upgradeTarget.Name));
							result = false;
						}
						else
						{
							result = this.CheckTroopUpgradeNumberLimit(leader, party, upgradeableCharacter);
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("[目标限制异常] 领袖={0} | 源兵种={1} | 目标={2} | 错误：{3}\n堆栈：{4}", new object[]
				{
					leader.Name,
					upgradeableCharacter.Name,
					upgradeTarget.Name,
					ex.Message,
					ex.StackTrace
				}));
				result = false;
			}
			return result;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00022C20 File Offset: 0x00020E20
		private bool CheckTroopUpgradeNumberLimit(Hero leader, PartyBase party, CharacterObject character)
		{
			int heroSpecialMaxNumbers = SpecialSoliderCalculator.GetHeroSpecialMaxNumbers(leader);
			TKLog.Instance.Debug(string.Format("[数量上限] 领袖{0}的8级兵种上限：{1}", leader.Name, heroSpecialMaxNumbers));
			bool flag = heroSpecialMaxNumbers <= 0;
			bool result;
			if (flag)
			{
				TKLog.Instance.Warning(string.Format("[数量上限] 领袖{0}的8级兵种上限≤0，禁止升级", leader.Name));
				result = false;
			}
			else
			{
				int num = this.Calculate8TierTroopCount(party);
				bool flag2 = num < heroSpecialMaxNumbers;
				TKLog.Instance.Debug(string.Format("[数量上限判定] 领袖：{0} | 源兵种：{1} | ", leader.Name, character.Name) + string.Format("当前8级总数：{0} | 上限：{1} | ", num, heroSpecialMaxNumbers) + string.Format("允许升级：{0} | 剩余名额：{1}", flag2, heroSpecialMaxNumbers - num));
				result = flag2;
			}
			return result;
		}
	}
}
