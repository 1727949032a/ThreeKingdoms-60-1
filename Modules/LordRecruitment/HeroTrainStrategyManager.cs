using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.Config;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment
{
	// Token: 0x020001D4 RID: 468
	public static class HeroTrainStrategyManager
	{
		// Token: 0x06000EE8 RID: 3816 RVA: 0x0008AC5C File Offset: 0x00088E5C
		public static void HeroStrategy(Hero hero, HeroTrainStrategyManager.TrainingStrategy strategyRecord)
		{
			bool flag = hero == null;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("英雄对象为空，终止编练策略执行");
				}
			}
			else
			{
				try
				{
					HeroTrainStrategyManager.ApplyHeroStrategyIfHasSpecialSoldier(hero, strategyRecord);
					HeroTrainStrategyManager.ApplyKingdomStrategyIfHasAllowedCulture(hero, strategyRecord);
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug(string.Format("{0} 编练策略执行完成，规模：{1}", hero.Name, strategyRecord));
					}
				}
				catch (Exception ex)
				{
					ILogger instance3 = TKLog.Instance;
					if (instance3 != null)
					{
						instance3.Error<Exception>(string.Format("{0} 执行编练策略异常：{1}\n{2}", hero.Name, ex.Message, ex.StackTrace), ex);
					}
				}
			}
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0008AD0C File Offset: 0x00088F0C
		private static void ApplyHeroStrategyIfHasSpecialSoldier(Hero hero, HeroTrainStrategyManager.TrainingStrategy strategyRecord)
		{
			LordRecruitmentBehavior behavior = Campaign.Current.CampaignBehaviorManager.GetBehavior<LordRecruitmentBehavior>();
			bool flag = behavior == null;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("LordRecruitmentBehavior未初始化，跳过编练策略");
				}
			}
			else
			{
				string stringId = hero.StringId;
				bool flag2 = string.IsNullOrEmpty(stringId);
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug(string.Format("{0} 无有效StringId，跳过编练策略", hero.Name));
					}
				}
				else
				{
					bool flag3 = !behavior.HasHeroSpecialSoliders(stringId);
					if (flag3)
					{
						ILogger instance3 = TKLog.Instance;
						if (instance3 != null)
						{
							instance3.Debug(string.Format("{0}（Key={1}）无特殊兵种配置，跳过编练策略", hero.Name, stringId));
						}
					}
					else
					{
						HeroTrainStrategyManager.ExecuteTrainStrategy(hero, strategyRecord);
					}
				}
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0008ADC0 File Offset: 0x00088FC0
		private static void ApplyKingdomStrategyIfHasAllowedCulture(Hero hero, HeroTrainStrategyManager.TrainingStrategy strategyRecord)
		{
			LordRecruitmentBehavior behavior = Campaign.Current.CampaignBehaviorManager.GetBehavior<LordRecruitmentBehavior>();
			bool flag = behavior == null;
			if (!flag)
			{
				List<string> allowedCulturesForLeader = behavior.GetAllowedCulturesForLeader(hero.Clan.Kingdom.Leader.StringId);
				bool flag2 = allowedCulturesForLeader == null || allowedCulturesForLeader.Count == 0;
				if (flag2)
				{
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Debug(string.Format("{0} 无允许文化配置，跳过势力编练策略", hero.Name));
					}
				}
				else
				{
					HeroTrainStrategyManager.ExecuteKingdomTrainStrategy(hero, strategyRecord, allowedCulturesForLeader);
				}
			}
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0008AE44 File Offset: 0x00089044
		private static void ExecuteKingdomTrainStrategy(Hero hero, HeroTrainStrategyManager.TrainingStrategy strategyRecord, List<string> allowedCultures)
		{
			try
			{
				HeroTrainStrategyManager.ExecuteTrainStrategy(hero, strategyRecord);
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug(string.Format("{0} 执行势力编练策略，规模={1}", hero.Name, strategyRecord));
				}
			}
			catch (Exception ex)
			{
				ILogger instance2 = TKLog.Instance;
				if (instance2 != null)
				{
					instance2.Error<Exception>(string.Format("{0} 势力编练策略执行失败：{1}\n{2}", hero.Name, ex.Message, ex.StackTrace), ex);
				}
			}
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0008AEC8 File Offset: 0x000890C8
		private static void ExecuteTrainStrategy(Hero hero, HeroTrainStrategyManager.TrainingStrategy strategyRecord)
		{
			try
			{
				bool flag = ((hero != null) ? hero.PartyBelongedTo : null) == null || hero.PartyBelongedTo.MemberRoster == null;
				if (flag)
				{
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Debug(string.Format("核心对象为空，英雄={0}，规模={1}", (hero != null) ? hero.Name : null, strategyRecord));
					}
				}
				else
				{
					LordRecruitmentBehavior behavior = Campaign.Current.CampaignBehaviorManager.GetBehavior<LordRecruitmentBehavior>();
					bool flag2 = behavior == null;
					if (!flag2)
					{
						HeroTrainStrategyConfig heroTrainStrategyConfig = HeroTrainStrategyManager.BuildHeroConfigDynamic(hero, behavior);
						bool flag3 = heroTrainStrategyConfig == null;
						if (flag3)
						{
							ILogger instance2 = TKLog.Instance;
							if (instance2 != null)
							{
								instance2.Debug(string.Format("未找到{0}的动态配置，英雄={1}", hero.Name, hero.Name));
							}
						}
						else
						{
							bool flag4 = heroTrainStrategyConfig.SolidersList == null || heroTrainStrategyConfig.SolidersList.Count == 0;
							if (flag4)
							{
								ILogger instance3 = TKLog.Instance;
								if (instance3 != null)
								{
									instance3.Debug(string.Format("无有效专属士兵，英雄={0}", hero.Name));
								}
							}
							else
							{
								List<CharacterObject> list = (from s in heroTrainStrategyConfig.SolidersList
								where s != null
								select s).ToList<CharacterObject>();
								bool flag5 = list.Count == 0;
								if (!flag5)
								{
									bool flag6 = MBRandom.RandomFloat >= heroTrainStrategyConfig.TriggerChance;
									if (flag6)
									{
										ILogger instance4 = TKLog.Instance;
										if (instance4 != null)
										{
											instance4.Debug(string.Format("触发概率不足（{0}），英雄={1}", heroTrainStrategyConfig.TriggerChance, hero.Name));
										}
									}
									else
									{
										ValueTuple<int, int> valueTuple;
										bool flag7 = !heroTrainStrategyConfig.ScaleCountRanges.TryGetValue(strategyRecord, out valueTuple);
										if (flag7)
										{
											ILogger instance5 = TKLog.Instance;
											if (instance5 != null)
											{
												instance5.Debug(string.Format("无{0}规模配置，英雄={1}", strategyRecord, hero.Name));
											}
										}
										else
										{
											int num = SpecialSoliderCalculator.GetHeroSpecialMaxNumbers(hero) - heroTrainStrategyConfig.ExtraLimit;
											num = Math.Max(0, num);
											int heroSpecialMaxNumbersToParty = SpecialSoliderCalculator.GetHeroSpecialMaxNumbersToParty(hero, list);
											bool flag8 = num <= heroSpecialMaxNumbersToParty;
											if (flag8)
											{
												ILogger instance6 = TKLog.Instance;
												if (instance6 != null)
												{
													instance6.Debug(string.Format("{0}已达最大数量（当前={1}，最大={2}）", hero.Name, heroSpecialMaxNumbersToParty, num));
												}
											}
											else
											{
												int num2 = MBRandom.RandomInt(valueTuple.Item1, valueTuple.Item2 + 1);
												num2 = Math.Max(1, num2);
												num2 = Math.Min(num2, num - heroSpecialMaxNumbersToParty);
												foreach (CharacterObject targetSolider in list)
												{
													HeroTrainStrategyManager.SpecialSoldierReplacement(hero, targetSolider, num2);
												}
												ILogger instance7 = TKLog.Instance;
												if (instance7 != null)
												{
													instance7.Debug(string.Format("{0}补充{1}个专属士兵，规模={2}", hero.Name, num2, strategyRecord));
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance8 = TKLog.Instance;
				if (instance8 != null)
				{
					instance8.Error<Exception>(string.Format("编练策略执行失败：英雄={0}, 规模={1}, 错误：{2}\n{3}", new object[]
					{
						(hero != null) ? hero.Name : null,
						strategyRecord,
						ex.Message,
						ex.StackTrace
					}), ex);
				}
			}
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0008B230 File Offset: 0x00089430
		private static HeroTrainStrategyConfig BuildHeroConfigDynamic(Hero hero, LordRecruitmentBehavior behavior)
		{
			bool flag = hero == null;
			HeroTrainStrategyConfig result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("英雄对象为空，无法构建配置");
				}
				result = null;
			}
			else
			{
				bool flag2 = behavior == null;
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug("招募行为管理器未初始化，无法构建配置");
					}
					result = null;
				}
				else
				{
					try
					{
						List<CharacterObject> list = null;
						bool flag3 = false;
						bool flag4 = !string.IsNullOrEmpty(hero.StringId);
						if (flag4)
						{
							list = behavior.GetTroopsByLordId(hero.StringId);
							flag3 = (list != null && list.Count > 0);
						}
						bool flag5 = !flag3;
						if (flag5)
						{
							list = HeroTrainStrategyManager.GetKingdomLeaderDefaultSoldiers(hero, behavior);
							bool flag6 = list == null || list.Count == 0;
							if (flag6)
							{
								ILogger instance3 = TKLog.Instance;
								if (instance3 != null)
								{
									instance3.Debug(string.Format("{0} 无专属兵种且所属势力无默认编练兵种", hero.Name));
								}
								return null;
							}
							ILogger instance4 = TKLog.Instance;
							if (instance4 != null)
							{
								instance4.Debug(string.Format("{0} 使用所属势力领袖的默认编练兵种", hero.Name));
							}
						}
						else
						{
							ILogger instance5 = TKLog.Instance;
							if (instance5 != null)
							{
								instance5.Debug(string.Format("{0} 使用专属特殊编练兵种", hero.Name));
							}
						}
						float num = flag3 ? 0.25f : 0.35f;
						int extraLimit = flag3 ? 10 : 0;
						Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>> trainingScaleRanges = HeroTrainStrategyManager.GetTrainingScaleRanges(flag3);
						HeroTrainStrategyConfig heroTrainStrategyConfig = HeroTrainStrategyConfig.Create(list, num, trainingScaleRanges, extraLimit);
						ILogger instance6 = TKLog.Instance;
						if (instance6 != null)
						{
							instance6.Debug(string.Format("{0} 编练配置构建完成（专属兵种：{1}，触发概率：{2}）", hero.Name, flag3, num));
						}
						result = heroTrainStrategyConfig;
					}
					catch (Exception ex)
					{
						ILogger instance7 = TKLog.Instance;
						if (instance7 != null)
						{
							instance7.Error<Exception>(string.Format("构建{0}编练配置失败 → {1}\n{2}", (hero != null) ? hero.Name : null, ex.Message, ex.StackTrace), ex);
						}
						result = null;
					}
				}
			}
			return result;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0008B424 File Offset: 0x00089624
		private static List<CharacterObject> GetKingdomLeaderDefaultSoldiers(Hero hero, LordRecruitmentBehavior behavior)
		{
			Clan clan = hero.Clan;
			object obj;
			if (clan == null)
			{
				obj = null;
			}
			else
			{
				Kingdom kingdom = clan.Kingdom;
				obj = ((kingdom != null) ? kingdom.Leader : null);
			}
			bool flag = obj == null;
			List<CharacterObject> result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug(string.Format("{0} 无有效所属势力/势力领袖，无法获取默认兵种", hero.Name));
				}
				result = new List<CharacterObject>();
			}
			else
			{
				string stringId = hero.Clan.Kingdom.Leader.StringId;
				bool flag2 = string.IsNullOrEmpty(stringId);
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug(string.Format("{0} 所属势力领袖无有效ID，无法获取默认兵种", hero.Name));
					}
					result = new List<CharacterObject>();
				}
				else
				{
					result = (behavior.GetHeroSpecialSoliderObjects(stringId) ?? new List<CharacterObject>());
				}
			}
			return result;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0008B4E0 File Offset: 0x000896E0
		[return: TupleElementNames(new string[]
		{
			"Min",
			"Max"
		})]
		private static Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>> GetTrainingScaleRanges(bool isUsingHeroSpecialSoldier)
		{
			Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>> result;
			if (isUsingHeroSpecialSoldier)
			{
				Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>> dictionary = new Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>>();
				dictionary[HeroTrainStrategyManager.TrainingStrategy.SmallScale] = new ValueTuple<int, int>(0, 1);
				dictionary[HeroTrainStrategyManager.TrainingStrategy.MediumScale] = new ValueTuple<int, int>(1, 2);
				dictionary[HeroTrainStrategyManager.TrainingStrategy.LargeScale] = new ValueTuple<int, int>(1, 3);
				result = dictionary;
			}
			else
			{
				Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>> dictionary2 = new Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>>();
				dictionary2[HeroTrainStrategyManager.TrainingStrategy.SmallScale] = new ValueTuple<int, int>(0, 2);
				dictionary2[HeroTrainStrategyManager.TrainingStrategy.MediumScale] = new ValueTuple<int, int>(1, 3);
				dictionary2[HeroTrainStrategyManager.TrainingStrategy.LargeScale] = new ValueTuple<int, int>(2, 4);
				result = dictionary2;
			}
			return result;
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0008B560 File Offset: 0x00089760
		private static void SpecialSoldierReplacement(Hero hero, CharacterObject targetSolider, int targetCount)
		{
			try
			{
				bool flag = hero == null;
				if (flag)
				{
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Debug("SpecialSoldierReplacement：英雄对象为空，终止士兵替换操作");
					}
				}
				else
				{
					bool flag2 = targetCount <= 0;
					if (flag2)
					{
						ILogger instance2 = TKLog.Instance;
						if (instance2 != null)
						{
							instance2.Debug(string.Format("{0}：英雄【{1}】替换目标数量{2}无效（需>0），终止替换", "SpecialSoldierReplacement", hero.Name, targetCount));
						}
					}
					else
					{
						bool flag3 = hero.PartyBelongedTo == null;
						if (flag3)
						{
							ILogger instance3 = TKLog.Instance;
							if (instance3 != null)
							{
								instance3.Debug(string.Format("{0}：英雄【{1}】无所属部队，终止士兵替换操作", "SpecialSoldierReplacement", hero.Name));
							}
						}
						else
						{
							bool flag4 = hero.PartyBelongedTo.MemberRoster == null;
							if (flag4)
							{
								ILogger instance4 = TKLog.Instance;
								if (instance4 != null)
								{
									instance4.Debug(string.Format("{0}：英雄【{1}】所属部队名册为空，终止士兵替换操作", "SpecialSoldierReplacement", hero.Name));
								}
							}
							else
							{
								MobileParty partyBelongedTo = hero.PartyBelongedTo;
								TextObject name = partyBelongedTo.Name;
								string text;
								if ((text = ((name != null) ? name.ToString() : null)) == null)
								{
									text = (partyBelongedTo.StringId ?? "未知部队");
								}
								string text2 = text;
								TextObject name2 = targetSolider.Name;
								string text3;
								if ((text3 = ((name2 != null) ? name2.ToString() : null)) == null)
								{
									text3 = (targetSolider.StringId ?? "未知士兵");
								}
								string text4 = text3;
								ILogger instance5 = TKLog.Instance;
								if (instance5 != null)
								{
									instance5.Information(string.Format("{0}：开始执行士兵替换 | 英雄：{1} | 所属部队：{2} | 目标士兵：{3} | 目标替换数量：{4}", new object[]
									{
										"SpecialSoldierReplacement",
										hero.Name,
										text2,
										text4,
										targetCount
									}));
								}
								List<TroopRosterElement> list = partyBelongedTo.MemberRoster.GetTroopRoster().Where(delegate(TroopRosterElement t)
								{
									CharacterObject character = t.Character;
									return character != null && !character.IsHero && t.Number > 0 && !string.Equals(t.Character.StringId, TKCharacterObjectHelper.BodyguardCharacterId, StringComparison.OrdinalIgnoreCase);
								}).ToList<TroopRosterElement>();
								bool flag5 = !list.Any<TroopRosterElement>();
								if (flag5)
								{
									ILogger instance6 = TKLog.Instance;
									if (instance6 != null)
									{
										instance6.Warning(string.Format("{0}：英雄【{1}】部队【{2}】无可用替换的普通士兵（非英雄/数量>0/有效模板），终止替换", "SpecialSoldierReplacement", hero.Name, text2));
									}
								}
								else
								{
									string text5 = string.Join(" | ", from t in list
									select string.Format("{0}（数量：{1}）", t.Character.Name, t.Number));
									ILogger instance7 = TKLog.Instance;
									if (instance7 != null)
									{
										instance7.Debug(string.Format("{0}：英雄【{1}】可替换士兵列表（共{2}种）：{3}", new object[]
										{
											"SpecialSoldierReplacement",
											hero.Name,
											list.Count,
											text5
										}));
									}
									List<ValueTuple<CharacterObject, int>> list2 = new List<ValueTuple<CharacterObject, int>>();
									int num = targetCount;
									foreach (TroopRosterElement troopRosterElement in list)
									{
										bool flag6 = num <= 0;
										if (flag6)
										{
											break;
										}
										TextObject name3 = troopRosterElement.Character.Name;
										string text6;
										if ((text6 = ((name3 != null) ? name3.ToString() : null)) == null)
										{
											text6 = (troopRosterElement.Character.StringId ?? "未知源士兵");
										}
										string text7 = text6;
										bool flag7 = troopRosterElement.Character.Tier != 6 && troopRosterElement.Character.Tier != 7;
										if (flag7)
										{
											ILogger instance8 = TKLog.Instance;
											if (instance8 != null)
											{
												instance8.Debug(string.Format("{0}：英雄【{1}】源士兵【{2}】等级小于当前替换兵种", "SpecialSoldierReplacement", hero.Name, text7));
											}
										}
										else
										{
											int troopCount = partyBelongedTo.MemberRoster.GetTroopCount(troopRosterElement.Character);
											bool flag8 = troopCount <= 0;
											if (flag8)
											{
												ILogger instance9 = TKLog.Instance;
												if (instance9 != null)
												{
													instance9.Debug(string.Format("{0}：英雄【{1}】源士兵【{2}】实时数量{3}≤0，跳过替换", new object[]
													{
														"SpecialSoldierReplacement",
														hero.Name,
														text7,
														troopCount
													}));
												}
											}
											else
											{
												int num2 = Math.Min(num, troopCount);
												list2.Add(new ValueTuple<CharacterObject, int>(troopRosterElement.Character, num2));
												num -= num2;
												ILogger instance10 = TKLog.Instance;
												if (instance10 != null)
												{
													instance10.Debug(string.Format("{0}：英雄【{1}】收集替换操作 | 源士兵：{2} | 计划替换数量：{3} | 剩余需替换数量：{4}", new object[]
													{
														"SpecialSoldierReplacement",
														hero.Name,
														text7,
														num2,
														num
													}));
												}
											}
										}
									}
									int num3 = 0;
									foreach (ValueTuple<CharacterObject, int> valueTuple in list2)
									{
										CharacterObject item = valueTuple.Item1;
										int item2 = valueTuple.Item2;
										TextObject name4 = item.Name;
										string text8;
										if ((text8 = ((name4 != null) ? name4.ToString() : null)) == null)
										{
											text8 = (item.StringId ?? "未知源士兵");
										}
										string text9 = text8;
										int troopCount2 = partyBelongedTo.MemberRoster.GetTroopCount(item);
										int num4 = Math.Min(item2, troopCount2);
										bool flag9 = num4 <= 0;
										if (flag9)
										{
											ILogger instance11 = TKLog.Instance;
											if (instance11 != null)
											{
												instance11.Warning(string.Format("{0}：英雄【{1}】源士兵【{2}】最终可替换数量{3}≤0，跳过本次替换", new object[]
												{
													"SpecialSoldierReplacement",
													hero.Name,
													text9,
													num4
												}));
											}
										}
										else
										{
											partyBelongedTo.MemberRoster.AddToCounts(item, -num4, false, 0, 0, true, -1);
											partyBelongedTo.MemberRoster.AddToCounts(targetSolider, num4, false, 0, 0, true, -1);
											num3 += num4;
											ILogger instance12 = TKLog.Instance;
											if (instance12 != null)
											{
												instance12.Information(string.Format("{0}：英雄【{1}】执行替换 | 源士兵：{2}（移除{3}） | 目标士兵：{4}（添加{5}）", new object[]
												{
													"SpecialSoldierReplacement",
													hero.Name,
													text9,
													num4,
													text4,
													num4
												}));
											}
										}
									}
									string text10 = (num <= 0) ? "全部完成" : string.Format("仅完成部分（剩余{0}未替换）", num);
									int troopCount3 = partyBelongedTo.MemberRoster.GetTroopCount(targetSolider);
									bool flag10 = hero.Clan == Clan.PlayerClan;
									if (flag10)
									{
										string[] array = new string[6];
										int num5 = 0;
										TextObject name5 = hero.Name;
										array[num5] = ((name5 != null) ? name5.ToString() : null);
										array[1] = " 训练出了 ";
										array[2] = targetCount.ToString();
										array[3] = "名";
										int num6 = 4;
										TextObject name6 = targetSolider.Name;
										array[num6] = ((name6 != null) ? name6.ToString() : null);
										array[5] = "。";
										InformationManager.DisplayMessage(new InformationMessage(string.Concat(array), Colors.Green));
									}
									ILogger instance13 = TKLog.Instance;
									if (instance13 != null)
									{
										instance13.Debug(string.Format("{0}：士兵替换操作完成 | 英雄：{1} | 目标数量：{2} | 实际替换数量：{3} | 结果：{4} | 最终部队【{5}】中{6} ({7})数量：{8}", new object[]
										{
											"SpecialSoldierReplacement",
											hero.Name,
											targetCount,
											num3,
											text10,
											text2,
											text4,
											targetSolider.Culture.Name,
											troopCount3
										}));
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance14 = TKLog.Instance;
				if (instance14 != null)
				{
					instance14.Error(string.Format("{0}执行失败：英雄={1}, 目标士兵={2}, 数量={3}, 错误：{4}\n堆栈：{5}", new object[]
					{
						"SpecialSoldierReplacement",
						(hero != null) ? hero.Name : null,
						((targetSolider != null) ? targetSolider.StringId : null) ?? "null",
						targetCount,
						ex.Message,
						ex.StackTrace
					}));
				}
			}
		}

		// Token: 0x02000379 RID: 889
		public enum TrainingStrategy
		{
			// Token: 0x04000CC4 RID: 3268
			SmallScale,
			// Token: 0x04000CC5 RID: 3269
			MediumScale,
			// Token: 0x04000CC6 RID: 3270
			LargeScale
		}
	}
}
