using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.PersonalTailor.GameModels;
using YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor
{
	// Token: 0x020000F7 RID: 247
	public class PTSubModule : ModuleBase
	{
		// Token: 0x0600061C RID: 1564 RVA: 0x0004AD94 File Offset: 0x00048F94
		public override void OnSubModuleLoad()
		{
			try
			{
				PTSubModule.harmony = new Harmony("mod.YiGu.ThreeKingdoms.Modules.PersonalTailor");
				AgentPatch.Init();
				HorseComponentPatch.Init();
				MissionCombatMechanicsHelperPatch.Patch(PTSubModule.harmony);
				InformationManager.DisplayMessage(new InformationMessage("PersonalTailor "));
			}
			catch
			{
				InformationManager.DisplayMessage(new InformationMessage("PersonalTailor load error "));
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0004AE04 File Offset: 0x00049004
		public override void OnGameStart(Game game, IGameStarter starterObject)
		{
			bool flag = !(Game.Current.GameType is Campaign);
			if (flag)
			{
				starterObject.AddModel(new ExtendCustomAgentApplyDamageModel());
				starterObject.AddModel(new ExtendCustomBattleAgentStatCalculateModel());
			}
			else
			{
				try
				{
					starterObject.AddModel(new ExtendSandboxAgentStatCalculateModel());
					InformationManager.DisplayMessage(new InformationMessage("PersonalTailor load success "));
					Campaign.Current.TimeControlMode = 1;
				}
				catch (Exception ex)
				{
					InformationManager.DisplayMessage(new InformationMessage("PersonalTailor load error"));
					string str = "error:\n";
					Exception ex2 = ex;
					InformationManager.DisplayMessage(new InformationMessage(str + ((ex2 != null) ? ex2.ToString() : null)));
				}
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0004AEBC File Offset: 0x000490BC
		public override void OnGameInitializationFinished(Game game)
		{
		}

		// Token: 0x040002F1 RID: 753
		public static Harmony harmony;
	}
}
