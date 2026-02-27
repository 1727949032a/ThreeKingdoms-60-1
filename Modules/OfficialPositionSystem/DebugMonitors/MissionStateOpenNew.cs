using System;
using System.Diagnostics;
using HarmonyLib;
using Newtonsoft.Json;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000190 RID: 400
	[HarmonyPatch(typeof(MissionState))]
	public class MissionStateOpenNew
	{
		// Token: 0x06000C19 RID: 3097 RVA: 0x0006EFDC File Offset: 0x0006D1DC
		[HarmonyPrefix]
		[HarmonyPatch("OpenNew")]
		public static void Prefix(string missionName, MissionInitializerRecord rec, InitializeMissionBehaviorsDelegate handler, bool addDefaultMissionBehaviors = true, bool needsMemoryCleanup = true)
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug(string.Format("MissionState|OpenNew: MissionName={0}, MissionInitializerRecord={1}, addDefaultMissionBehaviors={2}", missionName, JsonConvert.SerializeObject(rec), addDefaultMissionBehaviors));
			TKLog.Instance.Debug("MissionState|OpenNew StackTrace: " + stackTrace.ToString());
		}
	}
}
