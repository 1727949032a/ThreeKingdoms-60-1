using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using MCM.Abstractions.Base.PerSave;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Actions;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Config;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.JunXuGuan;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.TKEra;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001B9 RID: 441
	public class OfficialPositionJunSiMaBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000D4D RID: 3405 RVA: 0x00077B08 File Offset: 0x00075D08
		public OfficialPositionJunSiMaBehavior()
		{
			this.skill2TrainingAtLimitDict = new Dictionary<SkillObject, int>();
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00077C5C File Offset: 0x00075E5C
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnTick));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnPartyLeaveSettlement));
			CampaignEvents.OnTroopRecruitedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, Hero, CharacterObject, int>(this.OnTroopRecruited));
			CampaignEvents.PartyAttachedAnotherParty.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartyJoinedArmy));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x00077D2A File Offset: 0x00075F2A
		private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00077D35 File Offset: 0x00075F35
		private void OnGameLoaded(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00077D40 File Offset: 0x00075F40
		private void AddDialogAndGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddWaitGameMenu("camp_junsima", "{=tkjsm002}你来到了軍司馬所在的营帐，他似乎正在与归营的哨騎确认细节。", delegate(MenuCallbackArgs args)
			{
				args.MenuContext.SetBackgroundMeshName("empire_arena");
			}, null, null, new OnTickDelegate(this.menu_camp_junsima_on_tick), 3, 0, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima", "camp_junsima_option_meet", "{=tkjsm010}面见司马", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 22;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_ask_for_promotion_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima", "camp_junsima_option_ask_for_soldiers", "{=tkjsm011}请求分配士卒", new GameMenuOption.OnConditionDelegate(this.menu_option_camp_junsima_ask_for_soldiers_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_ask_for_soldiers_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima", "camp_junsima_option_sentry_around", "{=tkjsm012}请求担任哨骑", new GameMenuOption.OnConditionDelegate(this.menu_option_camp_junsima_sentry_around_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_sentry_around_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima", "camp_junsima_option_training_in_camp", "{=tkjsm013}营中操练", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 33;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_training_in_camp_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima", "camp_junsima_option_back_to_camp", "{=tkjsm014}返回中军校场", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_back_to_camp_on_consequence), false, -1, false, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_hello", "start", "op_player_camp_option", "{=tkjsm100}{PLAYER_NAME}，所为何事？", new ConversationSentence.OnConditionDelegate(this.conversation_op_junsima_camp_hello_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_leave_junsima", "op_player_camp_option", "close_window", "{=tkjsm101}告辞。", null, null, 199, null, null);
			campaignGameStarter.AddPlayerLine("op_player_ask_for_promotion", "op_player_camp_option", "op_junsima_camp_promotion_start", "{=tkjsm200}司马大人，关于在下军中职位变更一事...", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_ask_for_promotion_on_consequence), 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_promote_check", "op_junsima_camp_promotion_start", "op_junsima_camp_promote_check_result", "{=tkjsm201}嗯，军中大小战功均有记载，待我翻看查阅...", delegate()
			{
				bool flag = this.allPromotableOPsByJunSiMa.Count == 0;
				return !flag;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_can_promote", "op_junsima_camp_promote_check_result", "op_player_camp_promotion_option", "{=tkjsm202}你现在可以升迁至这些官职...", new ConversationSentence.OnConditionDelegate(this.conversation_op_junsima_camp_can_promote_on_condition), null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_can_not_promote", "op_junsima_camp_promote_check_result", "op_player_camp_option", "{=tkjsm203}看起来，想要升迁至更高阶的军职，你还欠缺些军功。", new ConversationSentence.OnConditionDelegate(this.conversation_op_junsima_camp_can_not_promote_on_condition), delegate()
			{
				this.ResetJunSiMaConversationSession();
			}, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_should_find_general_for_promote", "op_junsima_camp_promotion_start", "op_player_camp_option", "{=tkjsm204}以阁下现在的军中职务，想要进一步获得升迁，就不是我能够決定的了。请与{LEADER_TITLE}大人商议此事。", new ConversationSentence.OnConditionDelegate(this.conversation_op_junsima_should_find_general_for_promote_on_condition), delegate()
			{
				this.ResetJunSiMaConversationSession();
			}, 200, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_player_camp_promotion_option", "op_player_camp_promotion_option", "close_window", "{PROMOTION_OP}", "{=tkjsm205}其他可升迁军职...", "workshop_buy_3", new ConversationSentence.OnConditionDelegate(this.conversation_op_player_camp_promotion_option_on_condition), new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_camp_promotion_option_on_consequence), 100, null);
			campaignGameStarter.AddPlayerLine("op_player_camp_promotion_dialog_close", "op_player_camp_promotion_option", "close_window", "{=tkjsm206}多谢司马查阅，容我再做思量，告退。", null, delegate()
			{
				this.ResetJunSiMaConversationSession();
			}, 100, null, null);
			campaignGameStarter.AddPlayerLine("op_player_ask_for_retire", "op_player_camp_option", "op_junsima_camp_retire_start", "{=tkjsm300}司马大人，今日特来请辞。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_retire_check_0", "op_junsima_camp_retire_start", "op_junsima_camp_retire_double_confirm", "{=tkjsm301}哦？汝可确认要离伍归乡？", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_confirm_retire", "op_junsima_camp_retire_double_confirm", "op_junsima_camp_retire_confirm", "{=tkjsm302}正是。", null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_deny_retire", "op_junsima_camp_retire_double_confirm", "start", "{=tkjsm303}容属下再做思量...", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_retire_check_1", "op_junsima_camp_retire_confirm", "op_junsima_camp_retire_check_2", "{=tkjsm304}也罢，军旅劳苦，厮杀凶险，若说是想要解甲归田，也是正理。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_retire_check_2", "op_junsima_camp_retire_check_2", "op_junsima_camp_retire_check_3", "{=tkjsm305}你也算追随{LEADER_TITLE}大人多日...\n待我查阅军记...", delegate()
			{
				MBTextManager.SetTextVariable("LEADER_TITLE", OfficialPositionUtilities.GetHeroSGTitle(TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_retire_check_3", "op_junsima_camp_retire_check_3", "op_player_thank_for_merit_to_gold", "{=tkjsm306}嗯...到今日为止，你尚有军功{REMAINING_MERIT}。\n这里是钱{MERIT_TO_GOLD}，权且当做汝归乡的路资。你小心收好，这就收拾行李，离营去罢！", delegate()
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				int merit = heroActiveOfficialPosition.Merit;
				int num = merit * 10;
				heroActiveOfficialPosition.Merit = 0;
				TKCampaign.Current.OfficialPositionSystem.UpdateHeroOfficialPosition(Hero.MainHero, heroActiveOfficialPosition);
				MBTextManager.SetTextVariable("REMAINING_MERIT", "<img src=\"OfficialPosition\\icon_merit\" extend=\"6\">" + OfficialPositionUtilities.NumToChinese(merit), false);
				MBTextManager.SetTextVariable("MERIT_TO_GOLD", string.Format("<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">{0}", num), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_for_merit_to_gold", "op_player_thank_for_merit_to_gold", "close_window", "{=tkjsm307}多谢司马！在此拜别", null, delegate()
			{
				TKCampaign.Current.PlayerCampSystem.IsDoingRetirement = true;
				ChangeKingdomAction.ApplyByLeaveKingdom(Clan.PlayerClan, true);
				TKCampaign.Current.PlayerCampSystem.IsDoingRetirement = false;
				this._maxAllowedAssignedSoldiers = -1;
				bool flag = PlayerEncounter.Current != null;
				if (flag)
				{
					PlayerEncounter.Finish(true);
				}
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_ask_for_vacation", "op_player_camp_option", "op_junsima_camp_vacation_start", "{=tkjsm_vacation_00}司马大人，在下欲意告假以归乡省亲。", delegate()
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				bool canPlayerControlHimself = heroActiveMilitaryOP.CanPlayerControlHimself;
				bool result;
				if (canPlayerControlHimself)
				{
					result = false;
				}
				else
				{
					bool flag = Settlement.CurrentSettlement != null;
					result = !flag;
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_check_0", "op_junsima_camp_vacation_start", "op_junsima_camp_vacation_check_1", "{=tkjsm_vacation_01}军旅劳苦，思乡也是常情。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_check_1", "op_junsima_camp_vacation_check_1", "op_junsima_camp_vacation_check_2", "{=tkjsm_vacation_02}{GOVERNED_BY_HERO}有令：凡我军中正卒者，每{AT_SERVICE_DAY}日可有{VACATION_DAY}日归家期。", delegate()
			{
				MBTextManager.SetTextVariable("GOVERNED_BY_HERO", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader), false);
				int traitLevel = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader.GetTraitLevel(DefaultTraits.Mercy);
				int number = Math.Max(1, PerSaveSettings<CongJunXingMCMUISettings>.Instance.Vacation_StandardAtServiceDays - traitLevel);
				int number2 = Math.Max(1, PerSaveSettings<CongJunXingMCMUISettings>.Instance.Vacation_StandardVacationDays + traitLevel / 2);
				MBTextManager.SetTextVariable("AT_SERVICE_DAY", OfficialPositionUtilities.NumToChinese(number), false);
				MBTextManager.SetTextVariable("VACATION_DAY", OfficialPositionUtilities.NumToChinese(number2), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_check_2", "op_junsima_camp_vacation_check_2", "op_junsima_camp_vacation_check_player_option", "{=tkjsm_vacation_03}汝可是确认此刻要告假归家？", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_confirm_vacation", "op_junsima_camp_vacation_check_player_option", "op_junsima_camp_vacation_confirm", "{=tkjsm_vacation_04}正是。", null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_reason_for_vacation_diff", "op_junsima_camp_vacation_check_player_option", "op_junsima_camp_vacation_diff_explain", "{=tkjsm_vacation_05}我大汉兵役，凡六日者，可予三日之归家期。这与司马所言，似乎有所出入？", delegate()
			{
				int traitLevel = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader.GetTraitLevel(DefaultTraits.Mercy);
				return traitLevel != 0;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_diff_explain_0", "op_junsima_camp_vacation_diff_explain", "op_junsima_camp_vacation_diff_explain_next", "{=tkjsm_vacation_06}不错，可知尔尽然熟知大汉军例。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_diff_explain_mercy_0", "op_junsima_camp_vacation_diff_explain_next", "op_junsima_camp_vacation_diff_explain_mercy_1", "{=tkjsm_vacation_07}好教你得知，{GOVERNED_BY_HERO}待我等小卒素来宽容有恩。因此我等所部，归家期一事，自来稍加松弛。", delegate()
			{
				int traitLevel = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader.GetTraitLevel(DefaultTraits.Mercy);
				return traitLevel > 0;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_diff_explain_mercy_1", "op_junsima_camp_vacation_diff_explain_mercy_1", "op_junsima_camp_vacation_diff_explain_done", "{=tkjsm_vacation_08}倒是不必担心本司马故意讹你，哈哈！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_diff_explain_cruelty_0", "op_junsima_camp_vacation_diff_explain_next", "op_junsima_camp_vacation_diff_explain_cruelty_1", "{=tkjsm_vacation_09}只可惜{GOVERNED_BY_HERO}对军中兵卒要求素来严厉。因此军中归家期一事，自来约束十分严厉...", delegate()
			{
				int traitLevel = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader.GetTraitLevel(DefaultTraits.Mercy);
				return traitLevel < 0;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_diff_explain_cruelty_1", "op_junsima_camp_vacation_diff_explain_cruelty_1", "op_junsima_camp_vacation_diff_explain_done", "{=tkjsm_vacation_10}倒不是本司马故意苛刻尔等。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_vacation_explain_ack", "op_junsima_camp_vacation_diff_explain_done", "op_junsima_camp_vacation_check_2", "{=tkjsm_vacation_11}原来如此，多谢司马告知。", null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_deny_vacation", "op_junsima_camp_vacation_check_player_option", "start", "{=tkjsm_vacation_12}机会难得，容属下再做思量...", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_confirm_1", "op_junsima_camp_vacation_confirm", "op_junsima_camp_vacation_confirm_2", "{=tkjsm_vacation_13}既如此，容我记录一番...\n\n今有{PLAYER_MILITARY_OP}{PLAYER.NAME}，{PLAYER_BORN_SETTLEMENT}人氏。\n于{VACATION_START_DATE}请求归家省亲，预计{VACATION_DAY_COUNT}日后返回行伍。", delegate()
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				string threeKingdomsEra = ThreeKingdomsEraConverter.GetThreeKingdomsEra(CampaignTime.Now, Clan.PlayerClan.Kingdom);
				ValueTuple<string, string, string> threeKingdomsSeasonMonthDay = ThreeKingdomsEraConverter.GetThreeKingdomsSeasonMonthDay(CampaignTime.Now, Clan.PlayerClan.Kingdom);
				int traitLevel = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader.GetTraitLevel(DefaultTraits.Mercy);
				bool flag = PerSaveSettings<CongJunXingMCMUISettings>.Instance != null;
				if (flag)
				{
					int number = Math.Max(1, PerSaveSettings<CongJunXingMCMUISettings>.Instance.Vacation_StandardVacationDays + traitLevel / 2);
					MBTextManager.SetTextVariable("PLAYER_MILITARY_OP", heroActiveMilitaryOP.Name, false);
					MBTextManager.SetTextVariable("PLAYER_BORN_SETTLEMENT", Hero.MainHero.HomeSettlement.EncyclopediaLinkWithName, false);
					MBTextManager.SetTextVariable("VACATION_START_DATE", threeKingdomsEra + threeKingdomsSeasonMonthDay.Item1 + threeKingdomsSeasonMonthDay.Item2 + threeKingdomsSeasonMonthDay.Item3, false);
					MBTextManager.SetTextVariable("VACATION_DAY_COUNT", OfficialPositionUtilities.NumToChinese(number), false);
				}
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junsima_camp_vacation_confirm_2", "op_junsima_camp_vacation_confirm_2", "op_player_thank_for_vacation", "{=tkjsm_vacation_14}善。汝可收拾行李，例行休憩。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_for_vacation", "op_player_thank_for_vacation", "close_window", "{=tkjsm_vacation_15}多谢司马！在此拜别。", null, delegate()
			{
				int traitLevel = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader.GetTraitLevel(DefaultTraits.Mercy);
				bool flag = PerSaveSettings<CongJunXingMCMUISettings>.Instance != null;
				if (flag)
				{
					int num = Math.Max(1, PerSaveSettings<CongJunXingMCMUISettings>.Instance.Vacation_StandardVacationDays + traitLevel / 2);
					TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
					TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_LEAVE_CAMP_FOR_VACATION);
					this._playerVacationEndDate = CampaignTime.Now + CampaignTime.Days((float)num);
				}
				TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader.SetHasMet();
				bool flag2 = PlayerEncounter.Current != null;
				if (flag2)
				{
					PlayerEncounter.Finish(true);
				}
				GameMenu.ExitToLast();
				TKCampaign.Current.PlayerCampSystem.PauseFollowPartySession_NoRemoveFlags(true);
			}, 200, null, null);
			campaignGameStarter.AddWaitGameMenu("camp_junsima_doing_sentry", "{=tkjsm400}司马有令，命你带领小队在军队周围逡巡警戒，勘察情报。", new OnInitDelegate(this.menu_camp_junsima_doing_sentry_doing_sentry_on_init), null, null, null, 3, 0, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_doing_sentry", "menu_option_op_doing_hunter_back_to_camp", "{=tkjsm401}归营述职", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_doing_sentry_back_to_camp_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenu("camp_junsima_doing_sentry_start_battle", "{SENTRY_START_BATTLE_TITLE}", new OnInitDelegate(this.menu_camp_junsima_doing_sentry_start_battle_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_doing_sentry_start_battle", "menu_option_camp_junsima_doing_sentry_start_battle", "{SENTRY_START_BATTLE}", new GameMenuOption.OnConditionDelegate(this.menu_option_camp_junsima_doing_sentry_start_battle_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_doing_sentry_start_battle_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_doing_sentry_start_battle", "menu_option_camp_junsima_doing_sentry_opt_out_battle", "{=tkjsm505}放他们离去。", new GameMenuOption.OnConditionDelegate(this.menu_option_camp_junsima_doing_sentry_opt_out_battle_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_doing_sentry_opt_out_battle_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenu("camp_junsima_doing_sentry_end_battle", "{=tkjsm600}我等大胜！\n{PLAYER_BATTLE_RECORD}", new OnInitDelegate(this.menu_camp_junsima_doing_sentry_end_battle_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_doing_sentry_end_battle", "menu_option_op_doing_sentry_end_battle", "{=tkjsm601}派遣亲随，归营述职。亲自率队继续哨骑任务", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_doing_sentry_end_battle_continue_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_doing_sentry_end_battle", "menu_option_op_doing_sentry_end_battle", "{=tkjsm602}打扫战场，归营述职", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_doing_sentry_end_battle_back_to_junsima_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenu("camp_junsima_doing_sentry_end_battle_end_battle_fail", "{=tkjsm700}我等败绩，幸得将军及时派军接应...\n{PLAYER_BATTLE_RECORD}", new OnInitDelegate(this.menu_camp_junsima_doing_sentry_end_battle_fail_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_doing_sentry_end_battle_end_battle_fail", "menu_option_op_doing_sentry_end_battle_fail_back_to_camp", "{=tkjsm701}归营养伤...", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_doing_sentry_end_battle_fail_back_to_camp_on_consequence), false, -1, false, null);
			campaignGameStarter.AddWaitGameMenu("camp_junsima_select_training", "{=tkjsm900}今日想要操练：", delegate(MenuCallbackArgs args)
			{
				args.MenuContext.SetBackgroundMeshName("empire_arena");
			}, null, null, null, 3, 0, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_select_training_sword_shield", this.SwordShield.ToString(), null, delegate(MenuCallbackArgs args)
			{
				this.trainingItemType = 2;
				GameMenu.SwitchToMenu("camp_junsima_training");
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_select_training_two_handed_weapon", this.TwoHandedWeapon.ToString(), null, delegate(MenuCallbackArgs args)
			{
				this.trainingItemType = 3;
				GameMenu.SwitchToMenu("camp_junsima_training");
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_select_training_polearm", this.Polearm.ToString(), null, delegate(MenuCallbackArgs args)
			{
				this.trainingItemType = 4;
				GameMenu.SwitchToMenu("camp_junsima_training");
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_select_training_bow", this.Bow.ToString(), null, delegate(MenuCallbackArgs args)
			{
				this.trainingItemType = 8;
				GameMenu.SwitchToMenu("camp_junsima_training");
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_select_training_crossbow", this.Crossbow.ToString(), null, delegate(MenuCallbackArgs args)
			{
				this.trainingItemType = 9;
				GameMenu.SwitchToMenu("camp_junsima_training");
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_select_training_thrown", this.Thrown.ToString(), null, delegate(MenuCallbackArgs args)
			{
				this.trainingItemType = 10;
				GameMenu.SwitchToMenu("camp_junsima_training");
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_select_training_horse_riding", this.Riding.ToString(), null, delegate(MenuCallbackArgs args)
			{
				this.trainingItemType = 1;
				GameMenu.SwitchToMenu("camp_junsima_training");
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_select_training_horse_athletics", this.Athletics.ToString(), null, delegate(MenuCallbackArgs args)
			{
				this.trainingItemType = 14;
				GameMenu.SwitchToMenu("camp_junsima_training");
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_select_training", "menu_option_camp_junsima_training_stop", "{=tkjsm909}回帐歇息", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_training_stop_on_consequence), false, -1, false, null);
			campaignGameStarter.AddWaitGameMenu("camp_junsima_training", "{=tkjsm800}正在营中操练...", new OnInitDelegate(this.menu_op_training_in_camp_on_init), null, null, null, 3, 0, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junsima_training", "menu_option_camp_junsima_training_stop", "{=tkjsm801}回帐歇息", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junsima_training_stop_on_consequence), false, -1, false, null);
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0007887F File Offset: 0x00076A7F
		private void ResetJunSiMaConversationSession()
		{
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00078884 File Offset: 0x00076A84
		private void OnTick(MobileParty dt)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
			if (flag)
			{
				bool flag2 = MobileParty.MainParty.CurrentSettlement != null || this.IsInSentryBattle();
				if (flag2)
				{
					return;
				}
				LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(MobileParty.MainParty.Position2D, 5.5f);
				MobileParty mobileParty = null;
				float num = float.MaxValue;
				for (MobileParty mobileParty2 = MobileParty.FindNextLocatable(ref locatableSearchData); mobileParty2 != null; mobileParty2 = MobileParty.FindNextLocatable(ref locatableSearchData))
				{
					bool flag3 = mobileParty2.MapFaction.IsAtWarWith(MobileParty.MainParty.MapFaction) && mobileParty2.IsLordParty && (mobileParty2.Army == null || (mobileParty2.Army != null && mobileParty2.AttachedParties == null && mobileParty2.AttachedTo == null));
					if (flag3)
					{
						bool flag4 = Campaign.Current.Models.MapDistanceModel.GetDistance(MobileParty.MainParty, mobileParty2) < num;
						if (flag4)
						{
							bool flag5 = this.TryExpireEncounteredEnemyMobileParty(mobileParty2);
							if (flag5)
							{
								num = Campaign.Current.Models.MapDistanceModel.GetDistance(MobileParty.MainParty, mobileParty2);
								mobileParty = mobileParty2;
							}
						}
					}
				}
				bool flag6 = this.playerAsSentryGetSoldierSupportTime != CampaignTime.Zero && CampaignTime.Now > this.playerAsSentryGetSoldierSupportTime;
				if (flag6)
				{
					this.PlayerAsSentryGetSoldierSupportFromGeneral();
				}
				bool flag7 = mobileParty != null;
				if (flag7)
				{
					this.PlayerAsSentryEncounterRegularEnemySentry(mobileParty);
				}
				else
				{
					bool flag8 = this.playerAsSentryNextBattleTime != CampaignTime.Zero && CampaignTime.Now > this.playerAsSentryNextBattleTime;
					if (flag8)
					{
						bool isAttackedByBandit = MBRandom.RandomInt(0, 5) > 3;
						this.PlayerAsSentryEncounterBanditEnemy(isAttackedByBandit);
					}
				}
			}
			bool flag9 = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_CAMP_TRAINING);
			if (flag9)
			{
				bool flag10 = CampaignTime.Now >= this.trainingInCampToCompleteTime;
				if (flag10)
				{
					this.ExecuteTraining(this.trainingItemType, (float)this.hoursOfTrainingInCamp);
					this.ResetAsTrainingInCampSessionData();
				}
			}
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00078AC4 File Offset: 0x00076CC4
		private void OnDailyTick()
		{
			bool flag = this.sentryWinningStreak > 0;
			if (flag)
			{
				this.sentryWinningStreak--;
			}
			bool flag2 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_LEAVE_CAMP_FOR_VACATION);
			if (flag2)
			{
				Hero playerLatestEnrolledPartyLeader = TKCampaign.Current.PlayerCampSystem.GetPlayerLatestEnrolledPartyLeader();
				bool flag3 = this._playerVacationEndDate < CampaignTime.Now && playerLatestEnrolledPartyLeader != null;
				if (flag3)
				{
					int num = MBRandom.RandomInt(1, 3);
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(Hero.MainHero, playerLatestEnrolledPartyLeader, -num, false);
					MBInformationManager.AddQuickInformation(new TextObject(string.Format("告假省亲，因回归行伍失期，{0}对你的好感度下降了{1}点", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(playerLatestEnrolledPartyLeader), num), null), 1500, playerLatestEnrolledPartyLeader.CharacterObject, "");
				}
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00078B84 File Offset: 0x00076D84
		private void OnPartyLeaveSettlement(MobileParty mobileParty, Settlement settlement)
		{
			bool flag = mobileParty != null && TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() == mobileParty.Party;
			if (flag)
			{
				bool flag2 = MobileParty.MainParty.CurrentSettlement != null;
				if (flag2)
				{
					LeaveSettlementAction.ApplyForParty(MobileParty.MainParty);
				}
			}
			bool flag3 = mobileParty != null && mobileParty.Party == TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
			if (flag3)
			{
				this.ActivateAsSentryEncounterSession(false);
			}
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00078C10 File Offset: 0x00076E10
		private void OnTroopRecruited(Hero recruiter, Settlement settlement, Hero recruitmentSource, CharacterObject troop, int count)
		{
			bool flag = recruiter != null && recruiter.PartyBelongedTo != null && recruiter.PartyBelongedTo.Party == TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty();
			if (flag)
			{
				TKLog.Official.Debug(string.Format("招募士卒：將軍={0}, 士卒={1}, Count={2}", recruiter.Name, troop.Name, count));
				this.accumulatedRecruitedTroopNumber += count;
			}
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x00078C88 File Offset: 0x00076E88
		private void OnPartyJoinedArmy(MobileParty mobileParty)
		{
			bool flag = mobileParty.Party == TKCampaign.Current.PlayerCampSystem.PartyToFollow;
			if (flag)
			{
				bool flag2 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
				if (flag2)
				{
					this.RevokeAsSentryEncounterSession();
					TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
					GameMenu.SwitchToMenu("camp_junsima");
				}
			}
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00078CF4 File Offset: 0x00076EF4
		private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail actionDetail, bool showNotification = true)
		{
			bool flag = clan == null;
			if (!flag)
			{
				OfficialPositionCoreBehavior officialPositionSystem = TKCampaign.Current.OfficialPositionSystem;
				bool flag2 = clan == Clan.PlayerClan && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_LEAVE_CAMP_FOR_VACATION);
				if (flag2)
				{
					this.RevokePlayerVacation();
				}
				foreach (Hero hero in clan.Heroes)
				{
					bool flag3 = !hero.IsDead;
					if (flag3)
					{
						bool flag4 = clan != Clan.PlayerClan || !TKCampaign.Current.OfficialPositionMenuDialogues.HasOfficial;
						if (flag4)
						{
							OfficialPosition officialPositionByID = officialPositionSystem.GetOfficialPositionByID("sg_op_baishen");
							officialPositionSystem.HeroJoinForceWithInitialMilitaryOp(hero, clan.Leader, OfficialPositionJunSiMaBehavior.KingdomLeaderName(clan), officialPositionByID, 0);
						}
					}
				}
				bool flag5 = clan == Clan.PlayerClan;
				if (flag5)
				{
					bool hasOfficial = TKCampaign.Current.OfficialPositionMenuDialogues.HasOfficial;
					if (hasOfficial)
					{
						TKCampaign.Current.OfficialPositionMenuDialogues.HasOfficial = false;
					}
				}
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00078E20 File Offset: 0x00077020
		private static string KingdomLeaderName(Clan clan)
		{
			Kingdom kingdom = clan.Kingdom;
			return (kingdom != null && kingdom.Leader != null) ? clan.Kingdom.Leader.ToString() : clan.Leader.ToString();
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00078E64 File Offset: 0x00077064
		private bool conversation_op_junsima_camp_hello_on_condition()
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNSIMA) && !TKCampaign.Current.PlayerCampSystem.IsInBattle;
			bool result;
			if (flag)
			{
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.Name, false);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x00078ED4 File Offset: 0x000770D4
		private bool conversation_op_junsima_camp_can_promote_on_condition()
		{
			bool flag = this.allPromotableOPsByJunSiMaWithSufficientMerit == null || this.allPromotableOPsByJunSiMaWithSufficientMerit.Count == 0;
			return !flag;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00078F08 File Offset: 0x00077108
		private bool conversation_op_junsima_camp_can_not_promote_on_condition()
		{
			List<OfficialPosition> list = this.allPromotableOPsByJunSiMa;
			bool flag = list != null && list.Count > 0;
			if (flag)
			{
				bool flag2 = this.allPromotableOPsByJunSiMaWithSufficientMerit == null || this.allPromotableOPsByJunSiMaWithSufficientMerit.Count == 0;
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00078F58 File Offset: 0x00077158
		private bool conversation_op_junsima_should_find_general_for_promote_on_condition()
		{
			bool flag = this.allPromotableOPsByJunSiMa == null || this.allPromotableOPsByJunSiMa.Count == 0;
			bool result;
			if (flag)
			{
				MBTextManager.SetTextVariable("LEADER_TITLE", OfficialPositionUtilities.GetHeroSGTitle(TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader), false);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00078FB0 File Offset: 0x000771B0
		private void conversation_op_player_ask_for_promotion_on_consequence()
		{
			this.allPromotableOPsByJunSiMa = new List<OfficialPosition>();
			HeroOfficialPosition playerOp = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(CharacterObject.PlayerCharacter.HeroObject);
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(CharacterObject.PlayerCharacter.HeroObject);
			this.allPromotableOPsByJunSiMa = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByJunSiMa(heroActiveMilitaryOP, true, 1U);
			bool flag = this.allPromotableOPsByJunSiMa != null;
			if (flag)
			{
				this.allPromotableOPsByJunSiMaWithSufficientMerit = (from x in this.allPromotableOPsByJunSiMa
				where x.MeritNeeded <= playerOp.Merit
				select x).ToList<OfficialPosition>();
				bool flag2 = this.allPromotableOPsByJunSiMaWithSufficientMerit.Count > 0;
				if (flag2)
				{
					foreach (OfficialPosition officialPosition in this.allPromotableOPsByJunSiMaWithSufficientMerit)
					{
						ILogger official = TKLog.Official;
						string str = "有这些职位可以從【軍司馬】處获得晋升：";
						TextObject name = officialPosition.Name;
						official.Debug(str + ((name != null) ? name.ToString() : null));
					}
					ConversationSentence.SetObjectsToRepeatOver(this.allPromotableOPsByJunSiMaWithSufficientMerit, this.allPromotableOPsByJunSiMaWithSufficientMerit.Count);
				}
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x000790EC File Offset: 0x000772EC
		private bool conversation_op_player_camp_promotion_option_on_condition()
		{
			OfficialPosition officialPosition = ConversationSentence.CurrentProcessedRepeatObject as OfficialPosition;
			bool flag = officialPosition != null;
			bool result;
			if (flag)
			{
				ConversationSentence.SelectedRepeatLine.SetTextVariable("PROMOTION_OP", officialPosition.Name);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00079130 File Offset: 0x00077330
		private void conversation_op_player_camp_promotion_option_on_consequence()
		{
			TKLog.Official.Debug("选择晋升官位:");
			bool flag = ConversationSentence.SelectedRepeatObject == null;
			if (flag)
			{
				TKLog.Official.Error("错误：选中的官位对象为 null！");
			}
			else
			{
				OfficialPosition officialPosition = ConversationSentence.SelectedRepeatObject as OfficialPosition;
				bool flag2 = officialPosition == null;
				if (flag2)
				{
					TKLog.Official.Error("错误：选中对象不是 OfficialPosition 类型，实际类型：" + ConversationSentence.SelectedRepeatObject.GetType().Name);
				}
				else
				{
					ILogger official = TKLog.Official;
					string str = "你选择了晋升至这个官位：";
					TextObject name = officialPosition.Name;
					official.Debug(str + ((name != null) ? name.ToString() : null));
					bool flag3 = TKCampaign.Current == null;
					if (flag3)
					{
						TKLog.Official.Error("错误：TKCampaign 单例未初始化！");
					}
					else
					{
						OfficialPositionCoreBehavior officialPositionSystem = TKCampaign.Current.OfficialPositionSystem;
						bool flag4 = officialPositionSystem == null;
						if (flag4)
						{
							TKLog.Official.Error("错误：官位系统未初始化！");
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem = TKCampaign.Current.PlayerCampSystem;
							bool flag5 = playerCampSystem == null;
							if (flag5)
							{
								TKLog.Official.Error("错误：玩家营地系统未初始化！");
							}
							else
							{
								Hero belongingPartyLeader = playerCampSystem.BelongingPartyLeader;
								bool flag6 = belongingPartyLeader == null;
								if (flag6)
								{
									TKLog.Official.Error("错误：玩家无所属队伍领袖！");
								}
								else
								{
									string force = string.Empty;
									PartyBase playerCurrentEnrolledParty = playerCampSystem.GetPlayerCurrentEnrolledParty();
									bool flag7 = playerCurrentEnrolledParty != null;
									if (flag7)
									{
										Hero leaderHero = playerCurrentEnrolledParty.LeaderHero;
										bool flag8 = leaderHero != null;
										if (flag8)
										{
											Clan clan = leaderHero.Clan;
											bool flag9 = clan != null;
											if (flag9)
											{
												Kingdom kingdom = clan.Kingdom;
												force = (((kingdom != null) ? kingdom.ToString() : null) ?? string.Empty);
											}
										}
										else
										{
											force = playerCurrentEnrolledParty.Owner.Clan.Kingdom.ToString();
										}
									}
									TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, belongingPartyLeader, force, officialPosition, OfficialPositionPromoteReason.MERIT, true);
									ItemRoster enrollOrPromoteWeaponsArmorSet = JunXuGuanHelper.GetEnrollOrPromoteWeaponsArmorSet();
									InventoryManager.OpenScreenAsReceiveItems(enrollOrPromoteWeaponsArmorSet, new TextObject("{=tkjsm207}领取升迁赏赐", null), null);
									this.ResetJunSiMaConversationSession();
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00079338 File Offset: 0x00077538
		private void menu_camp_junsima_doing_sentry_start_battle_on_init(MenuCallbackArgs args)
		{
			switch (this.sentryBattleType)
			{
			case JunSiMaSentryBattleType.REGULAR_ENEMY:
				args.MenuContext.SetBackgroundMeshName("encounter_aserai");
				MBTextManager.SetTextVariable("SENTRY_START_BATTLE_TITLE", new TextObject("{=tkjsm500}我等与敌方哨骑相遇！", null), false);
				break;
			case JunSiMaSentryBattleType.BANDIT:
				args.MenuContext.SetBackgroundMeshName("encounter_looter");
				MBTextManager.SetTextVariable("SENTRY_START_BATTLE_TITLE", new TextObject("{=tkjsm502}林间匪盗，竟敢犯冲！", null), false);
				break;
			case JunSiMaSentryBattleType.ENCOUNTER_BANDIT:
				args.MenuContext.SetBackgroundMeshName("encounter_looter");
				MBTextManager.SetTextVariable("SENTRY_START_BATTLE_TITLE", new TextObject("{=tkjsm504}偶遇流匪，请下令！", null), false);
				break;
			}
			bool flag = PlayerEncounter.Battle == null;
			if (flag)
			{
				bool flag2 = MobileParty.MainParty.MapEvent != null;
				if (!flag2)
				{
					PlayerEncounter.StartBattle();
				}
			}
			PlayerEncounter.Update();
			bool flag3 = PlayerEncounter.Current == null;
			if (flag3)
			{
				Campaign.Current.SaveHandler.SignalAutoSave();
			}
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00079434 File Offset: 0x00077634
		private void menu_camp_junsima_on_tick(MenuCallbackArgs args, CampaignTime dt)
		{
			Campaign.Current.GameMenuManager.RefreshMenuOptions(args.MenuContext);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0007944F File Offset: 0x0007764F
		private void menu_option_camp_junsima_back_to_camp_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("player_in_camp_main");
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0007945D File Offset: 0x0007765D
		private void menu_camp_junsima_doing_sentry_doing_sentry_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_aserai");
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x00079471 File Offset: 0x00077671
		private void menu_option_camp_junsima_doing_sentry_back_to_camp_on_consequence(MenuCallbackArgs args)
		{
			this.RevokeAsSentryEncounterSession();
			GameMenu.SwitchToMenu("camp_junsima");
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00079486 File Offset: 0x00077686
		private void menu_option_camp_junsima_ask_for_promotion_on_consequence(MenuCallbackArgs args)
		{
			ConversationHelper.MeetSomeoneOfTheTargetParty(TKCampaign.Current.PlayerCampSystem.PartyToFollow, PartyOfficer.JunSiMa);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x000794A0 File Offset: 0x000776A0
		private bool menu_option_camp_junsima_ask_for_soldiers_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 13;
			bool flag = this.accumulatedRecruitedTroopNumber >= 20 && this.MaxAlloedAssignedSoldiers > 0;
			if (flag)
			{
				PartyBase playerCurrentEnrolledParty = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty();
				bool flag2 = playerCurrentEnrolledParty != null;
				if (flag2)
				{
					TroopRoster memberRoster = playerCurrentEnrolledParty.MobileParty.MemberRoster;
					int num = memberRoster.TotalRegulars - memberRoster.TotalWoundedRegulars;
					bool flag3 = num >= 20;
					if (flag3)
					{
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
						bool flag4 = heroActiveMilitaryOP != null && heroActiveMilitaryOP.Level > 1U;
						if (flag4)
						{
							args.IsEnabled = true;
							args.Tooltip = new TextObject("", null);
						}
						else
						{
							args.IsEnabled = false;
							args.Tooltip = new TextObject("{=tkjsma00}军职等阶不足，无法要求分配士卒至本小队。", null);
						}
					}
					else
					{
						args.IsEnabled = false;
						args.Tooltip = new TextObject("{=tkjsma01}将军本部力量薄弱，暂时无力调拨士卒填补我部。", null);
					}
				}
				else
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=tkjsma02}我们当前已不隶属将军所部，无法从将军中军获取士卒分配。是时候独立成军并招募锐士了！", null);
				}
			}
			else
			{
				args.IsEnabled = false;
				args.Tooltip = new TextObject("{=tkjsma03}中军尚未招募足够的新卒，无从分配。", null);
			}
			return true;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x000795DC File Offset: 0x000777DC
		private void menu_option_camp_junsima_ask_for_soldiers_on_consequence(MenuCallbackArgs args)
		{
			this.playerPartyOriginalRegularCount = MobileParty.MainParty.MemberRoster.TotalRegulars;
			this.playerAndOriginalCompanionList = new List<Hero>();
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				bool flag = troopRosterElement.Character != null && troopRosterElement.Character.IsHero;
				if (flag)
				{
					this.playerAndOriginalCompanionList.Add(troopRosterElement.Character.HeroObject);
				}
			}
			PartyScreenManager.OpenScreenWithDummyRosterWithMainParty(TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().MemberRoster, TroopRoster.CreateDummyTroopRoster(), new TextObject("{=tkjsma06}中军大营", null), TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().MemberRoster.Count, new PartyPresentationDoneButtonConditionDelegate(this.IsTroopTransferFromEnrollPartyOK), new PartyScreenClosedDelegate(this.OnTroopTransferDone), new IsTroopTransferableDelegate(this.IsTroopAvailableInEnrollParty), null);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x000796F4 File Offset: 0x000778F4
		private Tuple<bool, TextObject> IsTroopTransferFromEnrollPartyOK(TroopRoster leftMemberRoster, TroopRoster leftPrisonRoster, TroopRoster rightMemberRoster, TroopRoster rightPrisonRoster, int leftLimitNum, int rightLimitNum)
		{
			int totalRegulars = rightMemberRoster.TotalRegulars;
			Hero[] array = new Hero[this.playerAndOriginalCompanionList.Count];
			this.playerAndOriginalCompanionList.CopyTo(array);
			List<Hero> list = array.ToList<Hero>();
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				CharacterObject character = troopRosterElement.Character;
				bool flag = character != null && character.IsHero;
				if (flag)
				{
					list.Remove(troopRosterElement.Character.HeroObject);
				}
			}
			bool flag2 = this.MaxAlloedAssignedSoldiers < totalRegulars - this.playerPartyOriginalRegularCount;
			Tuple<bool, TextObject> result;
			if (flag2)
			{
				TextObject textObject = new TextObject("{=tkjsma04}本次最多调拨{MAX_ALLOWED_DISTRIBUTED_SOLDIER_NUMBER}名士卒。", null);
				textObject.SetTextVariable("MAX_ALLOWED_DISTRIBUTED_SOLDIER_NUMBER", this.MaxAlloedAssignedSoldiers);
				result = new Tuple<bool, TextObject>(false, textObject);
			}
			else
			{
				bool flag3 = list.Count > 0;
				if (flag3)
				{
					result = new Tuple<bool, TextObject>(false, new TextObject("{=tkjsma05}不允许將同伴交付将军本部。", null));
				}
				else
				{
					result = new Tuple<bool, TextObject>(true, new TextObject("", null));
				}
			}
			return result;
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0007982C File Offset: 0x00077A2C
		private void OnTroopTransferDone(PartyBase leftOwnerParty, TroopRoster leftMemberRoster, TroopRoster leftPrisonRoster, PartyBase rightOwnerParty, TroopRoster rightMemberRoster, TroopRoster rightPrisonRoster, bool fromCancel)
		{
			if (!fromCancel)
			{
				int num = rightMemberRoster.TotalRegulars - this.playerPartyOriginalRegularCount;
				this._maxAllowedAssignedSoldiers = Math.Max(0, this._maxAllowedAssignedSoldiers - num);
				TKLog.Instance.Debug(string.Format("[中军大营] 本次调拨：{0} 名，剩余配额：{1}", num, this._maxAllowedAssignedSoldiers));
			}
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0007988C File Offset: 0x00077A8C
		private int CalcMaxAlloedAssignedSoldiers(OfficialPosition playerOp)
		{
			bool flag = playerOp == null;
			int result;
			if (flag)
			{
				this._maxAllowedAssignedSoldiers = 0;
				result = 0;
			}
			else
			{
				bool flag2 = this.accumulatedRecruitedTroopNumber == 0;
				if (flag2)
				{
					this._maxAllowedAssignedSoldiers = 0;
				}
				else
				{
					this._maxAllowedAssignedSoldiers = (int)Math.Ceiling(playerOp.Level / this.accumulatedRecruitedTroopNumber * 30m);
				}
				result = this._maxAllowedAssignedSoldiers;
			}
			return result;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00079908 File Offset: 0x00077B08
		private bool IsTroopAvailableInEnrollParty(CharacterObject character, PartyScreenLogic.TroopType type, PartyScreenLogic.PartyRosterSide side, PartyBase LeftOwnerParty)
		{
			int level = (int)TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).Level;
			bool isHero = character.IsHero;
			bool result;
			if (isHero)
			{
				result = false;
			}
			else
			{
				bool flag = character.Tier > Math.Ceiling(level / TKCampaign.Current.OfficialPositionSystem.GetLowestGeneralLevelOpLevel() * 5m);
				result = !flag;
			}
			return result;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0007998C File Offset: 0x00077B8C
		private bool menu_option_camp_junsima_sentry_around_on_condition(MenuCallbackArgs args)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty.Army != null && TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty.AttachedTo != null;
			if (flag)
			{
				args.Tooltip = new TextObject("{=tkjsm402}此刻大军行进，我等小股哨骑，并不足用。", null);
				args.IsEnabled = false;
			}
			args.optionLeaveType = 23;
			return true;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x000799FF File Offset: 0x00077BFF
		private void menu_option_camp_junsima_sentry_around_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("camp_junsima_doing_sentry");
			this.ActivateAsSentryEncounterSession(true);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x00079A15 File Offset: 0x00077C15
		private void menu_option_camp_junsima_training_in_camp_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("camp_junsima_select_training");
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00079A24 File Offset: 0x00077C24
		private bool menu_option_camp_junsima_doing_sentry_start_battle_on_condition(MenuCallbackArgs args)
		{
			bool flag = this.sentryBattleType == JunSiMaSentryBattleType.REGULAR_ENEMY;
			if (flag)
			{
				MBTextManager.SetTextVariable("SENTRY_START_BATTLE", new TextObject("{=tkjsm501}拔刀迎敌！", null), false);
			}
			else
			{
				bool flag2 = this.sentryBattleType == JunSiMaSentryBattleType.BANDIT || this.sentryBattleType == JunSiMaSentryBattleType.ENCOUNTER_BANDIT;
				if (flag2)
				{
					MBTextManager.SetTextVariable("SENTRY_START_BATTLE", new TextObject("{=tkjsm503}杀了他们！", null), false);
				}
			}
			return true;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00079A94 File Offset: 0x00077C94
		private void menu_option_camp_junsima_doing_sentry_start_battle_on_consequence(MenuCallbackArgs args)
		{
			bool flag = Hero.MainHero != null && Hero.MainHero.MaxHitPoints > 0;
			if (flag)
			{
				int hitPoints = Hero.MainHero.HitPoints;
				int maxHitPoints = Hero.MainHero.MaxHitPoints;
				float num = (float)hitPoints / (float)maxHitPoints;
				bool flag2 = num < 0.2f;
				if (flag2)
				{
					int num2 = (int)((float)maxHitPoints * 0.21f);
					num2 = Math.Max(1, num2);
					Hero.MainHero.HitPoints = num2;
				}
			}
			TKCampaign.Current.PlayerCampSystem.IsInBattle = true;
			this.playerPartyStrengthBeforeEncounterEnemySentry = MobileParty.MainParty.Party.TotalStrength;
			TKLog.Instance.Debug(string.Format("军司马 | 先锋哨骑 | 玩家部队战前战力={0}", this.playerPartyStrengthBeforeEncounterEnemySentry));
			MenuHelper.EncounterAttackConsequence(args);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00079B5C File Offset: 0x00077D5C
		private bool menu_option_camp_junsima_doing_sentry_opt_out_battle_on_condition(MenuCallbackArgs args)
		{
			bool flag = this.sentryBattleType == JunSiMaSentryBattleType.ENCOUNTER_BANDIT;
			return flag || (Hero.MainHero != null && Hero.MainHero.MaxHitPoints > 0 && (float)Hero.MainHero.HitPoints / (float)Hero.MainHero.MaxHitPoints <= 0.2f);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x00079BB8 File Offset: 0x00077DB8
		private void menu_option_camp_junsima_doing_sentry_opt_out_battle_on_consequence(MenuCallbackArgs args)
		{
			this.DisbandEnemySentryParty(false);
			PlayerEncounter.Finish(true);
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
			GameMenu.ActivateGameMenu("camp_junsima_doing_sentry");
			this.ActivateAsSentryEncounterSession(true);
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00079BF0 File Offset: 0x00077DF0
		private void menu_camp_junsima_doing_sentry_end_battle_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("wait_raiding_village");
			bool flag = this.IsInSentryBattle();
			if (flag)
			{
				this.sentryWinningStreak++;
				this.ApplyRandomRelationChangeToGovernedByHero(true);
				MBTextManager.SetTextVariable("PLAYER_BATTLE_RECORD", Campaign.Current.GetCampaignBehavior<OfficialPositionInCampBattleBehavior>().GetLastBattlePlayerRecordMeritStr(), false);
				this.sentryBattleType = JunSiMaSentryBattleType.Nil;
				bool flag2 = this.lastEncounteredEnemyParty != null;
				if (flag2)
				{
					this.sentryEncounteredEnemyParties[this.lastEncounteredEnemyParty] = new Tuple<CampaignTime, bool>(CampaignTime.Now, true);
					TKLog.Instance.Debug(string.Format("【先鋒哨騎】，【战斗结束-胜利】。部隊加入交戰歷史：{0}，戰鬥時間：{1}，到此為止的流失的時間：{2}，到此為止的流失的小時：{3}", new object[]
					{
						this.lastEncounteredEnemyParty.Name,
						this.sentryEncounteredEnemyParties[this.lastEncounteredEnemyParty].Item1,
						this.sentryEncounteredEnemyParties[this.lastEncounteredEnemyParty].Item1.ElapsedMillisecondsUntilNow,
						this.sentryEncounteredEnemyParties[this.lastEncounteredEnemyParty].Item1.ElapsedHoursUntilNow
					}));
					this.DisbandEnemySentryParty(true);
				}
			}
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00079D20 File Offset: 0x00077F20
		private void menu_option_camp_junsima_doing_sentry_end_battle_continue_on_consequence(MenuCallbackArgs args)
		{
			Campaign.Current.GetCampaignBehavior<OfficialPositionInCampBattleBehavior>().CommitPlayerBattleRemit();
			PlayerEncounter.Finish(true);
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
			OfficialPositionUtilities.DoHealingAfterBattle(false, 0);
			GameMenu.ActivateGameMenu("camp_junsima_doing_sentry");
			this.ActivateAsSentryEncounterSession(true);
			this.TryTriggerGeneralRewardSoldiers();
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00079D78 File Offset: 0x00077F78
		private void menu_option_camp_junsima_doing_sentry_end_battle_back_to_junsima_on_consequence(MenuCallbackArgs args)
		{
			Campaign.Current.GetCampaignBehavior<OfficialPositionInCampBattleBehavior>().CommitPlayerBattleRemit();
			PlayerEncounter.Finish(true);
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
			OfficialPositionUtilities.DoHealingAfterBattle(false, 0);
			this.RevokeAsSentryEncounterSession();
			GameMenu.ActivateGameMenu("camp_junsima");
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00079DC8 File Offset: 0x00077FC8
		private void menu_camp_junsima_doing_sentry_end_battle_fail_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("wait_raiding_village");
			this.sentryWinningStreak = 0;
			this.ApplyRandomRelationChangeToGovernedByHero(false);
			MBTextManager.SetTextVariable("PLAYER_BATTLE_RECORD", Campaign.Current.GetCampaignBehavior<OfficialPositionInCampBattleBehavior>().GetLastBattlePlayerRecordMeritStr(), false);
			this.sentryBattleType = JunSiMaSentryBattleType.Nil;
			bool flag = this.lastEncounteredEnemyParty != null;
			if (flag)
			{
				this.sentryEncounteredEnemyParties[this.lastEncounteredEnemyParty] = new Tuple<CampaignTime, bool>(CampaignTime.Now, false);
				TKLog.Instance.Debug(string.Format("【先鋒哨騎】，【战斗结束-敗北】。部隊加入交戰歷史：{0}，相遇時間：{1}，到此為止的流失的時間：{2}，到此為止的流失的小時：{3}", new object[]
				{
					this.lastEncounteredEnemyParty.Name,
					this.sentryEncounteredEnemyParties[this.lastEncounteredEnemyParty].Item1,
					this.sentryEncounteredEnemyParties[this.lastEncounteredEnemyParty].Item1.ElapsedMillisecondsUntilNow,
					this.sentryEncounteredEnemyParties[this.lastEncounteredEnemyParty].Item1.ElapsedHoursUntilNow
				}));
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00079EDC File Offset: 0x000780DC
		private void menu_option_camp_junsima_doing_sentry_end_battle_fail_back_to_camp_on_consequence(MenuCallbackArgs args)
		{
			this.DisbandEnemySentryParty(true);
			TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
			EnrollPartyAction.ApplyRevokeSentryStatus();
			PlayerEncounter.Finish(true);
			TroopRoster memberRoster = PartyBase.MainParty.MemberRoster;
			Random random = new Random(DateTime.UtcNow.Millisecond);
			for (int i = 0; i < memberRoster.Count; i++)
			{
				Hero heroObject = memberRoster.GetCharacterAtIndex(i).HeroObject;
				bool flag = heroObject == Hero.MainHero || random.Next(2) == 1;
				if (flag)
				{
					OfficialPositionUtilities.DoHealingAfterBattle(true, random.Next(20, 30));
				}
			}
			int lastBattlePlayerRecordMerit = Campaign.Current.GetCampaignBehavior<OfficialPositionInCampBattleBehavior>().GetLastBattlePlayerRecordMerit();
			TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, -35 + lastBattlePlayerRecordMerit, true);
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
			GameMenu.ActivateGameMenu("player_in_camp_main");
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00079FD4 File Offset: 0x000781D4
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<CampaignTime>(base.GetType().Name + "_playerVacationEndDate", ref this._playerVacationEndDate);
			dataStore.SyncData<CampaignTime>(base.GetType().Name + "_playerAsSentryNextBattleTime", ref this.playerAsSentryNextBattleTime);
			dataStore.SyncData<CampaignTime>(base.GetType().Name + "_playerAsSentryGetSoldierSupportTime", ref this.playerAsSentryGetSoldierSupportTime);
			dataStore.SyncData<int>(base.GetType().Name + "_Winning_Streak", ref this.sentryWinningStreak);
			dataStore.SyncData<Dictionary<MobileParty, Tuple<CampaignTime, bool>>>(base.GetType().Name + "_Encountered_Enemy_Parties", ref this.sentryEncounteredEnemyParties);
			dataStore.SyncData<int>(base.GetType().Name + "_Accumulated_Recruited_Troop_Number", ref this.accumulatedRecruitedTroopNumber);
			dataStore.SyncData<int>("_maxAllowedAssignedSoldiers", ref this._maxAllowedAssignedSoldiers);
			dataStore.SyncData<string>("_cachedOpId", ref this._cachedOpId);
			dataStore.SyncData<MobileParty>(base.GetType().Name + "_Last_Encountered_Sentry_Enemey_Party", ref this.lastEncounteredEnemyParty);
			dataStore.SyncData<JunSiMaSentryBattleType>(base.GetType().Name + "_sentryBattleType", ref this.sentryBattleType);
			dataStore.SyncData<ItemObject.ItemTypeEnum>(base.GetType().Name + "_trainingItemType", ref this.trainingItemType);
			dataStore.SyncData<Dictionary<SkillObject, int>>(base.GetType().Name + "_skill2TrainingAtLimitDicct", ref this.skill2TrainingAtLimitDict);
			dataStore.SyncData<CampaignTime>(base.GetType().Name + "_trainingInCampToCompleteTime", ref this.trainingInCampToCompleteTime);
			dataStore.SyncData<int>(base.GetType().Name + "_hoursOfTrainingInCamp", ref this.hoursOfTrainingInCamp);
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x0007A1A0 File Offset: 0x000783A0
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x0007A1B8 File Offset: 0x000783B8
		public float Sentry_CasualtiesRatioThreshold
		{
			get
			{
				return this._sentry_CasualtiesRatioThreshold;
			}
			internal set
			{
				this._sentry_CasualtiesRatioThreshold = value;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x0007A1C4 File Offset: 0x000783C4
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x0007A1DC File Offset: 0x000783DC
		public int Sentry_EncounterEnemy_MinPollHour
		{
			get
			{
				return this._sentry_EncounterEnemy_MinPollHour;
			}
			internal set
			{
				this._sentry_EncounterEnemy_MinPollHour = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0007A1E8 File Offset: 0x000783E8
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x0007A200 File Offset: 0x00078400
		public int Sentry_EncounterEnemy_MaxPollHour
		{
			get
			{
				return this._sentry_EncounterEnemy_MaxPollHour;
			}
			internal set
			{
				this._sentry_EncounterEnemy_MaxPollHour = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0007A20C File Offset: 0x0007840C
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x0007A224 File Offset: 0x00078424
		public float Sentry_WinningStreakPartySpeedBonus
		{
			get
			{
				return this._sentry_WinningStreakPartySpeedBonus;
			}
			internal set
			{
				this._sentry_WinningStreakPartySpeedBonus = value;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0007A230 File Offset: 0x00078430
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x0007A248 File Offset: 0x00078448
		public float Sentry_EnemyPartySpeedDebuff
		{
			get
			{
				return this._sentry_EnemyPartySpeedDebuff;
			}
			internal set
			{
				this._sentry_EnemyPartySpeedDebuff = value;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0007A254 File Offset: 0x00078454
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x0007A26C File Offset: 0x0007846C
		public float Sentry_WinningStreakPartyMoraleBonus
		{
			get
			{
				return this._sentry_WinningStreakPartyMoraleBonus;
			}
			internal set
			{
				this._sentry_WinningStreakPartyMoraleBonus = value;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0007A278 File Offset: 0x00078478
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x0007A290 File Offset: 0x00078490
		public float Sentry_EnemyPartyMoraleDebuff
		{
			get
			{
				return this._sentry_EnemyPartyMoraleDebuff;
			}
			internal set
			{
				this._sentry_EnemyPartyMoraleDebuff = value;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x0007A29C File Offset: 0x0007849C
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0007A2B4 File Offset: 0x000784B4
		public int Sentry_MinEnemyRegularCount
		{
			get
			{
				return this._sentry_MinEnemyRegularCount;
			}
			internal set
			{
				this._sentry_MinEnemyRegularCount = value;
			}
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0007A2C0 File Offset: 0x000784C0
		public bool IsInSentryBattle()
		{
			return this.sentryBattleType > JunSiMaSentryBattleType.Nil;
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x0007A2DC File Offset: 0x000784DC
		public bool IsEnemySentryRegular
		{
			get
			{
				return this.isEnemySentryRegular;
			}
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0007A2F4 File Offset: 0x000784F4
		public float GetSentryWinningStreakSpeedBonusFactor()
		{
			return (float)this.sentryWinningStreak * this.Sentry_WinningStreakPartySpeedBonus;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0007A314 File Offset: 0x00078514
		public float GetSentryWinningStreakMoraleBonusFactor()
		{
			return (float)this.sentryWinningStreak * this.Sentry_WinningStreakPartyMoraleBonus;
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0007A334 File Offset: 0x00078534
		public float GetEnemySpeedDebuffValue(MobileParty mobileParty)
		{
			bool item = this.sentryEncounteredEnemyParties[mobileParty].Item2;
			bool flag = item;
			float result;
			if (flag)
			{
				result = -Math.Abs(this.Sentry_EnemyPartySpeedDebuff);
			}
			else
			{
				result = Math.Abs(this.Sentry_EnemyPartySpeedDebuff);
			}
			return result;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0007A37C File Offset: 0x0007857C
		public float GetEnemyMoraleBonusFactor(MobileParty mobileParty)
		{
			bool item = this.sentryEncounteredEnemyParties[mobileParty].Item2;
			bool flag = item;
			float result;
			if (flag)
			{
				result = -Math.Abs(this.Sentry_EnemyPartyMoraleDebuff);
			}
			else
			{
				result = Math.Abs(this.Sentry_EnemyPartyMoraleDebuff);
			}
			return result;
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0007A3C4 File Offset: 0x000785C4
		public bool TryExpireEncounteredEnemyMobileParty(MobileParty encounteredEnemyParty)
		{
			bool flag = this.sentryEncounteredEnemyParties.ContainsKey(encounteredEnemyParty);
			bool result;
			if (flag)
			{
				bool flag2 = this.sentryEncounteredEnemyParties[encounteredEnemyParty] == null;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = this.sentryEncounteredEnemyParties[encounteredEnemyParty].Item1.ElapsedDaysUntilNow >= 1.5f;
					if (flag3)
					{
						TKLog.Instance.Debug(string.Format("【先鋒接戰】交手過的部隊：{0}，相遇時間：{1}，到此為止的流失的時間：{2}，到此為止的流失的小時：{3}", new object[]
						{
							encounteredEnemyParty.Name,
							this.sentryEncounteredEnemyParties[encounteredEnemyParty].Item1,
							this.sentryEncounteredEnemyParties[encounteredEnemyParty].Item1.ElapsedMillisecondsUntilNow,
							this.sentryEncounteredEnemyParties[encounteredEnemyParty].Item1.ElapsedHoursUntilNow
						}));
						this.sentryEncounteredEnemyParties.Remove(encounteredEnemyParty);
						result = true;
					}
					else
					{
						result = false;
					}
				}
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0007A4CC File Offset: 0x000786CC
		public bool IsRecentlyEncounteredEnemyMobileParty(MobileParty encounteredEnemyParty)
		{
			bool flag = this.sentryEncounteredEnemyParties.ContainsKey(encounteredEnemyParty);
			bool result;
			if (flag)
			{
				bool flag2 = this.sentryEncounteredEnemyParties[encounteredEnemyParty] == null;
				result = !flag2;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0007A50C File Offset: 0x0007870C
		public bool IsEnemyPartyWonBattleLastEncounterd(MobileParty encounteredEnemyParty)
		{
			return this.sentryEncounteredEnemyParties[encounteredEnemyParty].Item2;
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0007A530 File Offset: 0x00078730
		private void ActivateAsSentryEncounterSession(bool resetCount)
		{
			MobileParty.MainParty.Ai.SetMoveEscortParty(TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().MobileParty);
			EnrollPartyAction.ApplySentryStatus();
			this.ResetAsSentryEncounterSessionData(resetCount);
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0007A588 File Offset: 0x00078788
		private void PlayerAsSentryEncounterRegularEnemySentry(MobileParty enemyParty)
		{
			this.lastEncounteredEnemyParty = enemyParty;
			this.sentryEncounteredEnemyParties[enemyParty] = null;
			this.sentryBattleType = JunSiMaSentryBattleType.REGULAR_ENEMY;
			TroopRoster memberRoster = enemyParty.MemberRoster;
			TroopRoster enemySentryRoster = new TroopRoster(enemyParty.Party);
			bool flag = memberRoster != null;
			if (flag)
			{
				int num = memberRoster.TotalRegulars - memberRoster.TotalWoundedRegulars;
				bool flag2 = num >= this.Sentry_MinEnemyRegularCount;
				if (!flag2)
				{
					return;
				}
				int num2 = new Random(DateTime.Now.Millisecond).Next((int)Math.Sqrt((double)num), num / 4);
				int num3 = 0;
				foreach (TroopRosterElement troopRosterElement in memberRoster.GetTroopRoster())
				{
					bool flag3 = !troopRosterElement.Character.IsHero && troopRosterElement.Number - troopRosterElement.WoundedNumber > 0;
					if (flag3)
					{
						int num4 = (int)((float)(troopRosterElement.Number - troopRosterElement.WoundedNumber) / (float)num * (float)num2);
						bool flag4 = num4 <= 0;
						if (flag4)
						{
							num4 = 1;
						}
						TroopRosterElement troopRosterElement2;
						troopRosterElement2..ctor(troopRosterElement.Character);
						troopRosterElement2.Number = num4;
						memberRoster.AddToCounts(troopRosterElement.Character, -num4, false, 0, 0, true, -1);
						enemySentryRoster.Add(troopRosterElement2);
						num3 += num4;
						bool flag5 = num3 >= num2;
						if (flag5)
						{
							break;
						}
					}
				}
			}
			MobileParty mobileParty2 = MobileParty.CreateParty("enemy_sentry_1", null, delegate(MobileParty mobileParty)
			{
				mobileParty.ActualClan = enemyParty.ActualClan;
				mobileParty.Party.SetVisualAsDirty();
				TextObject textObject = new TextObject("{=tkjsm405}{ENEMY_PARTY_NAME}所部哨骑", null);
				textObject.SetTextVariable("ENEMY_PARTY_NAME", enemyParty.LeaderHero.Name);
				mobileParty.SetCustomName(textObject);
				mobileParty.InitializeMobilePartyAroundPosition(enemySentryRoster, new TroopRoster(enemyParty.Party), PartyBase.MainParty.Position2D, 5f, 0f);
				mobileParty.Aggressiveness = 1f;
				mobileParty.Ai.DisableAi();
				mobileParty.Ai.SetMoveEngageParty(MobileParty.MainParty);
				mobileParty.IsVisible = true;
				mobileParty.IsActive = true;
			});
			this.lastEncounteredEnemyPartySentry = mobileParty2;
			MapEvent mapEvent = FieldBattleEventComponent.CreateFieldBattleEvent(PartyBase.MainParty, mobileParty2.Party).MapEvent;
			MobileParty.MainParty.MapEventSide = mapEvent.AttackerSide;
			this.isEnemySentryRegular = true;
			TKLog.Instance.Debug(string.Format("先鋒哨騎：进攻方={0}", MapEvent.PlayerMapEvent.AttackerSide.LeaderParty.Name));
			TKLog.Instance.Debug(string.Format("先鋒哨騎：防守方={0}", MapEvent.PlayerMapEvent.DefenderSide.LeaderParty.Name));
			GameMenu.ExitToLast();
			bool flag6 = PlayerEncounter.Current == null;
			if (flag6)
			{
				PlayerEncounter.Start();
			}
			bool flag7 = MobileParty.MainParty.MapEvent != null;
			if (flag7)
			{
				PlayerEncounter.Current.SetupFields(PartyBase.MainParty, mobileParty2.Party);
				PlayerEncounter.LeaveEncounter = false;
			}
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0007A840 File Offset: 0x00078A40
		public void DisbandEnemySentryParty(bool isSentryMergeBackTo)
		{
			bool flag = this.lastEncounteredEnemyPartySentry != null;
			if (flag)
			{
				if (isSentryMergeBackTo)
				{
					foreach (TroopRosterElement troopRosterElement in this.lastEncounteredEnemyPartySentry.MemberRoster.GetTroopRoster())
					{
						this.lastEncounteredEnemyParty.MemberRoster.AddToCounts(troopRosterElement.Character, troopRosterElement.Number, false, troopRosterElement.WoundedNumber, 0, true, -1);
					}
				}
				bool isActive = this.lastEncounteredEnemyPartySentry.IsActive;
				if (isActive)
				{
					DestroyPartyAction.Apply(null, this.lastEncounteredEnemyPartySentry);
				}
				this.lastEncounteredEnemyPartySentry = null;
				this.lastEncounteredEnemyParty = null;
			}
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0007A90C File Offset: 0x00078B0C
		private void PlayerAsSentryGetSoldierSupportFromGeneral()
		{
			InformationManager.ShowInquiry(new InquiryData(this.orderFromGeneral.ToString(), this.soldierSupportFromGeneral.ToString(), true, true, "接納", "拒絕", new Action(this.OnAcceptSoldierSupportFromGeneral), null, "", 0f, null, null, null), true, false);
			this.playerAsSentryGetSoldierSupportTime = CampaignTime.Zero;
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0007A970 File Offset: 0x00078B70
		private void OnAcceptSoldierSupportFromGeneral()
		{
			Random random = new Random(DateTime.UtcNow.Millisecond);
			PartyBase playerCurrentEnrolledParty = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty();
			bool flag = playerCurrentEnrolledParty == null;
			if (!flag)
			{
				TroopRoster memberRoster = playerCurrentEnrolledParty.MemberRoster;
				TroopRoster troopRoster = new TroopRoster(playerCurrentEnrolledParty);
				bool flag2 = memberRoster != null;
				if (flag2)
				{
					int i = 0;
					float num = 0f;
					while (i < 100)
					{
						List<TroopRosterElement> troopRoster2 = memberRoster.GetTroopRoster();
						TroopRosterElement troopRosterElement = memberRoster.GetTroopRoster()[random.Next(0, playerCurrentEnrolledParty.MemberRoster.Count)];
						bool flag3 = !troopRosterElement.Character.IsHero && troopRosterElement.Number - troopRosterElement.WoundedNumber > 0;
						if (flag3)
						{
							TroopRosterElement troopRosterElement2;
							troopRosterElement2..ctor(troopRosterElement.Character);
							troopRosterElement2.Number = 1;
							memberRoster.AddToCounts(troopRosterElement.Character, -1, false, 0, 0, true, -1);
							troopRoster.Add(troopRosterElement2);
							num += Campaign.Current.Models.MilitaryPowerModel.GetDefaultTroopPower(troopRosterElement.Character);
						}
						bool flag4 = num >= this.playerToReceiveSoldierSupportTotalStrength;
						if (flag4)
						{
							break;
						}
					}
				}
				PartyScreenManager.OpenScreenAsReceiveTroops(troopRoster, new TextObject("{=tkjsm406}将军所调拨之军士", null), null);
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x0007AAC0 File Offset: 0x00078CC0
		public void PlayerAsSentryEncounterBanditEnemy(bool isAttackedByBandit)
		{
			if (isAttackedByBandit)
			{
				this.sentryBattleType = JunSiMaSentryBattleType.BANDIT;
			}
			else
			{
				this.sentryBattleType = JunSiMaSentryBattleType.ENCOUNTER_BANDIT;
			}
			List<Clan> list = Clan.BanditFactions.ToList<Clan>();
			Random random = new Random(DateTime.Now.Millisecond);
			int index = random.Next(0, list.Count - 1);
			Clan clan = list[index];
			Settlement settlement = SettlementHelper.FindNearestSettlement(null, MobileParty.MainParty);
			MobileParty mobileParty = BanditPartyComponent.CreateLooterParty(clan.StringId + "_1", clan, settlement, true);
			mobileParty.InitializeMobilePartyAroundPosition(clan.DefaultPartyTemplate, MobileParty.MainParty.Position2D, 0.8f, 0.8f, -1);
			int num = MobileParty.MainParty.MemberRoster.TotalHealthyCount + MBRandom.RandomInt(-MobileParty.MainParty.MemberRoster.TotalHealthyCount / 3 * 2, MobileParty.MainParty.MemberRoster.TotalHealthyCount / 3 * 2);
			bool flag = num <= 3;
			if (flag)
			{
				num = MBRandom.RandomInt(3, 7);
			}
			int totalHealthyCount = mobileParty.MemberRoster.TotalHealthyCount;
			float num2 = 1f - (float)num / (float)totalHealthyCount;
			foreach (TroopRosterElement troopRosterElement in mobileParty.MemberRoster.GetTroopRoster())
			{
				mobileParty.MemberRoster.AddToCounts(troopRosterElement.Character, -(int)((float)troopRosterElement.Number * num2), false, 0, 0, true, -1);
			}
			MBList<TroopRosterElement> troopRoster = mobileParty.MemberRoster.GetTroopRoster();
			while (mobileParty.MemberRoster.TotalHealthyCount > num)
			{
				int index2 = MBRandom.RandomInt(0, troopRoster.Count);
				mobileParty.MemberRoster.AddToCounts(troopRoster[index2].Character, -1, false, 0, 0, true, -1);
			}
			mobileParty.Party.SetVisualAsDirty();
			mobileParty.Aggressiveness = 1f;
			mobileParty.Ai.SetMoveEngageParty(MobileParty.MainParty);
			mobileParty.Ai.DisableAi();
			MapEvent mapEvent = FieldBattleEventComponent.CreateFieldBattleEvent(PartyBase.MainParty, mobileParty.Party).MapEvent;
			MobileParty.MainParty.MapEventSide = mapEvent.AttackerSide;
			this.isEnemySentryRegular = false;
			TKLog.Instance.Debug(string.Format("先鋒哨騎：进攻方={0}", MapEvent.PlayerMapEvent.AttackerSide.LeaderParty.Name));
			TKLog.Instance.Debug(string.Format("先鋒哨騎：防守方={0}", MapEvent.PlayerMapEvent.DefenderSide.LeaderParty.Name));
			GameMenu.ExitToLast();
			bool flag2 = PlayerEncounter.Current == null;
			if (flag2)
			{
				PlayerEncounter.Start();
			}
			bool flag3 = MobileParty.MainParty.MapEvent != null;
			if (flag3)
			{
				PlayerEncounter.Current.SetupFields(PartyBase.MainParty, mobileParty.Party);
				PlayerEncounter.LeaveEncounter = false;
			}
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0007ADB8 File Offset: 0x00078FB8
		private void ResetAsSentryEncounterSessionData(bool resetCount)
		{
			if (resetCount)
			{
				int num = MBRandom.RandomInt(this.Sentry_EncounterEnemy_MinPollHour, this.Sentry_EncounterEnemy_MaxPollHour);
				this.playerAsSentryNextBattleTime = CampaignTime.Now + CampaignTime.Hours((float)num);
				this.playerAsSentryGetSoldierSupportTime = CampaignTime.Zero;
			}
			this.sentryBattleType = JunSiMaSentryBattleType.Nil;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0007AE08 File Offset: 0x00079008
		public void RevokeAsSentryEncounterSession()
		{
			TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
			EnrollPartyAction.ApplyRevokeSentryStatus();
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0007AE28 File Offset: 0x00079028
		private bool TryTriggerGeneralRewardSoldiers()
		{
			TKLog.Instance.Debug(string.Format("軍司馬 | 先鋒哨騎 | 玩家部隊戰後剩餘戰力={0}", PartyBase.MainParty.TotalStrength));
			float num = 1f - PartyBase.MainParty.TotalStrength / this.playerPartyStrengthBeforeEncounterEnemySentry;
			bool flag = num >= this.Sentry_CasualtiesRatioThreshold;
			bool result;
			if (flag)
			{
				Random random = new Random(DateTime.UtcNow.Millisecond);
				this.playerToReceiveSoldierSupportTotalStrength = this.playerPartyStrengthBeforeEncounterEnemySentry * (Extensions.NextFloat(random) * (this.Sentry_CasualtiesRatioThreshold / 2f) + this.Sentry_CasualtiesRatioThreshold / 2f);
				bool flag2 = this.playerAsSentryNextBattleTime != CampaignTime.Zero;
				if (flag2)
				{
					this.playerAsSentryGetSoldierSupportTime = this.playerAsSentryNextBattleTime - CampaignTime.Hours(MBRandom.RandomFloat * 3f);
				}
				result = true;
			}
			else
			{
				this.playerAsSentryGetSoldierSupportTime = CampaignTime.Zero;
				result = false;
			}
			return result;
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0007AF14 File Offset: 0x00079114
		private void ApplyRandomRelationChangeToGovernedByHero(bool isGain)
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition == null || heroActiveOfficialPosition.GovernedByHero == null;
			if (flag)
			{
				TKLog.Official.Debug("尝试获得与所隶属将军的好感度。但玩家的官职数据不完整。");
			}
			else
			{
				bool hasMet = heroActiveOfficialPosition.GovernedByHero.HasMet;
				if (hasMet)
				{
					int num = MBRandom.RandomInt(1, 3);
					ChangeRelationAction.ApplyPlayerRelation(heroActiveOfficialPosition.GovernedByHero, isGain ? num : (-num), false, true);
				}
			}
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0007AF8C File Offset: 0x0007918C
		public void RevokePlayerVacation()
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_LEAVE_CAMP_FOR_VACATION);
			if (flag)
			{
				TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_LEAVE_CAMP_FOR_VACATION);
				TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
				this._playerVacationEndDate = CampaignTime.Never;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0007AFEC File Offset: 0x000791EC
		private int MaxAlloedAssignedSoldiers
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				OfficialPosition officialPosition;
				if (tkcampaign == null)
				{
					officialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero) : null);
				}
				OfficialPosition officialPosition2 = officialPosition;
				bool flag = officialPosition2 != null;
				if (flag)
				{
					string text = officialPosition2.ID ?? "sg_op_baishen";
					bool flag2 = this._maxAllowedAssignedSoldiers == -1 || text != this._cachedOpId;
					if (flag2)
					{
						this._maxAllowedAssignedSoldiers = this.CalcMaxAlloedAssignedSoldiers(officialPosition2);
						this._cachedOpId = text;
					}
				}
				return this._maxAllowedAssignedSoldiers;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x0007B078 File Offset: 0x00079278
		// (set) Token: 0x06000DA0 RID: 3488 RVA: 0x0007B090 File Offset: 0x00079290
		public int TrainingInCamp_MinHour
		{
			get
			{
				return this._TrainingInCamp_MinHour;
			}
			internal set
			{
				this._TrainingInCamp_MinHour = value;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0007B09C File Offset: 0x0007929C
		// (set) Token: 0x06000DA2 RID: 3490 RVA: 0x0007B0B4 File Offset: 0x000792B4
		public int TrainingInCamp_MaxHour
		{
			get
			{
				return this._TrainingInCamp_MaxHour;
			}
			internal set
			{
				this._TrainingInCamp_MaxHour = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0007B0C0 File Offset: 0x000792C0
		// (set) Token: 0x06000DA4 RID: 3492 RVA: 0x0007B0D8 File Offset: 0x000792D8
		public int TrainingInCamp_BreakSkillLimitDifficulty
		{
			get
			{
				return this._breakSkillLimitDifficulty;
			}
			internal set
			{
				this._breakSkillLimitDifficulty = value;
			}
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0007B0E4 File Offset: 0x000792E4
		private int GetRandomTrainingInCampHour()
		{
			bool flag = this.TrainingInCamp_MinHour >= this.TrainingInCamp_MaxHour;
			int result;
			if (flag)
			{
				result = this.TrainingInCamp_MaxHour;
			}
			else
			{
				result = MBRandom.RandomInt(this.TrainingInCamp_MinHour, this.TrainingInCamp_MaxHour);
			}
			return result;
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0007B127 File Offset: 0x00079327
		private void ActivateAsTrainingInCampSession()
		{
			this.ResetAsTrainingInCampSessionData();
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_CAMP_TRAINING);
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0007B148 File Offset: 0x00079348
		private void ResetAsTrainingInCampSessionData()
		{
			this.hoursOfTrainingInCamp = this.GetRandomTrainingInCampHour();
			this.trainingInCampToCompleteTime = CampaignTime.Now + CampaignTime.Hours((float)this.hoursOfTrainingInCamp);
			TKLog.Official.Debug(string.Format("軍司馬 | 開始軍中操練 | 此刻时间：周{0} {1}时", this.trainingInCampToCompleteTime.GetDayOfWeek, this.trainingInCampToCompleteTime.GetHourOfDay));
			TKLog.Official.Debug(string.Format("軍司馬 | 開始軍中操練 | 預計操練獵所需耗用時辰：{0}", this.hoursOfTrainingInCamp));
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0007B1D3 File Offset: 0x000793D3
		public void RevokeTrainingInCampSession()
		{
			this.trainingItemType = 0;
			TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_CAMP_TRAINING);
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0007B1F4 File Offset: 0x000793F4
		private void ExecuteTraining(ItemObject.ItemTypeEnum itemType, float trainingHour)
		{
			switch (itemType)
			{
			case 1:
				this.TrainHero(itemType, this.Riding, DefaultSkills.Riding, trainingHour);
				break;
			case 2:
				this.TrainHero(itemType, this.SwordShield, DefaultSkills.OneHanded, trainingHour);
				break;
			case 3:
				this.TrainHero(itemType, this.TwoHandedWeapon, DefaultSkills.TwoHanded, trainingHour);
				break;
			case 4:
				this.TrainHero(itemType, this.Polearm, DefaultSkills.Polearm, trainingHour);
				break;
			case 8:
				this.TrainHero(itemType, this.Bow, DefaultSkills.Bow, trainingHour);
				break;
			case 9:
				this.TrainHero(itemType, this.Crossbow, DefaultSkills.Crossbow, trainingHour);
				break;
			case 10:
				this.TrainHero(itemType, this.Thrown, DefaultSkills.Throwing, trainingHour);
				break;
			case 14:
				this.TrainHero(itemType, this.Athletics, DefaultSkills.Athletics, trainingHour);
				break;
			}
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0007B304 File Offset: 0x00079504
		private void TrainHero(ItemObject.ItemTypeEnum trainingItem, TextObject trainingItemName, SkillObject skill, float trainingHour)
		{
			int skillValue = Hero.MainHero.GetSkillValue(skill);
			bool flag = skillValue > 255;
			if (flag)
			{
				InformationManager.DisplayMessage(new InformationMessage(string.Format("军中操练已至极限，{0}之道再难有寸进。", trainingItemName), Colors.Yellow));
			}
			else
			{
				int num = Campaign.Current.Models.CharacterDevelopmentModel.GetXpRequiredForSkillLevel(skillValue + 1) - Campaign.Current.Models.CharacterDevelopmentModel.GetXpRequiredForSkillLevel(skillValue);
				float xpMultiplier = Campaign.Current.Models.GenericXpModel.GetXpMultiplier(Hero.MainHero);
				float num2 = (float)(6 * PerSaveSettings<CongJunXingMCMUISettings>.Instance.TrainingInCamp_GainXpDifficulty);
				num2 += (float)MBRandom.RandomInt(-8, 9);
				int num3 = (int)((float)num * (trainingHour / xpMultiplier / num2));
				Hero.MainHero.HeroDeveloper.AddSkillXp(skill, (float)num3, false, true);
				InformationManager.DisplayMessage(new InformationMessage(string.Format("完成了一轮{0}的训练，获得了{1}经验。", trainingItemName, num3), Colors.Green));
				float focusFactor = Hero.MainHero.HeroDeveloper.GetFocusFactor(skill);
				bool flag2 = focusFactor < 0.1f;
				if (flag2)
				{
					int num4 = this.AddTrainAtLimitCount(skill);
					bool flag3 = num4 > Hero.MainHero.GetSkillValue(skill) * this._breakSkillLimitDifficulty / 60;
					if (flag3)
					{
						Hero.MainHero.HeroDeveloper.AddFocus(skill, 1, false);
						InformationManager.DisplayMessage(new InformationMessage(string.Format("近来军中训练颇有获益，感觉自己在{0}上有所突破。", trainingItemName), Colors.Green));
						this.ResetTrainAtLimitCount(skill);
					}
				}
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0007B478 File Offset: 0x00079678
		private int AddTrainAtLimitCount(SkillObject skill)
		{
			int num;
			bool flag = !this.skill2TrainingAtLimitDict.TryGetValue(skill, out num);
			if (flag)
			{
				this.skill2TrainingAtLimitDict.Add(skill, num = 0);
			}
			Dictionary<SkillObject, int> dictionary = this.skill2TrainingAtLimitDict;
			int num2 = dictionary[skill] + 1;
			dictionary[skill] = num2;
			return num2;
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0007B4CE File Offset: 0x000796CE
		private void ResetTrainAtLimitCount(SkillObject skill)
		{
			this.skill2TrainingAtLimitDict[skill] = 0;
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0007B4DF File Offset: 0x000796DF
		private void menu_op_training_in_camp_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("empire_arena");
			this.ActivateAsTrainingInCampSession();
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0007B4FA File Offset: 0x000796FA
		private void menu_option_camp_junsima_training_stop_on_consequence(MenuCallbackArgs args)
		{
			this.RevokeTrainingInCampSession();
			GameMenu.SwitchToMenu("camp_junsima");
		}

		// Token: 0x0400063F RID: 1599
		private List<OfficialPosition> allPromotableOPsByJunSiMa;

		// Token: 0x04000640 RID: 1600
		private List<OfficialPosition> allPromotableOPsByJunSiMaWithSufficientMerit;

		// Token: 0x04000641 RID: 1601
		private CampaignTime playerAsSentryNextBattleTime;

		// Token: 0x04000642 RID: 1602
		private CampaignTime playerAsSentryGetSoldierSupportTime;

		// Token: 0x04000643 RID: 1603
		private float playerPartyStrengthBeforeEncounterEnemySentry;

		// Token: 0x04000644 RID: 1604
		private float playerToReceiveSoldierSupportTotalStrength;

		// Token: 0x04000645 RID: 1605
		private int sentryWinningStreak;

		// Token: 0x04000646 RID: 1606
		private TextObject orderFromGeneral = new TextObject("{=tkjsm403}将军遣使", null);

		// Token: 0x04000647 RID: 1607
		private TextObject soldierSupportFromGeneral = new TextObject("{=tkjsm404}将军听闻我等先锋在与敌军的作战中损失颇重，特调拨军中士卒重振军势！", null);

		// Token: 0x04000648 RID: 1608
		private Dictionary<MobileParty, Tuple<CampaignTime, bool>> sentryEncounteredEnemyParties = new Dictionary<MobileParty, Tuple<CampaignTime, bool>>();

		// Token: 0x04000649 RID: 1609
		private MobileParty lastEncounteredEnemyParty;

		// Token: 0x0400064A RID: 1610
		private MobileParty lastEncounteredEnemyPartySentry;

		// Token: 0x0400064B RID: 1611
		private bool isEnemySentryRegular;

		// Token: 0x0400064C RID: 1612
		private JunSiMaSentryBattleType sentryBattleType;

		// Token: 0x0400064D RID: 1613
		private float _sentry_CasualtiesRatioThreshold = 0.5f;

		// Token: 0x0400064E RID: 1614
		private int _sentry_EncounterEnemy_MinPollHour = 8;

		// Token: 0x0400064F RID: 1615
		private int _sentry_EncounterEnemy_MaxPollHour = 14;

		// Token: 0x04000650 RID: 1616
		private float _sentry_WinningStreakPartySpeedBonus = 0.1f;

		// Token: 0x04000651 RID: 1617
		private float _sentry_EnemyPartySpeedDebuff = 1.25f;

		// Token: 0x04000652 RID: 1618
		private float _sentry_WinningStreakPartyMoraleBonus = 1f;

		// Token: 0x04000653 RID: 1619
		private float _sentry_EnemyPartyMoraleDebuff = 5f;

		// Token: 0x04000654 RID: 1620
		private int _sentry_MinEnemyRegularCount = 40;

		// Token: 0x04000655 RID: 1621
		private CampaignTime _playerVacationEndDate;

		// Token: 0x04000656 RID: 1622
		private int _maxAllowedAssignedSoldiers = -1;

		// Token: 0x04000657 RID: 1623
		private string _cachedOpId;

		// Token: 0x04000658 RID: 1624
		private int accumulatedRecruitedTroopNumber = 30;

		// Token: 0x04000659 RID: 1625
		private int playerPartyOriginalRegularCount;

		// Token: 0x0400065A RID: 1626
		private List<Hero> playerAndOriginalCompanionList = new List<Hero>();

		// Token: 0x0400065B RID: 1627
		private readonly TextObject SwordShield = new TextObject("{=tkjsm901}剑盾搏杀", null);

		// Token: 0x0400065C RID: 1628
		private readonly TextObject TwoHandedWeapon = new TextObject("{=tkjsm902}双手技击", null);

		// Token: 0x0400065D RID: 1629
		private readonly TextObject Polearm = new TextObject("{=tkjsm903}长矛刺击", null);

		// Token: 0x0400065E RID: 1630
		private readonly TextObject Bow = new TextObject("{=tkjsm904}射术", null);

		// Token: 0x0400065F RID: 1631
		private readonly TextObject Crossbow = new TextObject("{=tkjsm905}硬弩操控", null);

		// Token: 0x04000660 RID: 1632
		private readonly TextObject Thrown = new TextObject("{=tkjsm906}投掷技巧", null);

		// Token: 0x04000661 RID: 1633
		private readonly TextObject Riding = new TextObject("{=tkjsm907}骑术", null);

		// Token: 0x04000662 RID: 1634
		private readonly TextObject Athletics = new TextObject("{=tkjsm908}体魄", null);

		// Token: 0x04000663 RID: 1635
		private CampaignTime trainingInCampToCompleteTime;

		// Token: 0x04000664 RID: 1636
		private int hoursOfTrainingInCamp;

		// Token: 0x04000665 RID: 1637
		private ItemObject.ItemTypeEnum trainingItemType;

		// Token: 0x04000666 RID: 1638
		private Dictionary<SkillObject, int> skill2TrainingAtLimitDict;

		// Token: 0x04000667 RID: 1639
		private int _TrainingInCamp_MinHour = 6;

		// Token: 0x04000668 RID: 1640
		private int _TrainingInCamp_MaxHour = 10;

		// Token: 0x04000669 RID: 1641
		private int _breakSkillLimitDifficulty = 3;
	}
}
