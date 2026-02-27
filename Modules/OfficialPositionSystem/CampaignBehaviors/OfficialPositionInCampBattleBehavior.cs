using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Helpers;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.MissionBahaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001B4 RID: 436
	public class OfficialPositionInCampBattleBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000D28 RID: 3368 RVA: 0x00076A94 File Offset: 0x00074C94
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.OnMissionStartedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionStarted));
			CampaignEvents.BeforeHeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.BeforeHeroKilledEvent));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00076B1C File Offset: 0x00074D1C
		private void BeforeHeroKilledEvent(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification = true)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.PartyToFollow != null && TKCampaign.Current.PlayerCampSystem.PartyToFollow.LeaderHero == victim;
			if (flag)
			{
				TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(null, true);
				MapState mapState = Game.Current.GameStateManager.LastOrDefault<MapState>();
				bool flag2 = mapState != null && Campaign.Current.CurrentMenuContext != null;
				if (flag2)
				{
					GameMenu.ExitToLast();
				}
			}
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00076B9C File Offset: 0x00074D9C
		private void OnMissionStarted(IMission mission)
		{
			Mission mission2 = mission as Mission;
			bool flag = mission2 == null;
			if (!flag)
			{
				bool flag2 = mission2.CombatType == null && Clan.PlayerClan.Kingdom != null;
				if (flag2)
				{
					BattleRecordLogic battleRecordLogic = new BattleRecordLogic();
					Mission.Current.AddMissionBehavior(battleRecordLogic);
					BattleAchievementLogic battleAchievementLogic = new BattleAchievementLogic();
					Mission.Current.AddMissionBehavior(battleAchievementLogic);
				}
			}
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x00076C00 File Offset: 0x00074E00
		private void OnSiegeEventStarted(SiegeEvent siegeEvent)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null && TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().SiegeEvent != null && siegeEvent != null;
			if (flag)
			{
				MobileParty.MainParty.BesiegerCamp = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().MobileParty.BesiegerCamp;
			}
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00076C68 File Offset: 0x00074E68
		private void OnPlayerBattleEnd(MapEvent playerBattleMapEvent)
		{
			this.battleSummary = this.GetPlayerInCampBattleSummary(playerBattleMapEvent);
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(CharacterObject.PlayerCharacter.HeroObject);
			OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
			bool flag = heroActiveOfficialPosition != null && heroActiveOfficialPosition.IsOfficialForce() && heroMilitaryOP != null && !heroMilitaryOP.IsLowLevelMilitaryOP() && TKCampaign.Current.PlayerCampSystem.PartyToFollow == null && playerBattleMapEvent.HasWinner && playerBattleMapEvent.WinningSide == playerBattleMapEvent.PlayerSide;
			if (flag)
			{
				bool flag2 = this._playerBattleRecords.Count > 0;
				if (flag2)
				{
					int lastBattlePlayerRecordMerit = this.GetLastBattlePlayerRecordMerit();
					TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, lastBattlePlayerRecordMerit, true);
					this.ClearLastBattlePlayerRecord();
					MBInformationManager.AddQuickInformation(new TextObject(string.Format("获得功勛值：{0}点。", lastBattlePlayerRecordMerit), null), 0, null, "");
				}
			}
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x00076D4C File Offset: 0x00074F4C
		private string GetPlayerInCampBattleSummary(MapEvent playerBattleMapEvent)
		{
			BattleSideEnum playerSide = playerBattleMapEvent.PlayerSide;
			BattleSideEnum oppositeSide = Extensions.GetOppositeSide(playerBattleMapEvent.PlayerSide);
			int num = playerBattleMapEvent.GetMapEventSide(playerSide).Parties.Sum((MapEventParty party) => party.HealthyManCountAtStart);
			int number = playerBattleMapEvent.GetMapEventSide(oppositeSide).Parties.Sum((MapEventParty party) => party.HealthyManCountAtStart);
			int casualties = playerBattleMapEvent.GetMapEventSide(playerSide).Casualties;
			int casualties2 = playerBattleMapEvent.GetMapEventSide(oppositeSide).Casualties;
			float num2 = (float)casualties / (float)num;
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = num2 > 0.5f;
			if (flag)
			{
				stringBuilder.AppendLine("我等死战，堪堪获胜，只是我军也是伤亡惨重...");
			}
			else
			{
				bool flag2 = num2 > 0.3f;
				if (flag2)
				{
					stringBuilder.AppendLine("此役三军用命，克敌制胜！我等兵势稍损，须整顿再战，以养精蓄锐，图日后之胜。");
				}
				else
				{
					bool flag3 = num2 > 0.1f;
					if (flag3)
					{
						stringBuilder.AppendLine("敌军虽有抵抗，然而终究螳臂当车。我等稍有伤亡，却无碍大局。");
					}
					else
					{
						stringBuilder.AppendLine("敌军不堪一击！我军全胜！");
					}
				}
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"我军出战",
				OfficialPositionUtilities.NumToChinese(num),
				"名士兵，伤亡",
				OfficialPositionUtilities.NumToChinese(casualties),
				"人。"
			}));
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"敌方出战",
				OfficialPositionUtilities.NumToChinese(number),
				"名士兵，损失",
				OfficialPositionUtilities.NumToChinese(casualties2),
				"人。"
			}));
			stringBuilder.AppendLine();
			return stringBuilder.ToString();
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x00076F02 File Offset: 0x00075102
		private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x00076F0D File Offset: 0x0007510D
		private void OnGameLoaded(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00076F18 File Offset: 0x00075118
		private void AddDialogAndGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenu("menu_op_player_in_party_as_soldier_camp_attacked", "敌军向我方营寨发起进攻！", new OnInitDelegate(this.menu_op_player_in_party_as_soldier_camp_attacked_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("menu_op_player_in_party_as_soldier_camp_attacked", "menu_option_op_as_soldier_start_camp_defend", "拔刀迎敌！", new GameMenuOption.OnConditionDelegate(this.menu_option_op_as_soldier_start_camp_defend_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_op_as_soldier_start_camp_defend_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("menu_op_player_in_party_as_soldier_camp_attacked", "menu_option_op_as_soldier_start_camp_defend_simulation", "等待战果...", new GameMenuOption.OnConditionDelegate(this.menu_option_op_as_soldier_start_camp_defend_simulation_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_op_as_soldier_start_camp_defend_simulation_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenu("player_in_camp_battle_end", "{PLAYER_IN_CAMP_BATTLE_SUMMARY}\n{PLAYER_BATTLE_RECORD}", new OnInitDelegate(this.menu_op_player_in_party_as_soldier_end_battle_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("player_in_camp_battle_end", "menu_option_op_doing_hunter_end_battle_continue", "{=tkyyyy21}率领小队，继续狩猎。", new GameMenuOption.OnConditionDelegate(this.menu_option_op_doing_hunter_end_battle_continue_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_op_doing_hunter_end_battle_continue_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("player_in_camp_battle_end", "menu_option_op_doing_hunter_end_battle_continue", "{=tkyyyy31}继续帮助修理与打造军需武备。", new GameMenuOption.OnConditionDelegate(this.menu_option_op_repair_weapon_armor_end_battle_continue_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_op_repair_weapon_armor_end_battle_continue_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("player_in_camp_battle_end", "menu_option_op_as_soldier_end_battle", "{=tkyyyy41}打扫战场，归营包扎伤口。", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_op_as_soldier_end_battle_on_consequence), false, -1, false, null);
			campaignGameStarter.AddDialogLine("op_junsima_promotion_ask", "start", "op_player_promotion_response_option", "{=tkyyyy51}{PLAYER_NAME}，你自从军以来，作战勇猛，提振士气，颇有功劳。现在{LEADER_TITLE}看重你的才能，想要拔擢你为{PROMO_OP}，你可愿意？", new ConversationSentence.OnConditionDelegate(this.conversation_op_junsima_promotion_ask_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_promotion_response_yes", "op_player_promotion_response_option", "op_junsima_promotion_confirm", "在下愿意！请代为转达{LEADER_TITLE}，多谢{LEADER_TITLE}赏识！", () => true, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_promotion_response_yes_on_consequence), 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_promotion_confirm", "op_junsima_promotion_confirm", "close_window", "{=tkyyyy53}很好！且放心，我会带为致谢，相信{LEADER_TITLE}也会进一步期待你日后的表现的！", () => true, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_promotion_response_no", "op_player_promotion_response_option", "op_junsima_promotion_reject_confirm", "{=tkyyyy54}多谢{LEADER_TITLE}赏识...只不过我如今尚缺历练，请代为转达，小人想在现在的职位上继续磨砺！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_promotion_reject_confirm", "op_junsima_promotion_reject_confirm", "close_window", "{=tkyyyy55}既然如此，我会如实禀报{LEADER_TITLE}。等你准备好担任更高的军中职位时，再过来找我吧。", null, delegate()
			{
				this.incampOPToBePromotedTo = null;
			}, 200, null);
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00077164 File Offset: 0x00075364
		private void menu_option_op_as_soldier_end_battle_on_consequence(MenuCallbackArgs args)
		{
			bool flag = this.CommitPlayerBattleRemit();
			bool flag2 = !flag;
			if (flag2)
			{
			}
			TKCampaign.Current.JunXuGuan.RevokeHunterForArmySession();
			TKCampaign.Current.JunXuGuan.RevokeRepairWeaponArmorSession();
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
			OfficialPositionUtilities.DoHealingAfterBattle(false, 0);
			PlayerEncounter.Finish(true);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x000771C4 File Offset: 0x000753C4
		private void menu_op_player_in_party_as_soldier_camp_attacked_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_aserai");
			bool flag = PlayerEncounter.Battle == null;
			if (flag)
			{
				bool flag2 = MobileParty.MainParty.MapEvent != null;
				if (flag2)
				{
					PlayerEncounter.Init();
				}
				else
				{
					foreach (MobileParty mobileParty in TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().MobileParty.Army.Parties)
					{
						mobileParty.MapEventSide = MobileParty.MainParty.MapEventSide;
					}
					PlayerEncounter.StartBattle();
					foreach (MobileParty mobileParty2 in TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().MobileParty.Army.Parties)
					{
						mobileParty2.MapEventSide = MobileParty.MainParty.MapEventSide;
					}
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

		// Token: 0x06000D33 RID: 3379 RVA: 0x00077320 File Offset: 0x00075520
		private bool menu_option_op_as_soldier_start_camp_defend_on_condition(MenuCallbackArgs args)
		{
			return MenuHelper.EncounterAttackCondition(args);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00077338 File Offset: 0x00075538
		private void menu_option_op_as_soldier_start_camp_defend_on_consequence(MenuCallbackArgs args)
		{
			TKCampaign.Current.PlayerCampSystem.IsInBattle = true;
			MenuHelper.EncounterAttackConsequence(args);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00077354 File Offset: 0x00075554
		private bool menu_option_op_as_soldier_start_camp_defend_simulation_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 10;
			MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
			bool flag = playerMapEvent != null;
			if (flag)
			{
				int num = 0;
				foreach (MapEventParty mapEventParty in playerMapEvent.PartiesOnSide(MobileParty.MainParty.Party.Side))
				{
					num += mapEventParty.Party.MemberRoster.Sum(delegate(TroopRosterElement x)
					{
						bool flag3 = !x.Character.IsHero;
						int result;
						if (flag3)
						{
							result = x.Number - x.WoundedNumber;
						}
						else
						{
							bool flag4 = x.Character == CharacterObject.PlayerCharacter;
							if (flag4)
							{
								result = 0;
							}
							else
							{
								bool flag5 = !x.Character.HeroObject.IsWounded;
								if (flag5)
								{
									result = 1;
								}
								else
								{
									result = 0;
								}
							}
						}
						return result;
					});
				}
				bool flag2 = !playerMapEvent.IsSiegeAssault && playerMapEvent.HasTroopsOnBothSides() && playerMapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide) != null && num > 0;
				if (flag2)
				{
					bool isInvulnerable = playerMapEvent.IsInvulnerable;
					if (isInvulnerable)
					{
						playerMapEvent.IsInvulnerable = false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00077458 File Offset: 0x00075658
		private void menu_option_op_as_soldier_start_camp_defend_simulation_on_consequence(MenuCallbackArgs args)
		{
			TKCampaign.Current.PlayerCampSystem.IsInBattle = true;
			MenuHelper.EncounterOrderAttackConsequence(args);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x00077474 File Offset: 0x00075674
		private void menu_op_player_in_party_as_soldier_end_battle_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("wait_raiding_village");
			MBTextManager.SetTextVariable("PLAYER_IN_CAMP_BATTLE_SUMMARY", this.battleSummary, false);
			MBTextManager.SetTextVariable("PLAYER_BATTLE_RECORD", this.GetLastBattlePlayerRecordMeritStr(), false);
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x000774C8 File Offset: 0x000756C8
		private bool menu_option_op_doing_hunter_end_battle_continue_on_condition(MenuCallbackArgs args)
		{
			return TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_HUNTER);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x000774F9 File Offset: 0x000756F9
		private void menu_option_op_doing_hunter_end_battle_continue_on_consequence(MenuCallbackArgs args)
		{
			Campaign.Current.GetCampaignBehavior<OfficialPositionInCampBattleBehavior>().CommitPlayerBattleRemit();
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
			GameMenu.SwitchToMenu("camp_junxuguan_doing_hunter");
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00077528 File Offset: 0x00075728
		private bool menu_option_op_repair_weapon_armor_end_battle_continue_on_condition(MenuCallbackArgs args)
		{
			return TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_REPAIRING_WEAPON_ARMOR);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00077559 File Offset: 0x00075759
		private void menu_option_op_repair_weapon_armor_end_battle_continue_on_consequence(MenuCallbackArgs args)
		{
			Campaign.Current.GetCampaignBehavior<OfficialPositionInCampBattleBehavior>().CommitPlayerBattleRemit();
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
			GameMenu.SwitchToMenu("camp_junxuguan_repair_weapon_armor");
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00077588 File Offset: 0x00075788
		private bool conversation_op_junsima_promotion_ask_on_condition()
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.IsInBattle && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNSIMA) && CharacterObject.OneToOneConversationCharacter == TKCampaign.Current.PlayerCampSystem.EnrollPartyJunSiMa && !TKCampaign.Current.PlayerCampSystem.HasPlayerBeenPromotedOnce && this.incampOPToBePromotedTo != null;
			bool result;
			if (flag)
			{
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.Name, false);
				MBTextManager.SetTextVariable("PROMO_OP", this.incampOPToBePromotedTo.Name, false);
				MBTextManager.SetTextVariable("LEADER_TITLE", OfficialPositionUtilities.GetHeroSGTitle(TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader), false);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0007764C File Offset: 0x0007584C
		private void conversation_op_player_promotion_response_yes_on_consequence()
		{
			TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader, TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader.Clan.Kingdom.ToString(), this.incampOPToBePromotedTo, OfficialPositionPromoteReason.MERIT, true);
			TKCampaign.Current.OfficialPositionSystem.GivePlayerPromotionReward();
			TextObject textObject = new TextObject("{=tkyyyy56}现被拔擢为：{NEW_MILITARY_OP}", null);
			textObject.SetTextVariable("NEW_MILITARY_OP", this.incampOPToBePromotedTo.Name);
			MBInformationManager.AddQuickInformation(textObject, 0, null, "");
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x000776E8 File Offset: 0x000758E8
		public bool CommitPlayerBattleRemit()
		{
			int lastBattlePlayerRecordMerit = this.GetLastBattlePlayerRecordMerit();
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(CharacterObject.PlayerCharacter.HeroObject);
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(CharacterObject.PlayerCharacter.HeroObject);
			heroActiveOfficialPosition.ApplyMeritChange(lastBattlePlayerRecordMerit);
			this.ClearLastBattlePlayerRecord();
			TKLog.Instance.Debug("玩家战后功勋变动值=" + lastBattlePlayerRecordMerit.ToString());
			TKLog.Instance.Debug("玩家战后总功勋=" + heroActiveOfficialPosition.Merit.ToString());
			OfficialPosition officialPosition = null;
			List<OfficialPosition> list = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByJunSiMa(heroActiveMilitaryOP, true, 1U);
			list = (from op in list
			orderby op.MeritNeeded descending
			select op).ToList<OfficialPosition>();
			foreach (OfficialPosition officialPosition2 in list)
			{
				bool flag = heroActiveOfficialPosition.Merit >= officialPosition2.MeritNeeded;
				if (flag)
				{
					officialPosition = officialPosition2;
					break;
				}
			}
			bool flag2 = officialPosition != null;
			if (flag2)
			{
				ILogger instance = TKLog.Instance;
				string str = "获取战功后，可以升迁到最高的官职是：";
				TextObject name = officialPosition.Name;
				instance.Debug(str + ((name != null) ? name.ToString() : null) + ", 所需功勋=" + officialPosition.MeritNeeded.ToString());
				bool flag3 = !TKCampaign.Current.PlayerCampSystem.HasPlayerBeenPromotedOnce;
				if (flag3)
				{
					this.incampOPToBePromotedTo = officialPosition;
					ConversationHelper.MeetSomeoneOfTheTargetParty(TKCampaign.Current.PlayerCampSystem.PartyToFollow, PartyOfficer.JunSiMa);
					TKCampaign.Current.PlayerCampSystem.HasPlayerBeenPromotedOnce = true;
					return true;
				}
			}
			else
			{
				TKLog.Instance.Debug("获取战功后，依然无法升迁至任何官职。");
			}
			return false;
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x000778C8 File Offset: 0x00075AC8
		public void FinalizeLastBattlePlayerRecord(bool isFieldBattle, bool isSiegeBattle, bool isSallyOut, bool isLordsHallFight, bool isPlayerFirstKill, List<TroopRosterElementForPlayerBattleRecord> enemiesKilledByPlayerOnlySingleBattle)
		{
			bool flag = enemiesKilledByPlayerOnlySingleBattle == null || enemiesKilledByPlayerOnlySingleBattle.Count <= 0;
			if (!flag)
			{
				TextObject battleType;
				if (isFieldBattle)
				{
					battleType = new TextObject("{=tk_battle_type_FieldBattle}野外遭遇战", null);
				}
				else if (isSiegeBattle)
				{
					battleType = new TextObject("{=tk_battle_type_Siege}攻城战", null);
				}
				else if (isSallyOut)
				{
					battleType = new TextObject("{=tk_battle_type_SallyOut}突围战", null);
				}
				else if (isLordsHallFight)
				{
					battleType = new TextObject("{=tk_battle_type_LordsHallFight}内城攻坚战", null);
				}
				else
				{
					battleType = new TextObject("{=tk_battle_type_Normal}战斗", null);
				}
				PlayerBattleRecord item = new PlayerBattleRecord
				{
					BattleType = battleType,
					IsFirstKill = isPlayerFirstKill,
					PlayerKillRecord = enemiesKilledByPlayerOnlySingleBattle
				};
				this._playerBattleRecords.Add(item);
			}
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0007797F File Offset: 0x00075B7F
		public void ClearLastBattlePlayerRecord()
		{
			this.battleSummary = string.Empty;
			this._playerBattleRecords.Clear();
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0007799C File Offset: 0x00075B9C
		public string GetLastBattlePlayerRecordMeritStr()
		{
			return BattleRecordHelper.GetPlayerBattleMerit(this._playerBattleRecords);
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x000779BC File Offset: 0x00075BBC
		public int GetLastBattlePlayerRecordMerit()
		{
			bool flag;
			if (this._playerBattleRecords != null && this._playerBattleRecords.Count != 0)
			{
				flag = !this._playerBattleRecords.Any((PlayerBattleRecord r) => r.PlayerKillRecord.Count > 0);
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				int totalMerit = 0;
				this._playerBattleRecords.ForEach(delegate(PlayerBattleRecord r)
				{
					totalMerit += BattleRecordHelper.CalculateTotalRemitFromBattleRecord(r.IsFirstKill, r.PlayerKillRecord);
				});
				result = totalMerit;
			}
			return result;
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00077A48 File Offset: 0x00075C48
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<PlayerBattleRecord>>(base.GetType().Name + "_playerBattleRecords", ref this._playerBattleRecords);
			dataStore.SyncData<string>(base.GetType().Name + "_battleSummary", ref this.battleSummary);
		}

		// Token: 0x04000630 RID: 1584
		private OfficialPosition incampOPToBePromotedTo;

		// Token: 0x04000631 RID: 1585
		private List<PlayerBattleRecord> _playerBattleRecords = new List<PlayerBattleRecord>();

		// Token: 0x04000632 RID: 1586
		private string battleSummary;
	}
}
