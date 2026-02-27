using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Patch
{
	// Token: 0x020001DD RID: 477
	[HarmonyPatch(typeof(PartyUpgraderCampaignBehavior), "GetPossibleUpgradeTargets")]
	public class GetPossibleUpgradeTargets_Patch
	{
		// Token: 0x06000F09 RID: 3849 RVA: 0x0008CD8C File Offset: 0x0008AF8C
		static GetPossibleUpgradeTargets_Patch()
		{
			try
			{
				Type nestedType = typeof(PartyUpgraderCampaignBehavior).GetNestedType("TroopUpgradeArgs", BindingFlags.Instance | BindingFlags.NonPublic);
				bool flag = nestedType != null;
				if (flag)
				{
					GetPossibleUpgradeTargets_Patch.UpgradeTargetField = nestedType.GetField("UpgradeTarget", BindingFlags.Instance | BindingFlags.Public);
				}
				bool flag2 = nestedType == null || GetPossibleUpgradeTargets_Patch.UpgradeTargetField == null;
				if (flag2)
				{
					TKLog.Instance.Error("反射初始化失败：未找到TroopUpgradeArgs或UpgradeTarget字段，自定义升级规则失效");
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("反射缓存异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0008CE3C File Offset: 0x0008B03C
		private static void Postfix(PartyBase party, TroopRosterElement element, ref object __result)
		{
			try
			{
				IList list;
				bool flag;
				if (!(GetPossibleUpgradeTargets_Patch.UpgradeTargetField == null))
				{
					list = (__result as IList);
					flag = (list == null);
				}
				else
				{
					flag = true;
				}
				bool flag2 = flag;
				if (!flag2)
				{
					bool flag3 = list.Count <= 0;
					if (!flag3)
					{
						CharacterObject character = element.Character;
						bool flag4 = character == null;
						if (!flag4)
						{
							MobileParty mobileParty = party.MobileParty;
							bool flag5 = mobileParty != null && mobileParty.IsGarrison;
							bool flag6 = flag5;
							Kingdom kingdom;
							if (flag6)
							{
								MobileParty mobileParty2 = party.MobileParty;
								GarrisonPartyComponent garrisonPartyComponent = ((mobileParty2 != null) ? mobileParty2.PartyComponent : null) as GarrisonPartyComponent;
								object obj;
								if (garrisonPartyComponent == null)
								{
									obj = null;
								}
								else
								{
									Settlement settlement = garrisonPartyComponent.Settlement;
									if (settlement == null)
									{
										obj = null;
									}
									else
									{
										Clan ownerClan = settlement.OwnerClan;
										obj = ((ownerClan != null) ? ownerClan.Kingdom : null);
									}
								}
								bool flag7 = obj != null;
								if (!flag7)
								{
									return;
								}
								kingdom = garrisonPartyComponent.Settlement.OwnerClan.Kingdom;
							}
							else
							{
								Hero leaderHero = party.LeaderHero;
								object obj2;
								if (leaderHero == null)
								{
									obj2 = null;
								}
								else
								{
									Clan clan = leaderHero.Clan;
									obj2 = ((clan != null) ? clan.Kingdom : null);
								}
								bool flag8 = obj2 != null;
								if (!flag8)
								{
									return;
								}
								kingdom = leaderHero.Clan.Kingdom;
							}
							bool flag9 = character.Tier == 1;
							if (flag9)
							{
								string stringId = kingdom.StringId;
								bool flag10 = stringId == "zhangyan" || stringId == "yangfeng";
								bool flag11 = flag10;
								if (!flag11)
								{
									CharacterObject factionBasicTroop = GameSoldierUtil.GetFactionBasicTroop(kingdom);
									bool flag12 = factionBasicTroop == null;
									if (flag12)
									{
										TKLog.Instance.Error(string.Format("王国{0}无基础兵种配置，跳过过滤", (kingdom != null) ? kingdom.Name : null));
									}
									else
									{
										TKLog.Instance.Debug(string.Format("开始过滤Tier1升级项：部队{0}，目标保留{1}，原生项数{2}", party.Name, factionBasicTroop.Name, list.Count));
										int num = 0;
										int i = list.Count - 1;
										while (i >= 0)
										{
											try
											{
												CharacterObject characterObject = GetPossibleUpgradeTargets_Patch.UpgradeTargetField.GetValue(list[i]) as CharacterObject;
												bool flag13 = characterObject == factionBasicTroop;
												if (flag13)
												{
													num++;
												}
												else
												{
													list.RemoveAt(i);
												}
											}
											catch (Exception ex)
											{
												TKLog.Instance.Warning(string.Format("过滤第{0}个升级项异常：{1}，跳过该项目", i, ex.Message));
											}
											IL_249:
											i--;
											continue;
											goto IL_249;
										}
										TKLog.Instance.Debug(string.Format("Tier1升级项过滤完成：部队{0}，保留{1}项（{2}），移除{3}项", new object[]
										{
											party.Name,
											num,
											factionBasicTroop.Name,
											list.Count - num
										}));
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				TKLog.Instance.Error("补丁异常：" + ex2.Message + "\n堆栈：" + ex2.StackTrace);
			}
		}

		// Token: 0x04000708 RID: 1800
		private static readonly FieldInfo UpgradeTargetField;
	}
}
