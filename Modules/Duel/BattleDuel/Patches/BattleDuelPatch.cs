using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Patches
{
	// Token: 0x02000247 RID: 583
	[HarmonyPatch]
	internal class BattleDuelPatch
	{
		// Token: 0x060012DB RID: 4827 RVA: 0x000B3470 File Offset: 0x000B1670
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MissionOrderVM), "CheckCanBeOpened", new Type[]
		{
			typeof(bool)
		})]
		private static bool CheckCanBeOpened(ref bool __result, bool displayMessage)
		{
			Mission mission = Mission.Current;
			BattleDuelMissionLogic battleDuelMissionLogic = (mission != null) ? mission.GetMissionBehavior<BattleDuelMissionLogic>() : null;
			bool flag = battleDuelMissionLogic != null && battleDuelMissionLogic.IsInDuel;
			bool result;
			if (flag)
			{
				if (displayMessage)
				{
					InformationManager.DisplayMessage(new InformationMessage("正在单挑中，无法指挥。"));
				}
				__result = false;
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x000B34C4 File Offset: 0x000B16C4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MissionFormationMarkerVM), "RefreshFormationListInMission")]
		private static bool RefreshFormationListInMission(MissionFormationMarkerVM __instance)
		{
			BattleDuelPatch.<>c__DisplayClass1_0 CS$<>8__locals1 = new BattleDuelPatch.<>c__DisplayClass1_0();
			BattleDuelPatch.<>c__DisplayClass1_0 CS$<>8__locals2 = CS$<>8__locals1;
			Mission mission = Mission.Current;
			CS$<>8__locals2.battleDuelMissionLogic = ((mission != null) ? mission.GetMissionBehavior<BattleDuelMissionLogic>() : null);
			bool flag = CS$<>8__locals1.battleDuelMissionLogic != null && CS$<>8__locals1.battleDuelMissionLogic.IsInDuel;
			bool result;
			if (flag)
			{
				IReadOnlyList<MissionFormationMarkerTargetVM> targets = __instance.Targets;
				Func<MissionFormationMarkerTargetVM, bool> func;
				if ((func = CS$<>8__locals1.<>9__0) == null)
				{
					func = (CS$<>8__locals1.<>9__0 = ((MissionFormationMarkerTargetVM t) => !CS$<>8__locals1.battleDuelMissionLogic.DisplayFormations.Contains(t.Formation)));
				}
				foreach (MissionFormationMarkerTargetVM item in LinQuick.WhereQ<MissionFormationMarkerTargetVM>(targets, func).ToList<MissionFormationMarkerTargetVM>())
				{
					__instance.Targets.Remove(item);
				}
				using (List<Formation>.Enumerator enumerator2 = CS$<>8__locals1.battleDuelMissionLogic.DisplayFormations.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Formation formation = enumerator2.Current;
						bool flag2 = __instance.Targets.All((MissionFormationMarkerTargetVM t) => t.Formation != formation);
						if (flag2)
						{
							MissionFormationMarkerTargetVM missionFormationMarkerTargetVM = new MissionFormationMarkerTargetVM(formation);
							__instance.Targets.Add(missionFormationMarkerTargetVM);
							missionFormationMarkerTargetVM.IsEnabled = __instance.IsEnabled;
							missionFormationMarkerTargetVM.IsFormationTargetRelevant = __instance.IsFormationTargetRelevant;
						}
					}
				}
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}
	}
}
