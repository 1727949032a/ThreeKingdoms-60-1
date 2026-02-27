using System;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle;

namespace YiGu.ThreeKingdoms.Modules.RealBattleSize
{
	// Token: 0x020000D8 RID: 216
	public class PatchMissionAgentSpawnLogic
	{
		// Token: 0x06000507 RID: 1287 RVA: 0x00045F44 File Offset: 0x00044144
		private static bool MaxNumberOfTroopsForMissionPrefix(MissionAgentSpawnLogic __instance, ref int __result)
		{
			__result = 1000;
			return false;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00045F60 File Offset: 0x00044160
		public static bool SpawnTroopsPrefix(object __instance, ref int __result)
		{
			MissionAgentSpawnLogic logic = PatchMissionAgentSpawnLogic.SpawnLogicField.GetValue(__instance) as MissionAgentSpawnLogic;
			bool flag = logic.InitialSpawnOver();
			if (flag)
			{
				bool flag2 = logic.NumberOfAllAgents() >= logic.RealBattleSize();
				if (flag2)
				{
					InformationManager.DisplayMessage(new InformationMessage("Too many Agents"));
					__result = 0;
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00045FC0 File Offset: 0x000441C0
		private static bool BattleSizePrefix(MissionAgentSpawnLogic __instance, ref int __result)
		{
			bool flag = !__instance.InitialSpawnOver();
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				int num = __instance.NumberOfAllAgents() - (__instance.NumberOfActiveDefenderTroops + __instance.NumberOfActiveAttackerTroops);
				__result = __instance.RealBattleSize() - num;
				result = false;
			}
			return result;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00046004 File Offset: 0x00044204
		private static void IsInitialSpawnOverPostfix(MissionAgentSpawnLogic __instance, bool __result)
		{
			bool flag = __result && !__instance.InitialSpawnOver();
			if (flag)
			{
				ExtensionMissionAgentSpawnLogic._initialSpawnOver = true;
				bool flag2 = !(Game.Current.GameType is CustomGame);
				if (flag2)
				{
					MapEvent mapEvent = MobileParty.MainParty.MapEvent;
					bool flag3 = mapEvent.IsHideoutBattle || (mapEvent.IsSiegeAssault && PlayerSiege.BesiegedSettlement != null && PlayerSiege.BesiegedSettlement.CurrentSiegeState == 1);
					if (flag3)
					{
						return;
					}
				}
				PatchMissionAgentSpawnLogic.SetProportion(__instance);
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0004608C File Offset: 0x0004428C
		public static bool TotalSpawnNumberPrefix(MissionAgentSpawnLogic __instance, ref int __result)
		{
			__result = Math.Max((__instance.RealBattleSize() - __instance.NumberOfAgents) / 2 - 2, 0);
			return false;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000460B8 File Offset: 0x000442B8
		public static bool CheckReinforcementBatchPretfix(object __instance)
		{
			PatchMissionAgentSpawnLogic.TickRetreat(__instance);
			return true;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x000460D4 File Offset: 0x000442D4
		public unsafe static void SetProportion(MissionAgentSpawnLogic __instance)
		{
			float num = (float)__instance.GetAllTroopsForSide(1).ToArray<IAgentOriginBase>().Length;
			float num2 = (float)__instance.GetAllTroopsForSide(0).ToArray<IAgentOriginBase>().Length;
			float num3 = num + num2;
			fixed (MissionSpawnSettings* reinforcementSpawnSettings = __instance.ReinforcementSpawnSettings)
			{
				MissionSpawnSettings* ptr = reinforcementSpawnSettings;
				PatchMissionAgentSpawnLogic.SpawnSettings.AttackerReinforcementBatchPercentage = num / num3;
				PatchMissionAgentSpawnLogic.SpawnSettings.DefenderReinforcementBatchPercentage = num2 / num3;
				PatchMissionAgentSpawnLogic.SpawnSettings.GlobalReinforcementInterval = (float)RealBattleSizeConfig.ReinforcementInterval;
				*ptr = PatchMissionAgentSpawnLogic.SpawnSettings;
			}
			PatchMissionAgentSpawnLogic.CanRetreat = false;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00046158 File Offset: 0x00044358
		public unsafe static void TickRetreat(object instance)
		{
			MissionAgentSpawnLogic missionAgentSpawnLogic = PatchMissionAgentSpawnLogic.SpawnLogicField.GetValue(instance) as MissionAgentSpawnLogic;
			bool canRetreat = PatchMissionAgentSpawnLogic.CanRetreat;
			if (!canRetreat)
			{
				float num = (float)missionAgentSpawnLogic.NumberOfActiveDefenderTroops / (float)missionAgentSpawnLogic.NumberOfActiveAttackerTroops;
				bool flag = num > (float)RealBattleSizeConfig.RetreatProportion;
				if (flag)
				{
					fixed (MissionSpawnSettings* reinforcementSpawnSettings = missionAgentSpawnLogic.ReinforcementSpawnSettings)
					{
						MissionSpawnSettings* ptr = reinforcementSpawnSettings;
						PatchMissionAgentSpawnLogic.SpawnSettings.AttackerReinforcementBatchPercentage = 0f;
						*ptr = PatchMissionAgentSpawnLogic.SpawnSettings;
					}
					PatchMissionAgentSpawnLogic.CanRetreat = true;
				}
				else
				{
					bool flag2 = num < 1f / (float)RealBattleSizeConfig.RetreatProportion;
					if (flag2)
					{
						fixed (MissionSpawnSettings* reinforcementSpawnSettings2 = missionAgentSpawnLogic.ReinforcementSpawnSettings)
						{
							MissionSpawnSettings* ptr2 = reinforcementSpawnSettings2;
							PatchMissionAgentSpawnLogic.SpawnSettings.DefenderReinforcementBatchPercentage = 0f;
							*ptr2 = PatchMissionAgentSpawnLogic.SpawnSettings;
						}
						PatchMissionAgentSpawnLogic.CanRetreat = true;
					}
				}
			}
		}

		// Token: 0x04000261 RID: 609
		public static FieldInfo SpawnLogicField;

		// Token: 0x04000262 RID: 610
		public static MissionSpawnSettings SpawnSettings = new MissionSpawnSettings(0, 0, 2, 10f, 0f, 0f, 0.5f, 0, 0f, 0f, 1f, 0.75f);

		// Token: 0x04000263 RID: 611
		public static bool CanRetreat;
	}
}
