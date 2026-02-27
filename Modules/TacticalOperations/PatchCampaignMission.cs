using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x0200009F RID: 159
	public class PatchCampaignMission
	{
		// Token: 0x06000380 RID: 896 RVA: 0x0003A034 File Offset: 0x00038234
		[HarmonyPrefix]
		[HarmonyPatch("OpenBattleMission", new Type[]
		{
			typeof(MissionInitializerRecord)
		})]
		public static bool OpenBattleMissionPrefix(ref MissionInitializerRecord rec)
		{
			PatchCampaignMission.SetRecord(ref rec);
			return true;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0003A050 File Offset: 0x00038250
		private static void SetRecord(ref MissionInitializerRecord rec)
		{
			Hero owner = PlayerEncounter.Battle.AttackerSide.LeaderParty.Owner;
			bool flag = owner == null;
			if (!flag)
			{
				TacticalContext tacticalContext;
				TacticalContext.GetTacticalContext(owner, out tacticalContext);
				bool isAmbushing = tacticalContext.IsAmbushing;
				if (isAmbushing)
				{
					TerrainType terrainType = tacticalContext.TerrainType;
					rec.SceneName = TacticalOperationsConfig.GetRandomTacticalTerrainType(ref terrainType);
					rec.TerrainType = terrainType;
				}
			}
		}
	}
}
