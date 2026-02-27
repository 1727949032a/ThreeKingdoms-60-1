using System;
using HarmonyLib;
using SandBox.Missions.MissionLogics;
using SandBox.Missions.MissionLogics.Towns;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A4 RID: 164
	public class PatchMission
	{
		// Token: 0x0600038A RID: 906 RVA: 0x0003A1A4 File Offset: 0x000383A4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Mission), "SpawnAgent", new Type[]
		{
			typeof(AgentBuildData),
			typeof(bool)
		})]
		public static bool SpawnAgentPrefix(Mission __instance, ref AgentBuildData agentBuildData, bool spawnFromAgentVisuals)
		{
			bool flag = __instance.GetMissionBehavior<TownCenterMissionController>() != null || __instance.GetMissionBehavior<VillageMissionController>() != null;
			bool flag2 = flag;
			bool result;
			if (flag2)
			{
				result = true;
			}
			else
			{
				bool flag3 = !TacticalContext.IsTacticalBattle || !agentBuildData.AgentIsReinforcement;
				if (flag3)
				{
					result = true;
				}
				else
				{
					try
					{
						Formation agentFormation = agentBuildData.AgentFormation;
						bool flag4 = agentFormation == null || agentFormation.Team == null || __instance.Scene == null;
						if (flag4)
						{
							return true;
						}
						string reinforcementPrefabs = TacticalOperationsConfig.GetReinforcementPrefabs(agentFormation.Team.Side, agentFormation.FormationIndex);
						bool flag5 = string.IsNullOrWhiteSpace(reinforcementPrefabs);
						if (flag5)
						{
							return true;
						}
						GameEntity gameEntity = __instance.Scene.FindEntityWithName(reinforcementPrefabs);
						bool flag6 = gameEntity == null;
						if (flag6)
						{
							return true;
						}
						Vec3 globalPosition = gameEntity.GlobalPosition;
						agentBuildData = agentBuildData.InitialPosition(ref globalPosition).InitialDirection(ref Vec2.Forward);
					}
					catch (Exception ex)
					{
						TKLog.Instance.Error(string.Format("PatchMission|SpawnAgentPrefix has err:{0}", ex));
						bool flag7 = ex is NullReferenceException || ex is ArgumentException;
						bool flag8 = flag7;
						if (flag8)
						{
							TKLog.Instance.Error(string.Format("PatchMission|SpawnAgentPrefix has NullReferenceException or  ArgumentException:{0}", ex));
							return true;
						}
						TKLog.Instance.Error("阻止原方法执行，以防止进一步的错误。");
						return false;
					}
					result = true;
				}
			}
			return result;
		}
	}
}
