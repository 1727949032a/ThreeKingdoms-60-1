using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment
{
	// Token: 0x020001D9 RID: 473
	public static class SpecialSoliderCalculator
	{
		// Token: 0x06000EFF RID: 3839 RVA: 0x0008C388 File Offset: 0x0008A588
		public static int GetHeroSpecialMaxNumbers(Hero hero)
		{
			bool flag = ((hero != null) ? hero.Clan : null) == null;
			int result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("英雄/家族为空，返回默认值");
				}
				result = 15;
			}
			else
			{
				try
				{
					int num = hero.Clan.Tier * 5;
					int num2 = 0;
					bool flag2 = hero.Clan.Settlements != null;
					if (flag2)
					{
						num2 = hero.Clan.Settlements.Sum((Settlement s) => s.IsTown ? 2 : (s.IsCastle ? 1 : 0));
					}
					int num3 = hero.GetSkillValue(DefaultSkills.Leadership) / 50;
					int num4 = 0;
					TKCampaign tkcampaign = TKCampaign.Current;
					HeroOfficialPosition heroOfficialPosition;
					if (tkcampaign == null)
					{
						heroOfficialPosition = null;
					}
					else
					{
						OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
						heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(hero) : null);
					}
					HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
					bool flag3 = heroOfficialPosition2 != null;
					if (flag3)
					{
						OfficialPosition heroMilitaryOP = heroOfficialPosition2.GetHeroMilitaryOP();
						num4 = (int)(((heroMilitaryOP != null) ? heroMilitaryOP.Level : 0U) * 2U);
					}
					int num5 = 5 + num + num2 + num3 + num4;
					bool isClanLeader = hero.IsClanLeader;
					if (isClanLeader)
					{
						num5 += 5;
					}
					bool isKingdomLeader = hero.IsKingdomLeader;
					if (isKingdomLeader)
					{
						num5 += 10;
					}
					num5 = Math.Max(num5, 0);
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug(string.Format("{0} 最大特殊士兵数={1} ", hero.Name, num5) + string.Format("(基础={0}, 家族等级={1}, 城池={2}, 领导力={3}, 官职={4}, 领袖加成={5})", new object[]
						{
							5,
							num,
							num2,
							num3,
							num4,
							num5 - (5 + num + num2 + num3 + num4)
						}));
					}
					result = num5;
				}
				catch (Exception ex)
				{
					ILogger instance3 = TKLog.Instance;
					if (instance3 != null)
					{
						instance3.Error<Exception>(string.Format("{0}最大数量失败，错误：{1}", hero.Name, ex.Message), ex);
					}
					result = 15;
				}
			}
			return result;
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0008C590 File Offset: 0x0008A790
		public static int GetHeroSpecialMaxNumbersToParty(Hero hero, List<CharacterObject> heroSpecificSoliders)
		{
			bool flag = hero == null || heroSpecificSoliders == null || heroSpecificSoliders.Count == 0;
			int result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("英雄/专属士兵列表为空，返回0");
				}
				result = 0;
			}
			else
			{
				try
				{
					int num = 0;
					MobileParty partyBelongedTo = hero.PartyBelongedTo;
					bool flag2 = ((partyBelongedTo != null) ? partyBelongedTo.Party : null) == null || hero.PartyBelongedTo.LeaderHero == null;
					if (flag2)
					{
						ILogger instance2 = TKLog.Instance;
						if (instance2 != null)
						{
							instance2.Debug(string.Format("{0}无所属队伍，返回0", hero.Name));
						}
						result = 0;
					}
					else
					{
						PartyBase party = hero.PartyBelongedTo.Party;
						bool flag3 = party.NumberOfAllMembers < 40;
						if (flag3)
						{
							ILogger instance3 = TKLog.Instance;
							if (instance3 != null)
							{
								instance3.Debug(string.Format("{0}部队人数{1} < {2}，返回0", hero.Name, party.NumberOfAllMembers, 40));
							}
							result = 0;
						}
						else
						{
							num += SpecialSoliderCalculator.CountSolidersInRoster(party.MemberRoster, heroSpecificSoliders);
							bool flag4 = hero.IsClanLeader && hero.Clan.Settlements != null;
							if (flag4)
							{
								foreach (Settlement settlement in hero.Clan.Settlements)
								{
									bool flag5;
									if (settlement.IsCastle || settlement.IsTown)
									{
										Town town = settlement.Town;
										object obj;
										if (town == null)
										{
											obj = null;
										}
										else
										{
											MobileParty garrisonParty = town.GarrisonParty;
											obj = ((garrisonParty != null) ? garrisonParty.Party : null);
										}
										flag5 = (obj != null);
									}
									else
									{
										flag5 = false;
									}
									bool flag6 = flag5;
									if (flag6)
									{
										PartyBase party2 = settlement.Town.GarrisonParty.Party;
										num += SpecialSoliderCalculator.CountSolidersInRoster(party2.MemberRoster, heroSpecificSoliders);
									}
								}
							}
							ILogger instance4 = TKLog.Instance;
							if (instance4 != null)
							{
								instance4.Debug(string.Format("{0} 当前特殊士兵数={1} (专属士兵列表数={2})", hero.Name, num, heroSpecificSoliders.Count));
							}
							result = num;
						}
					}
				}
				catch (Exception ex)
				{
					ILogger instance5 = TKLog.Instance;
					if (instance5 != null)
					{
						instance5.Error<Exception>(string.Format("计算{0}当前数量失败，错误：{1}", hero.Name, ex.Message), ex);
					}
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0008C7EC File Offset: 0x0008A9EC
		private static int CountSolidersInRoster(TroopRoster roster, List<CharacterObject> targetSoliders)
		{
			bool flag = roster == null || roster.Count == 0 || targetSoliders == null || targetSoliders.Count == 0;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = 0;
				for (int i = 0; i < roster.Count; i++)
				{
					TroopRosterElement elementCopyAtIndex = roster.GetElementCopyAtIndex(i);
					bool flag2 = elementCopyAtIndex.Character != null && targetSoliders.Contains(elementCopyAtIndex.Character);
					if (flag2)
					{
						num += elementCopyAtIndex.Number;
					}
				}
				result = num;
			}
			return result;
		}
	}
}
