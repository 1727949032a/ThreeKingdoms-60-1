using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001C6 RID: 454
	public class PlayerInCampBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000E99 RID: 3737 RVA: 0x00087EC8 File Offset: 0x000860C8
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.OnTick));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x00087F4E File Offset: 0x0008614E
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddGameMenus(campaignGameStarter);
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00087F5C File Offset: 0x0008615C
		private void AddGameMenus(CampaignGameStarter gameSystemInitializer)
		{
			gameSystemInitializer.AddGameMenu("player_in_camp_meeting", "{=!}.", delegate(MenuCallbackArgs args)
			{
				args.MenuContext.SetBackgroundMeshName("empire_arena");
				bool flag = TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType != PlayerEnrollPartyType.Nil && !Campaign.Current.CampaignBehaviorManager.GetBehavior<OfficialPositionMenuDialoguesBehavior>().IsMeetingDone;
				if (flag)
				{
					this.DoEnrollMeeting();
				}
				else
				{
					bool leaveEncounter = PlayerEncounter.LeaveEncounter;
					if (leaveEncounter)
					{
						PlayerEncounter.Finish(true);
					}
					else
					{
						bool flag2 = PlayerEncounter.Battle == null;
						if (flag2)
						{
							PlayerEncounter.StartBattle();
						}
						bool battleChallenge = PlayerEncounter.BattleChallenge;
						if (battleChallenge)
						{
							GameMenu.SwitchToMenu("duel_starter_menu");
						}
						else
						{
							GameMenu.SwitchToMenu("encounter");
						}
					}
				}
			}, 0, 0, null);
			gameSystemInitializer.AddGameMenu("player_in_camp", "{IN_CAMP_INTRO}", new OnInitDelegate(this.game_menu_player_in_camp_on_init), 0, 0, null);
			gameSystemInitializer.AddGameMenuOption("player_in_camp", "menu_option_player_in_camp_attack", "{ATTACK_TEXT}", new GameMenuOption.OnConditionDelegate(this.menu_option_player_in_camp_attack_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_player_in_camp_attack_on_consequence), false, -1, false, null);
			gameSystemInitializer.AddGameMenuOption("player_in_camp", "menu_option_player_in_camp_defend_camp", "{DEFEND_CAMP_TEXT}", new GameMenuOption.OnConditionDelegate(this.menu_option_player_in_camp_defend_camp_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_player_in_camp_defend_camp_on_consequence), false, -1, false, null);
			gameSystemInitializer.AddGameMenuOption("player_in_camp", "menu_option_player_in_camp_cover_a_retreat", "{=tkice000}负责断后", new GameMenuOption.OnConditionDelegate(this.menu_option_player_in_camp_cover_a_retreat_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_player_in_camp_cover_a_retreat_on_consequence), true, -1, false, null);
			gameSystemInitializer.AddGameMenuOption("player_in_camp", "menu_option_player_in_camp_surrender", "{=tkice001}束手就擒", new GameMenuOption.OnConditionDelegate(this.menu_option_player_in_camp_surrender_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_player_in_camp_surrender_on_consequence), false, -1, false, null);
			gameSystemInitializer.AddGameMenu("player_in_camp_join_encounter", "{=!}.", new OnInitDelegate(this.game_menu_player_in_camp_join_encounter_on_init), 0, 0, null);
			gameSystemInitializer.AddGameMenu("player_in_camp_join_siege", "{=!}.", new OnInitDelegate(this.game_menu_player_in_camp_join_siege_on_init), 0, 0, null);
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x000880B4 File Offset: 0x000862B4
		[GameMenuInitializationHandler("player_in_camp_meeting")]
		private static void game_menu_player_in_camp_meeting_background_on_init(MenuCallbackArgs args)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty != null;
			if (flag)
			{
				args.MenuContext.SetBackgroundMeshName(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.MapFaction.Culture.EncounterBackgroundMesh);
			}
			else
			{
				args.MenuContext.SetBackgroundMeshName("incamp");
			}
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0008811C File Offset: 0x0008631C
		[GameMenuInitializationHandler("player_in_camp")]
		private static void game_menu_player_in_camp_background_on_init(MenuCallbackArgs args)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty != null;
			if (flag)
			{
				args.MenuContext.SetBackgroundMeshName(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.MapFaction.Culture.EncounterBackgroundMesh);
			}
			else
			{
				args.MenuContext.SetBackgroundMeshName("encounter_aserai");
			}
			Settlement currentSettlement = Settlement.CurrentSettlement;
			bool flag2 = PlayerEncounter.Battle != null && PlayerEncounter.Current.FirstInit;
			if (flag2)
			{
				PlayerEncounter.Current.FirstInit = false;
			}
			bool flag3 = currentSettlement != null && currentSettlement.IsVillage && PlayerEncounter.Battle != null;
			if (!flag3)
			{
				bool flag4 = PlayerEncounter.EncounteredParty != null && PlayerEncounter.EncounteredParty.IsMobile;
				if (flag4)
				{
				}
			}
			bool flag5 = PartyBase.MainParty.Side == null && PartyBase.MainParty.NumberOfHealthyMembers == 0;
			if (!flag5)
			{
				bool flag6 = currentSettlement != null;
				if (!flag6)
				{
					bool flag7 = MobileParty.MainParty.MapEvent != null && PlayerEncounter.CheckIfLeadingAvaliable() && PlayerEncounter.GetLeadingHero() != Hero.MainHero;
					if (!flag7)
					{
						bool flag8 = Settlement.CurrentSettlement != null && PlayerEncounter.EncounteredMobileParty.BesiegedSettlement == Settlement.CurrentSettlement;
						if (flag8)
						{
							TextObject textObject = new TextObject("{=dGoEWaeX}The enemy has begun their assault!", null);
						}
						else
						{
							bool flag9 = PlayerEncounter.EncounteredMobileParty.Army != null;
							if (!flag9)
							{
								bool flag10 = PlayerEncounter.EncounteredMobileParty.MapFaction != MobileParty.MainParty.MapFaction && PlayerEncounter.EncounteredMobileParty.MapFaction != null && !MobileParty.MainParty.MapFaction.IsAtWarWith(PlayerEncounter.EncounteredMobileParty.MapFaction) && !Campaign.Current.Models.EncounterModel.IsEncounterExemptFromHostileActions(PartyBase.MainParty, PlayerEncounter.EncounteredParty);
								if (!flag10)
								{
									bool flag11 = PlayerEncounter.Battle != null && PlayerEncounter.Battle.IsSallyOut && MobileParty.MainParty.BesiegedSettlement != null;
									if (flag11)
									{
									}
								}
							}
						}
					}
				}
			}
			bool flag12 = Settlement.CurrentSettlement != null;
			if (flag12)
			{
			}
			MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=tkpK8jzJ}报！前军已接敌！", null), false);
			MBTextManager.SetTextVariable("ATTACK_TEXT", (PlayerSiege.BesiegedSettlement != null) ? new TextObject("{=tkQFAo76}准备攻城", null) : new TextObject("{=tk4wdPfH}拔刀迎敌", null), false);
			Hero belongingPartyLeader = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader;
			Hero hero = null;
			bool flag13 = belongingPartyLeader != null;
			if (flag13)
			{
				MobileParty partyBelongedTo = belongingPartyLeader.PartyBelongedTo;
				hero = ((((partyBelongedTo != null) ? partyBelongedTo.Army : null) != null) ? belongingPartyLeader.PartyBelongedTo.Army.LeaderParty.LeaderHero : belongingPartyLeader);
			}
			PlayerInCampBehavior behavior = Campaign.Current.CampaignBehaviorManager.GetBehavior<PlayerInCampBehavior>();
			behavior._isInMiddleBattle = behavior.IsInMiddleBattle(PlayerEncounter.Battle, out behavior._middleBattleState);
			bool flag14 = PlayerEncounter.Battle.IsSiegeAssault && hero != null && PlayerSiege.BesiegedSettlement != null;
			if (flag14)
			{
				Settlement.SiegeState currentSiegeState = PlayerSiege.BesiegedSettlement.CurrentSiegeState;
				Settlement.SiegeState siegeState = currentSiegeState;
				if (siegeState != null)
				{
					if (siegeState == 1)
					{
						MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}我军已攻占{BESIEGED_SETTLEMENT_NAME}外城！将军{IN_CAMP_GENERAL}有令！向退守至内城的余孽发起猛攻！", null), false);
						MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
						MBTextManager.SetTextVariable("BESIEGED_SETTLEMENT_NAME", PlayerSiege.BesiegedSettlement.Name, false);
					}
				}
				else
				{
					MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}将军{IN_CAMP_GENERAL}有令！正面强攻{BESIEGED_SETTLEMENT_NAME}！", null), false);
					MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
					MBTextManager.SetTextVariable("BESIEGED_SETTLEMENT_NAME", PlayerSiege.BesiegedSettlement.Name, false);
				}
			}
			else
			{
				bool isSiegeOutside = PlayerEncounter.Battle.IsSiegeOutside;
				if (isSiegeOutside)
				{
					bool flag15 = PlayerEncounter.Battle.MapEventSettlement != null && PlayerEncounter.Battle.GetMapEventSide(PlayerEncounter.Battle.PlayerSide).MapFaction != PlayerEncounter.Battle.MapEventSettlement.MapFaction;
					if (flag15)
					{
						MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}敌方城池援军已达，正向我军营寨发起猛攻！", null), false);
						MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}杀退敌方城外援军！", null), false);
					}
					else
					{
						bool flag16 = PlayerEncounter.Battle.MapEventSettlement != null && PlayerEncounter.Battle.GetMapEventSide(PlayerEncounter.Battle.PlayerSide).MapFaction == PlayerEncounter.Battle.MapEventSettlement.MapFaction;
						if (flag16)
						{
							MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}我军{OWN_SETTLEMENT}已被围城数日!今援军已达，将军有令---", null), false);
							MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}击溃城外敌军！", null), false);
							MBTextManager.SetTextVariable("OWN_SETTLEMENT", PlayerEncounter.Battle.MapEventSettlement.EncyclopediaLinkWithName, false);
						}
					}
				}
				else
				{
					bool flag17 = PlayerEncounter.Battle.IsSallyOut && PlayerEncounter.Battle.GetMapEventSide(PlayerEncounter.Battle.PlayerSide).MapFaction != PlayerEncounter.Battle.MapEventSettlement.MapFaction;
					if (flag17)
					{
						MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}报！敌方援军已至!此刻{OWN_SETTLEMENT}之守军已大开城门，配合其援军出城夹击我等！", null), false);
						MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}不自量力！我们上！击溃他们！", null), false);
						MBTextManager.SetTextVariable("OWN_SETTLEMENT", PlayerEncounter.Battle.MapEventSettlement.EncyclopediaLinkWithName, false);
					}
					else
					{
						bool flag18 = PlayerEncounter.Battle.IsSallyOut && PlayerEncounter.Battle.GetMapEventSide(PlayerEncounter.Battle.PlayerSide).MapFaction == PlayerEncounter.Battle.MapEventSettlement.MapFaction;
						if (flag18)
						{
							MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}我方援军已至!", null), false);
							MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}开城门！与城外友军夹击敌军！", null), false);
							MBTextManager.SetTextVariable("OWN_SETTLEMENT", PlayerEncounter.Battle.MapEventSettlement.EncyclopediaLinkWithName, false);
						}
						else
						{
							bool isRaid = PlayerEncounter.Battle.IsRaid;
							if (isRaid)
							{
								bool flag19 = PlayerEncounter.Battle.AttackerSide.MapFaction != hero.MapFaction && PlayerEncounter.Battle.DefenderSide.LeaderParty.IsSettlement && PlayerEncounter.Battle.DefenderSide.LeaderParty.Settlement.IsVillage;
								if (flag19)
								{
									MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}哨骑探得前方竟有敌方将领{ENEMY_GENERAL}率所部劫掠{RAID_VILLAGE}！将军命我等速速出战，以惩此贼！", null), false);
									MBTextManager.SetTextVariable("ENEMY_GENERAL", PlayerEncounter.Battle.AttackerSide.LeaderParty.LeaderHero.EncyclopediaLinkWithName, false);
									MBTextManager.SetTextVariable("RAID_VILLAGE", PlayerEncounter.Battle.DefenderSide.LeaderParty.Settlement.Village.Name, false);
								}
								else
								{
									bool flag20 = PlayerEncounter.Battle.AttackerSide.MapFaction == hero.MapFaction && PlayerEncounter.Battle.DefenderSide.LeaderParty.IsSettlement && PlayerEncounter.Battle.DefenderSide.LeaderParty.Settlement.IsVillage;
									if (flag20)
									{
										string generalNameWithMilitaryOP_SimplifiedTitle = OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(PlayerEncounter.Battle.AttackerSide.LeaderParty.LeaderHero);
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}{PLAYER_SIDE_GENERAL}意欲率部劫掠{RAID_VILLAGE}。我等...", null), false);
										MBTextManager.SetTextVariable("PLAYER_SIDE_GENERAL", generalNameWithMilitaryOP_SimplifiedTitle, false);
										MBTextManager.SetTextVariable("RAID_VILLAGE", PlayerEncounter.Battle.DefenderSide.LeaderParty.Settlement.Village.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}军令如山，将此地夷为平地！", null), false);
										MBTextManager.SetTextVariable("DEFEND_CAMP_TEXT", new TextObject("{=tkQFAo76}留守营宅，以待归军...", null), false);
									}
								}
							}
							else
							{
								bool isInMiddleBattle = behavior._isInMiddleBattle;
								if (isInMiddleBattle)
								{
									switch (behavior._middleBattleState)
									{
									case PlayerMiddleBattleState.JustStarted:
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}两军阵列方开，战鼓雷鸣，前军已然交锋！将军{IN_CAMP_GENERAL}有令，整备军阵，稳步推进！", null), false);
										MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}拔刀迎敌", null), false);
										break;
									case PlayerMiddleBattleState.GreatAdvantage:
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}我军势如破竹，敌军阵脚大乱！将军{IN_CAMP_GENERAL}命令乘胜追击，务歼敌尽！", null), false);
										MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}乘胜追击", null), false);
										break;
									case PlayerMiddleBattleState.ModerateAdvantage:
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}敌军阵势已显疲惫，我军渐占上风。将军{IN_CAMP_GENERAL}命我等稳扎稳打，不可轻敌！", null), false);
										MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}乘胜追击", null), false);
										break;
									case PlayerMiddleBattleState.SlightAdvantage:
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}战况稍显有利，我军正步步紧逼，然敌军尚有余力。将军{IN_CAMP_GENERAL}令我等谨慎行事，伺机击破！", null), false);
										MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}稳步推进", null), false);
										break;
									case PlayerMiddleBattleState.SlightDisadvantage:
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}敌军气焰稍盛，我军稍处劣势。将军{IN_CAMP_GENERAL}命我军严阵以待，勿使敌军趁虚而入！", null), false);
										MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}列阵迎敌", null), false);
										break;
									case PlayerMiddleBattleState.ModerateDisadvantage:
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}敌军攻势甚猛，我军已然显露疲态。将军{IN_CAMP_GENERAL}令速整兵力，稳住阵脚，以待良机！", null), false);
										MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}列阵迎敌", null), false);
										break;
									case PlayerMiddleBattleState.GreatDisadvantage:
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}敌军势如猛虎，我军竟难以招架！将军{IN_CAMP_GENERAL}命令各部死守勿退！", null), false);
										MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}咬牙死守", null), false);
										break;
									case PlayerMiddleBattleState.LastPlayerStanding:
										MBTextManager.SetTextVariable("IN_CAMP_INTRO", new TextObject("{=*}大势已去，孤军奋战无以为继。我当...", null), false);
										MBTextManager.SetTextVariable("IN_CAMP_GENERAL", hero.Name, false);
										MBTextManager.SetTextVariable("ATTACK_TEXT", new TextObject("{=tkQFAo76}孤身冲阵而已！", null), false);
										break;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00088B4C File Offset: 0x00086D4C
		private void DoEnrollMeeting()
		{
			EnrollPartyTalkWith enrollPartyTalkWith = Campaign.Current.CampaignBehaviorManager.GetBehavior<OfficialPositionMenuDialoguesBehavior>().EnrollPartyTalkWith;
			EnrollPartyTalkWith enrollPartyTalkWith2 = enrollPartyTalkWith;
			if (enrollPartyTalkWith2 != EnrollPartyTalkWith.JunSiMa)
			{
				if (enrollPartyTalkWith2 == EnrollPartyTalkWith.General)
				{
					Campaign.Current.CampaignBehaviorManager.GetBehavior<OfficialPositionMenuDialoguesBehavior>().IsMeetingDone = true;
					ConversationHelper.MeetSomeoneOfTheTargetParty(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty, PartyOfficer.General);
				}
			}
			else
			{
				Campaign.Current.CampaignBehaviorManager.GetBehavior<OfficialPositionMenuDialoguesBehavior>().IsMeetingDone = true;
				ConversationHelper.MeetSomeoneOfTheTargetParty(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty, PartyOfficer.JunSiMa);
			}
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00088BD8 File Offset: 0x00086DD8
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			bool flag = mobileParty != null && TKCampaign.Current.PlayerCampSystem.PartyToFollow == mobileParty.Party && settlement.IsFortification;
			if (flag)
			{
				bool flag2 = Campaign.Current.CurrentMenuContext != null;
				if (flag2)
				{
					EncounterManager.StartSettlementEncounter(MobileParty.MainParty, settlement);
					Campaign.Current.CurrentMenuContext.GameMenu.StartWait();
				}
			}
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00088C44 File Offset: 0x00086E44
		private void OnSettlementLeft(MobileParty mobileParty, Settlement settlement)
		{
			bool flag = mobileParty != null && TKCampaign.Current.PlayerCampSystem.PartyToFollow == mobileParty.Party;
			if (flag)
			{
				bool flag2 = MobileParty.MainParty.CurrentSettlement != null;
				if (flag2)
				{
					LeaveSettlementAction.ApplyForParty(MobileParty.MainParty);
					PlayerEncounter.Finish(true);
				}
				bool flag3 = !string.IsNullOrEmpty(this._cachedMapGameMenuId);
				if (flag3)
				{
					GameMenu.ActivateGameMenu(this._cachedMapGameMenuId);
				}
			}
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00088CBC File Offset: 0x00086EBC
		private string TryRememberPlayerInCampMenu()
		{
			string stringId = Campaign.Current.CurrentMenuContext.GameMenu.StringId;
			bool flag = PlayerInCampBehavior.PlayerInCampMenus.Contains(stringId);
			string result;
			if (flag)
			{
				result = stringId;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00088CFC File Offset: 0x00086EFC
		private void OnTick(float dt)
		{
			PartyBase partyToFollow = TKCampaign.Current.PlayerCampSystem.PartyToFollow;
			Hero belongingPartyLeader = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader;
			bool flag = partyToFollow != null && belongingPartyLeader != null && partyToFollow.LeaderHero == belongingPartyLeader && belongingPartyLeader.IsAlive && !belongingPartyLeader.IsPrisoner;
			if (flag)
			{
				bool flag2 = partyToFollow.MapEvent != null && partyToFollow.MapEvent.HasTroopsOnBothSides() && MobileParty.MainParty.MapEvent == null;
				if (flag2)
				{
					while (Campaign.Current.CurrentMenuContext != null)
					{
						GameMenu.ExitToLast();
					}
					MobileParty.MainParty.IsActive = true;
					bool flag3 = partyToFollow.SiegeEvent != null;
					if (flag3)
					{
						bool flag4 = partyToFollow.SiegeEvent.BesiegerCamp.BattleSide == partyToFollow.Side;
						if (flag4)
						{
							EncounterManager.StartSettlementEncounter(MobileParty.MainParty, partyToFollow.SiegeEvent.BesiegedSettlement);
						}
						else
						{
							EncounterManager.StartPartyEncounter(PartyBase.MainParty, partyToFollow.MapEvent.PartiesOnSide(partyToFollow.OpponentSide).First<MapEventParty>().Party);
						}
					}
					else
					{
						EncounterManager.StartPartyEncounter(PartyBase.MainParty, partyToFollow.MapEvent.PartiesOnSide(partyToFollow.OpponentSide).First<MapEventParty>().Party);
					}
					MobileParty.MainParty.IsActive = false;
				}
				MobileParty.MainParty.IgnoreForHours(12f);
				bool flag5 = Campaign.Current.CurrentMenuContext != null;
				if (flag5)
				{
					this._cachedMapGameMenuId = (string.IsNullOrEmpty(this.TryRememberPlayerInCampMenu()) ? this._cachedMapGameMenuId : this.TryRememberPlayerInCampMenu());
				}
			}
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00088E9C File Offset: 0x0008709C
		private void OnPlayerBattleEnd(MapEvent mapEvent)
		{
			bool flag = mapEvent.HasWinner && TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
			if (flag)
			{
				bool flag2 = mapEvent.WinningSide == mapEvent.PlayerSide;
				if (flag2)
				{
					foreach (MapEventParty mapEventParty in mapEvent.DefenderSide.Parties)
					{
						foreach (TroopRosterElement troopRosterElement in mapEventParty.Party.MemberRoster.GetTroopRoster())
						{
							TKLog.Instance.Debug(string.Format("{0}，總數={1}，受傷人數={2}", troopRosterElement.Character.Name, troopRosterElement.Number, troopRosterElement.WoundedNumber));
						}
					}
					this.WinLastBattle = true;
				}
				else
				{
					this.WinLastBattle = false;
				}
			}
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00088FD0 File Offset: 0x000871D0
		private void game_menu_player_in_camp_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetPanelSound("event:/ui/panels/battle/slide_in");
			args.MenuContext.SetBackgroundMeshName("empire_arena");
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

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00089058 File Offset: 0x00087258
		private bool menu_option_player_in_camp_attack_on_condition(MenuCallbackArgs args)
		{
			return TKMenuHelper.EncounterAttackCondition(args);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00089070 File Offset: 0x00087270
		private void menu_option_player_in_camp_attack_on_consequence(MenuCallbackArgs args)
		{
			TKCampaign.Current.PlayerCampSystem.IsInBattle = true;
			TKMenuHelper.EncounterAttackConsequence(args);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0008908C File Offset: 0x0008728C
		private bool menu_option_player_in_camp_join_encounter_help_attack_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 23;
			MapEvent encounteredBattle = PlayerEncounter.EncounteredBattle;
			IFaction mapFaction = encounteredBattle.GetLeaderParty(0).MapFaction;
			this.CheckFactionAttackableHonorably(args, mapFaction);
			return encounteredBattle.CanPartyJoinBattle(PartyBase.MainParty, 1);
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000890D0 File Offset: 0x000872D0
		private void menu_option_player_in_camp_join_encounter_help_attack_on_consequence(MenuCallbackArgs args)
		{
			bool flag = PlayerEncounter.InsideSettlement && PlayerEncounter.EncounterSettlement.IsUnderSiege;
			if (flag)
			{
				PlayerEncounter.LeaveSettlement();
			}
			PlayerEncounter.JoinBattle(1);
			bool flag2 = PlayerEncounter.Battle.DefenderSide.TroopCount > 0;
			if (flag2)
			{
				GameMenu.SwitchToMenu("player_in_camp");
			}
			else
			{
				bool flag3 = MobileParty.MainParty.Army != null;
				if (flag3)
				{
					bool flag4 = MobileParty.MainParty.Army.LeaderParty != MobileParty.MainParty;
					if (flag4)
					{
						bool flag5 = !MobileParty.MainParty.Army.LeaderParty.AttachedParties.Contains(MobileParty.MainParty);
						if (flag5)
						{
							MobileParty.MainParty.Army.AddPartyToMergedParties(MobileParty.MainParty);
							Campaign.Current.CameraFollowParty = MobileParty.MainParty.Army.LeaderParty.Party;
							CampaignEventDispatcher.Instance.OnArmyOverlaySetDirty();
						}
						bool isRaid = PlayerEncounter.Battle.IsRaid;
						if (isRaid)
						{
							GameMenu.SwitchToMenu("raiding_village");
						}
						else
						{
							GameMenu.SwitchToMenu("army_wait");
						}
					}
					else
					{
						bool isRaid2 = PlayerEncounter.Battle.IsRaid;
						if (isRaid2)
						{
							GameMenu.SwitchToMenu("raiding_village");
							MobileParty.MainParty.Ai.SetMoveModeHold();
						}
						else
						{
							GameMenu.SwitchToMenu("player_in_camp");
						}
					}
				}
				else
				{
					bool isRaid3 = PlayerEncounter.Battle.IsRaid;
					if (isRaid3)
					{
						GameMenu.SwitchToMenu("raiding_village");
						MobileParty.MainParty.Ai.SetMoveModeHold();
					}
					else
					{
						GameMenu.SwitchToMenu("menu_siege_strategies");
						MobileParty.MainParty.Ai.SetMoveModeHold();
					}
				}
			}
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00089284 File Offset: 0x00087484
		private bool menu_option_player_in_camp_join_encounter_help_defend_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 23;
			MapEvent encounteredBattle = PlayerEncounter.EncounteredBattle;
			IFaction mapFaction = encounteredBattle.GetLeaderParty(1).MapFaction;
			this.CheckFactionAttackableHonorably(args, mapFaction);
			return encounteredBattle.CanPartyJoinBattle(PartyBase.MainParty, 0);
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x000892C8 File Offset: 0x000874C8
		private void CheckFactionAttackableHonorably(MenuCallbackArgs args, IFaction faction)
		{
			bool isFuture = faction.NotAttackableByPlayerUntilTime.IsFuture;
			if (isFuture)
			{
				args.IsEnabled = false;
				args.Tooltip = new TextObject("", null);
			}
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00089304 File Offset: 0x00087504
		private void menu_option_player_in_camp_join_encounter_help_defend_on_consequence(MenuCallbackArgs args)
		{
			PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
			bool flag = encounteredParty != null && encounteredParty.MapEvent != null;
			if (flag)
			{
				PlayerEncounter.JoinBattle(0);
				GameMenu.ActivateGameMenu("player_in_camp");
			}
			else
			{
				bool flag2 = PlayerEncounter.Current != null;
				if (flag2)
				{
					bool flag3 = PlayerEncounter.EncounterSettlement != null && PlayerEncounter.EncounterSettlement.SiegeEvent != null && !PlayerEncounter.EncounterSettlement.MapFaction.IsAtWarWith(MobileParty.MainParty.MapFaction);
					if (flag3)
					{
						PlayerEncounter.RestartPlayerEncounter(PlayerEncounter.EncounterSettlement.SiegeEvent.BesiegerCamp.LeaderParty.Party, PartyBase.MainParty, false);
					}
					GameMenu.ActivateGameMenu("player_in_camp");
				}
			}
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x000893B8 File Offset: 0x000875B8
		private bool menu_option_player_in_camp_defend_camp_on_condition(MenuCallbackArgs args)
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
						bool flag6 = !x.Character.IsHero;
						int result;
						if (flag6)
						{
							result = x.Number - x.WoundedNumber;
						}
						else
						{
							bool flag7 = x.Character == CharacterObject.PlayerCharacter;
							if (flag7)
							{
								result = 0;
							}
							else
							{
								bool flag8 = !x.Character.HeroObject.IsWounded;
								if (flag8)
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
				bool flag2 = playerMapEvent.HasTroopsOnBothSides() && playerMapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide) != null && num > 0;
				if (flag2)
				{
					MBTextManager.SetTextVariable("DEFEND_CAMP_TEXT", "{=sg_enrollparty_battlesendtroop_player_wait_in_camp}留守营寨，以待战果", false);
					bool isInvulnerable = playerMapEvent.IsInvulnerable;
					if (isInvulnerable)
					{
						playerMapEvent.IsInvulnerable = false;
					}
					return true;
				}
				bool flag3 = !playerMapEvent.IsSiegeAssault && playerMapEvent.HasTroopsOnBothSides() && playerMapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide) != null && num > 0;
				if (flag3)
				{
					bool flag4 = MobileParty.MainParty.MemberRoster.Sum(delegate(TroopRosterElement x)
					{
						bool flag6 = !x.Character.IsHero;
						int result;
						if (flag6)
						{
							result = x.Number - x.WoundedNumber;
						}
						else
						{
							bool flag7 = x.Character == CharacterObject.PlayerCharacter;
							if (flag7)
							{
								result = 0;
							}
							else
							{
								bool flag8 = !x.Character.HeroObject.IsWounded;
								if (flag8)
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
					}) > 0;
					if (flag4)
					{
						MBTextManager.SetTextVariable("DEFEND_CAMP_TEXT", "{=sg_enrollparty_battlesendtroop_player_has_soldiers}留守营寨", false);
					}
					else
					{
						MBTextManager.SetTextVariable("DEFEND_CAMP_TEXT", "{=sg_enrollparty_battlesendtroop_player_no_soldiers}静候战果", false);
					}
					bool isInvulnerable2 = playerMapEvent.IsInvulnerable;
					if (isInvulnerable2)
					{
						playerMapEvent.IsInvulnerable = false;
					}
					return true;
				}
				bool flag5 = Hero.MainHero.IsWounded && playerMapEvent.HasTroopsOnBothSides() && playerMapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide) != null && num > 0;
				if (flag5)
				{
					MBTextManager.SetTextVariable("DEFEND_CAMP_TEXT", "{=sg_enrollparty_battlesendtroop_player_wounded}留守营寨，静养待复", false);
					bool isInvulnerable3 = playerMapEvent.IsInvulnerable;
					if (isInvulnerable3)
					{
						playerMapEvent.IsInvulnerable = false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x000895D4 File Offset: 0x000877D4
		private void menu_option_player_in_camp_defend_camp_on_consequence(MenuCallbackArgs args)
		{
			TKCampaign.Current.PlayerCampSystem.IsInBattle = true;
			TKMenuHelper.EncounterOrderAttackConsequence(args);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x000895F0 File Offset: 0x000877F0
		private bool menu_option_player_in_camp_cover_a_retreat_on_condition(MenuCallbackArgs args)
		{
			return false;
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00089603 File Offset: 0x00087803
		private void menu_option_player_in_camp_cover_a_retreat_on_consequence(MenuCallbackArgs args)
		{
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00089608 File Offset: 0x00087808
		private bool menu_option_player_in_camp_surrender_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 21;
			bool isInBattle = TKCampaign.Current.PlayerCampSystem.IsInBattle;
			if (isInBattle)
			{
				MobileParty mobileParty = TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty;
				int totalHealthyCount = mobileParty.MemberRoster.TotalHealthyCount;
				bool flag = totalHealthyCount <= 0;
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0008966C File Offset: 0x0008786C
		private void menu_option_player_in_camp_surrender_on_consequence(MenuCallbackArgs args)
		{
			PlayerEncounter.PlayerSurrender = true;
			TKCampaign.Current.PlayerCampSystem.IsInBattle = false;
			PlayerEncounter.Update();
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x0008968C File Offset: 0x0008788C
		private void game_menu_player_in_camp_join_encounter_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_aserai");
			MapEvent encounteredBattle = PlayerEncounter.EncounteredBattle;
			PartyBase leaderParty = encounteredBattle.GetLeaderParty(0);
			bool flag = encounteredBattle.CanPartyJoinBattle(PartyBase.MainParty, 1);
			BattleSideEnum battleSideEnum;
			if (flag)
			{
				battleSideEnum = 1;
			}
			else
			{
				bool flag2 = encounteredBattle.CanPartyJoinBattle(PartyBase.MainParty, 0);
				if (!flag2)
				{
					TKLog.Instance.Error("Player to join_encounter but neither belongs to Attacker side nor Defender side.");
					bool flag3 = PlayerEncounter.Current != null;
					if (flag3)
					{
						PlayerEncounter.Finish(false);
					}
					while (Campaign.Current.CurrentMenuContext != null)
					{
						GameMenu.ExitToLast();
					}
					return;
				}
				battleSideEnum = 0;
			}
			bool isSallyOut = encounteredBattle.IsSallyOut;
			if (isSallyOut)
			{
			}
			bool isSettlement = leaderParty.IsSettlement;
			if (isSettlement)
			{
			}
			MBTextManager.SetTextVariable("IN_CAMP_JOIN_ENCOUNTER", GameTexts.FindText("str_come_across_battle", null), false);
			bool flag4 = battleSideEnum == 1;
			if (flag4)
			{
				bool flag5 = PlayerEncounter.InsideSettlement && PlayerEncounter.EncounterSettlement.IsUnderSiege;
				if (flag5)
				{
					PlayerEncounter.LeaveSettlement();
				}
				PlayerEncounter.JoinBattle(1);
				bool flag6 = PlayerEncounter.Battle.DefenderSide.TroopCount > 0;
				if (flag6)
				{
					GameMenu.SwitchToMenu("player_in_camp");
				}
				else
				{
					bool flag7 = MobileParty.MainParty.Army != null;
					if (flag7)
					{
						bool flag8 = MobileParty.MainParty.Army.LeaderParty != MobileParty.MainParty;
						if (flag8)
						{
							bool flag9 = !MobileParty.MainParty.Army.LeaderParty.AttachedParties.Contains(MobileParty.MainParty);
							if (flag9)
							{
								MobileParty.MainParty.Army.AddPartyToMergedParties(MobileParty.MainParty);
								Campaign.Current.CameraFollowParty = MobileParty.MainParty.Army.LeaderParty.Party;
								CampaignEventDispatcher.Instance.OnArmyOverlaySetDirty();
							}
							bool isRaid = PlayerEncounter.Battle.IsRaid;
							if (isRaid)
							{
								GameMenu.SwitchToMenu("raiding_village");
							}
							else
							{
								GameMenu.SwitchToMenu("army_wait");
							}
						}
						else
						{
							bool isRaid2 = PlayerEncounter.Battle.IsRaid;
							if (isRaid2)
							{
								GameMenu.SwitchToMenu("raiding_village");
								MobileParty.MainParty.Ai.SetMoveModeHold();
							}
							else
							{
								GameMenu.SwitchToMenu("player_in_camp");
							}
						}
					}
					else
					{
						bool isRaid3 = PlayerEncounter.Battle.IsRaid;
						if (isRaid3)
						{
							GameMenu.SwitchToMenu("raiding_village");
							MobileParty.MainParty.Ai.SetMoveModeHold();
						}
						else
						{
							GameMenu.SwitchToMenu("menu_siege_strategies");
							MobileParty.MainParty.Ai.SetMoveModeHold();
						}
					}
				}
			}
			else
			{
				bool flag10 = battleSideEnum == 0;
				if (flag10)
				{
					PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
					bool flag11 = encounteredParty != null && encounteredParty.MapEvent != null;
					if (flag11)
					{
						PlayerEncounter.JoinBattle(0);
						GameMenu.ActivateGameMenu("player_in_camp");
					}
					else
					{
						bool flag12 = PlayerEncounter.Current != null;
						if (flag12)
						{
							bool flag13 = PlayerEncounter.EncounterSettlement != null && PlayerEncounter.EncounterSettlement.SiegeEvent != null && !PlayerEncounter.EncounterSettlement.MapFaction.IsAtWarWith(MobileParty.MainParty.MapFaction);
							if (flag13)
							{
								PlayerEncounter.RestartPlayerEncounter(PlayerEncounter.EncounterSettlement.SiegeEvent.BesiegerCamp.LeaderParty.Party, PartyBase.MainParty, false);
							}
							GameMenu.ActivateGameMenu("player_in_camp");
						}
					}
				}
			}
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x000899E8 File Offset: 0x00087BE8
		private void game_menu_player_in_camp_join_siege_on_init(MenuCallbackArgs args)
		{
			try
			{
				bool flag = args == null;
				if (flag)
				{
					TKLog.Instance.Debug("从军行：MenuCallbackArgs 参数为空，无法处理加入攻城逻辑");
				}
				else
				{
					Settlement currentSettlement = Settlement.CurrentSettlement;
					bool flag2 = currentSettlement == null;
					if (flag2)
					{
						TKLog.Instance.Debug("从军行：当前没有选中的据点，无法加入攻城战斗");
					}
					else
					{
						bool flag3 = currentSettlement.SiegeEvent == null;
						if (flag3)
						{
							TKLog.Instance.Debug("从军行：当前据点没有攻城事件，无法加入攻城战斗");
						}
						else
						{
							bool flag4 = currentSettlement.SiegeEvent.BesiegerCamp == null;
							if (flag4)
							{
								TKLog.Instance.Debug("从军行：当前攻城事件没有攻城方营地，无法加入攻城战斗");
							}
							else
							{
								MobileParty leaderParty = currentSettlement.SiegeEvent.BesiegerCamp.LeaderParty;
								bool flag5 = leaderParty != null && leaderParty.IsMainParty;
								bool flag6 = currentSettlement.SiegeEvent.CanPartyJoinSide(MobileParty.MainParty.Party, 1);
								bool flag7 = !flag5 && !flag6;
								if (flag7)
								{
									TKLog.Instance.Debug("从军行：玩家无法加入攻城战斗（非领队队伍且无加入权限）");
								}
								else
								{
									PartyBase party = currentSettlement.Party;
									bool flag8 = ((party != null) ? party.MapEvent : null) != null;
									if (flag8)
									{
										PlayerEncounter.JoinBattle(1);
										GameMenu.SwitchToMenu("player_in_camp");
										TKLog.Instance.Debug("从军行：加入已有攻城战斗，切换至营地菜单");
									}
									else
									{
										bool flag9 = Hero.MainHero.CurrentSettlement != null;
										if (flag9)
										{
											PlayerEncounter.LeaveSettlement();
											TKLog.Instance.Debug("从军行：玩家已离开当前据点");
										}
										PlayerEncounter.Finish(true);
										MobileParty.MainParty.BesiegerCamp = currentSettlement.SiegeEvent.BesiegerCamp;
										PlayerSiege.StartPlayerSiege(1, false, currentSettlement);
										PlayerSiege.StartSiegePreparation();
										Campaign.Current.TimeControlMode = 1;
										TKLog.Instance.Debug("从军行：成功初始化攻城准备流程");
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("从军行：加入攻城菜单初始化失败 - " + ex.Message + "\n堆栈：" + ex.StackTrace);
			}
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00089BE8 File Offset: 0x00087DE8
		private bool IsInMiddleBattle(MapEvent battle, out PlayerMiddleBattleState playerMiddleBattleState)
		{
			bool flag = battle == null;
			bool result;
			if (flag)
			{
				playerMiddleBattleState = PlayerMiddleBattleState.Nil;
				result = false;
			}
			else
			{
				bool flag2 = !battle.HasWinner && (battle.AttackerSide.Casualties > 0 || battle.DefenderSide.Casualties > 0);
				if (flag2)
				{
					int attackerInitialForces = battle.AttackerSide.Parties.Sum((MapEventParty party) => party.HealthyManCountAtStart);
					int defenderInitialForces = battle.DefenderSide.Parties.Sum((MapEventParty party) => party.HealthyManCountAtStart);
					int casualties = battle.AttackerSide.Casualties;
					int casualties2 = battle.DefenderSide.Casualties;
					BattleSideEnum playerSide = battle.PlayerSide;
					playerMiddleBattleState = this.GetBattleState(playerSide, attackerInitialForces, defenderInitialForces, casualties, casualties2);
					result = true;
				}
				else
				{
					playerMiddleBattleState = PlayerMiddleBattleState.Nil;
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00089CDC File Offset: 0x00087EDC
		private PlayerMiddleBattleState GetBattleState(BattleSideEnum playerSide, int attackerInitialForces, int defenderInitialForces, int attackerCasualties, int defenderCasualties)
		{
			int num = (playerSide == 1) ? attackerInitialForces : defenderInitialForces;
			int num2 = (playerSide == 1) ? defenderInitialForces : attackerInitialForces;
			int num3 = (playerSide == 1) ? attackerCasualties : defenderCasualties;
			int num4 = (playerSide == 1) ? defenderCasualties : attackerCasualties;
			int num5 = num - num3;
			int num6 = num2 - num4;
			bool flag = (double)num3 / (double)num < 0.07 && (double)num4 / (double)num2 < 0.07;
			PlayerMiddleBattleState result;
			if (flag)
			{
				result = PlayerMiddleBattleState.JustStarted;
			}
			else
			{
				bool flag2 = num5 <= 1 && num6 > 10;
				if (flag2)
				{
					result = PlayerMiddleBattleState.LastPlayerStanding;
				}
				else
				{
					double num7 = (double)num5 / (double)num;
					double num8 = (double)num6 / (double)num2;
					double num9 = num7 / num8;
					bool flag3 = num9 > 2.0;
					if (flag3)
					{
						result = PlayerMiddleBattleState.GreatAdvantage;
					}
					else
					{
						bool flag4 = num9 > 1.5;
						if (flag4)
						{
							result = PlayerMiddleBattleState.ModerateAdvantage;
						}
						else
						{
							bool flag5 = num9 > 1.2;
							if (flag5)
							{
								result = PlayerMiddleBattleState.SlightAdvantage;
							}
							else
							{
								bool flag6 = num9 >= 0.8;
								if (flag6)
								{
									result = PlayerMiddleBattleState.SlightDisadvantage;
								}
								else
								{
									bool flag7 = num9 >= 0.5;
									if (flag7)
									{
										result = PlayerMiddleBattleState.ModerateDisadvantage;
									}
									else
									{
										result = PlayerMiddleBattleState.GreatDisadvantage;
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00089E0C File Offset: 0x0008800C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<string>(base.GetType().Name + "_cachedMapGameMenuId", ref this._cachedMapGameMenuId);
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00089E31 File Offset: 0x00088031
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x00089E39 File Offset: 0x00088039
		public bool WinLastBattle { get; private set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00089E42 File Offset: 0x00088042
		public string PlayerInCampMenuId
		{
			get
			{
				return this._cachedMapGameMenuId;
			}
		}

		// Token: 0x040006A8 RID: 1704
		private static readonly HashSet<string> PlayerInCampMenus = new HashSet<string>
		{
			"player_in_camp_main",
			"camp_junsima",
			"camp_junsima_doing_sentry",
			"camp_junsima_select_training",
			"camp_junsima_training",
			"camp_junxuguan",
			"camp_junxuguan_doing_hunter",
			"camp_junxuguan_repair_weapon_armor"
		};

		// Token: 0x040006AA RID: 1706
		private string _cachedMapGameMenuId;

		// Token: 0x040006AB RID: 1707
		private bool _isInMiddleBattle;

		// Token: 0x040006AC RID: 1708
		private PlayerMiddleBattleState _middleBattleState;
	}
}
