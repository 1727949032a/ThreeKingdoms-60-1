using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.Companion.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.Issues;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion;
using YiGu.ThreeKingdoms.Modules.Issues.PlayerCampIssue;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.GameComponents;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem
{
	// Token: 0x02000111 RID: 273
	public class OfficialPositionSubModule : ModuleBase
	{
		// Token: 0x06000651 RID: 1617 RVA: 0x0004CC10 File Offset: 0x0004AE10
		public override void OnSubModuleLoad()
		{
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0004CC14 File Offset: 0x0004AE14
		public override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			TKLog.Instance.Debug("OfficialPositionSubModule OnGameStart");
			new Harmony("Yigu.ThreeKingdoms.OfficialPositionSubModule").Patch(AccessTools.Method(typeof(EncounterGameMenuBehavior), "game_menu_army_join_on_condition", null, null), null, new HarmonyMethod(AccessTools.Method(typeof(EncounterGameMenuPlayerJoinArmyOptions), "Postfix", null, null)), null, null);
			base.OnGameStart(game, gameStarterObject);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0004CC80 File Offset: 0x0004AE80
		public override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			TKLog.Instance.Debug("OfficialPositionSubModule InitializeGameStarter");
			base.InitializeGameStarter(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			this.AddBehaviors(campaignGameStarter);
			this.AddModels(campaignGameStarter);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0004CCC0 File Offset: 0x0004AEC0
		private void AddBehaviors(CampaignGameStarter campaignGameStarter)
		{
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new OfficialPositionCoreBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionEnrollPartyBehavior());
				campaignGameStarter.AddBehavior(new PlayerInCampBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionMilitaryBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionDuDuBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionPoliticalBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionNobleBehavior());
				campaignGameStarter.AddBehavior(new AuthorityBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionInCampBattleBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionJunSiMaBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionJunXuGuanBehavior());
				campaignGameStarter.AddBehavior(new OfficialPositionMenuDialoguesBehavior());
				campaignGameStarter.AddBehavior(new TKCompanionCoreBehavior());
				campaignGameStarter.AddBehavior(new TKIssueManager());
				campaignGameStarter.AddBehavior(new TKHighAuthorityIssueManager());
				campaignGameStarter.AddBehavior(new TKPlayerCampIssueManager());
				campaignGameStarter.AddBehavior(new PlayerPromotionIssueBehavior());
				campaignGameStarter.AddBehavior(new ClanNameCampaignBehavior());
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0004CDB4 File Offset: 0x0004AFB4
		private void AddModels(CampaignGameStarter campaignGameStarter)
		{
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddModel(new PlayerInCampEncounterGameMenuModel());
				campaignGameStarter.AddModel(new TKDiplomacyModel());
				campaignGameStarter.AddModel(new ExtendDefaultMarriageModel());
				campaignGameStarter.AddModel(new ExtendDefaultBanditDensityModel());
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0004CDFC File Offset: 0x0004AFFC
		public override void OnAfterGameInitializationFinished(Game game, object initializerObject)
		{
			TKLog.Instance.Debug("OfficialPositionSubModule OnAfterGameInitializationFinished");
		}

		// Token: 0x040002F8 RID: 760
		public static readonly string ModuleName = "OfficialPositionSystem";
	}
}
