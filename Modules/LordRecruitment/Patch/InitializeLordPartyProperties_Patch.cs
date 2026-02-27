using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Patch
{
	// Token: 0x020001DE RID: 478
	[HarmonyPatch(typeof(LordPartyComponent), "InitializeLordPartyProperties")]
	public class InitializeLordPartyProperties_Patch
	{
		// Token: 0x06000F0C RID: 3852 RVA: 0x0008D164 File Offset: 0x0008B364
		private static void Postfix(LordPartyComponent __instance, MobileParty mobileParty)
		{
			try
			{
				bool flag = mobileParty == null || ((__instance != null) ? __instance.Owner : null) == null;
				if (flag)
				{
					TKLog.Instance.Warning("[LordInit] 部队/领主为空，跳过初始化控制");
				}
				else
				{
					Hero owner = __instance.Owner;
					Clan clan = owner.Clan;
					Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
					bool flag2 = kingdom == null;
					if (flag2)
					{
						TKLog.Instance.Warning(string.Format("{0}无所属王国，无法获取派系基础兵种，跳过替换", owner.Name));
					}
					else
					{
						bool flag3 = owner == Hero.MainHero || mobileParty.IsCaravan;
						if (flag3)
						{
							string str = (owner == Hero.MainHero) ? string.Format("玩家家族成员 {0}", owner.Name) : string.Format("非领主部队 {0}（类型：商队", mobileParty.Name);
							TKLog.Instance.Debug("[LordInit] 跳过 " + str + " 的部队初始化");
						}
						else
						{
							bool flag4 = owner.Culture == null;
							if (flag4)
							{
								TKLog.Instance.Warning(string.Format("[LordInit] 领主 {0} 无有效文化信息，跳过兵种替换", owner.Name));
							}
							else
							{
								TKLog.Instance.Debug(string.Format("[LordInit] 开始处理领主 {0} 部队初始化，原部队人数：{1}", owner.Name, mobileParty.MemberRoster.TotalManCount));
								CharacterObject factionBasicTroop = GameSoldierUtil.GetFactionBasicTroop(kingdom);
								bool flag5 = factionBasicTroop == null;
								if (flag5)
								{
									TKLog.Instance.Warning(string.Format("{0}所属王国[{1}]无有效基础兵种，跳过替换", owner.Name, kingdom.Name));
								}
								int replaceTotalCount = 0;
								InitializeLordPartyProperties_Patch.ProcessTroopReplacement(mobileParty, owner, kingdom, factionBasicTroop, ref replaceTotalCount);
								GameSoldierUtil.AddHeroSpecialTroops(mobileParty, owner);
								bool flag6 = Clan.PlayerClan != null && owner.Clan != Clan.PlayerClan;
								if (flag6)
								{
									InitializeLordPartyProperties_Patch.SupplementMidTierTroops(mobileParty, owner, kingdom, factionBasicTroop);
								}
								InitializeLordPartyProperties_Patch.UpdatePartyVisualAndLog(mobileParty, owner, replaceTotalCount);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[LordInit] 执行异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
			}
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0008D378 File Offset: 0x0008B578
		private static void ProcessTroopReplacement(MobileParty mobileParty, Hero leaderHero, Kingdom leaderKingdom, CharacterObject factionBasicTroop, ref int replaceTotalCount)
		{
			for (int i = mobileParty.MemberRoster.Count - 1; i >= 0; i--)
			{
				TroopRosterElement elementCopyAtIndex = mobileParty.MemberRoster.GetElementCopyAtIndex(i);
				CharacterObject character = elementCopyAtIndex.Character;
				bool flag = character == null || character.IsHero || character.Occupation == 2;
				if (!flag)
				{
					CultureObject culture = character.Culture;
					string text = (culture != null) ? culture.StringId : null;
					bool flag2 = string.IsNullOrEmpty(text);
					if (flag2)
					{
						TKLog.Instance.Warning(string.Format("[LordInit] 原兵种 {0} 无有效文化，跳过替换", character.Name));
					}
					else
					{
						GameSoldierUtil.ReplaceTroopIfNeeded(mobileParty, leaderHero, leaderKingdom, character, text, factionBasicTroop, elementCopyAtIndex, i, ref replaceTotalCount);
					}
				}
			}
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0008D430 File Offset: 0x0008B630
		private static void SupplementMidTierTroops(MobileParty mobileParty, Hero leaderHero, Kingdom leaderKingdom, CharacterObject factionBasicTroop)
		{
			try
			{
				TKLog.Instance.Debug(string.Format("[LordInit] 为玩家家族领主 {0} 补充中等级兵种", leaderHero.Name));
				GameSoldierUtil.SupplementMidTierTroopsIfMissing(mobileParty, leaderHero, leaderKingdom, factionBasicTroop);
				TKLog.Instance.Debug(string.Format("[LordInit] 中等级兵种补充逻辑执行完成，当前部队总人数：{0}", mobileParty.MemberRoster.TotalManCount));
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[LordInit] 补充中等级兵种异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
			}
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0008D4C8 File Offset: 0x0008B6C8
		private static void UpdatePartyVisualAndLog(MobileParty mobileParty, Hero leaderHero, int replaceTotalCount)
		{
			bool flag = replaceTotalCount > 0;
			if (flag)
			{
				mobileParty.Party.SetVisualAsDirty();
				TKLog.Instance.Debug(string.Format("[LordInit] 领主 {0} 部队初始化完成，共替换 {1} 种兵种，当前部队人数：{2}", leaderHero.Name, replaceTotalCount, mobileParty.MemberRoster.TotalManCount));
			}
			else
			{
				TKLog.Instance.Debug(string.Format("[LordInit] 领主 {0} 部队无需要替换的兵种，初始化完成", leaderHero.Name));
			}
		}
	}
}
