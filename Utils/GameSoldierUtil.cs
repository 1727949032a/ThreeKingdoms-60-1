using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x0200000A RID: 10
	public static class GameSoldierUtil
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00007FB8 File Offset: 0x000061B8
		private static CharacterObject GetCharacterObjectSafely(string troopId, int recursionDepth = 0)
		{
			bool flag = recursionDepth > 1;
			CharacterObject result;
			if (flag)
			{
				TKLog.Instance.Error("递归深度超限，troopId=" + troopId);
				result = null;
			}
			else
			{
				CharacterObject characterObject = CharacterObject.Find(troopId);
				bool flag2 = characterObject != null;
				if (flag2)
				{
					bool flag3 = characterObject.Name == null || string.IsNullOrEmpty(characterObject.Name.ToString());
					if (flag3)
					{
						TKLog.Instance.Error("兵种 " + troopId + " 的本地化文本无效");
					}
					result = characterObject;
				}
				else
				{
					bool flag4 = recursionDepth == 0 && troopId != "sili_sol_2001";
					if (flag4)
					{
						TKLog.Instance.Debug("兵种 " + troopId + " 未找到，尝试使用默认兵种 sili_sol_2001");
						result = GameSoldierUtil.GetCharacterObjectSafely("sili_sol_2001", 1);
					}
					else
					{
						TKLog.Instance.Error("兵种 " + troopId + " 未找到，且无法获取默认兵种");
						result = null;
					}
				}
			}
			return result;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000080A0 File Offset: 0x000062A0
		public static CharacterObject GetFactionBasicTroop(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			CharacterObject result;
			if (flag)
			{
				TKLog.Instance.Debug(" Kingdom 为 null，使用默认兵种");
				result = GameSoldierUtil.GetCharacterObjectSafely("sili_sol_2001", 0);
			}
			else
			{
				string text2;
				string text = GameSoldierUtil.KingdomToBasicTroopMap.TryGetValue(kingdom.StringId, out text2) ? text2 : "sili_sol_2001";
				CharacterObject characterObjectSafely = GameSoldierUtil.GetCharacterObjectSafely(text, 0);
				bool flag2 = characterObjectSafely == null;
				if (flag2)
				{
					TKLog.Instance.Error("无法获取有效兵种对象，Kingdom " + kingdom.StringId + ", TroopId " + text);
					result = null;
				}
				else
				{
					GameSoldierUtil.SetKingdomLeaderClanBasicTroop(kingdom, characterObjectSafely);
					result = characterObjectSafely;
				}
			}
			return result;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000813C File Offset: 0x0000633C
		private static void SetKingdomLeaderClanBasicTroop(Kingdom kingdom, CharacterObject basicTroop)
		{
			bool flag;
			if (kingdom == null)
			{
				flag = (null != null);
			}
			else
			{
				Hero leader = kingdom.Leader;
				flag = (((leader != null) ? leader.Clan : null) != null);
			}
			bool flag2 = flag && basicTroop != null;
			if (flag2)
			{
				bool flag3 = basicTroop.Name != null && !string.IsNullOrEmpty(basicTroop.Name.ToString());
				if (flag3)
				{
					kingdom.Leader.Clan.BasicTroop = basicTroop;
					TKLog.Instance.Debug(string.Format("设置 {0} 的基础兵种为 {1}", kingdom.Leader.Clan.Name, basicTroop.Name));
				}
				else
				{
					TKLog.Instance.Error("兵种 " + basicTroop.StringId + " 的本地化文本无效，跳过设置");
				}
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000081FC File Offset: 0x000063FC
		public static CharacterObject FindEquivalentTroopInTroopTree(CharacterObject originalTroop, CharacterObject basicTroop)
		{
			bool flag = originalTroop == null || basicTroop == null;
			CharacterObject result;
			if (flag)
			{
				TKLog.Instance.Error("原兵种/基础兵种为空，无法匹配兵种树");
				result = originalTroop;
			}
			else
			{
				int targetTier = originalTroop.Tier;
				bool isMounted = originalTroop.IsMounted;
				bool isRanged = originalTroop.IsRanged;
				TKLog.Instance.Debug(string.Format("开始匹配兵种树：基础兵种[{0}] | 目标等级T {1} | 骑[{2}] | 射[{3}]", new object[]
				{
					basicTroop.Name,
					targetTier,
					isMounted,
					isRanged
				}));
				List<CharacterObject> list = new List<CharacterObject>();
				GameSoldierUtil.CollectTroopTreeRecursively(basicTroop, list);
				bool flag2 = list.Count == 0;
				if (flag2)
				{
					TKLog.Instance.Warning(string.Format("基础兵种[{0}]无升级树，直接返回基础兵种", basicTroop.Name));
					result = basicTroop;
				}
				else
				{
					CharacterObject characterObject = list.FirstOrDefault((CharacterObject t) => t.Tier == targetTier && t.IsMounted == isMounted && t.IsRanged == isRanged && GameSoldierUtil.IsValidTroop(t) && t.Occupation == 7 && !t.IsHero);
					bool flag3 = characterObject != null;
					if (flag3)
					{
						TKLog.Instance.Debug(string.Format("兵种树匹配成功：完美匹配[{0}]（T{1}）", characterObject.Name, characterObject.Tier));
						result = characterObject;
					}
					else
					{
						CharacterObject characterObject2 = list.FirstOrDefault((CharacterObject t) => t.Tier == targetTier && t.IsMounted == isMounted && GameSoldierUtil.IsValidTroop(t) && t.Occupation == 7 && !t.IsHero);
						bool flag4 = characterObject2 != null;
						if (flag4)
						{
							TKLog.Instance.Debug(string.Format("兵种树匹配成功：次优匹配[{0}]（T{1}，同等级同骑乘）", characterObject2.Name, characterObject2.Tier));
							result = characterObject2;
						}
						else
						{
							CharacterObject characterObject3 = (from t in list
							where GameSoldierUtil.IsValidTroop(t) && t.Occupation == 7 && !t.IsHero
							orderby (Math.Abs(t.Tier - targetTier) == 0) ? 1 : 0 descending, Math.Abs(t.Tier - targetTier)
							select t).FirstOrDefault<CharacterObject>();
							bool flag5 = characterObject3 != null;
							if (flag5)
							{
								TKLog.Instance.Debug(string.Format("兵种树匹配成功：等级接近匹配[{0}]（T{1}，目标T{2}）", characterObject3.Name, characterObject3.Tier, targetTier));
								result = characterObject3;
							}
							else
							{
								TKLog.Instance.Warning(string.Format("兵种树无有效匹配，返回基础兵种[{0}]", basicTroop.Name));
								result = basicTroop;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000843C File Offset: 0x0000663C
		public static void CollectTroopTreeRecursively(CharacterObject currentTroop, List<CharacterObject> troopTree)
		{
			bool flag = currentTroop == null || troopTree.Contains(currentTroop);
			if (!flag)
			{
				troopTree.Add(currentTroop);
				foreach (CharacterObject currentTroop2 in currentTroop.UpgradeTargets)
				{
					GameSoldierUtil.CollectTroopTreeRecursively(currentTroop2, troopTree);
				}
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000848C File Offset: 0x0000668C
		public static CharacterObject FindEquivalentTroopForCulture(CharacterObject originalTroop, CultureObject targetCulture)
		{
			CharacterObject result;
			try
			{
				TKLog.Instance.Debug(string.Format("开始匹配原兵种:{0}（T{1}），目标文化{2}", (originalTroop != null) ? originalTroop.Name : null, (originalTroop != null) ? new int?(originalTroop.Tier) : null, (targetCulture != null) ? targetCulture.Name : null));
				bool flag = originalTroop == null || targetCulture == null;
				if (flag)
				{
					TKLog.Instance.Error("匹配失败:原兵种/目标文化为空");
					result = null;
				}
				else
				{
					int targetTier = originalTroop.Tier;
					bool isMounted = originalTroop.IsMounted;
					bool isRanged = originalTroop.IsRanged;
					List<CharacterObject> list = new List<CharacterObject>();
					foreach (CharacterObject characterObject in CharacterObject.All)
					{
						bool flag2 = ((characterObject != null) ? characterObject.Culture : null) == null;
						if (!flag2)
						{
							bool flag3 = characterObject.Culture == targetCulture && characterObject.Occupation == 7 && !characterObject.IsHero;
							if (flag3)
							{
								bool flag4 = characterObject.Tier == targetTier && characterObject.IsMounted == isMounted;
								if (flag4)
								{
									list.Add(characterObject);
								}
								else
								{
									bool flag5 = MathF.Abs(characterObject.Tier - targetTier) <= 1 && characterObject.IsMounted == isMounted;
									if (flag5)
									{
										list.Add(characterObject);
									}
								}
							}
						}
					}
					TKLog.Instance.Debug(string.Format("找到{0}个候选兵种", list.Count));
					bool flag6 = list.Count > 0;
					if (flag6)
					{
						CharacterObject characterObject2 = list.FirstOrDefault((CharacterObject c) => c.IsRanged == isRanged && c.Tier == targetTier);
						bool flag7 = characterObject2 != null && GameSoldierUtil.IsValidTroop(characterObject2);
						if (flag7)
						{
							TKLog.Instance.Debug(string.Format("找到完美匹配:{0}", characterObject2.Name));
							return characterObject2;
						}
						CharacterObject characterObject3 = (from c in list.Where(new Func<CharacterObject, bool>(GameSoldierUtil.IsValidTroop))
						orderby MathF.Abs(c.Tier - targetTier)
						select c).FirstOrDefault<CharacterObject>();
						bool flag8 = characterObject3 != null;
						if (flag8)
						{
							TKLog.Instance.Debug(string.Format("找到最优匹配:{0}", characterObject3.Name));
							return characterObject3;
						}
					}
					bool flag9 = targetCulture.BasicTroop != null && GameSoldierUtil.IsValidTroop(targetCulture.BasicTroop);
					if (flag9)
					{
						TKLog.Instance.Warning(string.Format("返回基础兵种:{0}", targetCulture.BasicTroop.Name));
						result = targetCulture.BasicTroop;
					}
					else
					{
						TKLog.Instance.Error(string.Format("无法找到有效兵种，返回原兵种:{0}", originalTroop.Name));
						result = originalTroop;
					}
				}
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("异常:{0}", arg));
				result = originalTroop;
			}
			return result;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000087B8 File Offset: 0x000069B8
		private static bool IsValidTroop(CharacterObject troop)
		{
			bool flag = troop == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				try
				{
					TextObject name = troop.Name;
					string text = (name != null) ? name.ToString() : null;
					bool flag2 = string.IsNullOrEmpty(text) || text.Contains("???");
					if (flag2)
					{
						TKLog.Instance.Warning("兵种 " + troop.StringId + " 的本地化文本无效");
						result = false;
					}
					else
					{
						result = true;
					}
				}
				catch
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00008844 File Offset: 0x00006A44
		public static CharacterObject GetBestMatchTroopFromCultures(CharacterObject originalTroop, List<string> targetCultureIds)
		{
			CharacterObject result;
			try
			{
				bool flag = originalTroop == null || targetCultureIds == null || !targetCultureIds.Any<string>();
				if (flag)
				{
					TKLog.Instance.Error("参数无效");
					result = originalTroop;
				}
				else
				{
					Dictionary<string, CultureObject> cultureObjectCache = MBObjectManager.Instance.GetObjectTypeList<CultureObject>().ToDictionary((CultureObject c) => c.StringId, (CultureObject c) => c, StringComparer.OrdinalIgnoreCase);
					List<CultureObject> list = (from id in targetCultureIds
					where cultureObjectCache.ContainsKey(id)
					select cultureObjectCache[id]).Distinct<CultureObject>().ToList<CultureObject>();
					bool flag2 = !list.Any<CultureObject>();
					if (flag2)
					{
						TKLog.Instance.Error("无有效文化，文化ID：" + string.Join(",", targetCultureIds));
						result = originalTroop;
					}
					else
					{
						List<CharacterObject> list2 = new List<CharacterObject>();
						foreach (CultureObject targetCulture in list)
						{
							CharacterObject characterObject = GameSoldierUtil.FindEquivalentTroopForCulture(originalTroop, targetCulture);
							bool flag3 = characterObject != null && GameSoldierUtil.IsValidTroop(characterObject);
							if (flag3)
							{
								list2.Add(characterObject);
							}
						}
						bool flag4 = !list2.Any<CharacterObject>();
						if (flag4)
						{
							TKLog.Instance.Warning("无匹配兵种，返回原兵种");
							result = originalTroop;
						}
						else
						{
							int originalTier = originalTroop.Tier;
							bool originalIsMounted = originalTroop.IsMounted;
							bool originalIsRanged = originalTroop.IsRanged;
							CharacterObject characterObject2 = list2.FirstOrDefault((CharacterObject t) => t.Tier == originalTier && t.IsMounted == originalIsMounted && t.IsRanged == originalIsRanged);
							bool flag5 = characterObject2 != null;
							if (flag5)
							{
								result = characterObject2;
							}
							else
							{
								CharacterObject characterObject3 = (from t in list2
								where t.IsMounted == originalIsMounted
								orderby Math.Abs(t.Tier - originalTier)
								select t).FirstOrDefault<CharacterObject>();
								CharacterObject characterObject4;
								if ((characterObject4 = characterObject3) == null)
								{
									characterObject4 = ((from t in list2
									orderby Math.Abs(t.Tier - originalTier)
									select t).FirstOrDefault<CharacterObject>() ?? originalTroop);
								}
								result = characterObject4;
							}
						}
					}
				}
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("异常:{0}", arg));
				result = originalTroop;
			}
			return result;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00008ABC File Offset: 0x00006CBC
		public static bool ReplaceTroopIfNeeded(MobileParty mobileParty, Hero leaderHero, Kingdom leaderKingdom, CharacterObject originalTroop, string recruitCultureId, CharacterObject factionBasicTroop, TroopRosterElement element, int index, ref int replaceTotalCount)
		{
			bool result;
			try
			{
				List<string> list;
				bool flag = Campaign.Current.CampaignBehaviorManager.GetBehavior<LordRecruitmentBehavior>().LeaderAllowedCultures.TryGetValue(leaderHero.StringId, out list);
				CharacterObject characterObject;
				if (flag)
				{
					bool flag2 = list.Contains(recruitCultureId, StringComparer.OrdinalIgnoreCase);
					if (flag2)
					{
						return false;
					}
					TKLog.Instance.Debug(string.Format("[LordInit] 白名单领袖{0}，发现非允许文化兵种：{1}（文化：{2}）", leaderHero.Name, originalTroop.Name, originalTroop.Culture.Name));
					characterObject = GameSoldierUtil.GetBestMatchTroopFromCultures(originalTroop, list);
				}
				else
				{
					bool flag3 = factionBasicTroop == null;
					if (flag3)
					{
						TKLog.Instance.Warning(string.Format("{0}所属王国[{1}]无有效基础兵种，跳过替换", leaderHero.Name, leaderKingdom.Name));
						return false;
					}
					TKLog.Instance.Debug(string.Format("{0}（{1}）| 开始匹配王国[{2}]基础兵种树[{3} （T{4}）]，原兵种{5}（T{6}）", new object[]
					{
						leaderHero.Name,
						leaderHero.Culture.Name,
						leaderKingdom.Name,
						factionBasicTroop.Name,
						factionBasicTroop.Tier,
						originalTroop.Name,
						originalTroop.Tier
					}));
					CharacterObject characterObject2 = GameSoldierUtil.FindEquivalentTroopInTroopTree(originalTroop, factionBasicTroop);
					bool flag4 = characterObject2 != null && characterObject2 != originalTroop;
					if (!flag4)
					{
						TKLog.Instance.Warning(string.Format("替换失败：未从{0}兵种树找到匹配兵种，保留原兵种", leaderKingdom.Name));
						return false;
					}
					characterObject = characterObject2;
				}
				bool flag5 = characterObject != null && characterObject != originalTroop;
				if (flag5)
				{
					int number = element.Number;
					int woundedNumber = element.WoundedNumber;
					int xp = element.Xp;
					int num = mobileParty.MemberRoster.FindIndexOfTroop(characterObject);
					bool flag6 = num >= 0;
					if (flag6)
					{
						mobileParty.MemberRoster.AddToCountsAtIndex(num, number, woundedNumber, xp, false);
						mobileParty.MemberRoster.AddToCountsAtIndex(index, -number, -woundedNumber, -xp, true);
					}
					else
					{
						mobileParty.MemberRoster.AddToCountsAtIndex(index, -number, -woundedNumber, -xp, true);
						mobileParty.MemberRoster.AddToCounts(characterObject, number, false, woundedNumber, xp, true, -1);
					}
					TKLog.Instance.Debug(string.Format("[LordInit] 替换成功：{0} → {1}", originalTroop.Name, characterObject.Name));
					replaceTotalCount++;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("[LordInit] 处理兵种替换失败（原兵种：{0}）：{1}\n堆栈：{2}", (originalTroop != null) ? originalTroop.Name : null, ex.Message, ex.StackTrace));
				result = false;
			}
			return result;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00008D68 File Offset: 0x00006F68
		public static void AddHeroSpecialTroops(MobileParty mobileParty, Hero leaderHero)
		{
			try
			{
				bool flag = mobileParty == null || (leaderHero == null || !leaderHero.IsActive);
				if (flag)
				{
					TKLog.Instance.Debug("[LordInit] 部队/领主为空或领主非活跃状态，跳过添加特殊兵种");
				}
				else
				{
					List<string> list;
					bool flag2 = !Campaign.Current.CampaignBehaviorManager.GetBehavior<LordRecruitmentBehavior>().HeroSpecialSolider.TryGetValue(leaderHero.StringId, out list);
					if (flag2)
					{
						TKLog.Instance.Debug(string.Format("[LordInit] 领主{0}无专属特殊兵种，跳过添加", leaderHero.Name));
					}
					else
					{
						bool flag3 = list == null || list.Count == 0;
						if (flag3)
						{
							TKLog.Instance.Debug(string.Format("[LordInit] 领主{0}的专属特殊兵种列表为空，跳过添加", leaderHero.Name));
						}
						else
						{
							foreach (string text in list)
							{
								bool flag4 = text == null;
								if (flag4)
								{
									TKLog.Instance.Warning(string.Format("[LordInit] 领主{0}的专属兵种列表中存在空值，跳过该条目", leaderHero.Name));
								}
								else
								{
									int num = MBRandom.RandomInt(9, 22);
									bool flag5 = num <= 0;
									if (flag5)
									{
										TKLog.Instance.Debug(string.Format("[LordInit] 领主{0}的特殊兵种{1}添加数量为0，跳过", leaderHero.Name, text));
									}
									else
									{
										mobileParty.MemberRoster.AddToCounts(CharacterObject.Find(text), num, false, 0, 0, true, -1);
										TKLog.Instance.Debug(string.Format("[LordInit] 为领主 {0} 添加特殊兵种：{1}，数量：{2}", leaderHero.Name, text, num));
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("[LordInit] 为领主{0}添加特殊兵种失败：{1}\n堆栈：{2}", (leaderHero != null) ? leaderHero.Name : null, ex.Message, ex.StackTrace));
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00008F68 File Offset: 0x00007168
		public static bool SupplementMidTierTroopsIfMissing(MobileParty mobileParty, Hero leaderHero, Kingdom leaderKingdom, CharacterObject factionBasicTroop)
		{
			bool result;
			try
			{
				TKLog.Instance.Debug(string.Format("[LordInit] 领主{0}部队缺少3-6级士兵，开始补充", leaderHero.Name));
				bool flag = factionBasicTroop == null;
				if (flag)
				{
					TKLog.Instance.Warning(string.Format("{0}所属王国[{1}]无有效基础兵种", leaderHero.Name, leaderKingdom.Name));
					result = false;
				}
				else
				{
					List<CharacterObject> list = new List<CharacterObject>();
					GameSoldierUtil.CollectTroopTreeRecursively(factionBasicTroop, list);
					int tier2;
					List<CharacterObject> list2 = list.Where(delegate(CharacterObject t)
					{
						int tier2 = t.Tier;
						return tier2 >= 3 && tier2 <= 6 && !t.IsHero;
					}).ToList<CharacterObject>();
					bool flag2 = list2.Count == 0;
					if (flag2)
					{
						TKLog.Instance.Warning(string.Format("[{0}]兵种树中无3-6级士兵", leaderKingdom.Name));
						result = false;
					}
					else
					{
						ValueTuple<int, int, string> tierRangeByIdentity = GameSoldierUtil.GetTierRangeByIdentity(leaderHero, leaderKingdom);
						int item = tierRangeByIdentity.Item1;
						int item2 = tierRangeByIdentity.Item2;
						string item3 = tierRangeByIdentity.Item3;
						TKLog.Instance.Debug(string.Format("[LordInit] 领主{0}身份为{1}，补充{2}-{3}级士兵", new object[]
						{
							leaderHero.Name,
							item3,
							item,
							item2
						}));
						TroopRoster memberRoster = mobileParty.MemberRoster;
						int num = MBRandom.RandomInt(22, 55);
						int num2 = 0;
						int tier = item;
						while (tier <= item2 && num2 < num)
						{
							List<CharacterObject> list3 = (from t in list2
							where t.Tier == tier
							select t).ToList<CharacterObject>();
							bool flag3 = list3.Count == 0;
							if (!flag3)
							{
								int num3 = MBRandom.RandomInt(12, 22);
								int currentTierCount = GameSoldierUtil.GetCurrentTierCount(memberRoster, list3);
								int num4 = Math.Max(0, num3 - currentTierCount);
								bool flag4 = num4 <= 0;
								if (flag4)
								{
									TKLog.Instance.Debug(string.Format("[LordInit] {0}的{1}级士兵已充足（{2}人），跳过", leaderHero.Name, tier, currentTierCount));
								}
								else
								{
									bool flag5 = num2 + num4 > num;
									if (flag5)
									{
										num4 = num - num2;
									}
									CharacterObject troop = GameSoldierUtil.SelectTroopForTier(memberRoster, list3);
									GameSoldierUtil.AddTroopsToRoster(mobileParty, troop, num4, leaderHero, tier);
									num2 += num4;
								}
							}
							tier2 = tier;
							tier = tier2 + 1;
						}
						TKLog.Instance.Debug(string.Format("[LordInit] 为{0}补充完成，共补充{1}人", leaderHero.Name, num2));
						result = (num2 > 0);
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[LordInit] 补充士兵失败：" + ex.Message + "\n" + ex.StackTrace);
				result = false;
			}
			return result;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000922C File Offset: 0x0000742C
		[return: TupleElementNames(new string[]
		{
			"startTier",
			"endTier",
			"desc"
		})]
		private static ValueTuple<int, int, string> GetTierRangeByIdentity(Hero leaderHero, Kingdom kingdom)
		{
			bool flag = kingdom.Leader == leaderHero;
			ValueTuple<int, int, string> result;
			if (flag)
			{
				result = new ValueTuple<int, int, string>(5, 6, "王国领袖");
			}
			else
			{
				Clan clan = leaderHero.Clan;
				bool flag2 = ((clan != null) ? clan.Leader : null) == leaderHero;
				if (flag2)
				{
					result = new ValueTuple<int, int, string>(4, 5, "家族领袖");
				}
				else
				{
					result = new ValueTuple<int, int, string>(3, 4, "普通领主");
				}
			}
			return result;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00009290 File Offset: 0x00007490
		private static int GetCurrentTierCount(TroopRoster roster, List<CharacterObject> tierTroops)
		{
			int num = 0;
			foreach (TroopRosterElement troopRosterElement in roster.GetTroopRoster())
			{
				bool flag = tierTroops.Contains(troopRosterElement.Character);
				if (flag)
				{
					num += troopRosterElement.Number;
				}
			}
			return num;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00009308 File Offset: 0x00007508
		private static CharacterObject SelectTroopForTier(TroopRoster roster, List<CharacterObject> tierTroops)
		{
			foreach (TroopRosterElement troopRosterElement in roster.GetTroopRoster())
			{
				bool flag = tierTroops.Contains(troopRosterElement.Character);
				if (flag)
				{
					TKLog.Instance.Debug(string.Format("[LordInit] 找到现有槽位：{0}（{1}人）", troopRosterElement.Character.Name, troopRosterElement.Number));
					return troopRosterElement.Character;
				}
			}
			return Extensions.GetRandomElement<CharacterObject>(tierTroops);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000093AC File Offset: 0x000075AC
		private static void AddTroopsToRoster(MobileParty party, CharacterObject troop, int count, Hero leader, int tier)
		{
			int num = MBRandom.RandomInt(0, count / 3);
			int num2 = MBRandom.RandomInt(100, 500);
			TroopRoster memberRoster = party.MemberRoster;
			TroopRosterElement troopRosterElement = memberRoster.GetTroopRoster().FirstOrDefault((TroopRosterElement e) => e.Character == troop);
			bool flag = troopRosterElement.Character != null;
			if (flag)
			{
				int xp = troopRosterElement.Xp;
				int number = troopRosterElement.Number;
				memberRoster.AddToCounts(troop, count, false, num, num2, true, -1);
				TKLog.Instance.Debug(string.Format("[LordInit] 为{0}补充{1}级士兵：{2} +{3}人（伤兵：{4}），", new object[]
				{
					leader.Name,
					tier,
					troop.Name,
					count,
					num
				}) + string.Format("原{0}人（经验{1}）→ 现{2}人", number, xp, number + count));
			}
			else
			{
				memberRoster.AddToCounts(troop, count, false, num, num2, true, -1);
				TKLog.Instance.Debug(string.Format("[LordInit] 为{0}新增{1}级士兵槽位：{2}，数量：{3}（伤兵：{4}，经验：{5}）", new object[]
				{
					leader.Name,
					tier,
					troop.Name,
					count,
					num,
					num2
				}));
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000951C File Offset: 0x0000771C
		public static void AddHeroCountrySystemTroops(MobileParty mobileParty, Hero leaderHero, CharacterObject element, int maxnums, int currentnums)
		{
			try
			{
				bool flag = mobileParty == null || (leaderHero == null || !leaderHero.IsActive);
				if (flag)
				{
					TKLog.Instance.Debug("[LordInit] 部队/领主为空或领主非活跃状态，跳过添加郡国兵种");
				}
				else
				{
					int num = MBRandom.RandomInt(0, 6);
					bool flag2 = num <= 0;
					if (flag2)
					{
						TKLog.Instance.Debug(string.Format("[LordInit] 领主{0}的郡国兵种{1}添加数量为0，跳过", leaderHero.Name, element));
					}
					bool flag3 = currentnums + num > maxnums;
					if (flag3)
					{
						num = maxnums - currentnums;
					}
					mobileParty.MemberRoster.AddToCounts(CharacterObject.Find(element.StringId), num, false, 0, 0, true, -1);
					TKLog.Instance.Debug(string.Format("[LordInit] 为领主 {0} 添加郡国兵种：{1}，数量：{2}", leaderHero.Name, element, num));
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("[LordInit] 为领主{0}添加特殊兵种失败：{1}\n堆栈：{2}", (leaderHero != null) ? leaderHero.Name : null, ex.Message, ex.StackTrace));
			}
		}

		// Token: 0x04000028 RID: 40
		public const string KingdomLiuZhang = "liuzhang";

		// Token: 0x04000029 RID: 41
		public const string KingdomMaTeng = "mateng";

		// Token: 0x0400002A RID: 42
		public const string KingdomLvBu = "lvbu";

		// Token: 0x0400002B RID: 43
		public const string KingdomLiuXie = "liuxie";

		// Token: 0x0400002C RID: 44
		public const string KingdomGongSunZan = "gongsunzan";

		// Token: 0x0400002D RID: 45
		public const string KingdomYuanShao = "yuanshao";

		// Token: 0x0400002E RID: 46
		public const string KingdomCaoCao = "caocao";

		// Token: 0x0400002F RID: 47
		public const string KingdomLiuBei = "liubei";

		// Token: 0x04000030 RID: 48
		public const string KingdomSunCe = "sunce";

		// Token: 0x04000031 RID: 49
		public const string KingdomYuanShu = "yuanshu";

		// Token: 0x04000032 RID: 50
		public const string KingdomShiXie = "shixie";

		// Token: 0x04000033 RID: 51
		public const string KingdomLiuBiao = "liubiao";

		// Token: 0x04000034 RID: 52
		public const string KingdomLiuChong = "liuchong";

		// Token: 0x04000035 RID: 53
		public const string KingdomLiJue = "lijue";

		// Token: 0x04000036 RID: 54
		public const string KingdomZhangYan = "zhangyan";

		// Token: 0x04000037 RID: 55
		public const string KingdomYangFeng = "yangfeng";

		// Token: 0x04000038 RID: 56
		public const string KingdomHanSui = "hansui";

		// Token: 0x04000039 RID: 57
		public const string KingdomZhangJi = "zhangji";

		// Token: 0x0400003A RID: 58
		public const string KingdomYanBaiHu = "yanbaihu";

		// Token: 0x0400003B RID: 59
		public const string KingdomLiuYou = "liuyou";

		// Token: 0x0400003C RID: 60
		public const string KingdomWangLang = "wanglang";

		// Token: 0x0400003D RID: 61
		public const string KingdomZhangLu = "zhanglu";

		// Token: 0x0400003E RID: 62
		public const string KingdomGongSunDu = "gongsundu";

		// Token: 0x0400003F RID: 63
		public const string KingdomKongRong = "kongrong";

		// Token: 0x04000040 RID: 64
		public const string KingdomZangBa = "zangba";

		// Token: 0x04000041 RID: 65
		public const string CultureYongLiang = "yongliang";

		// Token: 0x04000042 RID: 66
		public const string CultureYiZhou = "yizhou";

		// Token: 0x04000043 RID: 67
		public const string CultureYanZhou = "yanzhou";

		// Token: 0x04000044 RID: 68
		public const string CultureJiZhou = "jizhou";

		// Token: 0x04000045 RID: 69
		public const string CultureYouZhou = "youzhou";

		// Token: 0x04000046 RID: 70
		public const string CultureJingZhou = "jingzhou";

		// Token: 0x04000047 RID: 71
		public const string CultureSiLi = "sili";

		// Token: 0x04000048 RID: 72
		public const string CultureBingZhou = "bingzhou";

		// Token: 0x04000049 RID: 73
		public const string CultureYangZhou = "yangzhou";

		// Token: 0x0400004A RID: 74
		public const string CultureJiaoZhou = "jiaozhou";

		// Token: 0x0400004B RID: 75
		public const string CultureYuZhou = "yuzhou";

		// Token: 0x0400004C RID: 76
		public const string CultureQingZhou = "qingzhou";

		// Token: 0x0400004D RID: 77
		public const string CultureXuZhou = "xuzhou";

		// Token: 0x0400004E RID: 78
		public const string CultureHuangJin = "huangjin_bandits";

		// Token: 0x0400004F RID: 79
		public const string LordLiuXie = "lord_liuxie";

		// Token: 0x04000050 RID: 80
		public const string LordLiuChong = "lord_liuchong";

		// Token: 0x04000051 RID: 81
		public const string LordLiuBei = "lord_liubei";

		// Token: 0x04000052 RID: 82
		public const string LordGuanYu = "lord_guanyu";

		// Token: 0x04000053 RID: 83
		public const string LordLvBu = "lord_lvbu";

		// Token: 0x04000054 RID: 84
		public const string LordGaoShun = "lord_gaoshun";

		// Token: 0x04000055 RID: 85
		public const string LordMaChao = "lord_machao";

		// Token: 0x04000056 RID: 86
		public const string LordChenDao = "lord_chendao";

		// Token: 0x04000057 RID: 87
		public const string LordJuYi = "lord_juyi";

		// Token: 0x04000058 RID: 88
		public const string LordZhangHe = "lord_zhanghe";

		// Token: 0x04000059 RID: 89
		public const string LordGanNing = "lord_ganning";

		// Token: 0x0400005A RID: 90
		public const string LordGongSunZan = "lord_gongsunzan";

		// Token: 0x0400005B RID: 91
		public const string LordCaoCao = "lord_caocao";

		// Token: 0x0400005C RID: 92
		public const string LordSunce = "lord_sunce";

		// Token: 0x0400005D RID: 93
		public const string LordLiJue = "lord_lijue";

		// Token: 0x0400005E RID: 94
		public const string LordGuoSi = "lord_guosi";

		// Token: 0x0400005F RID: 95
		public const string LordFanChou = "lord_fanchou";

		// Token: 0x04000060 RID: 96
		public const string LordJiaXu = "lord_jiaxu";

		// Token: 0x04000061 RID: 97
		public const string LordZhangFei = "lord_zhangfei";

		// Token: 0x04000062 RID: 98
		public const string LordZhangYan = "lord_zhangyan";

		// Token: 0x04000063 RID: 99
		public const string LordYuDu = "lord_yudu";

		// Token: 0x04000064 RID: 100
		public const string LordBaiRao = "lord_bairao";

		// Token: 0x04000065 RID: 101
		public const string LordYangFeng = "lord_yangfeng";

		// Token: 0x04000066 RID: 102
		public const string LordLiYue = "lord_liyue";

		// Token: 0x04000067 RID: 103
		public const string LordXuHuang = "lord_xuhuang";

		// Token: 0x04000068 RID: 104
		public const string LordShiE = "sg_spc_special_npc_shie";

		// Token: 0x04000069 RID: 105
		public const string LordCaiWenJi = "sg_spc_special_npc_caiwenji";

		// Token: 0x0400006A RID: 106
		public const string LordWangYue = "sg_spc_special_npc_wangyue";

		// Token: 0x0400006B RID: 107
		public const string LordDongBai = "lord_dongbai";

		// Token: 0x0400006C RID: 108
		public const string DefaultBasicTroopId = "sili_sol_2001";

		// Token: 0x0400006D RID: 109
		public const string SoldierIdLiuBeiYiZhou = "liubei_sol_001";

		// Token: 0x0400006E RID: 110
		public const string SoldierIdCaoCaoYanZhou = "caocao_sol_000";

		// Token: 0x0400006F RID: 111
		public const string SoldierIdSunCeYangZhou = "sunce_sol_000";

		// Token: 0x04000070 RID: 112
		public const string SoldierIdMaTengYongLiang = "mateng_sol_000";

		// Token: 0x04000071 RID: 113
		public const string SoldierIdLiuZhangYiZhou = "liuzhang_sol_000";

		// Token: 0x04000072 RID: 114
		public const string SoldierIdLvBuBingZhou = "lvbu_sol_000";

		// Token: 0x04000073 RID: 115
		public const string SoldierIdGongSunZanYouZhou = "gongsunzan_sol_000";

		// Token: 0x04000074 RID: 116
		public const string SoldierIdYuanShaoJiZhou = "yuanshao_sol_000";

		// Token: 0x04000075 RID: 117
		public const string SoldierIdYuanShuYuZhou = "yuanshu_sol_000";

		// Token: 0x04000076 RID: 118
		public const string SoldierIdLiuBiaoJingZhou = "liubiao_sol_000";

		// Token: 0x04000077 RID: 119
		public const string SoldierIdShiXieJiaoZhou = "shixie_sol_000";

		// Token: 0x04000078 RID: 120
		public const string SoldierIdDongZhuoYongLiang = "dongzhuo_sol_000";

		// Token: 0x04000079 RID: 121
		public const string SoldierIdHuangJinBandits = "huangjin_sol_2001";

		// Token: 0x0400007A RID: 122
		public const string SoldierIdCaoCaoYanZhouJiShe = "caocao_sol_013";

		// Token: 0x0400007B RID: 123
		public const string SoldierIdHanXiaoQi = "sili_sol_6004";

		// Token: 0x0400007C RID: 124
		public const string SoldierIdHanLianNuShiSiLi = "sili_sol_6005";

		// Token: 0x0400007D RID: 125
		public const string SoldierIdHanYuLinSiLi = "sili_sol_7001";

		// Token: 0x0400007E RID: 126
		public const string SoldierIdHanLianNuRuiShiSiLi = "sili_sol_7002";

		// Token: 0x0400007F RID: 127
		public static readonly List<string> SoldierIds = new List<string>
		{
			"liubei_sol_001",
			"caocao_sol_000",
			"sunce_sol_000",
			"mateng_sol_000",
			"liuzhang_sol_000",
			"lvbu_sol_000",
			"gongsunzan_sol_000",
			"yuanshao_sol_000",
			"yuanshu_sol_000",
			"liubiao_sol_000",
			"shixie_sol_000",
			"dongzhuo_sol_000"
		};

		// Token: 0x04000080 RID: 128
		private static readonly Dictionary<string, string> KingdomToBasicTroopMap = new Dictionary<string, string>
		{
			{
				"liuxie",
				"sili_sol_2001"
			},
			{
				"caocao",
				"caocao_sol_000"
			},
			{
				"liubei",
				"liubei_sol_001"
			},
			{
				"sunce",
				"sunce_sol_000"
			},
			{
				"mateng",
				"mateng_sol_000"
			},
			{
				"liuzhang",
				"liuzhang_sol_000"
			},
			{
				"lvbu",
				"lvbu_sol_000"
			},
			{
				"gongsunzan",
				"gongsunzan_sol_000"
			},
			{
				"yuanshao",
				"yuanshao_sol_000"
			},
			{
				"yuanshu",
				"yuanshu_sol_000"
			},
			{
				"liubiao",
				"liubiao_sol_000"
			},
			{
				"shixie",
				"shixie_sol_000"
			},
			{
				"lijue",
				"dongzhuo_sol_000"
			},
			{
				"zhangyan",
				"huangjin_sol_2001"
			},
			{
				"yangfeng",
				"huangjin_sol_2001"
			}
		};

		// Token: 0x04000081 RID: 129
		private const int MinSpecialSoliderNum = 9;

		// Token: 0x04000082 RID: 130
		private const int MaxSpecialSoliderNum = 22;

		// Token: 0x04000083 RID: 131
		private const int MinSoliderNum = 22;

		// Token: 0x04000084 RID: 132
		private const int MaxSoliderNum = 55;

		// Token: 0x04000085 RID: 133
		private const int MinTierSoliderNum = 12;

		// Token: 0x04000086 RID: 134
		private const int MaxTierSoliderNum = 22;

		// Token: 0x04000087 RID: 135
		private const int MinSoliderXp = 100;

		// Token: 0x04000088 RID: 136
		private const int MaxSoliderXp = 500;
	}
}
