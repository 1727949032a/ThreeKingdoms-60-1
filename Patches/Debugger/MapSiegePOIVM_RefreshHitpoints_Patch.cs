using System;
using System.Text;
using HarmonyLib;
using SandBox.View.Map;
using SandBox.ViewModelCollection.MapSiege;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches.Debugger
{
	// Token: 0x02000042 RID: 66
	[HarmonyPatch(typeof(MapSiegePOIVM))]
	public class MapSiegePOIVM_RefreshHitpoints_Patch
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x00011150 File Offset: 0x0000F350
		[HarmonyPrefix]
		[HarmonyPatch("RefreshHitpoints")]
		public static bool Prefix(MapSiegePOIVM __instance)
		{
			bool flag = PlayerSiege.PlayerSiegeEvent != null && PlayerSiege.PlayerSiegeEvent.BesiegedSettlement != null && __instance.MachineIndex >= PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.SettlementWallSectionHitPointsRatioList.Count;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				try
				{
					bool flag2 = PlayerSiege.PlayerSiegeEvent == null;
					if (flag2)
					{
						TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindCurrentHitpoints", 0f);
						TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindMaxHitpoints", 0f);
						result = false;
					}
					else
					{
						MapSiegePOIVM.POIType type = __instance.Type;
						bool flag3 = type == 0;
						if (flag3)
						{
							MBReadOnlyList<float> settlementWallSectionHitPointsRatioList = PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.SettlementWallSectionHitPointsRatioList;
							TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindMaxHitpoints", PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.MaxWallHitPoints / (float)PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.WallSectionCount);
							TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindCurrentHitpoints", settlementWallSectionHitPointsRatioList[__instance.MachineIndex] * TKReflectionHelper.GetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindMaxHitpoints"));
							TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, int>(__instance, "_bindMachineType", (TKReflectionHelper.GetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindCurrentHitpoints") <= 0f) ? 1 : 0);
							result = false;
						}
						else
						{
							bool flag4 = type - 1 > 3;
							if (flag4)
							{
								result = false;
							}
							else
							{
								bool flag5 = __instance.Machine == null;
								if (flag5)
								{
									TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindCurrentHitpoints", 0f);
									TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindMaxHitpoints", 0f);
									result = false;
								}
								else
								{
									bool isActive = __instance.Machine.IsActive;
									if (isActive)
									{
										TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindCurrentHitpoints", __instance.Machine.Hitpoints);
										TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindMaxHitpoints", __instance.Machine.MaxHitPoints);
										result = false;
									}
									else
									{
										bool isBeingRedeployed = __instance.Machine.IsBeingRedeployed;
										if (isBeingRedeployed)
										{
											TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindCurrentHitpoints", __instance.Machine.RedeploymentProgress);
											TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindMaxHitpoints", 1f);
											result = false;
										}
										else
										{
											TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindCurrentHitpoints", __instance.Machine.Progress);
											TKReflectionHelper.SetPrivateFieldValue<MapSiegePOIVM, float>(__instance, "_bindMaxHitpoints", 1f);
											result = false;
										}
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					bool flag6 = __instance.Machine != null;
					if (flag6)
					{
						TKLog.Instance.Debug(string.Format("MapSiegePOIVM|RefreshHitpoints: MachineIsActive={0} SiegeEngine={1}", __instance.Machine.IsActive, __instance.Machine.SiegeEngine.Name));
					}
					StringBuilder stringBuilder = new StringBuilder();
					PartyVisual visualOfParty = PartyVisualManager.Current.GetVisualOfParty(PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.Party);
					stringBuilder.AppendLine(string.Format("MapSiegePOIVM|RefreshHitpoints: SettlementBreachableWallFramesCount={0}", visualOfParty.GetBreachableWallFrames().Length));
					TKLog.Instance.Debug(string.Format("MapSiegePOIVM|RefreshHitpoints: SettlementBreachableWallFramesCount={0}", visualOfParty.GetBreachableWallFrames().Length));
					stringBuilder.AppendLine(string.Format("MapSiegePOIVM|RefreshHitpoints: Settlement={0} SettlementWallSectionHitPointsRatioList={1} WallSectionCount={2}", PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.Name, string.Join<float>(",", PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.SettlementWallSectionHitPointsRatioList), PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.WallSectionCount));
					TKLog.Instance.Debug(string.Format("MapSiegePOIVM|RefreshHitpoints: Settlement={0} SettlementWallSectionHitPointsRatioList={1} WallSectionCount={2}", PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.Name, string.Join<float>(",", PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.SettlementWallSectionHitPointsRatioList), PlayerSiege.PlayerSiegeEvent.BesiegedSettlement.WallSectionCount));
					stringBuilder.AppendLine(string.Format("MapSiegePOIVM|RefreshHitpoints: MachineIndex={0} MachineType={1} POIType={2} HasItem={3} IsConstructing={4} IsPlayerSidePOI={5}", new object[]
					{
						__instance.MachineIndex,
						__instance.MachineType,
						__instance.Type,
						__instance.HasItem,
						__instance.IsConstructing,
						__instance.IsPlayerSidePOI
					}));
					TKLog.Instance.Debug(string.Format("MapSiegePOIVM|RefreshHitpoints: MachineIndex={0} MachineType={1} POIType={2} HasItem={3} IsConstructing={4} IsPlayerSidePOI={5}", new object[]
					{
						__instance.MachineIndex,
						__instance.MachineType,
						__instance.Type,
						__instance.HasItem,
						__instance.IsConstructing,
						__instance.IsPlayerSidePOI
					}));
					throw new Exception(stringBuilder.ToString() + "\n" + ex.Message);
				}
			}
			return result;
		}
	}
}
