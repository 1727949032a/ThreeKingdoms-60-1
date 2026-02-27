using System;
using System.Reflection;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200002E RID: 46
	[HarmonyPatch(typeof(LeaveTroopsToSettlementAction), "ApplyInternal")]
	public static class LeaveTroopsToSettlementActionPatch
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x0000F530 File Offset: 0x0000D730
		[HarmonyPrefix]
		private static bool Prefix(MobileParty mobileParty, Settlement settlement, ref int numberOfTroopsWillBeLeft, bool archersAreHighPriority)
		{
			bool result;
			try
			{
				LeaveTroopsToSettlementActionPatch.SafeApplyInternal(mobileParty, settlement, numberOfTroopsWillBeLeft, archersAreHighPriority);
				result = false;
			}
			catch (Exception ex)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Error("[LeaveTroopsToSettlementAction] 安全执行异常: " + ex.Message);
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000F588 File Offset: 0x0000D788
		private static void SafeApplyInternal(MobileParty mobileParty, Settlement settlement, int numberOfTroopsWillBeLeft, bool archersAreHighPriority)
		{
			bool flag = mobileParty == null || settlement == null || mobileParty.Party == null;
			if (!flag)
			{
				bool flag2 = mobileParty.IsVillager || mobileParty.IsCaravan;
				if (!flag2)
				{
					CharacterObject characterSafely = LeaveTroopsToSettlementActionPatch.GetCharacterSafely(mobileParty, settlement, numberOfTroopsWillBeLeft, archersAreHighPriority);
					bool flag3 = characterSafely == null;
					if (!flag3)
					{
						LeaveTroopsToSettlementActionPatch.ExecuteTroopTransfer(mobileParty, settlement, characterSafely, numberOfTroopsWillBeLeft);
					}
				}
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000F5E4 File Offset: 0x0000D7E4
		private static CharacterObject GetCharacterSafely(MobileParty mobileParty, Settlement settlement, int numberOfTroopsWillBeLeft, bool archersAreHighPriority)
		{
			CharacterObject result;
			try
			{
				bool flag = numberOfTroopsWillBeLeft > 0;
				if (flag)
				{
					result = LeaveTroopsToSettlementActionPatch.GetCharacterFromParty(mobileParty.Party, mobileParty.MemberRoster.TotalRegulars, archersAreHighPriority);
				}
				else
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
					bool flag2 = obj == null;
					if (flag2)
					{
						result = null;
					}
					else
					{
						result = LeaveTroopsToSettlementActionPatch.GetCharacterFromParty(settlement.Town.GarrisonParty.Party, settlement.Town.GarrisonParty.MemberRoster.TotalRegulars, false);
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Error("[GetCharacterSafely] 获取角色异常: " + ex.Message);
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000F6A8 File Offset: 0x0000D8A8
		private static CharacterObject GetCharacterFromParty(PartyBase party, int totalRegulars, bool preferArchers)
		{
			bool flag = party == null || totalRegulars <= 0;
			CharacterObject result;
			if (flag)
			{
				result = null;
			}
			else
			{
				int num = preferArchers ? 4 : 1;
				CharacterObject characterObject = null;
				for (int i = 0; i < num; i++)
				{
					int num2 = MBRandom.RandomInt(totalRegulars);
					MethodInfo getCharacterFromPartyRankMethod = LeaveTroopsToSettlementActionPatch.GetCharacterFromPartyRankMethod;
					object obj = (getCharacterFromPartyRankMethod != null) ? getCharacterFromPartyRankMethod.Invoke(party, new object[]
					{
						num2,
						null,
						null,
						0,
						true
					}) : null;
					bool flag2 = obj is bool && (bool)obj;
					if (flag2)
					{
						ParameterInfo[] parameters = LeaveTroopsToSettlementActionPatch.GetCharacterFromPartyRankMethod.GetParameters();
						characterObject = LeaveTroopsToSettlementActionPatch.GetCharacterFromRoster(party, num2, preferArchers);
						bool flag3 = characterObject != null && (!preferArchers || characterObject.IsRanged);
						if (flag3)
						{
							break;
						}
					}
				}
				result = characterObject;
			}
			return result;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000F784 File Offset: 0x0000D984
		private static CharacterObject GetCharacterFromRoster(PartyBase party, int partyRank, bool preferArchers)
		{
			int num = 0;
			for (int i = 0; i < party.MemberRoster.Count; i++)
			{
				TroopRosterElement elementCopyAtIndex = party.MemberRoster.GetElementCopyAtIndex(i);
				CharacterObject character = elementCopyAtIndex.Character;
				bool flag = character != null && !character.IsHero;
				if (flag)
				{
					num += elementCopyAtIndex.Number - elementCopyAtIndex.WoundedNumber;
					bool flag2 = num > partyRank;
					if (flag2)
					{
						return elementCopyAtIndex.Character;
					}
				}
			}
			return null;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000F80C File Offset: 0x0000DA0C
		private static void ExecuteTroopTransfer(MobileParty mobileParty, Settlement settlement, CharacterObject character, int numberOfTroopsWillBeLeft)
		{
			bool flag = character == null;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Warning(string.Format("转移失败：兵种为NULL | 部队：{0}| 定居点：{1}", (mobileParty != null) ? mobileParty.Name : null, (settlement != null) ? settlement.Name : null));
				}
			}
			else
			{
				bool flag2 = mobileParty == null;
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Error(string.Format("转移失败：移动部队为NULL | 兵种：{0}", character.Name));
					}
				}
				else
				{
					object obj;
					if (settlement == null)
					{
						obj = null;
					}
					else
					{
						Town town = settlement.Town;
						obj = ((town != null) ? town.GarrisonParty : null);
					}
					bool flag3 = obj == null;
					if (flag3)
					{
						ILogger instance3 = TKLog.Instance;
						if (instance3 != null)
						{
							instance3.Error(string.Format("转移失败：定居点/驻军为空 | 部队：{0}| 兵种：{1}", mobileParty.Name, character.Name));
						}
					}
					else
					{
						string text = (numberOfTroopsWillBeLeft > 0) ? "留下到驻军" : "从驻军取出";
						ILogger instance4 = TKLog.Instance;
						if (instance4 != null)
						{
							instance4.Information(string.Format(" 开始转移 | 类型：{0} | 部队：{1} | 定居点：{2}| 兵种：{3}| 请求数量：{4}", new object[]
							{
								text,
								mobileParty.Name,
								settlement.Name,
								character.Name,
								numberOfTroopsWillBeLeft
							}));
						}
						bool flag4 = numberOfTroopsWillBeLeft > 0;
						if (flag4)
						{
							int troopCount = mobileParty.MemberRoster.GetTroopCount(character);
							int num = Math.Min(numberOfTroopsWillBeLeft, troopCount);
							bool flag5 = num < numberOfTroopsWillBeLeft;
							if (flag5)
							{
								ILogger instance5 = TKLog.Instance;
								if (instance5 != null)
								{
									instance5.Warning(string.Format("留下士兵：{0} | 部队可用：{1} | 实际留下：{2}", numberOfTroopsWillBeLeft, troopCount, num));
								}
							}
							mobileParty.MemberRoster.AddToCounts(character, -num, false, 0, 0, true, -1);
							settlement.Town.GarrisonParty.MemberRoster.AddToCounts(character, num, false, 0, 0, true, -1);
							ILogger instance6 = TKLog.Instance;
							if (instance6 != null)
							{
								instance6.Debug(string.Format("完成留下操作 | 部队：{0} | 定居点：{1}| 兵种：{2} | 实际留下：{3} | 部队剩余该兵种：{4} | 驻军新增后：{5}", new object[]
								{
									mobileParty.Name,
									settlement.Name,
									character.Name,
									num,
									mobileParty.MemberRoster.GetTroopCount(character),
									settlement.Town.GarrisonParty.MemberRoster.GetTroopCount(character)
								}));
							}
						}
						else
						{
							int num2 = Math.Abs(numberOfTroopsWillBeLeft);
							int troopCount2 = settlement.Town.GarrisonParty.MemberRoster.GetTroopCount(character);
							int num3 = Math.Min(num2, troopCount2);
							bool flag6 = num3 < num2;
							if (flag6)
							{
								ILogger instance7 = TKLog.Instance;
								if (instance7 != null)
								{
									instance7.Warning(string.Format("取出数量调整 | 请求取出：{0} | 驻军可用：{1} | 实际取出：{2}", num2, troopCount2, num3));
								}
							}
							settlement.Town.GarrisonParty.MemberRoster.AddToCounts(character, -num3, false, 0, 0, true, -1);
							mobileParty.MemberRoster.AddToCounts(character, num3, false, 0, 0, true, -1);
							ILogger instance8 = TKLog.Instance;
							if (instance8 != null)
							{
								instance8.Debug(string.Format("完成取出操作 | 部队：{0} | 定居点：{1}| 兵种：{2} | 实际取出：{3} | 驻军剩余该兵种：{4} | 部队新增后：{5}", new object[]
								{
									mobileParty.Name,
									settlement.Name,
									character.Name,
									num3,
									settlement.Town.GarrisonParty.MemberRoster.GetTroopCount(character),
									mobileParty.MemberRoster.GetTroopCount(character)
								}));
							}
						}
						mobileParty.Party.SetVisualAsDirty();
						settlement.Town.GarrisonParty.Party.SetVisualAsDirty();
						ILogger instance9 = TKLog.Instance;
						if (instance9 != null)
						{
							instance9.Debug("转移流程结束,视觉显示已更新");
						}
					}
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000FB94 File Offset: 0x0000DD94
		[HarmonyPostfix]
		private static void Postfix(MobileParty mobileParty, Settlement settlement, ref int numberOfTroopsWillBeLeft, bool archersAreHighPriority)
		{
			try
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Information(string.Format("Postfix| 部队：{0} | 定居点：{1}| 请求数量：{2}", mobileParty.Name, settlement.Name, numberOfTroopsWillBeLeft));
				}
				int numberOfAllMembers = mobileParty.Party.NumberOfAllMembers;
				int numberOfAllMembers2 = settlement.Town.GarrisonParty.Party.NumberOfAllMembers;
				bool flag = numberOfTroopsWillBeLeft > 0 && numberOfTroopsWillBeLeft > numberOfAllMembers;
				if (flag)
				{
					numberOfTroopsWillBeLeft = numberOfAllMembers;
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug(string.Format("修正超出部队数量的转移请求: {0}", numberOfTroopsWillBeLeft));
					}
				}
				else
				{
					bool flag2 = numberOfTroopsWillBeLeft < 0 && Math.Abs(numberOfTroopsWillBeLeft) > numberOfAllMembers2;
					if (flag2)
					{
						numberOfTroopsWillBeLeft = -numberOfAllMembers2;
						ILogger instance3 = TKLog.Instance;
						if (instance3 != null)
						{
							instance3.Debug(string.Format("修正超出驻军数量的转移请求: {0}", numberOfTroopsWillBeLeft));
						}
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance4 = TKLog.Instance;
				if (instance4 != null)
				{
					instance4.Error("has err: " + ex.Message);
				}
			}
		}

		// Token: 0x040000A7 RID: 167
		private static readonly MethodInfo GetCharacterFromPartyRankMethod = typeof(PartyBase).GetMethod("GetCharacterFromPartyRank", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
