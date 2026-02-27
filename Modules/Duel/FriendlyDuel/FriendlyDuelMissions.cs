using System;
using SandBox;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers;

namespace YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel
{
	// Token: 0x02000239 RID: 569
	[MissionManager]
	public static class FriendlyDuelMissions
	{
		// Token: 0x06001284 RID: 4740 RVA: 0x000B153C File Offset: 0x000AF73C
		[MissionMethod]
		public static Mission OpenFriendlyDuelMission(string scene, Hero enemyHero, bool noHorse, string sceneLevels = "")
		{
			return MissionState.OpenNew("FriendlyDuel", SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, sceneLevels, false, 0), (Mission mission) => new MissionBehavior[]
			{
				new MissionOptionsComponent(),
				new CampaignMissionComponent(),
				new MissionBasicTeamLogic(),
				new MissionFacialAnimationHandler(),
				new AgentHumanAILogic(),
				new HeroSkillHandler(),
				new MissionHardBorderPlacer(),
				new MissionBoundaryPlacer(),
				new MissionBoundaryCrossingHandler(),
				new FriendlyDuelMissionLogic(enemyHero, noHorse)
			}, true, true);
		}
	}
}
