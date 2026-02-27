using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Patch
{
	// Token: 0x020001DB RID: 475
	public static class TierUserUpgradeRestriction
	{
		// Token: 0x06000F03 RID: 3843 RVA: 0x0008C880 File Offset: 0x0008AA80
		private static bool IsTroopRestricted(CharacterObject character)
		{
			bool flag = character == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				List<string> list;
				bool flag2 = TierUserUpgradeRestriction.RestrictedTroops.TryGetValue(character.Tier, out list);
				if (flag2)
				{
					result = (character.Tier == 7 || list.Contains(character.StringId));
				}
				else
				{
					bool flag3 = character.Tier == 6;
					if (flag3)
					{
						try
						{
							Hero mainHero = Hero.MainHero;
							string text;
							if (mainHero == null)
							{
								text = null;
							}
							else
							{
								Clan clan = mainHero.Clan;
								if (clan == null)
								{
									text = null;
								}
								else
								{
									Kingdom kingdom = clan.Kingdom;
									text = ((kingdom != null) ? kingdom.StringId : null);
								}
							}
							string text2 = text ?? string.Empty;
							TKLog.Instance.Debug(string.Format("[Tier6限制] 玩家所属王国：{0} | 检查兵种：{1}（ID={2}）", string.IsNullOrEmpty(text2) ? "无" : text2, character.Name, character.StringId));
							bool flag4 = !string.IsNullOrEmpty(text2);
							if (flag4)
							{
								bool flag5 = text2 == "liuxie" || text2 == "liuchong";
								bool flag6 = flag5;
								if (flag6)
								{
									string text3 = string.Empty;
									bool flag7 = text2 == "liuxie";
									if (flag7)
									{
										text3 = "sili_sol_6005";
									}
									else
									{
										bool flag8 = text2 == "liuchong";
										if (flag8)
										{
											text3 = "sili_sol_6004";
										}
									}
									bool flag9 = !string.IsNullOrEmpty(text3) && character.StringId == text3;
									if (flag9)
									{
										TKLog.Instance.Debug(string.Format("[升级限制] 触发Tier6王国专属规则 | 兵种={0} | Tier=6 | 玩家王国={1} | 限制兵种ID={2}", character.Name, text2, text3));
										return true;
									}
								}
								else
								{
									string stringId = character.StringId;
									flag5 = (stringId == "sili_sol_6004" || stringId == "sili_sol_6005");
									bool flag10 = flag5;
									if (flag10)
									{
										TKLog.Instance.Debug(string.Format("[升级限制] 触发Tier6通用限制规则 | 兵种={0}（ID={1}） | Tier=6 | 玩家王国={2}（非刘协/刘宠阵营）", character.Name, character.StringId, text2));
										return true;
									}
								}
							}
							else
							{
								string stringId = character.StringId;
								bool flag5 = stringId == "sili_sol_6004" || stringId == "sili_sol_6005";
								bool flag11 = flag5;
								if (flag11)
								{
									TKLog.Instance.Debug(string.Format("[升级限制] 触发Tier6无王国限制规则 | 兵种={0}（ID={1}） | Tier=6 | 玩家无所属王国", character.Name, character.StringId));
									return true;
								}
							}
						}
						catch (Exception ex)
						{
							TKLog.Instance.Error("[Tier6兵种限制] 异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
							return false;
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0008CB34 File Offset: 0x0008AD34
		private static string GetRestrictionMessage(CharacterObject character)
		{
			bool flag = character == null;
			string result;
			if (flag)
			{
				result = "玩家无法升级八阶精英士兵";
			}
			else
			{
				bool flag2 = character.Tier == 5 && character.StringId == "caocao_sol_013";
				if (flag2)
				{
					result = "玩家无法升级该精英兵种";
				}
				else
				{
					result = "玩家无法升级八阶精英士兵";
				}
			}
			return result;
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0008CB84 File Offset: 0x0008AD84
		private static void HideUpgradeUiForRestrictedTroop(PartyCharacterVM instance)
		{
			bool flag = instance == null;
			if (!flag)
			{
				try
				{
					instance.IsUpgradableTroop = false;
					instance.IsTroopUpgradable = false;
					instance.NumOfUpgradeableTroops = 0;
					instance.NumOfReadyToUpgradeTroops = 0;
					instance.MaxXP = 0;
					instance.CurrentXP = 0;
					instance.UpgradeCostText = string.Empty;
					instance.StrNumOfUpgradableTroop = string.Empty;
					instance.HasEnoughGold = false;
					instance.AnyUpgradeHasRequirement = false;
					instance.HasMoreThanTwoUpgrades = false;
					MBBindingList<UpgradeTargetVM> upgrades = instance.Upgrades;
					if (upgrades != null)
					{
						upgrades.Clear();
					}
					FieldInfo field = typeof(PartyCharacterVM).GetField("_isExperienceBarVisible", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field != null)
					{
						field.SetValue(instance, false);
					}
					FieldInfo field2 = typeof(PartyCharacterVM).GetField("_isUpgradeButtonVisible", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field2 != null)
					{
						field2.SetValue(instance, false);
					}
					ILogger instance2 = TKLog.Instance;
					string format = "[升级限制UI] 已隐藏{0}的所有升级相关UI";
					CharacterObject character = instance.Character;
					instance2.Debug(string.Format(format, (character != null) ? character.Name : null));
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error("[隐藏升级UI] 异常：" + ex.Message);
				}
			}
		}

		// Token: 0x04000703 RID: 1795
		private const int BaseTier = 1;

		// Token: 0x04000704 RID: 1796
		private const string RestrictionHint = "必须加入该势力才能获得该兵种";

		// Token: 0x04000705 RID: 1797
		private const string RestrictionMessage = "玩家无法升级八阶精英士兵";

		// Token: 0x04000706 RID: 1798
		private const string WuWanRestrictionMessage = "玩家无法升级该精英兵种";

		// Token: 0x04000707 RID: 1799
		private static readonly Dictionary<int, List<string>> RestrictedTroops = new Dictionary<int, List<string>>
		{
			{
				5,
				new List<string>
				{
					"caocao_sol_013"
				}
			},
			{
				7,
				new List<string>()
			}
		};

		// Token: 0x0200037E RID: 894
		[HarmonyPatch(typeof(PartyScreenLogic), "ValidateCommand")]
		public class BlockUserTierUpgrade_Patch
		{
			// Token: 0x06001910 RID: 6416 RVA: 0x000CEE3C File Offset: 0x000CD03C
			private static bool Prefix(PartyScreenLogic.PartyCommand command, ref bool __result)
			{
				bool result;
				try
				{
					bool flag = command == null || command.Code != 1 || command.Character == null;
					if (flag)
					{
						result = true;
					}
					else
					{
						bool flag2 = TierUserUpgradeRestriction.IsTroopRestricted(command.Character);
						if (flag2)
						{
							__result = false;
							string restrictionMessage = TierUserUpgradeRestriction.GetRestrictionMessage(command.Character);
							InformationManager.DisplayMessage(new InformationMessage(restrictionMessage, Colors.Red));
							TKLog.Instance.Debug(string.Format("[升级限制拦截] 阻止玩家升级：{0}（Tier{1}）", command.Character.Name, command.Character.Tier));
							result = false;
						}
						else
						{
							result = true;
						}
					}
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error("[升级限制拦截] 异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
					result = true;
				}
				return result;
			}
		}

		// Token: 0x0200037F RID: 895
		[HarmonyPatch(typeof(PartyCharacterVM), "get_Character")]
		public static class Patch_Fix_Character_Getter_For_BatchUpgrade
		{
			// Token: 0x06001912 RID: 6418 RVA: 0x000CEF2C File Offset: 0x000CD12C
			private static void Postfix(PartyCharacterVM __instance, ref CharacterObject __result)
			{
				try
				{
					CharacterObject characterObject = __result;
					bool flag = characterObject == null || characterObject.Tier != 1 || __instance.Side != 1;
					if (!flag)
					{
						Hero mainHero = Hero.MainHero;
						CharacterObject factionTroop = GameSoldierUtil.GetFactionBasicTroop(mainHero.Clan.Kingdom);
						bool flag2 = factionTroop == null || string.IsNullOrEmpty(factionTroop.StringId);
						if (!flag2)
						{
							CharacterObject[] array = (from t in __result.UpgradeTargets
							where t != null && t.StringId == factionTroop.StringId
							select t).ToArray<CharacterObject>();
							bool flag3 = array.Length == 0;
							if (flag3)
							{
								array = new CharacterObject[]
								{
									factionTroop
								};
							}
							FieldInfo field = typeof(CharacterObject).GetField("<UpgradeTargets>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
							bool flag4 = field != null;
							if (flag4)
							{
								field.SetValue(__result, array);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ILogger instance = TKLog.Instance;
					string str = "has err:";
					Exception ex2 = ex;
					instance.Error(str + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}

		// Token: 0x02000380 RID: 896
		[HarmonyPatch(typeof(PartyCharacterVM), "InitializeUpgrades")]
		public class SafeInitializeUpgrades_Patch
		{
			// Token: 0x06001913 RID: 6419 RVA: 0x000CF058 File Offset: 0x000CD258
			static SafeInitializeUpgrades_Patch()
			{
				bool flag = TierUserUpgradeRestriction.SafeInitializeUpgrades_Patch.UpgradeTargetField == null;
				if (flag)
				{
					TKLog.Instance.Error("[Tier1升级] 无法获取 UpgradeTargetVM._upgradeTarget 字段");
				}
			}

			// Token: 0x06001914 RID: 6420 RVA: 0x000CF0A4 File Offset: 0x000CD2A4
			private static void Postfix(PartyCharacterVM __instance)
			{
				try
				{
					bool flag = ((__instance != null) ? __instance.Character : null) == null;
					if (flag)
					{
						TKLog.Instance.Debug("[Tier1升级] 实例或角色为空，跳过处理");
					}
					else
					{
						bool flag2 = TierUserUpgradeRestriction.IsTroopRestricted(__instance.Character) && __instance.Side == 1;
						if (flag2)
						{
							TierUserUpgradeRestriction.HideUpgradeUiForRestrictedTroop(__instance);
						}
						else
						{
							bool flag3;
							if (__instance.Character.Tier == 1)
							{
								MBBindingList<UpgradeTargetVM> upgrades = __instance.Upgrades;
								flag3 = (upgrades != null && upgrades.Count > 1);
							}
							else
							{
								flag3 = false;
							}
							bool flag4 = flag3;
							if (flag4)
							{
								Clan clan = Hero.MainHero.Clan;
								CharacterObject factionBasicTroop = GameSoldierUtil.GetFactionBasicTroop((clan != null) ? clan.Kingdom : null);
								bool flag5 = factionBasicTroop == null || string.IsNullOrEmpty(factionBasicTroop.StringId);
								if (flag5)
								{
									TKLog.Instance.Debug("[Tier1升级] 无法获取势力基础兵种,跳过特殊处理");
								}
								else
								{
									TKLog.Instance.Debug(string.Format("[Tier1升级] 处理{0}的升级选项，势力基础兵种:{1}", __instance.Character.Name, factionBasicTroop.Name));
									bool hasAvailableUpgrades = false;
									foreach (UpgradeTargetVM upgradeTargetVM in __instance.Upgrades)
									{
										bool flag6 = upgradeTargetVM == null;
										if (!flag6)
										{
											CharacterObject characterObject;
											bool flag7;
											if (!(TierUserUpgradeRestriction.SafeInitializeUpgrades_Patch.UpgradeTargetField == null))
											{
												characterObject = (TierUserUpgradeRestriction.SafeInitializeUpgrades_Patch.UpgradeTargetField.GetValue(upgradeTargetVM) as CharacterObject);
												flag7 = (characterObject == null);
											}
											else
											{
												flag7 = true;
											}
											bool flag8 = flag7;
											if (flag8)
											{
												TKLog.Instance.Warning("[Tier1升级] 无法获取升级项的目标CharacterObject,跳过");
											}
											else
											{
												bool flag9 = characterObject.StringId != factionBasicTroop.StringId;
												if (flag9)
												{
													upgradeTargetVM.Refresh(0, "必须加入该势力才能获得该兵种", false, true, true, true);
													TKLog.Instance.Debug(string.Format("[Tier1升级] 禁用升级选项: {0} -> {1}", __instance.Character.Name, characterObject.Name));
												}
												else
												{
													hasAvailableUpgrades = true;
													TKLog.Instance.Debug(string.Format("[Tier1升级] 保留可用升级选项: {0} -> {1}", __instance.Character.Name, characterObject.Name));
												}
											}
										}
									}
									TierUserUpgradeRestriction.SafeInitializeUpgrades_Patch.UpdateTroopUpgradeStatus(__instance, hasAvailableUpgrades);
								}
							}
							else
							{
								bool flag10 = __instance.Upgrades == null || __instance.Upgrades.Count == 0;
								if (flag10)
								{
									__instance.IsUpgradableTroop = false;
									__instance.IsTroopUpgradable = false;
									TKLog.Instance.Debug(string.Format("[Tier1升级] {0}无升级选项，标记为不可升级", __instance.Character.Name));
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error("[InitializeUpgrades Postfix] 异常:" + ex.Message + "\n堆栈:" + ex.StackTrace);
					TierUserUpgradeRestriction.HideUpgradeUiForRestrictedTroop(__instance);
				}
			}

			// Token: 0x06001915 RID: 6421 RVA: 0x000CF388 File Offset: 0x000CD588
			private static void UpdateTroopUpgradeStatus(PartyCharacterVM instance, bool hasAvailableUpgrades)
			{
				instance.IsUpgradableTroop = hasAvailableUpgrades;
				instance.IsTroopUpgradable = hasAvailableUpgrades;
				instance.OnPropertyChanged("IsUpgradableTroop");
				instance.OnPropertyChanged("IsTroopUpgradable");
				TKLog.Instance.Debug(string.Format("[Tier1升级] 更新{0}升级状态: {1}", instance.Character.Name, hasAvailableUpgrades ? "可升级" : "不可升级"));
			}

			// Token: 0x04000CCE RID: 3278
			private static readonly FieldInfo UpgradeTargetField = typeof(UpgradeTargetVM).GetField("_upgradeTarget", BindingFlags.Instance | BindingFlags.NonPublic);
		}
	}
}
