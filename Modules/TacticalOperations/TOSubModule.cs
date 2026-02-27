using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000B1 RID: 177
	public class TOSubModule : ModuleBase
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x0003C5F8 File Offset: 0x0003A7F8
		public override void OnSubModuleLoad()
		{
			TOSubModule.harmony = new Harmony("com.YiGu.ThreeKingdoms.Modules.TacticalOperations");
			MethodInfo method = typeof(MobileParty).GetMethod("TaleWorlds.CampaignSystem.Map.IMapEntity.OnMapClick", AccessTools.all);
			TOSubModule.harmony.Patch(method, new HarmonyMethod(typeof(PatchMobileParty).GetMethod("OnMapClickPrefix")), null, null, null);
			MethodInfo method2 = typeof(Settlement).GetMethod("TaleWorlds.CampaignSystem.Map.IMapEntity.OnMapClick", AccessTools.all);
			TOSubModule.harmony.Patch(method2, new HarmonyMethod(typeof(PatchSettlement).GetMethod("OnMapClickPrefix")), null, null, null);
			MethodInfo method3 = typeof(RangedSiegeWeaponAi).Assembly.GetType("TaleWorlds.MountAndBlade.RangedSiegeWeaponAi+ThreatSeeker").GetMethod("GetPositionMultiplierOfFormation", AccessTools.all);
			TOSubModule.harmony.Patch(method3, new HarmonyMethod(typeof(PatchThreatSeeker).GetMethod("GetPositionMultiplierOfFormationPrefix")), null, null, null);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0003C6EC File Offset: 0x0003A8EC
		public override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new TacticalBehavior());
			}
			bool flag2 = game.GameType.CurrentGame.GameType is CustomGame;
			if (flag2)
			{
				TacticalContext.IsTacticalBattle = true;
			}
		}

		// Token: 0x040001AC RID: 428
		public static Harmony harmony;
	}
}
