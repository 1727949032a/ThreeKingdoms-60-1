using System;
using System.Collections.Generic;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x0200000C RID: 12
	public static class MobilePartyUtils
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00009834 File Offset: 0x00007A34
		public static void CleanPartyTroop(PartyBase party)
		{
			try
			{
				TroopRoster memberRoster = party.MemberRoster;
				TroopRoster prisonRoster = party.PrisonRoster;
				bool flag = memberRoster != null;
				if (flag)
				{
					MobilePartyUtils.CleanInvalidTroopRosterElements(party.MobileParty, memberRoster);
				}
				bool flag2 = prisonRoster != null;
				if (flag2)
				{
					MobilePartyUtils.CleanInvalidTroopRosterElements(party.MobileParty, prisonRoster);
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("批量清理部队名册失败: " + ex.Message);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000098BC File Offset: 0x00007ABC
		public static void CleanupAllPartyRosters()
		{
			try
			{
				foreach (MobileParty mobileParty in MobileParty.All)
				{
					bool flag = ((mobileParty != null) ? mobileParty.MemberRoster : null) != null;
					if (flag)
					{
						MobilePartyUtils.CleanInvalidTroopRosterElements(mobileParty, mobileParty.MemberRoster);
					}
					bool flag2 = ((mobileParty != null) ? mobileParty.PrisonRoster : null) != null;
					if (flag2)
					{
						MobilePartyUtils.CleanInvalidTroopRosterElements(mobileParty, mobileParty.PrisonRoster);
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("批量清理部队名册失败: " + ex.Message);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00009988 File Offset: 0x00007B88
		private static void CleanInvalidTroopRosterElements(MobileParty mp, TroopRoster mr)
		{
			string text;
			if (mp == null)
			{
				text = null;
			}
			else
			{
				TextObject name = mp.Name;
				text = ((name != null) ? name.ToString() : null);
			}
			string arg = text ?? "空";
			int num = (mr != null) ? mr.Count : 0;
			string text2 = string.Format("部队：{0} | 名册总数：{1}", arg, num);
			bool flag = mr == null || num <= 0;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug(string.Format("{0} - 名册为空/无效 count={1}），跳过清理", text2, num));
				}
			}
			else
			{
				bool flag2 = false;
				List<int> list = new List<int>();
				int num2 = num;
				ILogger instance2 = TKLog.Instance;
				if (instance2 != null)
				{
					instance2.Debug(string.Format("{0} - 开始检测无效名册元素，初始元素数：{1}", text2, num2));
				}
				int i = mr.Count - 1;
				while (i >= 0)
				{
					try
					{
						TroopRosterElement? troopRosterElement;
						try
						{
							troopRosterElement = new TroopRosterElement?(mr.GetElementCopyAtIndex(i));
						}
						catch (Exception ex)
						{
							ILogger instance3 = TKLog.Instance;
							if (instance3 != null)
							{
								instance3.Error(ex, string.Format("{0} - 索引{1}：获取名册元素失败，标记为无效", text2, i));
							}
							list.Add(i);
							goto IL_517;
						}
						bool flag3 = troopRosterElement == null;
						if (flag3)
						{
							ILogger instance4 = TKLog.Instance;
							if (instance4 != null)
							{
								instance4.Warning(string.Format("{0} - 索引{1}：名册元素为空，标记为无效", text2, i));
							}
							list.Add(i);
						}
						else
						{
							CharacterObject character = troopRosterElement.Value.Character;
							string text3;
							if (character == null)
							{
								text3 = null;
							}
							else
							{
								TextObject name2 = character.Name;
								text3 = ((name2 != null) ? name2.ToString() : null);
							}
							string arg2 = text3 ?? "空名称";
							string arg3 = ((character != null) ? character.StringId : null) ?? "空ID";
							bool flag4 = character != null && character.IsHero;
							string text4 = string.Format("角色：{0}（ID：{1}，IsHero：{2}）", arg2, arg3, flag4);
							bool flag5 = character == null;
							if (flag5)
							{
								ILogger instance5 = TKLog.Instance;
								if (instance5 != null)
								{
									instance5.Warning(string.Format("{0} - 索引{1}：{2} - 角色对象为空，标记为无效", text2, i, text4));
								}
								list.Add(i);
							}
							else
							{
								bool flag6 = flag4;
								if (flag6)
								{
									Hero heroObject = character.HeroObject;
									bool flag7 = heroObject == null;
									if (flag7)
									{
										ILogger instance6 = TKLog.Instance;
										if (instance6 != null)
										{
											instance6.Warning(string.Format("{0} - 索引{1}：{2} - 英雄对象为空，标记为无效", text2, i, text4));
										}
										list.Add(i);
										goto IL_517;
									}
									bool isAlive = heroObject.IsAlive;
									bool flag8 = !isAlive;
									if (flag8)
									{
										ILogger instance7 = TKLog.Instance;
										if (instance7 != null)
										{
											instance7.Warning(string.Format("{0} - 索引{1}：{2} - 英雄已死亡（IsAlive：{3}），标记为无效", new object[]
											{
												text2,
												i,
												text4,
												isAlive
											}));
										}
										list.Add(i);
										goto IL_517;
									}
									int skillValue;
									try
									{
										skillValue = character.GetSkillValue(DefaultSkills.Athletics);
									}
									catch (Exception ex2)
									{
										ILogger instance8 = TKLog.Instance;
										if (instance8 != null)
										{
											instance8.Warning(string.Format("{0} - 索引{1}：{2} - 获取Athletics技能值异常：{3}，标记为无效", new object[]
											{
												text2,
												i,
												text4,
												ex2.Message
											}));
										}
										list.Add(i);
										goto IL_517;
									}
									bool flag9 = skillValue < 0;
									if (flag9)
									{
										ILogger instance9 = TKLog.Instance;
										if (instance9 != null)
										{
											instance9.Warning(string.Format("{0} - 索引{1}：{2} - Athletics技能值{3}（负数），标记为无效", new object[]
											{
												text2,
												i,
												text4,
												skillValue
											}));
										}
										list.Add(i);
										goto IL_517;
									}
									try
									{
										character.GetBodyProperties(character.Equipment ?? new Equipment(), -1);
										int level = character.Level;
										Occupation occupation = character.Occupation;
										CultureObject culture = character.Culture;
										bool flag10;
										if (culture == null)
										{
											flag10 = (null != null);
										}
										else
										{
											TextObject name3 = culture.Name;
											flag10 = (((name3 != null) ? name3.ToString() : null) != null);
										}
										if (!flag10)
										{
										}
										CultureObject culture2 = character.Culture;
										if (((culture2 != null) ? culture2.StringId : null) == null)
										{
										}
										if (character.Race.ToString() == null)
										{
										}
									}
									catch (Exception ex3)
									{
										ILogger instance10 = TKLog.Instance;
										if (instance10 != null)
										{
											instance10.Warning(string.Format("{0} - 索引{1}：{2} - 验证英雄核心属性异常：{3}，标记为无效", new object[]
											{
												text2,
												i,
												text4,
												ex3.Message
											}));
										}
										list.Add(i);
										goto IL_517;
									}
								}
								TextObject name4 = character.Name;
								string value = ((name4 != null) ? name4.ToString() : null) ?? string.Empty;
								bool flag11 = string.IsNullOrEmpty(value);
								if (flag11)
								{
									ILogger instance11 = TKLog.Instance;
									if (instance11 != null)
									{
										instance11.Warning(string.Format("{0} - 索引{1}：{2} - 角色名称为空（Name={3}），标记为无效", new object[]
										{
											text2,
											i,
											text4,
											name4
										}));
									}
									list.Add(i);
								}
								else
								{
									ILogger instance12 = TKLog.Instance;
									if (instance12 != null)
									{
										instance12.Debug(string.Format("{0} - 索引{1}：{2} - 所有校验通过", text2, i, text4));
									}
								}
							}
						}
					}
					catch (Exception ex4)
					{
						ILogger instance13 = TKLog.Instance;
						if (instance13 != null)
						{
							instance13.Error(ex4, string.Format("{0} - 索引{1}：检测元素时发生未预期异常，标记为无效 | 异常信息：{2}", text2, i, ex4.Message));
						}
						list.Add(i);
					}
					IL_517:
					i--;
					continue;
					goto IL_517;
				}
				bool flag12 = list.Count > 0;
				if (flag12)
				{
					ILogger instance14 = TKLog.Instance;
					if (instance14 != null)
					{
						instance14.Debug(string.Format("{0} - 开始清理无效元素，共{1}个无效索引：[{2}]", text2, list.Count, string.Join<int>(",", list)));
					}
					for (int j = list.Count - 1; j >= 0; j--)
					{
						int num3 = list[j];
						bool flag13 = num3 >= 0 && num3 < mr.Count;
						if (flag13)
						{
							mr.SetElementNumber(num3, 0);
							flag2 = true;
							ILogger instance15 = TKLog.Instance;
							if (instance15 != null)
							{
								instance15.Debug(string.Format("{0} - 索引{1}：已将数量设为0", text2, num3));
							}
						}
						else
						{
							ILogger instance16 = TKLog.Instance;
							if (instance16 != null)
							{
								instance16.Warning(string.Format("{0} - 索引{1}：超出名册范围（当前名册数{2}），跳过清理", text2, num3, mr.Count));
							}
						}
					}
				}
				else
				{
					ILogger instance17 = TKLog.Instance;
					if (instance17 != null)
					{
						instance17.Debug(text2 + " - 未检测到无效元素，无需清理");
					}
				}
				int count = mr.Count;
				mr.RemoveZeroCounts();
				int count2 = mr.Count;
				int num4 = count - count2;
				bool flag14 = num4 > 0;
				if (flag14)
				{
					ILogger instance18 = TKLog.Instance;
					if (instance18 != null)
					{
						instance18.Debug(string.Format("{0} - 清理零数量元素完成，移除{1}个零计数元素 | 清理前：{2} → 清理后：{3}", new object[]
						{
							text2,
							num4,
							count,
							count2
						}));
					}
				}
				else
				{
					bool flag15 = flag2 && num4 == 0;
					if (flag15)
					{
						ILogger instance19 = TKLog.Instance;
						if (instance19 != null)
						{
							instance19.Debug(text2 + " - 无零数量元素需要移除");
						}
					}
				}
				bool flag16 = flag2;
				if (flag16)
				{
					bool flag17 = mp != null && mp.Party != null;
					if (flag17)
					{
						mp.Party.SetVisualAsDirty();
						ILogger instance20 = TKLog.Instance;
						if (instance20 != null)
						{
							instance20.Debug(text2 + " - 名册有修改，已触发部队视觉更新");
						}
					}
					else
					{
						ILogger instance21 = TKLog.Instance;
						if (instance21 != null)
						{
							instance21.Warning(string.Format("{0} - 名册有修改，但移动部队（mp={1}/PartyBase为空, mp.Party={2}），跳过视觉更新", text2, mp.Name, (mp != null) ? mp.Party : null));
						}
					}
				}
				ILogger instance22 = TKLog.Instance;
				if (instance22 != null)
				{
					instance22.Debug(string.Format("{0} - 清理完成 | 初始元素数：{1} → 最终元素数：{2} | 清理无效元素数：{3} | 移除零计数元素数：{4}", new object[]
					{
						text2,
						num2,
						mr.Count,
						list.Count,
						num4
					}));
				}
			}
		}
	}
}
