using System;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000AA RID: 170
	internal class PatchVolumeBox
	{
		// Token: 0x06000398 RID: 920 RVA: 0x0003A4B4 File Offset: 0x000386B4
		[HarmonyPrefix]
		[HarmonyPatch("HasAgentsInAttackerSide")]
		public static bool HasAgentsInAttackerSidePrefix(VolumeBox __instance, ref bool __result)
		{
			bool flag = !TacticalContext.IsTacticalBattle;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				MatrixFrame globalFrame = __instance.GameEntity.GetGlobalFrame();
				AgentProximityMap.ProximityMapSearchStruct proximityMapSearchStruct = AgentProximityMap.BeginSearch(Mission.Current, globalFrame.origin.AsVec2, globalFrame.rotation.GetScaleVector().AsVec2.Length, false);
				while (proximityMapSearchStruct.LastFoundAgent != null)
				{
					Agent lastFoundAgent = proximityMapSearchStruct.LastFoundAgent;
					bool flag2 = lastFoundAgent.Team != null && lastFoundAgent.Team.Side == null && __instance.IsPointIn(lastFoundAgent.Position);
					if (flag2)
					{
						__result = true;
						return false;
					}
					AgentProximityMap.FindNext(Mission.Current, ref proximityMapSearchStruct);
				}
				__result = false;
				result = false;
			}
			return result;
		}
	}
}
