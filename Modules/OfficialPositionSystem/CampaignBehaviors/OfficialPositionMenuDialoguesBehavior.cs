using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.HistoryKingdoms;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Actions;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.JunXuGuan;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001BE RID: 446
	public class OfficialPositionMenuDialoguesBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000DE6 RID: 3558 RVA: 0x0007C724 File Offset: 0x0007A924
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTickParty));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.ConversationEnded.AddNonSerializedListener(this, new Action<IEnumerable<CharacterObject>>(this.ConversationEnded));
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0007C7AA File Offset: 0x0007A9AA
		private void ConversationEnded(IEnumerable<CharacterObject> conversationCharacters)
		{
			this.ResetPlayerEnrollSession();
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0007C7B4 File Offset: 0x0007A9B4
		private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0007C7BF File Offset: 0x0007A9BF
		private void OnGameLoaded(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0007C7CC File Offset: 0x0007A9CC
		private void OnHourlyTickParty(MobileParty dt)
		{
			TKCampaign tkcampaign = TKCampaign.Current;
			bool flag;
			if (tkcampaign == null)
			{
				flag = (null != null);
			}
			else
			{
				OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
				flag = (((playerCampSystem != null) ? playerCampSystem.PartyToFollow : null) != null);
			}
			bool flag2 = flag && !TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
			if (flag2)
			{
				bool flag3 = TKCampaign.Current.PlayerCampSystem.PartyToFollow.IsMobile && TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty.IsActive;
				if (flag3)
				{
					PartyBase.MainParty.MobileParty.Position2D = TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty.Position2D;
				}
				else
				{
					bool isSettlement = TKCampaign.Current.PlayerCampSystem.PartyToFollow.IsSettlement;
					if (isSettlement)
					{
						PartyBase.MainParty.MobileParty.Position2D = TKCampaign.Current.PlayerCampSystem.PartyToFollow.Settlement.GatePosition;
					}
				}
			}
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0007C8C2 File Offset: 0x0007AAC2
		private void OnDailyTick()
		{
			TKCampaign.Current.PlayerCampSystem.EnrollTotalDay++;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0007C8DC File Offset: 0x0007AADC
		private void OnGameNewSessionLaunched(CampaignGameStarter starter)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null;
			if (flag)
			{
				TKLog.Instance.Debug("[OfficialPosition Behavior | OnGameNewSessionLaunched]: 玩家已入伍");
				HideMainPartyMapUIs.ForceMainPartyHide();
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0007C918 File Offset: 0x0007AB18
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("OfficialPosition_hasPlayerMetWithGeneralFirstTiem", ref this.hasPlayerMetWithGeneralFirstTime);
			dataStore.SyncData<bool>("OfficialPosition_hasPlayerEverLeadAlone", ref this.hasPlayerEverLeadAlone);
			dataStore.SyncData<bool>("OfficialPosition_hasPlayerEverTouchPolitics", ref this.hasPlayerEverTouchPolitics);
			dataStore.SyncData<List<Kingdom>>("OfficialPosition_hasPlayerEnlistedInKingdom", ref this._hasPlayerEnlistedInKingdom);
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0007C970 File Offset: 0x0007AB70
		private void AddDialogAndGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddWaitGameMenu("player_in_camp_main", "你正在【{PARTY_IDENTITY}】帐下效命。\n军队当前的目标：{PARTY_TARGET}\n\n军中职位：{PLAYER_OP_ARMY}\n累计军功：{PLAYER_OP_MERIT}\n当前俸禄：{PLAYER_OP_SALARY}每日\n自从军来：已过{PLAYER_ENROLL_DAY}日", new OnInitDelegate(this.menu_player_in_camp_main_on_init), null, null, new OnTickDelegate(this.menu_player_in_camp_main_on_tick), 3, 0, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("player_in_camp_main", "menu_option_player_in_camp_main_find_general", "去往将军营帐", new GameMenuOption.OnConditionDelegate(this.menu_option_player_in_camp_main_find_general_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_player_in_camp_main_find_general_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("player_in_camp_main", "menu_option_player_in_camp_main_find_junxuguan", "找到军需官", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 14;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_player_in_camp_main_find_junxuguan_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("player_in_camp_main", "menu_option_player_in_camp_main_find_junsima", "找到军司马", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 13;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_player_in_camp_main_find_junsima_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("player_in_camp_main", "menu_option_player_in_camp_main_leave_party", "率队行进", new GameMenuOption.OnConditionDelegate(this.menu_option_player_in_camp_main_leave_party_on_condition), new GameMenuOption.OnConsequenceDelegate(this.menu_option_player_in_camp_main_leave_party_on_consequence), false, -1, false, null);
			campaignGameStarter.AddDialogLine("op_junsima_enlist_ask", "start", "op_player_enlist_ask_option", "我们乃是{PARTY_IDENTITY}所部。此刻正在招募善战之士，足下是想要加入我军吗？", delegate()
			{
				bool flag = this.EnrollPartyTalkWith == EnrollPartyTalkWith.JunSiMa;
				bool result;
				if (flag)
				{
					Hero mainHero = Hero.MainHero;
					bool flag2 = mainHero.Spouse == TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero;
					if (flag2)
					{
						result = false;
					}
					else
					{
						bool flag3 = HistoryKingdomsBehavior.SupportHan && TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero.Clan.Kingdom.StringId != "liuxie";
						if (flag3)
						{
							result = false;
						}
						else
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
								officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero) : null);
							}
							OfficialPosition officialPosition2 = officialPosition;
							string text = "PARTY_IDENTITY";
							TextObject textObject = (officialPosition2 != null) ? officialPosition2.Name : null;
							string str = (textObject != null) ? textObject.ToString() : null;
							TKCampaign tkcampaign2 = TKCampaign.Current;
							string str2;
							if (tkcampaign2 == null)
							{
								str2 = null;
							}
							else
							{
								OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign2.PlayerCampSystem;
								if (playerCampSystem == null)
								{
									str2 = null;
								}
								else
								{
									PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
									if (currentEncounteredParty == null)
									{
										str2 = null;
									}
									else
									{
										Hero leaderHero = currentEncounteredParty.LeaderHero;
										if (leaderHero == null)
										{
											str2 = null;
										}
										else
										{
											TextObject encyclopediaLinkWithName = leaderHero.EncyclopediaLinkWithName;
											str2 = ((encyclopediaLinkWithName != null) ? encyclopediaLinkWithName.ToString() : null);
										}
									}
								}
							}
							MBTextManager.SetTextVariable(text, str + str2, false);
							result = true;
						}
					}
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_yes", "op_player_enlist_ask_option", "op_player_enlist_ask_option_yes", "是的！", delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					flag = (((playerCampSystem != null) ? new PlayerEnrollPartyType?(playerCampSystem.PlayerEnrollPartyType) : null).GetValueOrDefault() == PlayerEnrollPartyType.NewEnroll);
				}
				return flag && this.EnrollPartyTalkWith == EnrollPartyTalkWith.JunSiMa;
			}, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_no", "op_player_enlist_ask_option", "op_player_enlist_ask_meet_general", "此行前来，正有要事与{PARTY_IDENTITY}将军相商。", delegate()
			{
				bool flag = this.EnrollPartyTalkWith == EnrollPartyTalkWith.JunSiMa;
				bool result;
				if (flag)
				{
					string text = "PARTY_IDENTITY";
					TKCampaign tkcampaign = TKCampaign.Current;
					string text2;
					if (tkcampaign == null)
					{
						text2 = null;
					}
					else
					{
						OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
						if (playerCampSystem == null)
						{
							text2 = null;
						}
						else
						{
							PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
							if (currentEncounteredParty == null)
							{
								text2 = null;
							}
							else
							{
								Hero leaderHero = currentEncounteredParty.LeaderHero;
								if (leaderHero == null)
								{
									text2 = null;
								}
								else
								{
									TextObject encyclopediaLinkWithName = leaderHero.EncyclopediaLinkWithName;
									text2 = ((encyclopediaLinkWithName != null) ? encyclopediaLinkWithName.ToString() : null);
								}
							}
						}
					}
					MBTextManager.SetTextVariable(text, text2, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 199, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_press_an_attack", "op_player_enlist_ask_option", "op_player_enlist_press_an_attack_junsima_verify", "此行前来...特为取尔等性命而来！", () => this.EnrollPartyTalkWith == EnrollPartyTalkWith.JunSiMa, null, 199, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_no", "op_player_enlist_ask_option", "close_window", "（抱拳）只是路过而已，我这就离去。", () => this.EnrollPartyTalkWith == EnrollPartyTalkWith.JunSiMa, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 197, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_enlist_offer_player_worst_official_position", "op_player_enlist_ask_option_yes", "op_player_enlist_enroll_party_offers_worst_official_position", "欢迎加入。\n\n只是足下名不见经传，初入军中，恐怕只得委以{INITIAL_OP}一职。\n\n不知你是否愿意？", new ConversationSentence.OnConditionDelegate(this.conversation_op_offer_player_worst_official_position_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_player_to_buy_official_position", "op_player_enlist_enroll_party_offers_worst_official_position", "op_player_enlist_consider_buy_higher_official_position", "在下家中颇有资产，愿意倾力资助我军。只盼军中职位一事...\n能有妥善安排。", new ConversationSentence.OnConditionDelegate(this.conversation_op_player_enlist_player_to_buy_official_position_on_condition), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_player_refuse_official_position", "op_player_enlist_enroll_party_offers_worst_official_position", "close_window", "家中尚有老小尚未安顿妥当，容我下次再来。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 199, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_player_accept_worst_official_position", "op_player_enlist_enroll_party_offers_worst_official_position", "op_player_enlist_done", "是！", null, delegate()
			{
				this.EnrollPartyTalkWith = EnrollPartyTalkWith.Nil;
				TKCampaign tkcampaign = TKCampaign.Current;
				if (tkcampaign != null)
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					if (officialPositionSystem != null)
					{
						Hero mainHero = Hero.MainHero;
						TKCampaign tkcampaign2 = TKCampaign.Current;
						Hero governedByHero;
						if (tkcampaign2 == null)
						{
							governedByHero = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign2.PlayerCampSystem;
							if (playerCampSystem == null)
							{
								governedByHero = null;
							}
							else
							{
								PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
								governedByHero = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero : null);
							}
						}
						TKCampaign tkcampaign3 = TKCampaign.Current;
						string forceName;
						if (tkcampaign3 == null)
						{
							forceName = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign3.PlayerCampSystem;
							if (playerCampSystem2 == null)
							{
								forceName = null;
							}
							else
							{
								PartyBase currentEncounteredParty2 = playerCampSystem2.CurrentEncounteredParty;
								if (currentEncounteredParty2 == null)
								{
									forceName = null;
								}
								else
								{
									Hero leaderHero = currentEncounteredParty2.LeaderHero;
									if (leaderHero == null)
									{
										forceName = null;
									}
									else
									{
										Clan clan = leaderHero.Clan;
										if (clan == null)
										{
											forceName = null;
										}
										else
										{
											Kingdom kingdom = clan.Kingdom;
											if (kingdom == null)
											{
												forceName = null;
											}
											else
											{
												TextObject name = kingdom.Name;
												forceName = ((name != null) ? name.ToString() : null);
											}
										}
									}
								}
							}
						}
						officialPositionSystem.HeroJoinForceWithInitialMilitaryOp(mainHero, governedByHero, forceName, this.cacheMilitaryOPToBePromotedTo, 0);
					}
				}
			}, 200, null, null);
			campaignGameStarter.AddDialogLine("op_player_enlist_consider_buy_higher_official_position", "op_player_enlist_consider_buy_higher_official_position", "op_player_enlist_consider_higher_op_result", "既然是愿意以家资相助，自然可以另行安排。将军有令在先，这些军中职务可以便宜从事，你意下如何？", new ConversationSentence.OnConditionDelegate(this.conversation_op_player_enlist_consider_buy_higher_official_position_on_condition), null, 200, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_player_enlist_choose_buy_official_position", "op_player_enlist_consider_higher_op_result", "op_player_enlist_done", "{BUY_OP}", "其他的职位...", "op_player_enlist_consider_buy_higher_official_position", new ConversationSentence.OnConditionDelegate(this.conversation_op_player_enlist_choose_buy_official_position_on_condition), new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_choose_buy_official_position_on_consequence), 200, new ConversationSentence.OnClickableConditionDelegate(this.conversation_op_player_enlist_choose_buy_official_position_on_clickable_condition));
			campaignGameStarter.AddPlayerLine("op_player_enlist_reject_buy_official_position_direct_enroll", "op_player_enlist_consider_higher_op_result", "op_player_enlist_done", "思虑再三，在下愿意直接投效。", null, delegate()
			{
				this.EnrollPartyTalkWith = EnrollPartyTalkWith.Nil;
				TKCampaign tkcampaign = TKCampaign.Current;
				if (tkcampaign != null)
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					if (officialPositionSystem != null)
					{
						Hero mainHero = Hero.MainHero;
						TKCampaign tkcampaign2 = TKCampaign.Current;
						Hero governedByHero;
						if (tkcampaign2 == null)
						{
							governedByHero = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign2.PlayerCampSystem;
							if (playerCampSystem == null)
							{
								governedByHero = null;
							}
							else
							{
								PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
								governedByHero = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero : null);
							}
						}
						TKCampaign tkcampaign3 = TKCampaign.Current;
						string forceName;
						if (tkcampaign3 == null)
						{
							forceName = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign3.PlayerCampSystem;
							if (playerCampSystem2 == null)
							{
								forceName = null;
							}
							else
							{
								PartyBase currentEncounteredParty2 = playerCampSystem2.CurrentEncounteredParty;
								if (currentEncounteredParty2 == null)
								{
									forceName = null;
								}
								else
								{
									Hero leaderHero = currentEncounteredParty2.LeaderHero;
									if (leaderHero == null)
									{
										forceName = null;
									}
									else
									{
										Clan clan = leaderHero.Clan;
										if (clan == null)
										{
											forceName = null;
										}
										else
										{
											Kingdom kingdom = clan.Kingdom;
											if (kingdom == null)
											{
												forceName = null;
											}
											else
											{
												TextObject name = kingdom.Name;
												forceName = ((name != null) ? name.ToString() : null);
											}
										}
									}
								}
							}
						}
						officialPositionSystem.HeroJoinForceWithInitialMilitaryOp(mainHero, governedByHero, forceName, this.cacheMilitaryOPToBePromotedTo, 0);
					}
				}
			}, 199, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_reject_buy_official_position", "op_player_enlist_consider_higher_op_result", "close_window", "此行仓促，容我归家以筹钱粮，再来投军。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 198, null, null);
			campaignGameStarter.AddDialogLine("op_player_enlist_done", "op_player_enlist_done", "close_window", "很好，欢迎加入{PARTY_IDENTITY}旗下。\n \n军规严明，你多加小心勿要触犯。\n \n既然是参军入伍，以后每日会有口粮分发。每月根据你的军职会有军饷发放。\n \n对了，记得去军需官那里领取你的兵器与甲胄，那可是你在军中安身立命的不可或缺之物。", new ConversationSentence.OnConditionDelegate(this.conversation_op_player_enlist_done_on_condition), new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_done_on_consequence), 200, null);
			campaignGameStarter.AddDialogLine("op_player_enlist_ask_meet_general_reject", "op_player_enlist_ask_meet_general", "op_player_enlist_say_goodbye", "足下一来并无官位，我等亦未曾耳闻阁下之名。将军军务繁忙，恐无法相见。", delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero hero;
				if (tkcampaign == null)
				{
					hero = null;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					if (playerCampSystem == null)
					{
						hero = null;
					}
					else
					{
						PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
						hero = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero : null);
					}
				}
				Hero hero2 = hero;
				bool isKingdomLeader = hero2.IsKingdomLeader;
				return !isKingdomLeader;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_player_enlist_ask_meet_zhugong_reject", "op_player_enlist_ask_meet_general", "op_player_enlist_say_goodbye", "足下今无官爵之任，虽闻大名，然声望未盛，主公军务繁忙，恐难以相见，还望见谅。", delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero hero;
				if (tkcampaign == null)
				{
					hero = null;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					if (playerCampSystem == null)
					{
						hero = null;
					}
					else
					{
						PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
						hero = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero : null);
					}
				}
				Hero hero2 = hero;
				bool flag = hero2 != null && !hero2.IsKingdomLeader;
				return !flag;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_say_goodbye", "op_player_enlist_say_goodbye", "close_window", "既如此，告辞。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 100, null, null);
			campaignGameStarter.AddDialogLine("op_player_enlist_press_an_attack_junsima_verify", "op_player_enlist_press_an_attack_junsima_verify", "op_player_enlist_press_an_attack_player_verify", "汝等竟欲刀兵相向？望三思！若执意为敌，休怪吾等刀剑无情！（拔刀）。[if:idle_angry][ib:warrior]", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_press_an_attack_player_cancel", "op_player_enlist_press_an_attack_player_verify", "op_player_enlist_press_an_attack_junsima_cancel", "适才相戏耳~", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_player_enlist_press_an_attack_junsima_cancel", "op_player_enlist_press_an_attack_junsima_cancel", "close_window", "（收刀）适可而止，莫逾法度，否则弓刀既张，休怪吾等无留情之意！[if:convo_dismayed][ib:nervous]", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 200, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_press_an_attack_player_confirm", "op_player_enlist_press_an_attack_player_verify", "op_player_enlist_press_an_attack_junsima_confirm", "哈！刀兵在手，胜负凭天命！今日一战，汝等是生是死，便看尔等造化了！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_player_enlist_press_an_attack_junsima_confirm", "op_player_enlist_press_an_attack_junsima_confirm", "op_player_enlist_press_an_attack_player_ready_to_press_an_attack", "（吹哨）敌袭！！！警备！！！[if:idle_angry][ib:warrior]", null, delegate()
			{
				MobileParty encounteredMobileParty = PlayerEncounter.EncounteredMobileParty;
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero hero;
				if (tkcampaign == null)
				{
					hero = null;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					if (playerCampSystem == null)
					{
						hero = null;
					}
					else
					{
						PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
						hero = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero : null);
					}
				}
				Hero hero2 = hero;
				bool flag = encounteredMobileParty != null && !FactionManager.IsAtWarAgainstFaction(Hero.MainHero.MapFaction, encounteredMobileParty.MapFaction) && Hero.MainHero.MapFaction.Leader == Hero.MainHero;
				if (flag)
				{
					ChangeRelationAction.ApplyPlayerRelation(hero2, -10, true, true);
					ChangeRelationAction.ApplyPlayerRelation((hero2 != null) ? hero2.MapFaction.Leader : null, -10, true, true);
					DeclareWarAction.ApplyByPlayerHostility(Hero.MainHero.MapFaction, encounteredMobileParty.MapFaction);
				}
			}, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_press_an_attack_player_ready_to_press_an_attack", "op_player_enlist_press_an_attack_player_ready_to_press_an_attack", "close_window", "二三子！列阵！", null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_ask_new_enroll", "hero_main_options", "op_general_enlist_ask", "拜见{LEADER_TITLE}，此番前来，特为投军效力一事。", delegate()
			{
				bool flag = Clan.PlayerClan.Tier != 1;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					TKCampaign tkcampaign = TKCampaign.Current;
					bool flag2;
					if (tkcampaign == null)
					{
						flag2 = true;
					}
					else
					{
						OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
						flag2 = (((playerCampSystem != null) ? new PlayerEnrollPartyType?(playerCampSystem.PlayerEnrollPartyType) : null).GetValueOrDefault() != PlayerEnrollPartyType.NewEnroll);
					}
					bool flag3 = flag2;
					if (flag3)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag4 = !oneToOneConversationCharacter.IsHero;
						if (flag4)
						{
							result = false;
						}
						else
						{
							Hero mainHero = Hero.MainHero;
							bool flag5 = mainHero.Spouse == oneToOneConversationCharacter.HeroObject;
							if (flag5)
							{
								result = false;
							}
							else
							{
								bool flag6 = HistoryKingdomsBehavior.SupportHan && oneToOneConversationCharacter.HeroObject.Clan.Kingdom.StringId != "liuxie";
								if (flag6)
								{
									result = false;
								}
								else
								{
									string text = "LEADER_TITLE";
									string surname = TKNameHelper.GetSurname(oneToOneConversationCharacter.HeroObject);
									TextObject sg_GENERAL = OfficialPositionConstants.SG_GENERAL;
									MBTextManager.SetTextVariable(text, surname + ((sg_GENERAL != null) ? sg_GENERAL.ToString() : null), false);
									result = true;
								}
							}
						}
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_enlist_ask", "op_general_enlist_ask", "op_player_enlist_ask_general_option", "{ENROLL_GREETING}", delegate()
			{
				bool flag = Clan.PlayerClan.Tier != 1;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsLowLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							TextObject textObject = new TextObject("既是投军，未知壮士下有何本事？", null);
							MBTextManager.SetTextVariable("ENROLL_GREETING", textObject.ToString(), false);
							result = true;
						}
					}
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_yes_to_general", "op_player_enlist_ask_general_option", "op_player_enlist_ask_general_option_yes", "启禀将军，{HAVE_INIT_SKILLS}。", delegate()
			{
				Dictionary<SkillObject, int> dictionary = new Dictionary<SkillObject, int>
				{
					{
						DefaultSkills.Athletics,
						Hero.MainHero.GetSkillValue(DefaultSkills.Athletics)
					},
					{
						DefaultSkills.Scouting,
						Hero.MainHero.GetSkillValue(DefaultSkills.Scouting)
					},
					{
						DefaultSkills.Riding,
						Hero.MainHero.GetSkillValue(DefaultSkills.Riding)
					},
					{
						DefaultSkills.Bow,
						Hero.MainHero.GetSkillValue(DefaultSkills.Bow)
					},
					{
						DefaultSkills.Crossbow,
						Hero.MainHero.GetSkillValue(DefaultSkills.Crossbow)
					},
					{
						DefaultSkills.Engineering,
						Hero.MainHero.GetSkillValue(DefaultSkills.Engineering)
					},
					{
						DefaultSkills.Medicine,
						Hero.MainHero.GetSkillValue(DefaultSkills.Medicine)
					},
					{
						DefaultSkills.OneHanded,
						Hero.MainHero.GetSkillValue(DefaultSkills.OneHanded)
					},
					{
						DefaultSkills.TwoHanded,
						Hero.MainHero.GetSkillValue(DefaultSkills.TwoHanded)
					},
					{
						DefaultSkills.Polearm,
						Hero.MainHero.GetSkillValue(DefaultSkills.Polearm)
					}
				};
				KeyValuePair<SkillObject, int> playerTopSkill = Extensions.MaxBy<KeyValuePair<SkillObject, int>, int>(dictionary, (KeyValuePair<SkillObject, int> skill) => skill.Value);
				bool flag = playerTopSkill.Value < 50;
				if (flag)
				{
					MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人不知什么战阵搏杀技巧，但有一身气力，愿投效将军帐下，为一马前卒，效犬马之劳！", false);
				}
				else
				{
					bool flag2 = playerTopSkill.Value >= 50 && playerTopSkill.Value < 100;
					if (flag2)
					{
						bool flag3 = playerTopSkill.Key == DefaultSkills.Athletics || playerTopSkill.Key == DefaultSkills.Scouting;
						if (flag3)
						{
							MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人体力尚可，惯于山林奔走，可担任斥候，侦查敌情，为将军先探路径。", false);
						}
						else
						{
							bool flag4 = playerTopSkill.Key == DefaultSkills.Riding;
							if (flag4)
							{
								MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人粗通骑术，愿为骑兵，随时策马冲锋陷阵。", false);
							}
							else
							{
								bool flag5 = playerTopSkill.Key == DefaultSkills.Bow || playerTopSkill.Key == DefaultSkills.Crossbow;
								if (flag5)
								{
									MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人粗通弓弩，愿充任弓兵，精练射术，护卫军阵外围。", false);
								}
								else
								{
									bool flag6 = playerTopSkill.Key == DefaultSkills.Engineering;
									if (flag6)
									{
										MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人略懂一些工匠之法，可修建工事，攻城拔寨，助军攻城略地。", false);
									}
									else
									{
										bool flag7 = playerTopSkill.Key == DefaultSkills.Medicine;
										if (flag7)
										{
											MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人略微懂得一些医术，愿为医官，救治伤兵，不辱使命。", false);
										}
										else
										{
											bool flag8 = playerTopSkill.Key == DefaultSkills.OneHanded || playerTopSkill.Key == DefaultSkills.TwoHanded;
											if (flag8)
											{
												MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人此前粗略习得一些剑法，愿为先锋，搏杀敌寇，立下战功！", false);
											}
											else
											{
												bool flag9 = playerTopSkill.Key == DefaultSkills.Polearm;
												if (flag9)
												{
													MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "乡间农闲时组织训练，以防盗匪，因此小人略微懂得长矛的用法，愿为枪兵，列阵厮杀！", false);
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						bool flag10 = playerTopSkill.Key == DefaultSkills.Athletics || playerTopSkill.Key == DefaultSkills.Scouting;
						if (flag10)
						{
							MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人体力上佳，且惯于山林奔走，可为斥候，深入敌后，探查敌情，确保军队安全。", false);
						}
						else
						{
							bool flag11 = playerTopSkill.Key == DefaultSkills.Riding;
							if (flag11)
							{
								MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人自幼与马为伴，精通骑术，愿领军骑兵，以迅雷不及掩耳之势冲击敌阵。", false);
							}
							else
							{
								bool flag12 = playerTopSkill.Key == DefaultSkills.Bow || playerTopSkill.Key == DefaultSkills.Crossbow;
								if (flag12)
								{
									MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人于弓弩一道上多有精研，可堪战阵，精准射击，乱敌阵脚。", false);
								}
								else
								{
									bool flag13 = playerTopSkill.Key == DefaultSkills.Engineering;
									if (flag13)
									{
										MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人精于工匠之法，可建造攻城器械，布阵工事，助军攻城略地。", false);
									}
									else
									{
										bool flag14 = playerTopSkill.Key == DefaultSkills.Medicine;
										if (flag14)
										{
											MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人于医术多有涉猎，如军中有伤疾，我定然有所助益，保全将士性命。", false);
										}
										else
										{
											bool flag15 = playerTopSkill.Key == DefaultSkills.OneHanded || playerTopSkill.Key == DefaultSkills.TwoHanded;
											if (flag15)
											{
												MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人精于剑法技击之术，愿为前锋，将敌阵砍破，护卫大军。", false);
											}
											else
											{
												bool flag16 = playerTopSkill.Key == DefaultSkills.Polearm;
												if (flag16)
												{
													MBTextManager.SetTextVariable("HAVE_INIT_SKILLS", "小人多有使用长矛，可在军中列阵厮杀，坚定不移，突击敌军。", false);
												}
											}
										}
									}
								}
							}
						}
					}
				}
				OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerTopSkill = playerTopSkill;
				return true;
			}, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_no_to_general", "op_player_enlist_ask_general_option", "close_window", "启将军，只是路过而已，鄙人这就离去。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_confirm_player_enroll_option_yes_00", "op_player_enlist_ask_general_option_yes", "op_general_confirm_player_enroll_option_yes_01", "{GENERAL_GIVE_OP_THOUGHT}", delegate()
			{
				KeyValuePair<SkillObject, int> playerTopSkill = OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerTopSkill;
				bool flag = playerTopSkill.Value < 50;
				if (flag)
				{
					MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "倒是不必过谦。方才司马已向我说明汝的背景。似乎在足下的乡里{PLAYER_HOME_SETTLEMENT}，汝还是颇有才能闻名的。", false);
					MBTextManager.SetTextVariable("PLAYER_HOME_SETTLEMENT", Hero.MainHero.HomeSettlement.EncyclopediaLinkWithName, false);
				}
				else
				{
					bool flag2 = playerTopSkill.Value >= 50 && playerTopSkill.Value < 100;
					if (flag2)
					{
						bool flag3 = playerTopSkill.Key == DefaultSkills.Athletics || playerTopSkill.Key == DefaultSkills.Scouting;
						if (flag3)
						{
							MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "原来如此，如果擅长山林奔走的话，这在我军斥候队伍中可是不可多得的人才啊。", false);
						}
						else
						{
							bool flag4 = playerTopSkill.Key == DefaultSkills.Riding;
							if (flag4)
							{
								MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "哦？阁下略懂骑术？恰好我军骑兵正需能人之助，你可迅速培训新兵，随我奋勇作战。", false);
							}
							else
							{
								bool flag5 = playerTopSkill.Key == DefaultSkills.Bow || playerTopSkill.Key == DefaultSkills.Crossbow;
								if (flag5)
								{
									MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "既然是习得弓弩之术，你在弓弩队中一定能有很大作为，助我军誓取胜利。", false);
								}
								else
								{
									bool flag6 = playerTopSkill.Key == DefaultSkills.Engineering;
									if (flag6)
									{
										MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "军队日常行军与攻城建寨当然是少不了匠人，足下能有这门手艺，确实可贵，攻城战中必有重用。", false);
									}
									else
									{
										bool flag7 = playerTopSkill.Key == DefaultSkills.Medicine;
										if (flag7)
										{
											MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "好，军阵厮杀，受伤染疾乃是常有之事，足下如果粗通医术的话，想必会为我军救护伤兵贡献许多力量。", false);
										}
										else
										{
											bool flag8 = playerTopSkill.Key == DefaultSkills.OneHanded || playerTopSkill.Key == DefaultSkills.TwoHanded;
											if (flag8)
											{
												MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "足下既然略懂剑术，那确实再好不过，能加入我军，在战场搏杀中必定能立下赫赫战功。", false);
											}
											else
											{
												bool flag9 = playerTopSkill.Key == DefaultSkills.Polearm;
												if (flag9)
												{
													MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "军阵搏杀，最终严整队形，听奉号令。足下既然参加过乡训，想必也能快速熟悉军旅生活，此为我军不可或缺之才。", false);
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						bool flag10 = playerTopSkill.Key == DefaultSkills.Athletics || playerTopSkill.Key == DefaultSkills.Scouting;
						if (flag10)
						{
							MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "哈哈！好！体力与灵活度上佳，看起来是斥候的好苗子。能独当一面，探查敌情，深入敌后斩将夺旗。", false);
						}
						else
						{
							bool flag11 = playerTopSkill.Key == DefaultSkills.Riding;
							if (flag11)
							{
								MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "原来如此，精通骑术吗？你可担任骑兵统领，带领精骑在战场上纵横驰骋，破敌无数。", false);
							}
							else
							{
								bool flag12 = playerTopSkill.Key == DefaultSkills.Bow || playerTopSkill.Key == DefaultSkills.Crossbow;
								if (flag12)
								{
									MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "军中确实稍缺弓弩手，你若能以神箭穿杨之技立功，必定技惊四座，震慑敌寇。", false);
								}
								else
								{
									bool flag13 = playerTopSkill.Key == DefaultSkills.Engineering;
									if (flag13)
									{
										MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "好！那么攻城建寨之事，有赖足下了！你将负责建设和防御工事，为我军攻城略地助一臂之力。", false);
									}
									else
									{
										bool flag14 = playerTopSkill.Key == DefaultSkills.Medicine;
										if (flag14)
										{
											MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "太好了，军中自然是欢迎像您这样医术高明之士的！有您在，必定能救护伤员，减少战损。", false);
										}
										else
										{
											bool flag15 = playerTopSkill.Key == DefaultSkills.OneHanded || playerTopSkill.Key == DefaultSkills.TwoHanded || playerTopSkill.Key == DefaultSkills.Polearm;
											if (flag15)
											{
												MBTextManager.SetTextVariable("GENERAL_GIVE_OP_THOUGHT", "哦？如此，我军阵前锋线，又得一助力矣！你将是我军斩将夺旗的利剑，势如破竹。", false);
											}
										}
									}
								}
							}
						}
					}
				}
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_general_confirm_player_enroll_option_yes_01", "op_general_confirm_player_enroll_option_yes_01", "op_player_consider_enroll_option", "本将欲任命汝为{PLAYER_INIT_OP}。不知足下愿意否？", delegate()
			{
				KeyValuePair<SkillObject, int> playerTopSkill = OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerTopSkill;
				bool flag = playerTopSkill.Value < 50;
				int num;
				if (flag)
				{
					num = Clan.PlayerClan.Tier + 2;
				}
				else
				{
					int value = playerTopSkill.Value;
					bool flag2 = value >= 50 && value < 100;
					if (flag2)
					{
						num = Clan.PlayerClan.Tier + 2 + 1;
					}
					else
					{
						num = Clan.PlayerClan.Tier + 2 + 2;
					}
				}
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign tkcampaign = TKCampaign.Current;
				OfficialPosition officialPosition;
				if (tkcampaign == null)
				{
					officialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(heroObject.Clan.Kingdom.Leader) : null);
				}
				OfficialPosition officialPosition2 = officialPosition;
				long num2 = (long)num;
				uint? num3 = (officialPosition2 != null) ? new uint?(officialPosition2.Level) : null;
				long? num4 = (num3 != null) ? new long?((long)((ulong)num3.GetValueOrDefault())) : null;
				num = (int)((num2 > num4.GetValueOrDefault() & num4 != null) ? (officialPosition2.Level - 1U) : ((uint)num));
				TKCampaign tkcampaign2 = TKCampaign.Current;
				OfficialPosition officialPosition3;
				if (tkcampaign2 == null)
				{
					officialPosition3 = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem2 = tkcampaign2.OfficialPositionSystem;
					officialPosition3 = ((officialPositionSystem2 != null) ? officialPositionSystem2.GetRandomMilitaryOpAtLevel(heroObject.Clan.Kingdom, Hero.MainHero, (uint)num) : null);
				}
				OfficialPosition officialPosition4 = officialPosition3;
				MBTextManager.SetTextVariable("PLAYER_INIT_OP", (officialPosition4 != null) ? officialPosition4.Name : null, false);
				OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedInitMilitaryOP = officialPosition4;
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_yes_to_general_option", "op_player_consider_enroll_option", "op_general_confirm_player_enroll_option_yes_02", "多谢将军抬爱！属下定当竭尽所能！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_confirm_player_enroll_option_yes_02", "op_general_confirm_player_enroll_option_yes_02", "op_player_confirm_general_enroll_yes", "好！军需官！速速将适合这位壮士的甲胄呈上！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_confirm_general_enroll_yes", "op_player_confirm_general_enroll_yes", "op_player_receive_general_give_armor_set", "多谢将军！（接过甲胄）", null, delegate()
			{
				this.TkEndMercenaryService();
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign tkcampaign = TKCampaign.Current;
				if (tkcampaign != null)
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					if (officialPositionSystem != null)
					{
						officialPositionSystem.HeroJoinForceWithInitialMilitaryOp(Hero.MainHero, heroObject, heroObject.Clan.Kingdom.Name.ToString(), OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedInitMilitaryOP, 0);
					}
				}
				this.HasOfficial = true;
				Clan clan = Hero.MainHero.Clan;
				TKCampaign tkcampaign2 = TKCampaign.Current;
				Kingdom kingdom;
				if (tkcampaign2 == null)
				{
					kingdom = null;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign2.PlayerCampSystem;
					if (playerCampSystem == null)
					{
						kingdom = null;
					}
					else
					{
						PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
						if (currentEncounteredParty == null)
						{
							kingdom = null;
						}
						else
						{
							Hero leaderHero = currentEncounteredParty.LeaderHero;
							if (leaderHero == null)
							{
								kingdom = null;
							}
							else
							{
								Clan clan2 = leaderHero.Clan;
								kingdom = ((clan2 != null) ? clan2.Kingdom : null);
							}
						}
					}
				}
				ChangeKingdomAction.ApplyByJoinToKingdom(clan, kingdom, true);
				KeyValuePair<SkillObject, int> playerTopSkill = OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerTopSkill;
				int num = 2;
				bool flag = playerTopSkill.Value < 50;
				ItemRoster enrollOrPromoteWeaponsArmorSet;
				if (flag)
				{
					enrollOrPromoteWeaponsArmorSet = JunXuGuanHelper.GetEnrollOrPromoteWeaponsArmorSet(num, heroObject.Culture, heroObject.Clan.Kingdom, playerTopSkill.Key);
				}
				else
				{
					bool flag2 = playerTopSkill.Value >= 50 && playerTopSkill.Value < 100;
					if (flag2)
					{
						enrollOrPromoteWeaponsArmorSet = JunXuGuanHelper.GetEnrollOrPromoteWeaponsArmorSet(num + 1, heroObject.Culture, heroObject.Clan.Kingdom, playerTopSkill.Key);
					}
					else
					{
						enrollOrPromoteWeaponsArmorSet = JunXuGuanHelper.GetEnrollOrPromoteWeaponsArmorSet(num + 2, heroObject.Culture, heroObject.Clan.Kingdom, playerTopSkill.Key);
					}
				}
				InventoryManager.OpenScreenAsReceiveItems(enrollOrPromoteWeaponsArmorSet, new TextObject("领取甲胄", null), null);
				TKCampaign tkcampaign3 = TKCampaign.Current;
				if (tkcampaign3 != null)
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign3.PlayerCampSystem;
					if (playerCampSystem2 != null)
					{
						playerCampSystem2.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_TO_CLAIM_ENROLL_WEAPONS_ARMORS);
					}
				}
				TKCampaign tkcampaign4 = TKCampaign.Current;
				if (tkcampaign4 != null)
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem3 = tkcampaign4.PlayerCampSystem;
					if (playerCampSystem3 != null)
					{
						playerCampSystem3.FlagPlayerWith(EnrollPartyConstants.PLAYER_TO_GET_INTRODUCE_FROM_JUNXUGUAN);
					}
				}
			}, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_complete_player_enroll", "op_player_receive_general_give_armor_set", "op_general_complete_player_enroll", "很好！你可先随军需官下去安顿下来，之后随军听令。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_complete_enroll_with_general", "op_general_complete_player_enroll", "close_window", "属下告退。", null, delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				if (tkcampaign != null)
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					if (playerCampSystem != null)
					{
						TKCampaign tkcampaign2 = TKCampaign.Current;
						PartyBase newEnrollParty;
						if (tkcampaign2 == null)
						{
							newEnrollParty = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign2.PlayerCampSystem;
							newEnrollParty = ((playerCampSystem2 != null) ? playerCampSystem2.CurrentEncounteredParty : null);
						}
						playerCampSystem.PlayerChangeEnrolledParty(newEnrollParty, true);
					}
				}
				TKCampaign tkcampaign3 = TKCampaign.Current;
				if (tkcampaign3 != null)
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem3 = tkcampaign3.PlayerCampSystem;
					if (playerCampSystem3 != null)
					{
						playerCampSystem3.FlagPlayerWith(EnrollPartyConstants.PLAYER_COMPLETE_ENROLL);
					}
				}
				this.ResetPlayerEnrollSession();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_no_to_general_option", "op_player_consider_enroll_option", "close_window", "鄙人思前想后，目下学艺不精，不敢有所拖累。今日暂且拜别。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_start", "lord_introduction", "op_new_enroll_jiazu_level_2_npc_greeting", "{ENROLL_GREETING}", delegate()
			{
				bool flag = Clan.PlayerClan.Tier != 2;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsMediumLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero mainHero = Hero.MainHero;
							bool flag4 = mainHero.Spouse == oneToOneConversationCharacter.HeroObject;
							if (flag4)
							{
								result = false;
							}
							else
							{
								bool flag5 = HistoryKingdomsBehavior.SupportHan && oneToOneConversationCharacter.HeroObject.Clan.Kingdom.StringId != "liuxie";
								if (flag5)
								{
									result = false;
								}
								else
								{
									Hero heroObject = oneToOneConversationCharacter.HeroObject;
									bool flag6 = !heroObject.IsClanLeader;
									if (flag6)
									{
										TextObject textObject = new TextObject("原来是{Player_HomeSettlement}一地的名士{Player_Name}！幸会！\n\n吾乃是{FORCE_LEADER_NAME_WITH_OP}帐下，{GENERAL_NAME_WITH_OP}。", null);
										textObject.SetTextVariable("Player_HomeSettlement", Hero.MainHero.HomeSettlement.EncyclopediaLinkWithName);
										textObject.SetTextVariable("Player_Name", Hero.MainHero.EncyclopediaLinkWithName);
										textObject.SetTextVariable("FORCE_LEADER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Leader));
										textObject.SetTextVariable("GENERAL_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject));
										MBTextManager.SetTextVariable("ENROLL_GREETING", textObject.ToString(), false);
										result = true;
									}
									else
									{
										result = false;
									}
								}
							}
						}
					}
				}
				return result;
			}, null, 201, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_npc_greeting", "op_new_enroll_jiazu_level_2_npc_greeting", "hero_main_options", "未知阁下今日军中到访，有何见教？", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_2_player_00", "hero_main_options", "op_new_enroll_jiazu_level_2_general_00", "今日前来，特为投靠尔。", delegate()
			{
				bool flag = Clan.PlayerClan.Tier != 2;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsMediumLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
							bool flag4 = !heroObject.IsClanLeader;
							result = flag4;
						}
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_general_00", "op_new_enroll_jiazu_level_2_general_00", "op_new_enroll_jiazu_level_2_general_01", "先生愿意襄助我军，则我军又得一大臂助矣！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_general_01", "op_new_enroll_jiazu_level_2_general_01", "op_new_enroll_jiazu_level_2_general_02", "只是在下虽忝为{GENERAL_M_OP}，然则不过{LEADER_GENERAL}下辖部将而已，才浅德薄，不敢以先生为幕僚。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				string text = "GENERAL_M_OP";
				TKCampaign tkcampaign = TKCampaign.Current;
				TextObject textObject;
				if (tkcampaign == null)
				{
					textObject = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					textObject = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(heroObject).Name : null);
				}
				MBTextManager.SetTextVariable(text, textObject, false);
				MBTextManager.SetTextVariable("LEADER_GENERAL", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Leader), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_general_02", "op_new_enroll_jiazu_level_2_general_02", "op_new_enroll_jiazu_level_2_player_01", "如若先生意欲出山，或可至{LEADER_GENERAL_M_OP}门下拜访。{LEADER_GENERAL_Xing_Only}将军定然看重！", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				MBTextManager.SetTextVariable("LEADER_GENERAL_M_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Leader), false);
				MBTextManager.SetTextVariable("LEADER_GENERAL_Xing_Only", heroObject.Clan.Leader.FirstName, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_2_player_01", "op_new_enroll_jiazu_level_2_player_01", "hero_leave", "多谢{GENERAL_Xing_Only}将军指路。那么，我这就动身去往{LEADER_GENERAL_Xing_Only}将军处。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				MBTextManager.SetTextVariable("GENERAL_Xing_Only", heroObject.FirstName, false);
				MBTextManager.SetTextVariable("LEADER_GENERAL_Xing_Only", heroObject.Clan.Leader.FirstName, false);
				return true;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_clanLeader_welcome", "lord_introduction", "op_new_enroll_jiazu_level_2_player_00", "{ENROLL_GREETING}", delegate()
			{
				bool flag = Clan.PlayerClan.Tier != 2;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsMediumLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero mainHero = Hero.MainHero;
							bool flag4 = mainHero.Spouse == oneToOneConversationCharacter.HeroObject;
							if (flag4)
							{
								result = false;
							}
							else
							{
								bool flag5 = HistoryKingdomsBehavior.SupportHan && oneToOneConversationCharacter.HeroObject.Clan.Kingdom.StringId != "liuxie";
								if (flag5)
								{
									result = false;
								}
								else
								{
									Hero heroObject = oneToOneConversationCharacter.HeroObject;
									bool isClanLeader = heroObject.IsClanLeader;
									if (isClanLeader)
									{
										TextObject textObject = new TextObject("吾乃{ClanLeader_SelfIntro}。\n\n阁下莫非是{Player_HomeSettlement}一地的名士{Player_Name}？", null);
										TKCampaign tkcampaign = TKCampaign.Current;
										OfficialPosition officialPosition;
										if (tkcampaign == null)
										{
											officialPosition = null;
										}
										else
										{
											OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
											officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(heroObject) : null);
										}
										OfficialPosition officialPosition2 = officialPosition;
										MBTextManager.SetTextVariable("ClanLeader_SelfIntro", officialPosition2.Name.ToString() + heroObject.Name.ToString(), false);
										MBTextManager.SetTextVariable("Player_HomeSettlement", Hero.MainHero.HomeSettlement.EncyclopediaLinkWithName, false);
										MBTextManager.SetTextVariable("Player_Name", Hero.MainHero.EncyclopediaLinkWithName, false);
										MBTextManager.SetTextVariable("ENROLL_GREETING", textObject.ToString(), false);
										result = true;
									}
									else
									{
										result = false;
									}
								}
							}
						}
					}
				}
				return result;
			}, null, 100, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_2_player_10", "op_new_enroll_jiazu_level_2_player_00", "op_new_enroll_jiazu_level_2_general_10", "正是。见过{LEADER_GENERAL_Xing_Only}将军", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool isClanLeader = heroObject.IsClanLeader;
				bool result;
				if (isClanLeader)
				{
					MBTextManager.SetTextVariable("LEADER_GENERAL_Xing_Only", heroObject.FirstName, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_general_10", "op_new_enroll_jiazu_level_2_general_10", "hero_main_options", "幸会！不知阁下今日前来，有何要事？", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_2_player_10", "hero_main_options", "op_new_enroll_jiazu_level_2_general_11", "在下今日特为投靠将军而来！", delegate()
			{
				bool flag = Clan.PlayerClan.Tier != 2;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsMediumLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero mainHero = Hero.MainHero;
							Hero heroObject = oneToOneConversationCharacter.HeroObject;
							bool flag4 = mainHero.Spouse == heroObject;
							if (flag4)
							{
								result = false;
							}
							else
							{
								bool flag5 = HistoryKingdomsBehavior.SupportHan && heroObject.Clan.Kingdom.StringId != "liuxie";
								if (flag5)
								{
									result = false;
								}
								else
								{
									bool isClanLeader = heroObject.IsClanLeader;
									result = isClanLeader;
								}
							}
						}
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_general_11", "op_new_enroll_jiazu_level_2_general_11", "op_new_enroll_jiazu_level_2_general_12", "哦？如此，则我等又获一大臂助矣！！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_general_12", "op_new_enroll_jiazu_level_2_general_12", "op_new_enroll_jiazu_level_2_general_13", "幸甚...幸甚！！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_general_13", "op_new_enroll_jiazu_level_2_general_13", "op_new_enroll_jiazu_level_2_player_11_op_options", "不知{PLAYER_NAME}你有何志向？如今我等所部，尚有这几个军中职务尚待补缺：", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				uint num = TKCampaign.Current.OfficialPositionSystem.GetHighestSoldierOpLevel();
				uint num2 = TKCampaign.Current.OfficialPositionSystem.GetLowestXiaoWeiOPLevel();
				TKCampaign tkcampaign = TKCampaign.Current;
				OfficialPosition officialPosition;
				if (tkcampaign == null)
				{
					officialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(heroObject.Clan.Kingdom.Leader) : null);
				}
				OfficialPosition officialPosition2 = officialPosition;
				uint num3 = num;
				uint? num4 = (officialPosition2 != null) ? new uint?(officialPosition2.Level) : null;
				num = ((num3 > num4.GetValueOrDefault() & num4 != null) ? (officialPosition2.Level - 1U) : num);
				uint num5 = num2;
				num4 = ((officialPosition2 != null) ? new uint?(officialPosition2.Level) : null);
				num2 = ((num5 > num4.GetValueOrDefault() & num4 != null) ? (officialPosition2.Level - 1U) : num2);
				List<OfficialPosition> list = new List<OfficialPosition>();
				TKCampaign tkcampaign2 = TKCampaign.Current;
				OfficialPosition officialPosition3;
				if (tkcampaign2 == null)
				{
					officialPosition3 = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem2 = tkcampaign2.OfficialPositionSystem;
					officialPosition3 = ((officialPositionSystem2 != null) ? officialPositionSystem2.GetRandomMilitaryOpAtLevel(heroObject.Clan.Kingdom, Hero.MainHero, num) : null);
				}
				OfficialPosition officialPosition4 = officialPosition3;
				bool flag = officialPosition4 != null;
				if (flag)
				{
					list.Add(officialPosition4);
				}
				TKCampaign tkcampaign3 = TKCampaign.Current;
				OfficialPosition officialPosition5;
				if (tkcampaign3 == null)
				{
					officialPosition5 = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem3 = tkcampaign3.OfficialPositionSystem;
					officialPosition5 = ((officialPositionSystem3 != null) ? officialPositionSystem3.GetRandomMilitaryOpAtLevel(heroObject.Clan.Kingdom, Hero.MainHero, num - 1U) : null);
				}
				officialPosition4 = officialPosition5;
				bool flag2 = officialPosition4 != null;
				if (flag2)
				{
					list.Add(officialPosition4);
				}
				TKCampaign tkcampaign4 = TKCampaign.Current;
				officialPosition4 = ((tkcampaign4 != null) ? tkcampaign4.OfficialPositionSystem.GetRandomMilitaryOpAtLevel(heroObject.Clan.Kingdom, Hero.MainHero, num2) : null);
				bool flag3 = officialPosition4 != null;
				if (flag3)
				{
					list.Add(officialPosition4);
				}
				TKCampaign tkcampaign5 = TKCampaign.Current;
				OfficialPosition officialPosition6;
				if (tkcampaign5 == null)
				{
					officialPosition6 = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem4 = tkcampaign5.OfficialPositionSystem;
					if (officialPositionSystem4 == null)
					{
						officialPosition6 = null;
					}
					else
					{
						Kingdom kingdom = heroObject.Clan.Kingdom;
						Hero mainHero = Hero.MainHero;
						uint num6 = num2 + 1U;
						num4 = ((officialPosition2 != null) ? new uint?(officialPosition2.Level) : null);
						officialPosition6 = officialPositionSystem4.GetRandomMilitaryOpAtLevel(kingdom, mainHero, (num6 > num4.GetValueOrDefault() & num4 != null) ? (officialPosition2.Level - 1U) : (num2 + 1U));
					}
				}
				officialPosition4 = officialPosition6;
				bool flag4 = officialPosition4 != null;
				if (flag4)
				{
					list.Add(officialPosition4);
				}
				bool flag5 = list.Count > 0;
				bool result;
				if (flag5)
				{
					ConversationSentence.SetObjectsToRepeatOver(list, list.Count);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_new_enroll_jiazu_level_2_player_11_op_options", "op_new_enroll_jiazu_level_2_player_11_op_options", "op_new_enroll_jiazu_level_2_general_14", "{AVAILABLE_OP}", "{=5z4hEq68}I am thinking of a different workshop.", "workshop_buy_3", delegate()
			{
				OfficialPosition officialPosition = ConversationSentence.CurrentProcessedRepeatObject as OfficialPosition;
				bool flag = officialPosition != null;
				bool result;
				if (flag)
				{
					ConversationSentence.SelectedRepeatLine.SetTextVariable("AVAILABLE_OP", officialPosition.Name);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				OfficialPosition officialPosition = ConversationSentence.SelectedRepeatObject as OfficialPosition;
				bool flag = officialPosition != null;
				if (flag)
				{
					ILogger instance = TKLog.Instance;
					string str = "你选择了这个官位：";
					TextObject name = officialPosition.Name;
					instance.Debug(str + ((name != null) ? name.ToString() : null));
					TKCampaign tkcampaign = TKCampaign.Current;
					if (tkcampaign != null)
					{
						OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
						if (officialPositionSystem != null)
						{
							Hero mainHero = Hero.MainHero;
							TKCampaign tkcampaign2 = TKCampaign.Current;
							Hero governedByHero;
							if (tkcampaign2 == null)
							{
								governedByHero = null;
							}
							else
							{
								OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign2.PlayerCampSystem;
								if (playerCampSystem == null)
								{
									governedByHero = null;
								}
								else
								{
									PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
									governedByHero = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero : null);
								}
							}
							TKCampaign tkcampaign3 = TKCampaign.Current;
							string forceName;
							if (tkcampaign3 == null)
							{
								forceName = null;
							}
							else
							{
								OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign3.PlayerCampSystem;
								if (playerCampSystem2 == null)
								{
									forceName = null;
								}
								else
								{
									PartyBase currentEncounteredParty2 = playerCampSystem2.CurrentEncounteredParty;
									if (currentEncounteredParty2 == null)
									{
										forceName = null;
									}
									else
									{
										Hero leaderHero = currentEncounteredParty2.LeaderHero;
										if (leaderHero == null)
										{
											forceName = null;
										}
										else
										{
											Clan clan = leaderHero.Clan;
											if (clan == null)
											{
												forceName = null;
											}
											else
											{
												Kingdom kingdom = clan.Kingdom;
												if (kingdom == null)
												{
													forceName = null;
												}
												else
												{
													TextObject name2 = kingdom.Name;
													forceName = ((name2 != null) ? name2.ToString() : null);
												}
											}
										}
									}
								}
							}
							officialPositionSystem.HeroJoinForceWithInitialMilitaryOp(mainHero, governedByHero, forceName, officialPosition, 0);
						}
					}
					TKCampaign tkcampaign4 = TKCampaign.Current;
					if (tkcampaign4 != null)
					{
						OfficialPositionMilitaryBehavior military = tkcampaign4.Military;
						if (military != null)
						{
							military.UpdateHeroMilitaryOfficialPositionRecord(Hero.MainHero, heroObject.Clan.Kingdom, officialPosition);
						}
					}
					Hero mainHero2 = Hero.MainHero;
					TKCampaign tkcampaign5 = TKCampaign.Current;
					PartyBase partyBase;
					if (tkcampaign5 == null)
					{
						partyBase = null;
					}
					else
					{
						OfficialPositionEnrollPartyBehavior playerCampSystem3 = tkcampaign5.PlayerCampSystem;
						partyBase = ((playerCampSystem3 != null) ? playerCampSystem3.CurrentEncounteredParty : null);
					}
					GiveGoldAction.ApplyForCharacterToParty(mainHero2, partyBase, officialPosition.DailyWage, false);
				}
			}, 100, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_2_general_14", "op_new_enroll_jiazu_level_2_general_14", "op_new_enroll_jiazu_level_2_player_12", "甚善！我麾下的诸多将领皆盼望与君共事。愿你助我一臂之力，共创霸业。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_2_player_12", "op_new_enroll_jiazu_level_2_player_12", "close_window", "（抱拳）我会竭尽所能，不负厚望。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_done_on_consequence), 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_start", "lord_introduction", "op_new_enroll_jiazu_level_3_npc_greeting", "{ENROLL_GREETING}", delegate()
			{
				bool flag = Clan.PlayerClan.Tier <= 2;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsHighLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero mainHero = Hero.MainHero;
							Hero heroObject = oneToOneConversationCharacter.HeroObject;
							bool flag4 = mainHero.Spouse == heroObject;
							if (flag4)
							{
								result = false;
							}
							else
							{
								bool flag5 = HistoryKingdomsBehavior.SupportHan && heroObject.Clan.Kingdom.StringId != "liuxie";
								if (flag5)
								{
									result = false;
								}
								else
								{
									bool flag6 = !heroObject.IsKingdomLeader;
									if (flag6)
									{
										TextObject textObject = new TextObject("原来是闻名遐迩的{PLAYER_NAME}先生。幸會！幸会！\n\n在下是{FORCE_LEADER_NAME_WITH_OP}帐下，{GENERAL_NAME_WITH_OP}。", null);
										textObject.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName);
										bool flag7 = !heroObject.IsClanLeader;
										if (flag7)
										{
											textObject.SetTextVariable("FORCE_LEADER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Leader));
											textObject.SetTextVariable("GENERAL_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject));
										}
										else
										{
											textObject.SetTextVariable("FORCE_LEADER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Kingdom.Leader));
											textObject.SetTextVariable("GENERAL_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject));
										}
										MBTextManager.SetTextVariable("ENROLL_GREETING", textObject.ToString(), false);
										result = true;
									}
									else
									{
										result = false;
									}
								}
							}
						}
					}
				}
				return result;
			}, null, 201, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_npc_greeting", "op_new_enroll_jiazu_level_3_npc_greeting", "hero_main_options", "不知先生今日造访，所为何事？", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_3_player_01", "hero_main_options", "op_new_enroll_jiazu_level_3_general_01", "今日前来，正欲投效{FORCE_LEADER_NAME}将军，只是不知将军现在何处，故而前来一问。", delegate()
			{
				bool flag = Clan.PlayerClan.Tier <= 2;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsHighLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero heroObject = oneToOneConversationCharacter.HeroObject;
							bool flag4 = !heroObject.IsKingdomLeader;
							if (flag4)
							{
								MBTextManager.SetTextVariable("FORCE_LEADER_NAME", heroObject.Clan.Kingdom.Leader.EncyclopediaLinkWithName, false);
								result = true;
							}
							else
							{
								result = false;
							}
						}
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_general_01", "op_new_enroll_jiazu_level_3_general_01", "op_new_enroll_jiazu_level_3_player_02", "原来如此！能有{PLAYER_NAME}先生这样的贤士前来投奔，想必主公必然大悦！就我所了解的，主公目下应当正率队周旋于{LEADER_CURRENT_LOCATION}一带，先生可前去拜访。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
				MBTextManager.SetTextVariable("LEADER_CURRENT_LOCATION", heroObject.Clan.Kingdom.Leader.LastKnownClosestSettlement.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_3_player_02", "op_new_enroll_jiazu_level_3_player_02", "hero_leave", "多谢指路。那么，我这就动身去往{LEADER_GENERAL_Xing_Only}将军处。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				MBTextManager.SetTextVariable("LEADER_GENERAL_Xing_Only", heroObject.Clan.Kingdom.Leader.FirstName, false);
				return true;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_kingdomLeader_welcome", "lord_introduction", "op_new_enroll_jiazu_level_3_player", "{ENROLL_GREETING}", delegate()
			{
				bool flag = Clan.PlayerClan.Tier <= 2;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsHighLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero mainHero = Hero.MainHero;
							Hero heroObject = oneToOneConversationCharacter.HeroObject;
							bool flag4 = mainHero.Spouse == heroObject;
							if (flag4)
							{
								result = false;
							}
							else
							{
								bool flag5 = HistoryKingdomsBehavior.SupportHan && heroObject.Clan.Kingdom.StringId != "liuxie";
								if (flag5)
								{
									result = false;
								}
								else
								{
									bool isKingdomLeader = heroObject.IsKingdomLeader;
									if (isKingdomLeader)
									{
										TextObject textObject = new TextObject("吾乃{ClanLeader_SelfIntro}。\n\n這不是名士{PLAYER_NAME}先生嗎？今日前来，所为何事呀？", null);
										TKCampaign tkcampaign = TKCampaign.Current;
										OfficialPosition officialPosition;
										if (tkcampaign == null)
										{
											officialPosition = null;
										}
										else
										{
											OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
											officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(heroObject) : null);
										}
										OfficialPosition officialPosition2 = officialPosition;
										MBTextManager.SetTextVariable("ClanLeader_SelfIntro", ((officialPosition2 != null) ? officialPosition2.Name.ToString() : null) + heroObject.Name.ToString(), false);
										MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
										MBTextManager.SetTextVariable("ENROLL_GREETING", textObject.ToString(), false);
										result = true;
									}
									else
									{
										result = false;
									}
								}
							}
						}
					}
				}
				return result;
			}, null, 100, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_3_player_10", "op_new_enroll_jiazu_level_3_player", "op_new_enroll_jiazu_level_3_player_111", "（抱拳致意）见过{FORCE_LEADER_OP}", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool isKingdomLeader = heroObject.IsKingdomLeader;
				bool result;
				if (isKingdomLeader)
				{
					string text = "FORCE_LEADER_OP";
					TKCampaign tkcampaign = TKCampaign.Current;
					TextObject textObject;
					if (tkcampaign == null)
					{
						textObject = null;
					}
					else
					{
						OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
						textObject = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(heroObject).Name : null);
					}
					MBTextManager.SetTextVariable(text, textObject, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_player_111", "op_new_enroll_jiazu_level_3_player_111", "op_new_enroll_jiazu_level_3_player_112", "哈哈！先生不必多礼。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_player_112", "op_new_enroll_jiazu_level_3_player_112", "hero_main_options", "未知先生今日拜访，有何见教啊？", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_3_player_11", "hero_main_options", "op_new_enroll_jiazu_level_3_general_11", "特来投奔麾下，愿效犬马之劳！", delegate()
			{
				bool flag = Clan.PlayerClan.Tier <= 2;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.EnrollPartyIntroType != EnrollPartyIntro.BeginAsHighLevelMilitary;
					if (flag2)
					{
						result = false;
					}
					else
					{
						CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
						bool flag3 = !oneToOneConversationCharacter.IsHero;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero heroObject = oneToOneConversationCharacter.HeroObject;
							bool isKingdomLeader = heroObject.IsKingdomLeader;
							result = isKingdomLeader;
						}
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_general_11", "op_new_enroll_jiazu_level_3_general_11", "op_new_enroll_jiazu_level_3_general_12", "... ...", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_general_12", "op_new_enroll_jiazu_level_3_general_12", "op_new_enroll_jiazu_level_3_general_13", "哎呀呀！这可是天大的喜事啊！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_general_13", "op_new_enroll_jiazu_level_3_general_13", "op_new_enroll_jiazu_level_3_player_12", "得蒙先生相助，我可高枕无忧矣！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_3_player_12", "op_new_enroll_jiazu_level_3_player_12", "op_new_enroll_jiazu_level_3_general_14", "承蒙主公青眼，属下定然竭尽全力，辅佐大业！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_general_14", "op_new_enroll_jiazu_level_3_general_14", "op_new_enroll_jiazu_level_3_general_15", "好...好。好！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_general_15", "op_new_enroll_jiazu_level_3_general_15", "op_new_enroll_jiazu_level_3_player_13", "{PLAYER_NAME}先生，我封你为{PLAYER_NEW_OP}，赐钱{ENROLL_REWARD}！", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				uint lowestGeneralOpLevel = TKCampaign.Current.OfficialPositionSystem.GetLowestGeneralOpLevel();
				int num = Clan.PlayerClan.Tier - 3;
				uint num2 = lowestGeneralOpLevel + (uint)num;
				TKCampaign tkcampaign = TKCampaign.Current;
				OfficialPosition officialPosition;
				if (tkcampaign == null)
				{
					officialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(heroObject.Clan.Kingdom.Leader) : null);
				}
				OfficialPosition officialPosition2 = officialPosition;
				uint num3 = num2;
				uint? num4 = (officialPosition2 != null) ? new uint?(officialPosition2.Level) : null;
				num2 = ((num3 > num4.GetValueOrDefault() & num4 != null) ? (officialPosition2.Level - 1U) : num2);
				TKCampaign tkcampaign2 = TKCampaign.Current;
				OfficialPosition officialPosition3;
				if (tkcampaign2 == null)
				{
					officialPosition3 = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem2 = tkcampaign2.OfficialPositionSystem;
					officialPosition3 = ((officialPositionSystem2 != null) ? officialPositionSystem2.GetRandomMilitaryOpAtLevel(heroObject.Clan.Kingdom, Hero.MainHero, num2) : null);
				}
				OfficialPosition officialPosition4 = officialPosition3;
				bool flag = officialPosition4 != null;
				bool result;
				if (flag)
				{
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedInitMilitaryOP = officialPosition4;
					MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
					MBTextManager.SetTextVariable("PLAYER_NEW_OP", officialPosition4.Name, false);
					MBTextManager.SetTextVariable("ENROLL_REWARD", (officialPosition4.Level * 1500U).ToString() + "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">", false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_3_player_13", "op_new_enroll_jiazu_level_3_player_13", "op_new_enroll_jiazu_level_3_general_16", "谢主公！", null, delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign tkcampaign = TKCampaign.Current;
				if (tkcampaign != null)
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					if (officialPositionSystem != null)
					{
						Hero mainHero = Hero.MainHero;
						TKCampaign tkcampaign2 = TKCampaign.Current;
						Hero governedByHero;
						if (tkcampaign2 == null)
						{
							governedByHero = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign2.PlayerCampSystem;
							if (playerCampSystem == null)
							{
								governedByHero = null;
							}
							else
							{
								PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
								governedByHero = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero : null);
							}
						}
						TKCampaign tkcampaign3 = TKCampaign.Current;
						string forceName;
						if (tkcampaign3 == null)
						{
							forceName = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign3.PlayerCampSystem;
							if (playerCampSystem2 == null)
							{
								forceName = null;
							}
							else
							{
								PartyBase currentEncounteredParty2 = playerCampSystem2.CurrentEncounteredParty;
								if (currentEncounteredParty2 == null)
								{
									forceName = null;
								}
								else
								{
									Hero leaderHero = currentEncounteredParty2.LeaderHero;
									if (leaderHero == null)
									{
										forceName = null;
									}
									else
									{
										Clan clan = leaderHero.Clan;
										if (clan == null)
										{
											forceName = null;
										}
										else
										{
											Kingdom kingdom = clan.Kingdom;
											if (kingdom == null)
											{
												forceName = null;
											}
											else
											{
												TextObject name = kingdom.Name;
												forceName = ((name != null) ? name.ToString() : null);
											}
										}
									}
								}
							}
						}
						officialPositionSystem.HeroJoinForceWithInitialMilitaryOp(mainHero, governedByHero, forceName, OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedInitMilitaryOP, 0);
					}
				}
				TKCampaign tkcampaign4 = TKCampaign.Current;
				if (tkcampaign4 != null)
				{
					tkcampaign4.Military.UpdateHeroMilitaryOfficialPositionRecord(Hero.MainHero, heroObject.Clan.Kingdom, OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedInitMilitaryOP);
				}
				GiveGoldAction.ApplyForPartyToCharacter(null, Hero.MainHero, (int)(OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedInitMilitaryOP.Level * 1500U), false);
			}, 200, null, null);
			campaignGameStarter.AddDialogLine("op_new_enroll_jiazu_level_3_general_16", "op_new_enroll_jiazu_level_3_general_16", "op_new_enroll_jiazu_level_3_player_14", "不必多礼！望先生好生休息，日后随我戕伐乱贼，定鼎天下！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_new_enroll_jiazu_level_3_player_14", "op_new_enroll_jiazu_level_3_player_14", "close_window", "（抱拳）是！属下告退。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_done_on_consequence), 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_enlist_yes_re_enroll", "op_player_enlist_ask_option", "op_player_re_enroll_ask_option_yes", "{=xxxxx}某在此之前，曾在{PLAYER_PREV_GENERAL}所部擔任{PREV_OP}，只是前次因為一些緣由請辭而去。此番意圖重新為我軍效力，不知軍中職務一事，可否妥善安排？", delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					flag = (((playerCampSystem != null) ? new PlayerEnrollPartyType?(playerCampSystem.PlayerEnrollPartyType) : null).GetValueOrDefault() == PlayerEnrollPartyType.ReEnrollToForceWithLowLevelOP);
				}
				bool flag2 = flag;
				bool result;
				if (flag2)
				{
					TKCampaign tkcampaign2 = TKCampaign.Current;
					HeroOfficialPosition heroOfficialPosition;
					if (tkcampaign2 == null)
					{
						heroOfficialPosition = null;
					}
					else
					{
						OfficialPositionCoreBehavior officialPositionSystem = tkcampaign2.OfficialPositionSystem;
						if (officialPositionSystem == null)
						{
							heroOfficialPosition = null;
						}
						else
						{
							Hero mainHero = Hero.MainHero;
							TKCampaign tkcampaign3 = TKCampaign.Current;
							string forceName;
							if (tkcampaign3 == null)
							{
								forceName = null;
							}
							else
							{
								OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign3.PlayerCampSystem;
								if (playerCampSystem2 == null)
								{
									forceName = null;
								}
								else
								{
									PartyBase currentEncounteredParty = playerCampSystem2.CurrentEncounteredParty;
									if (currentEncounteredParty == null)
									{
										forceName = null;
									}
									else
									{
										Hero leaderHero = currentEncounteredParty.LeaderHero;
										if (leaderHero == null)
										{
											forceName = null;
										}
										else
										{
											Clan clan = leaderHero.Clan;
											if (clan == null)
											{
												forceName = null;
											}
											else
											{
												Kingdom kingdom = clan.Kingdom;
												if (kingdom == null)
												{
													forceName = null;
												}
												else
												{
													TextObject name = kingdom.Name;
													forceName = ((name != null) ? name.ToString() : null);
												}
											}
										}
									}
								}
							}
							heroOfficialPosition = officialPositionSystem.GetHeroOfficialPositionInForce(mainHero, forceName);
						}
					}
					HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
					OfficialPosition officialPosition = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null;
					MBTextManager.SetTextVariable("PREV_OP", (officialPosition != null) ? officialPosition.Name : null, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junsima_offer_player_re_enroll_op_option", "op_player_re_enroll_ask_option_yes", "op_junsima_offer_player_re_enroll_op_option", "原來如此。既然此前在我軍中有過作戰經歷，此番重新為我軍效力，軍中職務一事自然有區別對待。只是一來恐汝久疏戰陣，二來畢竟當初請辭離去，權衡下來，我認為也只有這幾個軍中職務適合汝，如何？", delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				HeroOfficialPosition heroOfficialPosition;
				if (tkcampaign == null)
				{
					heroOfficialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					Hero mainHero = Hero.MainHero;
					TKCampaign tkcampaign2 = TKCampaign.Current;
					string forceName;
					if (tkcampaign2 == null)
					{
						forceName = null;
					}
					else
					{
						OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign2.PlayerCampSystem;
						if (playerCampSystem == null)
						{
							forceName = null;
						}
						else
						{
							PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
							forceName = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero.Clan.Kingdom.Name.ToString() : null);
						}
					}
					heroOfficialPosition = officialPositionSystem.GetHeroOfficialPositionInForce(mainHero, forceName);
				}
				HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
				OfficialPosition currentOfficialPosition = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null;
				TKCampaign tkcampaign3 = TKCampaign.Current;
				List<OfficialPosition> list = (tkcampaign3 != null) ? tkcampaign3.OfficialPositionSystem.GetLowerLevelMilitaryOPsWithDiffRange(currentOfficialPosition, true, true, false, false, 1U, 2U) : null;
				bool flag = list != null && list.Count <= 0;
				if (flag)
				{
					List<OfficialPosition> list2 = list;
					TKCampaign tkcampaign4 = TKCampaign.Current;
					list2.Add((tkcampaign4 != null) ? tkcampaign4.OfficialPositionSystem.GetOfficialPositionByID("sg_op_zhengzu") : null);
				}
				bool flag2 = list != null;
				if (flag2)
				{
					ConversationSentence.SetObjectsToRepeatOver(list, list.Count);
				}
				return true;
			}, null, 200, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_player_re_enroll_choose_official_position", "op_junsima_offer_player_re_enroll_op_option", "op_player_re_enlist_done", "{RE_ENROLL_OP}", "{=5z4hEq68}I am thinking of a different workshop.", "workshop_buy_3", delegate()
			{
				OfficialPosition officialPosition = ConversationSentence.CurrentProcessedRepeatObject as OfficialPosition;
				bool flag = officialPosition != null;
				bool result;
				if (flag)
				{
					ConversationSentence.SelectedRepeatLine.SetTextVariable("RE_ENROLL_OP", officialPosition.Name);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, delegate()
			{
				OfficialPosition officialPosition = ConversationSentence.SelectedRepeatObject as OfficialPosition;
				bool flag = officialPosition != null;
				if (flag)
				{
					ILogger official = TKLog.Official;
					string format = "你在重新效力於【{0}】時选择了这个軍職：";
					TKCampaign tkcampaign = TKCampaign.Current;
					string str = string.Format(format, (tkcampaign != null) ? tkcampaign.PlayerCampSystem.CurrentEncounteredParty.LeaderHero.Clan.Kingdom.Name : null);
					TextObject name = officialPosition.Name;
					official.Debug(str + ((name != null) ? name.ToString() : null));
					TKCampaign tkcampaign2 = TKCampaign.Current;
					if (tkcampaign2 != null)
					{
						OfficialPositionCoreBehavior officialPositionSystem = tkcampaign2.OfficialPositionSystem;
						Hero mainHero = Hero.MainHero;
						TKCampaign tkcampaign3 = TKCampaign.Current;
						Hero promotedBy;
						if (tkcampaign3 == null)
						{
							promotedBy = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign3.PlayerCampSystem;
							if (playerCampSystem == null)
							{
								promotedBy = null;
							}
							else
							{
								PartyBase currentEncounteredParty = playerCampSystem.CurrentEncounteredParty;
								promotedBy = ((currentEncounteredParty != null) ? currentEncounteredParty.LeaderHero : null);
							}
						}
						TKCampaign tkcampaign4 = TKCampaign.Current;
						string force;
						if (tkcampaign4 == null)
						{
							force = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign4.PlayerCampSystem;
							if (playerCampSystem2 == null)
							{
								force = null;
							}
							else
							{
								PartyBase currentEncounteredParty2 = playerCampSystem2.CurrentEncounteredParty;
								if (currentEncounteredParty2 == null)
								{
									force = null;
								}
								else
								{
									Hero leaderHero = currentEncounteredParty2.LeaderHero;
									if (leaderHero == null)
									{
										force = null;
									}
									else
									{
										Clan clan = leaderHero.Clan;
										if (clan == null)
										{
											force = null;
										}
										else
										{
											Kingdom kingdom = clan.Kingdom;
											if (kingdom == null)
											{
												force = null;
											}
											else
											{
												TextObject name2 = kingdom.Name;
												force = ((name2 != null) ? name2.ToString() : null);
											}
										}
									}
								}
							}
						}
						officialPositionSystem.DemoteCharacter(mainHero, promotedBy, force, officialPosition, OfficialPositionDemoteReason.RE_ENROLL, true);
					}
					string str2 = "你選擇了 ";
					TextObject name3 = officialPosition.Name;
					MBInformationManager.AddQuickInformation(new TextObject(str2 + ((name3 != null) ? name3.ToString() : null) + " 職位", null), 0, null, "");
				}
			}, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_re_enroll_cancel", "op_junsima_offer_player_re_enroll_op_option", "close_window", "容我再考虑。", null, delegate()
			{
				PlayerEncounter.Finish(true);
				GameMenu.ExitToLast();
			}, 199, null, null);
			campaignGameStarter.AddDialogLine("op_player_re_enlist_done", "op_player_re_enlist_done", "close_window", "很好，欢迎重归我军！\n \n军规严明，想必尔已烂熟于心。\n \n每日口粮分发,每月军饷自不必多说。\n \n记得去军需官那里领取你的兵器与甲胄，这便下去好生整备休息吧。", new ConversationSentence.OnConditionDelegate(this.conversation_op_player_enlist_done_on_condition), new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_done_on_consequence), 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_low_military_level_player_ask", "hero_main_options", "op_re_enroll_low_military_level_general_NOT_ME_00", "在下想重新回归本势力，请将军收留。", delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				if (tkcampaign == null)
				{
					flag = true;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					flag = (((playerCampSystem != null) ? new PlayerEnrollPartyType?(playerCampSystem.PlayerEnrollPartyType) : null).GetValueOrDefault() != PlayerEnrollPartyType.ReEnrollToForceWithLowLevelOP);
				}
				bool flag2 = flag;
				bool result;
				if (flag2)
				{
					result = false;
				}
				else
				{
					CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
					bool flag3;
					if (oneToOneConversationCharacter.IsHero)
					{
						Clan clan = oneToOneConversationCharacter.HeroObject.Clan;
						flag3 = (((clan != null) ? clan.Kingdom : null) == null);
					}
					else
					{
						flag3 = true;
					}
					bool flag4 = flag3;
					if (flag4)
					{
						result = false;
					}
					else
					{
						Hero heroObject = oneToOneConversationCharacter.HeroObject;
						TKCampaign tkcampaign2 = TKCampaign.Current;
						Hero hero;
						if (tkcampaign2 == null)
						{
							hero = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem = tkcampaign2.OfficialPositionSystem;
							hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
						}
						Hero hero2 = hero;
						bool flag5 = heroObject == hero2;
						result = !flag5;
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_NOT_ME_00", "op_re_enroll_low_military_level_general_NOT_ME_00", "op_re_enroll_low_military_level_general_NOT_ME_01", "我记得{PLAYER_NAME}你曾在{PLAYER_GOVERNED_BY_HERO}麾下效力，而后突然弃之而去。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero hero;
				if (tkcampaign == null)
				{
					hero = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
				}
				Hero hero2 = hero;
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
				MBTextManager.SetTextVariable("PLAYER_GOVERNED_BY_HERO", hero2.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_NOT_ME_01", "op_re_enroll_low_military_level_general_NOT_ME_01", "op_re_enroll_low_military_level_general_NOT_ME_02", "军中自有法度：抛弃袍泽，弃营而走，此乃重罪。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_NOT_ME_02", "op_re_enroll_low_military_level_general_NOT_ME_02", "op_re_enroll_low_military_level_player_ask_00", "尔若是想要重新为主公效力，就先去到原本从属的将军{PLAYER_GOVERNED_BY_HERO}那领受惩处吧！{GOVERNED_HERO_GENDER}应当在{NEAR_SETTLEMENT}一带行进。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero hero;
				if (tkcampaign == null)
				{
					hero = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
				}
				Hero hero2 = hero;
				MBTextManager.SetTextVariable("PLAYER_GOVERNED_BY_HERO", hero2.EncyclopediaLinkWithName, false);
				MBTextManager.SetTextVariable("GOVERNED_HERO_GENDER", hero2.IsFemale ? "她" : "他", false);
				MBTextManager.SetTextVariable("NEAR_SETTLEMENT", hero2.LastKnownClosestSettlement.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_low_military_level_player_ask_00", "op_re_enroll_low_military_level_player_ask_00", "op_re_enroll_low_military_level_general_NOT_ME_03", "原来如此，多谢将军。告辞。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_NOT_ME_03", "op_re_enroll_low_military_level_general_NOT_ME_03", "close_window", "告辞。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_low_military_level_player_start", "hero_main_options", "op_re_enroll_low_military_level_general_00", "此次前来拜见将军，正为此前抛弃行伍，归家而去一事...", delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				if (tkcampaign == null)
				{
					flag = true;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					flag = (((playerCampSystem != null) ? new PlayerEnrollPartyType?(playerCampSystem.PlayerEnrollPartyType) : null).GetValueOrDefault() != PlayerEnrollPartyType.ReEnrollToForceWithLowLevelOP);
				}
				bool flag2 = flag;
				bool result;
				if (flag2)
				{
					result = false;
				}
				else
				{
					CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
					bool flag3;
					if (oneToOneConversationCharacter.IsHero)
					{
						Clan clan = oneToOneConversationCharacter.HeroObject.Clan;
						flag3 = (((clan != null) ? clan.Kingdom : null) == null);
					}
					else
					{
						flag3 = true;
					}
					bool flag4 = flag3;
					if (flag4)
					{
						result = false;
					}
					else
					{
						Hero heroObject = oneToOneConversationCharacter.HeroObject;
						TKCampaign tkcampaign2 = TKCampaign.Current;
						Hero hero;
						if (tkcampaign2 == null)
						{
							hero = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem = tkcampaign2.OfficialPositionSystem;
							hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
						}
						Hero hero2 = hero;
						bool flag5 = heroObject == hero2;
						result = flag5;
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_00", "op_re_enroll_low_military_level_general_00", "op_re_enroll_low_military_level_player_EXPLAIN", "哦？汝还有何话可说？", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_low_military_level_player_EXPLAIN_0", "op_re_enroll_low_military_level_player_EXPLAIN", "op_re_enroll_low_military_level_general_01", "前次弃官而去，确实因为心生倦怠，厌弃军旅。在下不想狡辩。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_01", "op_re_enroll_low_military_level_general_01", "op_re_enroll_low_military_level_general_02", "... ...", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_02", "op_re_enroll_low_military_level_general_02", "op_re_enroll_low_military_level_general_03", "也罢...", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_03", "op_re_enroll_low_military_level_general_03", "op_re_enroll_low_military_level_general_04", "尔毕竟在军中未有担任什么要职，因此前次弃营离去，也并未对我军心有何影响。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_04", "op_re_enroll_low_military_level_general_04", "op_re_enroll_low_military_level_general_05", "只是如果你意欲归来，那么就需得按照军法加以处罚！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_05", "op_re_enroll_low_military_level_general_05", "op_re_enroll_low_military_level_player_00", "尔可是做好准备了？！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_low_military_level_player_ACCEPT_PULISH", "op_re_enroll_low_military_level_player_00", "op_re_enroll_low_military_level_general_ACCEPT_PULISH_00", "... 戴罪之人，已准备好接受军法。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_ACCEPT_PULISH_00", "op_re_enroll_low_military_level_general_ACCEPT_PULISH_00", "op_re_enroll_low_military_level_general_ACCEPT_PULISH_01", "好！司马！记下：\n前{PLAYER_NAME_WITH_OP}弃军而走，触犯军法。\n现虽主动归军，不罚不足以服众！", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				string text = "PLAYER_NAME_WITH_OP";
				Hero mainHero = Hero.MainHero;
				TKCampaign tkcampaign = TKCampaign.Current;
				OfficialPosition heroMilitaryOp;
				if (tkcampaign == null)
				{
					heroMilitaryOp = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					heroMilitaryOp = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroLastOpInForce(Hero.MainHero, heroObject.Clan.Kingdom, OfficialPositionIndex.Military) : null);
				}
				MBTextManager.SetTextVariable(text, OfficialPositionUtilities.GetGeneralNameWithMilitaryOp(mainHero, heroMilitaryOp), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_ACCEPT_PULISH_01", "op_re_enroll_low_military_level_general_ACCEPT_PULISH_01", "op_re_enroll_low_military_level_general_ACCEPT_PULISH_02", "故此：\n删去{PLAYER_NAME}过往所有战功，并兼职降一级，委以{PLAYER_NEW_OP}一职。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				uint num = TKCampaign.Current.OfficialPositionSystem.GetHeroLastOpInForce(Hero.MainHero, heroObject.Clan.Kingdom, OfficialPositionIndex.Military).Level;
				uint lowestSoldierOPLevel = TKCampaign.Current.OfficialPositionSystem.GetLowestSoldierOPLevel();
				bool flag = num <= lowestSoldierOPLevel;
				if (flag)
				{
					num = lowestSoldierOPLevel;
				}
				else
				{
					num -= 1U;
				}
				TKCampaign tkcampaign = TKCampaign.Current;
				OfficialPosition officialPosition;
				if (tkcampaign == null)
				{
					officialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetRandomMilitaryOpAtLevel(heroObject.Clan.Kingdom, Hero.MainHero, num) : null);
				}
				OfficialPosition officialPosition2 = officialPosition;
				OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP = officialPosition2;
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
				MBTextManager.SetTextVariable("PLAYER_NEW_OP", (officialPosition2 != null) ? officialPosition2.Name : null, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_ACCEPT_PULISH_02", "op_re_enroll_low_military_level_general_ACCEPT_PULISH_02", "op_re_enroll_low_military_level_player_ACCEPT_PULISH_01", "{PLAYER_NAME}！饶恕尔之死罪，希望日后戴罪立功，所有进益！", delegate()
			{
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_low_military_level_player_ACCEPT_PULISH_01", "op_re_enroll_low_military_level_player_ACCEPT_PULISH_01", "hero_leave", "谢将军宽恕！", null, delegate()
			{
				this.TkEndMercenaryService();
				OfficialPositionCoreBehavior officialPositionSystem = TKCampaign.Current.OfficialPositionSystem;
				Hero mainHero = Hero.MainHero;
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero promotedBy;
				if (tkcampaign == null)
				{
					promotedBy = null;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					promotedBy = ((playerCampSystem != null) ? playerCampSystem.CurrentEncounteredParty.LeaderHero : null);
				}
				TKCampaign tkcampaign2 = TKCampaign.Current;
				string force;
				if (tkcampaign2 == null)
				{
					force = null;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem2 = tkcampaign2.PlayerCampSystem;
					if (playerCampSystem2 == null)
					{
						force = null;
					}
					else
					{
						PartyBase currentEncounteredParty = playerCampSystem2.CurrentEncounteredParty;
						if (currentEncounteredParty == null)
						{
							force = null;
						}
						else
						{
							Hero leaderHero = currentEncounteredParty.LeaderHero;
							if (leaderHero == null)
							{
								force = null;
							}
							else
							{
								Clan clan = leaderHero.Clan;
								if (clan == null)
								{
									force = null;
								}
								else
								{
									Kingdom kingdom = clan.Kingdom;
									if (kingdom == null)
									{
										force = null;
									}
									else
									{
										TextObject name = kingdom.Name;
										force = ((name != null) ? name.ToString() : null);
									}
								}
							}
						}
					}
				}
				officialPositionSystem.DemoteCharacter(mainHero, promotedBy, force, OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP, OfficialPositionDemoteReason.RE_ENROLL, true);
				TKCampaign tkcampaign3 = TKCampaign.Current;
				if (tkcampaign3 != null)
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem3 = tkcampaign3.PlayerCampSystem;
					if (playerCampSystem3 != null)
					{
						playerCampSystem3.PlayerChangeEnrolledParty(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty, true);
					}
				}
				this.HasOfficial = true;
				Clan clan2 = Hero.MainHero.Clan;
				TKCampaign tkcampaign4 = TKCampaign.Current;
				Kingdom kingdom2;
				if (tkcampaign4 == null)
				{
					kingdom2 = null;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem4 = tkcampaign4.PlayerCampSystem;
					kingdom2 = ((playerCampSystem4 != null) ? playerCampSystem4.GetPlayerCurrentEnrolledParty().LeaderHero.Clan.Kingdom : null);
				}
				ChangeKingdomAction.ApplyByJoinToKingdom(clan2, kingdom2, true);
				this.ResetPlayerEnrollSession();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_low_military_level_player_REJECT_PULISH", "op_re_enroll_low_military_level_player_00", "op_re_enroll_low_military_level_general_REJECT_PULISH", "禀将军，既如此，属下还是先行告辞...", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_low_military_level_general_REJECT_PULISH_00", "op_re_enroll_low_military_level_general_REJECT_PULISH", "close_window", "哼！...既如此，速速退下！", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_ask_0", "hero_main_options", "op_re_enroll_medium_military_level_general_CONSIDER", "在下{PLAYER_NAME}，想重新回归本势力，请裁夺。", delegate()
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				if (tkcampaign == null)
				{
					flag = true;
				}
				else
				{
					OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
					flag = (((playerCampSystem != null) ? new PlayerEnrollPartyType?(playerCampSystem.PlayerEnrollPartyType) : null).GetValueOrDefault() != PlayerEnrollPartyType.ReEnrollToForceWithMediumLevelOP);
				}
				bool flag2 = flag;
				bool result;
				if (flag2)
				{
					result = false;
				}
				else
				{
					CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
					bool flag3;
					if (oneToOneConversationCharacter.IsHero)
					{
						Clan clan = oneToOneConversationCharacter.HeroObject.Clan;
						flag3 = (((clan != null) ? clan.Kingdom : null) == null);
					}
					else
					{
						flag3 = true;
					}
					bool flag4 = flag3;
					if (flag4)
					{
						result = false;
					}
					else
					{
						Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
						TKCampaign tkcampaign2 = TKCampaign.Current;
						Hero hero;
						if (tkcampaign2 == null)
						{
							hero = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem = tkcampaign2.OfficialPositionSystem;
							hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
						}
						Hero hero2 = hero;
						MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
						bool flag5 = heroObject != hero2 && !heroObject.IsKingdomLeader;
						result = flag5;
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_general_NOT_ME_00", "op_re_enroll_medium_military_level_general_CONSIDER", "op_re_enroll_medium_military_level_general_NOT_ME_01", "{PLAYER_NAME}是吗？我记得你此前曾在{PLAYER_GOVERNED_BY_HERO}麾下效力...我记得似乎曾担任{PLAYER_PREV_OP}一职吧？", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero hero;
				if (tkcampaign == null)
				{
					hero = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
				}
				Hero hero2 = hero;
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
				MBTextManager.SetTextVariable("PLAYER_GOVERNED_BY_HERO", (hero2 != null) ? hero2.EncyclopediaLinkWithName : null, false);
				TKCampaign tkcampaign2 = TKCampaign.Current;
				OfficialPosition officialPosition;
				if (tkcampaign2 == null)
				{
					officialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem2 = tkcampaign2.OfficialPositionSystem;
					officialPosition = ((officialPositionSystem2 != null) ? officialPositionSystem2.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GetHeroMilitaryOP() : null);
				}
				OfficialPosition officialPosition2 = officialPosition;
				MBTextManager.SetTextVariable("PLAYER_PREV_OP", (officialPosition2 != null) ? officialPosition2.Name : null, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_general_NOT_ME_01", "op_re_enroll_medium_military_level_general_NOT_ME_01", "op_re_enroll_medium_military_level_general_NOT_ME_02", "（叹气）虽然不知阁下辞官而去是何缘由...但阁下的离去对于我军确实造成了些许动荡...", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_general_NOT_ME_02", "op_re_enroll_medium_military_level_general_NOT_ME_02", "op_re_enroll_medium_military_level_player_NOT_ME_00", "关于重新效力于我军一事，烦请重新与{PLAYER_GOVERNED_BY_HERO}商议。{GOVERNED_HERO_GENDER}此刻应当在{NEAR_SETTLEMENT}一带行进。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				Hero governedByHero = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero;
				bool flag = !governedByHero.IsKingdomLeader;
				if (flag)
				{
					string text = "PLAYER_GOVERNED_BY_HERO";
					TextObject encyclopediaLinkWithName = governedByHero.EncyclopediaLinkWithName;
					MBTextManager.SetTextVariable(text, ((encyclopediaLinkWithName != null) ? encyclopediaLinkWithName.ToString() : null) + OfficialPositionConstants.SG_GENERAL.ToString(), false);
				}
				else
				{
					MBTextManager.SetTextVariable("PLAYER_GOVERNED_BY_HERO", OfficialPositionConstants.SG_ZHUGONG, false);
				}
				MBTextManager.SetTextVariable("GOVERNED_HERO_GENDER", governedByHero.IsFemale ? "她" : "他", false);
				MBTextManager.SetTextVariable("NEAR_SETTLEMENT", governedByHero.LastKnownClosestSettlement.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_NOT_ME_00", "op_re_enroll_medium_military_level_player_NOT_ME_00", "op_re_enroll_medium_military_level_general_NOT_ME_03", "（抱拳）多谢将军。告辞。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_general_NOT_ME_03", "op_re_enroll_medium_military_level_general_NOT_ME_03", "close_window", "告辞。", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_enlist_no_on_consequence), 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_ask_1", "hero_main_options", "op_re_enroll_medium_military_level_zhugong_CONSIDER", "拜见主公！在下{PLAYER_NAME}，曾在{PLAYER_GOVERNED_BY_HERO}麾下担任{PLAYER_PREV_OP}一职。现想重新回归本势力，望主公裁夺。", delegate()
			{
				bool flag = TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType != PlayerEnrollPartyType.ReEnrollToForceWithMediumLevelOP;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
					bool flag2;
					if (oneToOneConversationCharacter.IsHero)
					{
						Clan clan = oneToOneConversationCharacter.HeroObject.Clan;
						flag2 = (((clan != null) ? clan.Kingdom : null) == null);
					}
					else
					{
						flag2 = true;
					}
					bool flag3 = flag2;
					if (flag3)
					{
						result = false;
					}
					else
					{
						Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
						TKCampaign tkcampaign = TKCampaign.Current;
						Hero hero;
						if (tkcampaign == null)
						{
							hero = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
							hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
						}
						Hero hero2 = hero;
						MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
						string text = "PLAYER_GOVERNED_BY_HERO";
						TextObject textObject = (hero2 != null) ? hero2.EncyclopediaLinkWithName : null;
						MBTextManager.SetTextVariable(text, ((textObject != null) ? textObject.ToString() : null) + OfficialPositionConstants.SG_GENERAL.ToString(), false);
						TKCampaign tkcampaign2 = TKCampaign.Current;
						OfficialPosition officialPosition;
						if (tkcampaign2 == null)
						{
							officialPosition = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem2 = tkcampaign2.OfficialPositionSystem;
							officialPosition = ((officialPositionSystem2 != null) ? officialPositionSystem2.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GetHeroMilitaryOP() : null);
						}
						OfficialPosition officialPosition2 = officialPosition;
						MBTextManager.SetTextVariable("PLAYER_PREV_OP", (officialPosition2 != null) ? officialPosition2.Name : null, false);
						bool flag4 = heroObject != hero2 && heroObject.IsKingdomLeader;
						result = flag4;
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_zhugong_BLAME_00", "op_re_enroll_medium_military_level_zhugong_CONSIDER", "op_re_enroll_medium_military_level_zhugong_BLAME_01", "... ...", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_zhugong_BLAME_01", "op_re_enroll_medium_military_level_zhugong_BLAME_01", "op_re_enroll_medium_military_level_zhugong_BLAME_02", "{ZHUGONG_BLAME}", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero hero;
				if (tkcampaign == null)
				{
					hero = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
				}
				Hero hero2 = hero;
				CharacterTraits heroTraits = heroObject.GetHeroTraits();
				bool flag = heroTraits.Mercy >= 1;
				if (flag)
				{
					MBTextManager.SetTextVariable("ZHUGONG_BLAME", "也罢...{PLAYER_GOVERNED_BY_HERO}将军在与我的书信往来中多有提及阁下，想必阁下的确是{GOVERNED_HERO_GENDER}的一大臂助。", false);
					string text = "PLAYER_GOVERNED_BY_HERO";
					TextObject encyclopediaLinkWithName = hero2.EncyclopediaLinkWithName;
					MBTextManager.SetTextVariable(text, ((encyclopediaLinkWithName != null) ? encyclopediaLinkWithName.ToString() : null) + OfficialPositionConstants.SG_GENERAL.ToString(), false);
					MBTextManager.SetTextVariable("GOVERNED_HERO_GENDER", hero2.IsFemale ? "她" : "他", false);
				}
				else
				{
					bool flag2 = heroTraits.Mercy <= -1;
					if (flag2)
					{
						MBTextManager.SetTextVariable("ZHUGONG_BLAME", "哼...前番不辞而别，带走我军大好儿郎。如今尔又何敢现身！", false);
					}
					else
					{
						bool flag3 = heroTraits.Honor >= 1;
						if (flag3)
						{
							MBTextManager.SetTextVariable("ZHUGONG_BLAME", "{PLAYER_GOVERNED_BY_HERO}将军在与我的书信往来中多有提及阁下，想必阁下的确是{GOVERNED_HERO_GENDER}的一大臂助...", false);
						}
						else
						{
							MBTextManager.SetTextVariable("ZHUGONG_BLAME", "此事交由{PLAYER_GOVERNED_BY_HERO}自行定夺。", false);
							string text2 = "PLAYER_GOVERNED_BY_HERO";
							TextObject encyclopediaLinkWithName2 = hero2.EncyclopediaLinkWithName;
							MBTextManager.SetTextVariable(text2, ((encyclopediaLinkWithName2 != null) ? encyclopediaLinkWithName2.ToString() : null) + OfficialPositionConstants.SG_GENERAL.ToString(), false);
							MBTextManager.SetTextVariable("GOVERNED_HERO_GENDER", hero2.IsFemale ? "她" : "他", false);
						}
					}
				}
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_zhugong_BLAME_02", "op_re_enroll_medium_military_level_zhugong_BLAME_02", "op_re_enroll_medium_military_level_zhugong_BLAME_Completed", "{ZHUGONG_BLAME}", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign tkcampaign = TKCampaign.Current;
				Hero hero;
				if (tkcampaign == null)
				{
					hero = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
				}
				Hero hero2 = hero;
				CharacterTraits heroTraits = heroObject.GetHeroTraits();
				bool flag = heroTraits.Mercy >= 1;
				if (flag)
				{
					MBTextManager.SetTextVariable("ZHUGONG_BLAME", "我会书信一封交予{PLAYER_GOVERNED_BY_HERO}，你自今日起，安心重回{GOVERNED_HERO_GENDER}麾下听命。", false);
					string text = "PLAYER_GOVERNED_BY_HERO";
					TextObject encyclopediaLinkWithName = hero2.EncyclopediaLinkWithName;
					MBTextManager.SetTextVariable(text, ((encyclopediaLinkWithName != null) ? encyclopediaLinkWithName.ToString() : null) + OfficialPositionConstants.SG_GENERAL.ToString(), false);
					MBTextManager.SetTextVariable("GOVERNED_HERO_GENDER", hero2.IsFemale ? "她" : "他", false);
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.Agree;
				}
				else
				{
					bool flag2 = heroTraits.Mercy <= -1;
					if (flag2)
					{
						MBTextManager.SetTextVariable("ZHUGONG_BLAME", "念在汝多有苦劳，今日暂且饶你一命！现贬尔为{PLAYER_DEMOTED_OP}，且自去{PLAYER_GOVERNED_BY_HERO}帐下重新报到去吧！", false);
						string text2 = "PLAYER_GOVERNED_BY_HERO";
						TextObject textObject = (hero2 != null) ? hero2.EncyclopediaLinkWithName : null;
						MBTextManager.SetTextVariable(text2, ((textObject != null) ? textObject.ToString() : null) + OfficialPositionConstants.SG_GENERAL.ToString(), false);
						TKCampaign tkcampaign2 = TKCampaign.Current;
						OfficialPosition officialPosition;
						if (tkcampaign2 == null)
						{
							officialPosition = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem2 = tkcampaign2.OfficialPositionSystem;
							officialPosition = ((officialPositionSystem2 != null) ? officialPositionSystem2.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GetHeroMilitaryOP() : null);
						}
						OfficialPosition officialPosition2 = officialPosition;
						TKCampaign tkcampaign3 = TKCampaign.Current;
						List<OfficialPosition> list;
						if (tkcampaign3 == null)
						{
							list = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem3 = tkcampaign3.OfficialPositionSystem;
							list = ((officialPositionSystem3 != null) ? officialPositionSystem3.GetLowerLevelMilitaryOPsWithDiffRange(officialPosition2, false, true, true, true, 1U, 1U) : null);
						}
						List<OfficialPosition> list2 = list;
						bool flag3 = list2 != null && list2.Count > 0;
						if (flag3)
						{
							OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP = list2.First<OfficialPosition>();
							OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.AgreeWithDemote;
						}
						else
						{
							OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP = officialPosition2;
							OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.Agree;
						}
						MBTextManager.SetTextVariable("PLAYER_DEMOTED_OP", OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP.Name, false);
					}
					else
					{
						bool flag4 = heroTraits.Honor >= 1;
						if (flag4)
						{
							MBTextManager.SetTextVariable("ZHUGONG_BLAME", "尔虽然才能上佳，只是为将者，当以信义为先！前番阁下弃官而走，如今主动归来，固然可喜，然今后万万不可再随性而为，罔顾军法！切记切记！", false);
							OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.Agree;
						}
						else
						{
							MBTextManager.SetTextVariable("ZHUGONG_BLAME", "汝自去寻{GOVERNED_HERO_GENDER}。吾无意插手此事。", false);
							MBTextManager.SetTextVariable("GOVERNED_HERO_GENDER", hero2.IsFemale ? "她" : "他", false);
							OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.None;
						}
					}
				}
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_accept_zhugong_0", "op_re_enroll_medium_military_level_zhugong_BLAME_Completed", "hero_leave", "{PLAYER_ACCEPT}", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				CharacterTraits heroTraits = heroObject.GetHeroTraits();
				bool flag = heroTraits.Mercy >= 1;
				if (flag)
				{
					MBTextManager.SetTextVariable("PLAYER_ACCEPT", "多谢主公！", false);
				}
				else
				{
					bool flag2 = heroTraits.Mercy <= -1;
					if (flag2)
					{
						MBTextManager.SetTextVariable("PLAYER_ACCEPT", "谢主公不杀之恩...", false);
					}
					else
					{
						bool flag3 = heroTraits.Honor >= 1;
						if (flag3)
						{
							MBTextManager.SetTextVariable("PLAYER_ACCEPT", "末将必铭记在心！", false);
						}
						else
						{
							MBTextManager.SetTextVariable("PLAYER_ACCEPT", "是！容告退。", false);
						}
					}
				}
				return true;
			}, delegate()
			{
				bool flag = OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState > PlayerReEnrollState.None;
				if (flag)
				{
					this.TkEndMercenaryService();
					Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
					TKCampaign tkcampaign = TKCampaign.Current;
					Hero hero;
					if (tkcampaign == null)
					{
						hero = null;
					}
					else
					{
						OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
						hero = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero : null);
					}
					Hero promotedBy = hero;
					TKCampaign tkcampaign2 = TKCampaign.Current;
					if (tkcampaign2 != null)
					{
						OfficialPositionCoreBehavior officialPositionSystem2 = tkcampaign2.OfficialPositionSystem;
						if (officialPositionSystem2 != null)
						{
							officialPositionSystem2.HeroJoinForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
						}
					}
					bool flag2 = OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState == PlayerReEnrollState.AgreeWithDemote;
					if (flag2)
					{
						TKCampaign tkcampaign3 = TKCampaign.Current;
						if (tkcampaign3 != null)
						{
							OfficialPositionCoreBehavior officialPositionSystem3 = tkcampaign3.OfficialPositionSystem;
							if (officialPositionSystem3 != null)
							{
								officialPositionSystem3.DemoteCharacter(Hero.MainHero, promotedBy, heroObject.Clan.Kingdom.Name.ToString(), OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP, OfficialPositionDemoteReason.RE_ENROLL, true);
							}
						}
					}
					this.HasOfficial = true;
					ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, heroObject.Clan.Kingdom, true);
					this.ResetPlayerEnrollSession();
				}
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_ask_2", "hero_main_options", "op_re_enroll_medium_military_level_governed_by_general_consider", "此番拜见将军，正为此前抛弃行伍，归家而去一事...", delegate()
			{
				bool flag = TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType != PlayerEnrollPartyType.ReEnrollToForceWithMediumLevelOP;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
					bool flag2 = !oneToOneConversationCharacter.IsHero || oneToOneConversationCharacter.HeroObject.Clan == null || oneToOneConversationCharacter.HeroObject.Clan.Kingdom == null;
					if (flag2)
					{
						result = false;
					}
					else
					{
						Hero heroObject = oneToOneConversationCharacter.HeroObject;
						Hero governedByHero = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero;
						bool flag3 = heroObject == governedByHero;
						result = flag3;
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_accept_00", "op_re_enroll_medium_military_level_governed_by_general_consider", "op_re_enroll_medium_military_level_player_EXPLAIN_accept_00", "{GENERAL_ACCEPT}", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				Hero governedByHero = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero;
				CharacterTraits heroTraits = heroObject.GetHeroTraits();
				bool flag = heroTraits.Mercy >= 1 || heroTraits.Generosity >= 1;
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("GENERAL_ACCEPT", "哦？{PLAYER_NAME}意欲重归我军效力否？", false);
					MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 203, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_accept_00", "op_re_enroll_medium_military_level_player_EXPLAIN_accept_00", "op_re_enroll_medium_military_level_governed_by_general_accept_01", "（抱拳）属下愿重归将军麾下效力！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_accept_01", "op_re_enroll_medium_military_level_governed_by_general_accept_01", "op_re_enroll_medium_military_level_governed_by_general_accept_02", "哈哈！{PLAYER_NAME}你重新归来，实在是一大喜事！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_accept_02", "op_re_enroll_medium_military_level_governed_by_general_accept_02", "op_re_enroll_medium_military_level_player_EXPLAIN_accept_01", "左右！取钱{MONEY_AWARD},羊{FOOD_AWARD}头，以资{PLAYER_NAME}所部！", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				OfficialPosition heroMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GetHeroMilitaryOP();
				MBTextManager.SetTextVariable("MONEY_AWARD", OfficialPositionUtilities.NumToChinese((int)(heroMilitaryOP.Level * 2000U)), false);
				MBTextManager.SetTextVariable("FOOD_AWARD", OfficialPositionUtilities.NumToChinese((int)heroMilitaryOP.Level), false);
				OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.MoneyAward = (int)(heroMilitaryOP.Level * 2000U);
				bool flag = OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.ItemsAward == null;
				if (flag)
				{
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.ItemsAward = new Dictionary<ItemObject, int>();
				}
				OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.ItemsAward.Add(Game.Current.ObjectManager.GetObject<ItemObject>("sheep"), (int)heroMilitaryOP.Level);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_accept_01", "op_re_enroll_medium_military_level_player_EXPLAIN_accept_01", "hero_leave", "（抱拳）谢将军！容属下告退，稍整行伍。", null, delegate()
			{
				this.TkEndMercenaryService();
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				HeroOfficialPosition heroOfficialPositionInForce = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				heroOfficialPositionInForce.ApplyMeritChange(-heroOfficialPositionInForce.Merit);
				TKCampaign.Current.OfficialPositionSystem.HeroJoinForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				GiveGoldAction.ApplyBetweenCharacters(heroObject, Hero.MainHero, OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.MoneyAward, false);
				foreach (KeyValuePair<ItemObject, int> keyValuePair in OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.ItemsAward)
				{
					MobileParty.MainParty.ItemRoster.AddToCounts(keyValuePair.Key, keyValuePair.Value);
				}
				this.HasOfficial = true;
				ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, heroObject.Clan.Kingdom, true);
				this.ResetPlayerEnrollSession();
			}, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_Honor_00", "op_re_enroll_medium_military_level_governed_by_general_consider", "op_re_enroll_medium_military_level_player_EXPLAIN_Honor_00", "{GENERAL_BLAME}", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				Hero governedByHero = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero;
				CharacterTraits heroTraits = heroObject.GetHeroTraits();
				bool flag = heroTraits.Honor >= 1;
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("GENERAL_BLAME", "{PLAYER_NAME}，为将者，以信义为先！\n你自襄助我军以来，屡有建树。\n即便是厌倦行伍，意欲离去，本将也绝不阻拦。\n只是前番为何要不辞而别？", false);
					MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 202, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_Honor_00", "op_re_enroll_medium_military_level_player_EXPLAIN_Honor_00", "op_re_enroll_medium_military_level_governed_by_general_Honor_01", "（抱拳）属下惭愧！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_Honor_01", "op_re_enroll_medium_military_level_governed_by_general_Honor_01", "op_re_enroll_medium_military_level_governed_by_general_Honor_02", "也罢！\n\n你平日作战勇猛，所率部曲之勇武气力，也属本将麾下第一等。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_Honor_02", "op_re_enroll_medium_military_level_governed_by_general_Honor_02", "op_re_enroll_medium_military_level_governed_by_general_Honor_03", "此次归来，本将心里当然是及其高兴的！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_Honor_03", "op_re_enroll_medium_military_level_governed_by_general_Honor_03", "op_re_enroll_medium_military_level_governed_by_general_Honor_04", "只是军法不容情。若不对你稍加处罚，恐其他部将心有不服。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_Honor_04", "op_re_enroll_medium_military_level_governed_by_general_Honor_04", "op_re_enroll_medium_military_level_player_EXPLAIN_Honor_01", "{PLAYER_NAME}听令！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_Honor_01", "op_re_enroll_medium_military_level_player_EXPLAIN_Honor_01", "op_re_enroll_medium_military_level_governed_by_general_Honor_05", "（抱拳）是！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_Honor_05", "op_re_enroll_medium_military_level_governed_by_general_Honor_05", "op_re_enroll_medium_military_level_governed_by_general_Honor_06", "前次弃营而去，此番归来，罚钱{MONEY_PENALTY}，以儆效尤！", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				OfficialPosition heroMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GetHeroMilitaryOP();
				MBTextManager.SetTextVariable("MONEY_PENALTY", OfficialPositionUtilities.NumToChinese((int)(heroMilitaryOP.Level * 1000U)), false);
				OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.MoneyAward = (int)(-heroMilitaryOP.Level * 1000U);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_Honor_06", "op_re_enroll_medium_military_level_governed_by_general_Honor_06", "op_re_enroll_medium_military_level_player_EXPLAIN_Honor_02", "而后复起为{PLAYER_OP}，所率诸军士，依旧归尔统辖。望：多加反思，勿要再犯！", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				OfficialPosition heroMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GetHeroMilitaryOP();
				MBTextManager.SetTextVariable("PLAYER_OP", heroMilitaryOP.Name.ToString(), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_Honor_02", "op_re_enroll_medium_military_level_player_EXPLAIN_Honor_02", "hero_leave", "（抱拳）得令！", null, delegate()
			{
				this.TkEndMercenaryService();
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign.Current.OfficialPositionSystem.HeroJoinForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				GiveGoldAction.ApplyBetweenCharacters(heroObject, Hero.MainHero, OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.MoneyAward, false);
				this.HasOfficial = true;
				ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, heroObject.Clan.Kingdom, true);
				this.ResetPlayerEnrollSession();
			}, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_BRUTAL_00", "op_re_enroll_medium_military_level_governed_by_general_consider", "op_re_enroll_medium_military_level_player_EXPLAIN_BRUTAL_00", "{GENERAL_BLAME}", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				Hero governedByHero = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero;
				CharacterTraits heroTraits = heroObject.GetHeroTraits();
				bool flag = heroTraits.Mercy <= -1;
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("GENERAL_BLAME", "{PLAYER_NAME}！前番弃官而走，如今竟还敢在本将面前聒噪！\n当本将佩刀不利么？！", false);
					MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 201, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_BRUTAL_00", "op_re_enroll_medium_military_level_player_EXPLAIN_BRUTAL_00", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_01", "（抱拳）将军赎罪！前番辞官离去，乃是心迷神乱。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_BRUTAL_01", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_01", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_02", "哦？", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_BRUTAL_01", "op_re_enroll_medium_military_level_player_EXPLAIN_BRUTAL_01", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_05", "（抱拳）正是。此次拜见，意欲重归将军帐下！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_BRUTAL_02", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_02", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_03", "哼！若非正值用人之际，汝的人头，我今日就收下了！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_BRUTAL_03", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_03", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_04", "...", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_BRUTAL_04", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_04", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_05", "{PLAYER_NAME}！前次背离本将而去，念在多有苦劳，今日权且留汝性命。", delegate()
			{
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_BRUTAL_05", "op_re_enroll_medium_military_level_governed_by_general_BRUTAL_05", "op_re_enroll_medium_military_level_player_EXPLAIN_BRUTAL_02", "贬为{PLAYER_DEMOTED_OP}，速去整顿部曲，随候听命去吧！", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				OfficialPosition heroMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GetHeroMilitaryOP();
				List<OfficialPosition> lowerLevelMilitaryOPsWithDiffRange = TKCampaign.Current.OfficialPositionSystem.GetLowerLevelMilitaryOPsWithDiffRange(heroMilitaryOP, false, true, true, true, 1U, 1U);
				bool flag = lowerLevelMilitaryOPsWithDiffRange.Count > 0;
				if (flag)
				{
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP = lowerLevelMilitaryOPsWithDiffRange.First<OfficialPosition>();
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.Agree;
				}
				else
				{
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP = heroMilitaryOP;
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.AgreeWithDemote;
				}
				MBTextManager.SetTextVariable("PLAYER_DEMOTED_OP", OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP.Name, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_BRUTAL_02", "op_re_enroll_medium_military_level_player_EXPLAIN_BRUTAL_02", "hero_leave", "... 谢将军宽恕！属下告退！", null, delegate()
			{
				this.TkEndMercenaryService();
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKCampaign.Current.OfficialPositionSystem.HeroJoinForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				TKCampaign.Current.OfficialPositionSystem.DemoteCharacter(Hero.MainHero, heroObject, heroObject.Clan.Kingdom.Name.ToString(), OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP, OfficialPositionDemoteReason.RE_ENROLL, true);
				GiveGoldAction.ApplyBetweenCharacters(heroObject, Hero.MainHero, OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.MoneyAward, false);
				this.HasOfficial = true;
				ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, heroObject.Clan.Kingdom, true);
				this.ResetPlayerEnrollSession();
			}, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_NORMAL_00", "op_re_enroll_medium_military_level_governed_by_general_consider", "op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_00", "{GENERAL_BLAME}", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				Hero governedByHero = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GovernedByHero;
				CharacterTraits heroTraits = heroObject.GetHeroTraits();
				MBTextManager.SetTextVariable("GENERAL_BLAME", "此次归来，可是为了重回本将帐下一事？", false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_00", "op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_00", "op_re_enroll_medium_military_level_governed_by_general_NORMAL_01", "（抱拳）正是！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_NORMAL_01", "op_re_enroll_medium_military_level_governed_by_general_NORMAL_01", "op_re_enroll_medium_military_level_governed_by_general_NORMAL_02", "嗯...", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_NORMAL_02", "op_re_enroll_medium_military_level_governed_by_general_NORMAL_02", "op_re_enroll_medium_military_level_governed_by_general_NORMAL_03", "目下正值用人之际，{PLAYER_NAME}你倒是不必担心严苛责罚。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_NORMAL_02", "op_re_enroll_medium_military_level_governed_by_general_NORMAL_03", "op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_01", "只是此前所记军功，该有半数被扣除，以塞众人之口。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_01", "op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_01", "op_re_enroll_medium_military_level_governed_by_general_NORMAL_04", "（抱拳）多谢将军雅量！", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_medium_military_level_governed_by_general_NORMAL_04", "op_re_enroll_medium_military_level_governed_by_general_NORMAL_04", "op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_02", "倒是无需多言。且随粮官去领取粮秣，尔后好生安顿，随时听令。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_02", "op_re_enroll_medium_military_level_player_EXPLAIN_NORMAL_02", "hero_leave", "... 谢将军！属下告退！", null, delegate()
			{
				this.TkEndMercenaryService();
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				HeroOfficialPosition heroOfficialPositionInForce = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				heroOfficialPositionInForce.ApplyMeritChange(-heroOfficialPositionInForce.Merit / 2);
				TKCampaign.Current.OfficialPositionSystem.HeroJoinForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				this.HasOfficial = true;
				ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, heroObject.Clan.Kingdom, true);
				this.ResetPlayerEnrollSession();
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_high_military_level_player_ask_scenario_0", "hero_main_options", "op_re_enroll_high_military_level_zhugong_consider", "参见{LEADER_TITLE}，此番前来，所为重归麾下一事...", delegate()
			{
				bool flag = TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType != PlayerEnrollPartyType.ReEnrollToForceWithHighLevelOP;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
					bool flag2 = !oneToOneConversationCharacter.IsHero || !oneToOneConversationCharacter.HeroObject.IsKingdomLeader;
					if (flag2)
					{
						result = false;
					}
					else
					{
						MBTextManager.SetTextVariable("LEADER_TITLE", OfficialPositionUtilities.GetHeroSGTitle(oneToOneConversationCharacter.HeroObject), false);
						result = true;
					}
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLineWithVariation("op_re_enroll_high_military_level_zhugong_scenario_accept_00", "op_re_enroll_high_military_level_zhugong_consider", "op_re_enroll_high_military_level_zhugong_scenario_accept_01", delegate()
			{
				bool flag = Campaign.Current.ConversationManager.IsTagApplicable("FriendlyRelationshipTag", Hero.OneToOneConversationHero.CharacterObject) || Campaign.Current.ConversationManager.IsTagApplicable("ChivalrousTag", Hero.OneToOneConversationHero.CharacterObject) || Campaign.Current.ConversationManager.IsTagApplicable("PersonaEarnestTag", Hero.OneToOneConversationHero.CharacterObject) || Campaign.Current.ConversationManager.IsTagApplicable("PlayerIsFamousTag", Hero.OneToOneConversationHero.CharacterObject);
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("Player_Name", Hero.MainHero.EncyclopediaLinkWithName, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, "", "", "", "", null).Variation(new object[]
			{
				"{=xxxxxx}哎，{PLAYER_NAME}先前如何忍心弃我离去！",
				"FriendlyRelationshipTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}哦？{PLAYER_NAME}竟愿重归，共铸大业？！",
				"PlayerIsFamousTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}...",
				"ChivalrousTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}哎！彼时先生在我帐下效力之时，吾应是未曾亏待过先生才是。",
				"PersonaEarnestTag",
				1
			});
			campaignGameStarter.AddDialogLineWithVariation("op_re_enroll_high_military_level_zhugong_scenario_accept_01", "op_re_enroll_high_military_level_zhugong_scenario_accept_01", "op_re_enroll_high_military_level_zhugong_scenario_accept_02", delegate()
			{
				MBTextManager.SetTextVariable("Player_Name", Hero.MainHero.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, "", "", "", "", null).Variation(new object[]
			{
				"{=xxxxxx}你我前番名为君臣，实则兄弟！此番归来，还请万万不要再有离去的念头啊！",
				"FriendlyRelationshipTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}能重新得到像{PLAYER_NAME}您这样的名士襄助，实在是一大幸事啊！",
				"PlayerIsFamousTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}哈哈！{PLAYER_NAME}此言当真否！\n我若能重得{Player_Name}辅佐，乃是一大喜事啊！！",
				"ChivalrousTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}此番先生归来，乃是我心所望。只盼{PLAYER_NAME}你不要再行背离之事。我待将军以诚，望先生待我亦如是！",
				"PersonaEarnestTag",
				1
			});
			campaignGameStarter.AddDialogLineWithVariation("op_re_enroll_high_military_level_zhugong_scenario_accept_02", "op_re_enroll_high_military_level_zhugong_scenario_accept_02", "op_re_enroll_high_military_level_player_accepted_scenario_0", delegate()
			{
				MBTextManager.SetTextVariable("Player_Name", Hero.MainHero.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, "", "", "", "", null).Variation(new object[]
			{
				"{=xxxxxx}速速拿回官印，你我一同平定天下！",
				"FriendlyRelationshipTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}请{PLAYER_NAME}稍作休息，明日，我当设宴庆祝先生归来！",
				"PlayerIsFamousTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}命汝速速官复原职，随我出征！",
				"ChivalrousTag",
				1
			}).Variation(new object[]
			{
				"{=xxxxxx}我会着人将你的官印送至你的营帐，今日着实高兴！但{PLAYER_NAME}你赶路不易，今日暂且退下歇息，我们改日再设宴为君贺！",
				"PersonaEarnestTag",
				1
			});
			campaignGameStarter.AddPlayerLine("op_re_enroll_high_military_level_player_accepted_scenario_0", "op_re_enroll_high_military_level_player_accepted_scenario_0", "hero_leave", "{PLAYER_THANK}", delegate()
			{
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				bool flag = !oneToOneConversationCharacter.IsHero || !oneToOneConversationCharacter.HeroObject.IsKingdomLeader;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = Campaign.Current.ConversationManager.IsTagApplicable("FriendlyRelationshipTag", Hero.OneToOneConversationHero.CharacterObject);
					if (flag2)
					{
						MBTextManager.SetTextVariable("PLAYER_THANK", "{=xxxxx}{ZHUGONG_NAME}... （抱拳）领命！", false);
					}
					else
					{
						bool flag3 = Campaign.Current.ConversationManager.IsTagApplicable("PlayerIsFamousTag", Hero.OneToOneConversationHero.CharacterObject);
						if (flag3)
						{
							MBTextManager.SetTextVariable("PLAYER_THANK", "{=xxxxx}多谢主公厚爱，末将先行告退。", false);
						}
						else
						{
							bool flag4 = Campaign.Current.ConversationManager.IsTagApplicable("ChivalrousTag", Hero.OneToOneConversationHero.CharacterObject);
							if (flag4)
							{
								MBTextManager.SetTextVariable("PLAYER_THANK", "{=xxxxx}（抱拳）是！", false);
							}
							else
							{
								bool flag5 = Campaign.Current.ConversationManager.IsTagApplicable("PersonaEarnestTag", Hero.OneToOneConversationHero.CharacterObject);
								if (!flag5)
								{
									return false;
								}
								MBTextManager.SetTextVariable("PLAYER_THANK", "{=xxxxx}末将惭愧... 谢主公！", false);
							}
						}
					}
					result = true;
				}
				return result;
			}, delegate()
			{
				this.TkEndMercenaryService();
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				HeroOfficialPosition heroOfficialPositionInForce = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				heroOfficialPositionInForce.GovernedByHero = heroObject;
				TKCampaign.Current.OfficialPositionSystem.HeroJoinForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				this.HasOfficial = true;
				ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, heroObject.Clan.Kingdom, true);
				this.ResetPlayerEnrollSession();
			}, 200, null, null);
			campaignGameStarter.AddDialogLineWithVariation("op_re_enroll_high_military_level_zhugong_scenario_demote_00", "op_re_enroll_high_military_level_zhugong_consider", "op_re_enroll_high_military_level_zhugong_scenario_demote_01", () => Campaign.Current.ConversationManager.IsTagApplicable("GenerosityTag", Hero.OneToOneConversationHero.CharacterObject) || Campaign.Current.ConversationManager.IsTagApplicable("HonorTag", Hero.OneToOneConversationHero.CharacterObject), null, 200, "", "", "", "", null).Variation(new object[]
			{
				"{=xxxxxx}哎... 前番背我而去，今日如何又要再归帐下呢？",
				"GenerosityTag",
				1,
				"HonorTag",
				1
			});
			campaignGameStarter.AddDialogLineWithVariation("op_re_enroll_high_military_level_zhugong_scenario_demote_01", "op_re_enroll_high_military_level_zhugong_scenario_demote_01", "op_re_enroll_high_military_level_zhugong_scenario_demote_02", () => true, null, 200, "", "", "", "", null).Variation(new object[]
			{
				"{=xxxxxx}也罢！乱世之中，人心丧乱，唯求自保而已...",
				"GenerosityTag",
				1,
				"HonorTag",
				1
			});
			campaignGameStarter.AddDialogLineWithVariation("op_re_enroll_high_military_level_zhugong_scenario_demote_02", "op_re_enroll_high_military_level_zhugong_scenario_demote_02", "op_re_enroll_high_military_level_zhugong_scenario_demote_03", () => true, null, 200, "", "", "", "", null).Variation(new object[]
			{
				"{=xxxxxx}虽如此，倘若不加以处罚，则不能服众！",
				"GenerosityTag",
				1,
				"HonorTag",
				1
			});
			campaignGameStarter.AddDialogLineWithVariation("op_re_enroll_high_military_level_zhugong_scenario_demote_03", "op_re_enroll_high_military_level_zhugong_scenario_demote_03", "op_re_enroll_high_military_level_zhugong_scenario_demote_04", () => true, null, 200, "", "", "", "", null).Variation(new object[]
			{
				"{=xxxxxx}...",
				"GenerosityTag",
				1,
				"HonorTag",
				1
			});
			campaignGameStarter.AddDialogLineWithVariation("op_re_enroll_high_military_level_zhugong_scenario_demote_04", "op_re_enroll_high_military_level_zhugong_scenario_demote_04", "op_re_enroll_high_military_level_player_demoted_scenario_0", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				OfficialPosition heroMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString()).GetHeroMilitaryOP();
				List<OfficialPosition> lowerLevelMilitaryOPsWithDiffRange = TKCampaign.Current.OfficialPositionSystem.GetLowerLevelMilitaryOPsWithDiffRange(heroMilitaryOP, false, false, false, true, 1U, 1U);
				bool flag = lowerLevelMilitaryOPsWithDiffRange.Count > 0;
				if (flag)
				{
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP = lowerLevelMilitaryOPsWithDiffRange.First<OfficialPosition>();
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.AgreeWithDemote;
				}
				else
				{
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP = heroMilitaryOP;
					OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState = PlayerReEnrollState.Agree;
				}
				MBTextManager.SetTextVariable("PLAYER_DEMOTED_OP", OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP.Name, false);
				MBTextManager.SetTextVariable("Player_Name", Hero.MainHero.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, "", "", "", "", null).Variation(new object[]
			{
				"{=xxxxxx}{Player_Name}听命！前番弃军而去，有违军法！今贬为{PLAYER_DEMOTED_OP}，以正人心！",
				"GenerosityTag",
				1,
				"HonorTag",
				1
			});
			campaignGameStarter.AddPlayerLine("op_re_enroll_high_military_level_player_demoted_scenario_0", "op_re_enroll_high_military_level_player_demoted_scenario_0", "hero_leave", "{PLAYER_THANK}", delegate()
			{
				MBTextManager.SetTextVariable("PLAYER_THANK", "{=xxxxx}多谢主公！末将告退！", false);
				return true;
			}, delegate()
			{
				this.TkEndMercenaryService();
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				HeroOfficialPosition heroOfficialPositionInForce = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				heroOfficialPositionInForce.GovernedByHero = heroObject;
				TKCampaign.Current.OfficialPositionSystem.HeroJoinForce(Hero.MainHero, heroObject.Clan.Kingdom.Name.ToString());
				bool flag = OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.PlayerReEnrollState == PlayerReEnrollState.AgreeWithDemote;
				if (flag)
				{
					TKCampaign.Current.OfficialPositionSystem.DemoteCharacter(Hero.MainHero, heroObject, heroObject.Clan.Kingdom.Name.ToString(), OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection.CachedReEnrollMilitaryOP, OfficialPositionDemoteReason.RE_ENROLL, true);
				}
				this.HasOfficial = true;
				ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, heroObject.Clan.Kingdom, true);
				this.ResetPlayerEnrollSession();
			}, 200, null, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_high_military_level_zhugong_scenario_reject_00", "op_re_enroll_high_military_level_zhugong_consider", "op_re_enroll_high_military_level_zhugong_scenario_reject_01", "{=xxxxx}汝昔日既然弃我而去，今日又何必重投旧主。[if:convo_mocking_revenge][ib:warrior2]", null, null, 199, null);
			campaignGameStarter.AddDialogLine("op_re_enroll_high_military_level_zhugong_scenario_reject_01", "op_re_enroll_high_military_level_zhugong_scenario_reject_01", "op_re_enroll_high_military_level_player_rejected_scenario_0", "{=xxxxx}今日不计较陈年旧事，但重新效力于我之一事，勿复再言！[if:convo_insulted][ib:warrior2]", null, null, 199, null);
			campaignGameStarter.AddPlayerLine("op_re_enroll_high_military_level_player_rejected_scenario_0", "op_re_enroll_high_military_level_player_rejected_scenario_0", "hero_leave", "如此，则告退了！", null, null, 199, null, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_camp_hello", "start", "op_player_camp_receive_set_from_junxuguan", "新面孔？嗯，待我查阅竹帛...\n\n姓名：{PLAYER_NAME}\n年龄：{PLAYER_AGE}\n{PLAYER_BIRTH_PLACE}\n\n欢迎加入我军。这是你的武器与甲胄，收下吧！", new ConversationSentence.OnConditionDelegate(this.conversation_op_junxuguan_camp_hello_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_camp_receive_set_from_junxuguan", "op_player_camp_receive_set_from_junxuguan", "op_junxuguan_camp_complete_give_player_set", "是！多谢长官！", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_op_player_camp_receive_set_from_junxuguan_on_consequence), 200, null, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_camp_complete_give_player_set", "op_junxuguan_camp_complete_give_player_set", "op_junxuguan_camp_hint_to_player", "很好...看起来甲胄的大小刚好合身。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_camp_hint_to_player", "op_junxuguan_camp_hint_to_player", "op_player_camp_thank_junxuguan", "军中劳苦，大家都是为了在乱世中生存...\n\n你先好好熟悉一下军营环境吧，有不懂的地方可以再来问我。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_camp_thank_junxuguan", "op_player_camp_thank_junxuguan", "close_window", "是！多谢长官。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_camp_hello_2", "start", "op_junxuguan_camp_introduce_0", "{PLAYER_NAME}，看起来你已经安顿好了。刚好有时间，我给你介绍一下你在军营内可以做的一些事情吧。", new ConversationSentence.OnConditionDelegate(this.conversation_op_junxuguan_camp_hello2_on_condition), null, 200, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_camp_introduce_0", "op_junxuguan_camp_introduce_0", "op_junxuguan_camp_introduce_1", "首先，战场厮杀虽然凶险，但也是快速获得军功的最佳途径。\n\n记住，你可以使用军功，在我这里兑换各类物资。\n这也是将军大人立下的规矩，希望藉此来激励军中的勇武之士。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_camp_introduce_1", "op_junxuguan_camp_introduce_1", "op_junxuguan_camp_introduce_2", "再者，军中每日会有操练，但倘若你尚有余力的话，有时候不妨来我这里寻一些额外的差事做一做。\n\n一来你可以锻炼自己除开厮杀以外的能力，二来嘛...如果你差事完成地出色，我这里也会有些许的奖励。", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_camp_introduce_2", "op_junxuguan_camp_introduce_2", "op_player_camp_thank_junxuguan_2", "最后，每一次我们在对敌战斗中获得了胜利后，你可以尽早来我这里看一看...\n\n这里届时可以兑换到我们从敌军那里缴获的各类战利品。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_camp_thank_junxuguan_2", "op_player_camp_thank_junxuguan_2", "close_window", "多谢讲解，我都记下了！", null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_report_to_general", "hero_main_options", "op_player_report_to_general", "{PLAYER_REPORT_TO_GENERAL}", new ConversationSentence.OnConditionDelegate(this.op_player_report_to_general_on_condition), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_listen_to_player_start", "op_player_report_to_general", "op_general_listen_to_player_start", "哦？{PLAYER_TITLE}有事但说无妨。", new ConversationSentence.OnConditionDelegate(this.op_general_listen_to_player_start_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_report_to_general_back", "op_general_listen_to_player_start", "lord_start", "{=xxxxx}並非緊要事務，容屬下稍後稟報。", null, null, 195, null, null);
			campaignGameStarter.AddPlayerLine("op_player_ask_for_promotion", "op_general_listen_to_player_start", "op_player_ask_for_promotion", "{PLAYER_ASK_FOR_PROMOTION}", new ConversationSentence.OnConditionDelegate(this.CanPlayerAskForPromotion), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_listen_to_player_ask_for_promotion_cannot", "op_player_ask_for_promotion", "op_general_offer_player_promotion_confirm_cannot", "{GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_CANNOT}", new ConversationSentence.OnConditionDelegate(this.op_general_listen_to_player_ask_for_promotion_cannot_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_general_offer_player_promotion_confirm_cannot", "op_general_offer_player_promotion_confirm_cannot", "lord_start", "{=xxxxx}多謝{" + DialogConstants.NpcTitle + "}告知，既如此，属下告退。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_listen_to_player_ask_for_promotion_give_option", "op_player_ask_for_promotion", "op_general_listen_to_player_ask_for_promotion_give_option", "{GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_GIVE_OPTION}", new ConversationSentence.OnConditionDelegate(this.op_general_listen_to_player_ask_for_promotion_give_option_on_condition), null, 200, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_general_offer_player_promotion_option", "op_general_listen_to_player_ask_for_promotion_give_option", "op_general_offer_player_promotion_option", "{PROMOTION_OPTION}", string.Empty, string.Empty, new ConversationSentence.OnConditionDelegate(this.op_general_offer_player_promotion_option_on_condition), new ConversationSentence.OnConsequenceDelegate(this.op_general_offer_player_promotion_option_on_consequence), 200, new ConversationSentence.OnClickableConditionDelegate(this.op_general_offer_player_promotion_option_on_clickable_condition));
			campaignGameStarter.AddPlayerLine("op_general_offer_player_promotion_option_cancel", "op_general_listen_to_player_ask_for_promotion_give_option", "lord_start", "{=xxxxx}多謝{" + DialogConstants.NpcTitle + "}告知，屬下想在升遷之前再多多積攢軍功...", new ConversationSentence.OnConditionDelegate(this.op_general_offer_player_promotion_option_cancel_on_condition), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_confirm_player_promotion", "op_general_offer_player_promotion_option", "op_general_confirm_player_promotion", "{=xxxxx}好！現擢爾為{PROMOTED_OP}。望：盡忠職守，襄助大業！", new ConversationSentence.OnConditionDelegate(this.op_general_confirm_player_promotion_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_general_for_promotion", "op_general_confirm_player_promotion", "op_general_send_player_promotion_reward", "{=xxxxx}屬下萬死不辭！", new ConversationSentence.OnConditionDelegate(this.op_player_thank_general_for_promotion_on_condition), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_send_player_promotion_reward", "op_general_send_player_promotion_reward", "op_player_receive_promotion_reward", "{=xxxxx}好！賜:甲胄一副，刀兵一柄，請將軍收下。", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_receive_promotion_reward", "op_player_receive_promotion_reward", "op_general_complete_player_promotion", "{=xxxxx}多謝{" + DialogConstants.NpcTitle + "}！", null, new ConversationSentence.OnConsequenceDelegate(this.op_player_receive_promotion_reward_on_consequence), 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_complete_player_promotion", "op_general_complete_player_promotion", "op_player_complete_promotion", "{=xxxxx}哈哈，好！將軍且先退下，好生練兵備戰！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_complete_promotion", "op_player_complete_promotion", "hero_leave", "{=xxxxx}是！屬下告退。", null, new ConversationSentence.OnConsequenceDelegate(this.op_player_complete_promotion), 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_hint_player_promotion_cannot_lead_alone", "op_general_offer_player_promotion_option", "op_general_hint_player_promotion_cannot_lead_alone", "{=xxxxx}哦？想要遷至這一軍職自無不可...只是屆時閣下就不可獨領一軍，必須隨主隊行進。不知將軍願意否？", new ConversationSentence.OnConditionDelegate(this.op_general_hint_player_promotion_cannot_lead_alone_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_general_for_hint_cannot_lead_alone_yes", "op_general_hint_player_promotion_cannot_lead_alone", "op_general_offer_player_promotion_option", "{=xxxxx}是！屬下還是願意跟隨主隊行動，並無意再繼續獨領一軍。", null, new ConversationSentence.OnConsequenceDelegate(this.op_player_thank_general_for_hint_cannot_lead_alone_yes_on_consequence), 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_general_for_hint_cannot_lead_alone_no", "op_general_hint_player_promotion_cannot_lead_alone", "lord_start", "{=xxxxx}屬下還是願意獨領一軍，至於升遷之事，我再另做決算吧。", null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_general_for_promotion_continue", "op_general_confirm_player_promotion", "op_player_thank_general_for_promotion_continue", "{=xxxxx}是！", new ConversationSentence.OnConditionDelegate(this.op_player_thank_general_for_promotion_continue_on_condition), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_hint_player_can_lead_alone", "op_player_thank_general_for_promotion_continue", "op_general_hint_player_can_lead_alone", "{=xxxxx}還有一件事：你現在的軍中資歷與展現出的能力，我已十分信任。如若你有意獨領一軍，只管行事，我中軍自有糧草輜重相助。", new ConversationSentence.OnConditionDelegate(this.op_general_confirm_player_promotion_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_general_for_hint_of_lead_alone", "op_general_hint_player_can_lead_alone", "op_general_send_player_promotion_reward", "{=xxxxx}是！多謝將軍信任！屬下領命！", null, new ConversationSentence.OnConsequenceDelegate(this.op_player_thank_general_for_hint_of_lead_alone_on_consequence), 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_general_for_promotion_continue_2", "op_general_confirm_player_promotion", "op_player_thank_general_for_promotion_continue_2", "{=xxxxx}是！", new ConversationSentence.OnConditionDelegate(this.op_player_thank_general_for_promotion_continue_2_on_condition), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_hint_player_can_touch_politics", "op_player_thank_general_for_promotion_continue_2", "op_general_hint_player_can_touch_politics", "{=xxxxx}此外，有一件要事囑咐你：自你擔任此官職之後，也算得上是登堂入室了，從此以後，你可以就我們境內的政策頒布提出意見，亦或是請求封賜一縣之地。希望將軍對日後的政務也多加留心。此外，既行將軍之事，日後恐怕無法再以偏營跟隨吾之左右，你當獨立成軍，秣馬厲兵，以待軍用！", new ConversationSentence.OnConditionDelegate(this.op_general_confirm_player_promotion_on_condition), null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_thank_general_for_hint_of_touch_politics", "op_general_hint_player_can_touch_politics", "op_general_send_player_promotion_reward", "{=xxxxx}是！多謝主公信任！屬下萬死不辭！", null, new ConversationSentence.OnConsequenceDelegate(this.op_player_thank_general_for_hint_of_touch_politics_on_consequence), 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_ask_for_town", "op_general_listen_to_player_start", "op_player_ask_for_town", "稟主公，末將請賜一城池，以為主公經營固守！", new ConversationSentence.OnConditionDelegate(this.CanPlayerAskForTown), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_listen_to_player_ask_for_town_give_option", "op_player_ask_for_town", "op_general_listen_to_player_ask_for_town_give_option", "{=xxxxx}原來如此，此刻確實有城池需要得力將領坐鎮，將軍不妨說說看對哪座城池的防務有興趣？", delegate()
			{
				List<Settlement> list = (from s in Hero.MainHero.Clan.Kingdom.Leader.Clan.Settlements
				where s.IsTown
				select s).ToList<Settlement>();
				bool flag = list.Count <= 1;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					int playerAskForTownMeritNeeded = this.GetPlayerAskForTownMeritNeeded();
					HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
					bool flag2 = heroActiveOfficialPosition != null;
					if (flag2)
					{
						bool flag3 = heroActiveOfficialPosition.Merit < playerAskForTownMeritNeeded;
						if (flag3)
						{
							result = false;
						}
						else
						{
							ConversationSentence.SetObjectsToRepeatOver(list, 5);
							result = true;
						}
					}
					else
					{
						result = false;
					}
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_general_listen_to_player_ask_for_town_reject_no_town", "op_player_ask_for_town", "op_general_listen_to_player_ask_for_town_reject", "{=xxxxx}只是目下並無合適交付將軍鎮守的城池，此事日後再議吧。", delegate()
			{
				List<Settlement> list = (from s in Hero.MainHero.Clan.Kingdom.Leader.Clan.Settlements
				where s.IsTown
				select s).ToList<Settlement>();
				return list.Count <= 1;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_general_listen_to_player_ask_for_town_reject_no_merit", "op_player_ask_for_town", "op_general_listen_to_player_ask_for_town_reject", "{=xxxxx}目下雖然有需要重將鎮守的城池，然而將軍此刻軍中威望與功勛稍有欠缺，恐難服眾。", delegate()
			{
				List<Settlement> list = (from s in Hero.MainHero.Clan.Kingdom.Leader.Clan.Settlements
				where s.IsTown
				select s).ToList<Settlement>();
				bool flag = list.Count <= 1;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					int playerAskForTownMeritNeeded = this.GetPlayerAskForTownMeritNeeded();
					HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
					bool flag2 = heroActiveOfficialPosition != null;
					if (flag2)
					{
						bool flag3 = heroActiveOfficialPosition.Merit < playerAskForTownMeritNeeded;
						result = flag3;
					}
					else
					{
						result = true;
					}
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_report_to_general_confirm_no_town", "op_general_listen_to_player_ask_for_town_reject", "lord_start", "{=xxxxx}是...末將告退。", null, null, 200, null, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_general_offer_player_town_option", "op_general_listen_to_player_ask_for_town_give_option", "op_general_offer_player_town_option", "{TOWN_OPTION}", string.Empty, string.Empty, delegate()
			{
				Settlement settlement = ConversationSentence.CurrentProcessedRepeatObject as Settlement;
				bool flag = settlement != null;
				bool result;
				if (flag)
				{
					ConversationSentence.SelectedRepeatLine.SetTextVariable("TOWN_OPTION", settlement.Name);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, delegate()
			{
				int playerAskForTownMeritNeeded = this.GetPlayerAskForTownMeritNeeded();
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag = heroActiveOfficialPosition != null;
				if (flag)
				{
					heroActiveOfficialPosition.ApplyMeritChange(-playerAskForTownMeritNeeded);
				}
				Settlement settlement = ConversationSentence.CurrentProcessedRepeatObject as Settlement;
				ChangeOwnerOfSettlementAction.ApplyByDefault(Hero.MainHero, settlement);
				this.settlementToGiveToPlayer = settlement;
			}, 200, null);
			campaignGameStarter.AddPlayerLine("op_general_offer_player_town_option_cancel", "op_general_listen_to_player_ask_for_town_give_option", "lord_start", "{=xxxxx}多謝主公告知，屬下還沒準備好城池防守事宜，容末將再做思考..", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_confirm_player_town", "op_general_offer_player_town_option", "op_general_confirm_player_town", "{=xxxxx}好！我將{TOWN_OFFER}交予將軍你來鎮守！希望將軍不負重托！", delegate()
			{
				MBTextManager.SetTextVariable("TOWN_OFFER", this.settlementToGiveToPlayer.EncyclopediaLinkWithName, false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_complete_town", "op_general_confirm_player_town", "hero_leave", "{=xxxxx}是！末將定然不負主公厚望！屬下告退。", null, delegate()
			{
				this.settlementToGiveToPlayer = null;
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_ask_for_influence", "op_general_listen_to_player_start", "op_player_ask_for_influence", "稟主公，末将请求能够更多地参与朝堂商议。", new ConversationSentence.OnConditionDelegate(this.CanPlayerExchangeMeritForInfluence), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_listen_to_player_ask_for_influence_give_option", "op_player_ask_for_influence", "op_general_listen_to_player_ask_for_influence_give_option", "{=xxxxx}原来如此...{" + DialogConstants.PlayerName + "}你久历战阵，倘若能在朝堂上有所建言，我等也定能有所得。只不过将军你能腾出多少精力来参与朝堂上的讨论呢？", delegate()
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag = heroActiveOfficialPosition != null && heroActiveOfficialPosition.IsOfficialForce();
				bool result;
				if (flag)
				{
					bool flag2 = heroActiveOfficialPosition.Merit >= 100;
					if (flag2)
					{
						List<object> list = new List<object>();
						int num = 1;
						while (heroActiveOfficialPosition.Merit / (100 * num) > 0 && 100 * num <= 1600)
						{
							list.Add(100 * num);
							num *= 2;
						}
						ConversationSentence.SetObjectsToRepeatOver(list, 5);
						MBTextManager.SetTextVariable(DialogConstants.PlayerName, Hero.MainHero.EncyclopediaLinkWithName, false);
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_general_listen_to_player_ask_for_influence_reject", "op_player_ask_for_influence", "op_general_listen_to_player_ask_for_influence_reject", "{=xxxxx}恐将军威望稍有不足，在朝堂之上难以施加影响，请将军先以军中事务为先！", delegate()
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag = heroActiveOfficialPosition != null && heroActiveOfficialPosition.IsOfficialForce();
				bool result;
				if (flag)
				{
					bool flag2 = heroActiveOfficialPosition.Merit >= 100;
					result = !flag2;
				}
				else
				{
					result = true;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_report_to_general_confirm_no_influence", "op_general_listen_to_player_ask_for_influence_reject", "lord_start", "{=xxxxx}是...末将告退。", null, null, 200, null, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_general_offer_player_influence_option", "op_general_listen_to_player_ask_for_influence_give_option", "op_general_offer_player_influence_option", "{INFLUENCE_EXCHANGE_OPTION}", string.Empty, string.Empty, delegate()
			{
				int num = int.Parse(ConversationSentence.CurrentProcessedRepeatObject.ToString());
				ConversationSentence.SelectedRepeatLine.SetTextVariable("INFLUENCE_EXCHANGE_OPTION", string.Format("{0}点功勛换取{1}点朝堂影响力", num, this.GetInfluenceByMerit(num)));
				return true;
			}, delegate()
			{
				int num = int.Parse(ConversationSentence.SelectedRepeatObject.ToString());
				TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, -num, false);
				GainKingdomInfluenceAction.ApplyForDefault(Hero.MainHero, (float)this.GetInfluenceByMerit(num));
				MBHelper.AddQuickInformation(string.Format("消耗了{0}点功勛，兑换了{1}点朝堂影响力。", num, this.GetInfluenceByMerit(num)), null);
			}, 200, null);
			campaignGameStarter.AddPlayerLine("op_general_offer_player_influence_option_cancel", "op_general_listen_to_player_ask_for_influence_give_option", "lord_start", "{=xxxxx}多谢主公告知，容末将再做考虑..", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_confirm_player_influence", "op_general_offer_player_influence_option", "op_general_confirm_player_influence", "{=xxxxx}好！我等也希望将军日后能在商议政策时，多有良策献上！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_complete_influence", "op_general_confirm_player_influence", "hero_leave", "{=xxxxx}是！末将定然不负主公厚望！属下告退。", null, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_ask_for_merge_party", "op_general_listen_to_player_start", "op_player_ask_for_merge_party", string.Concat(new string[]
			{
				"{=xxxxx}启禀{",
				DialogConstants.NpcTitle,
				"}，属下想要率所部回归中军，共同行动，听随{",
				DialogConstants.NpcTitle,
				"}号令。"
			}), new ConversationSentence.OnConditionDelegate(this.CanPlayerAskForMergingBack), null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_consider_merge_party", "op_player_ask_for_merge_party", "op_general_consider_merge_party", "{=xxxxx}既如此，本将即刻命人整理帐篷，清理空地，将军可速率所部入营同行！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_confirm_merge_party", "op_general_consider_merge_party", "hero_leave", "{=xxxxx}遵命！", null, new ConversationSentence.OnConsequenceDelegate(this.op_player_confirm_merge_party_on_consequence), 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_request_rejoin_to_general", "hero_main_options", "op_player_request_rejoin_to_general", "{PLAYER_REQUEST_REJOIN_TO_GENERAL}", delegate()
			{
				bool flag = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_WAIT_FOR_BELONGING_PARTY_REJOIN);
				bool result;
				if (flag)
				{
					OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
					Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
					bool flag2 = oneToOneConversationHero != TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader;
					if (flag2)
					{
						result = false;
					}
					else
					{
						MBTextManager.SetTextVariable("PLAYER_REQUEST_REJOIN_TO_GENERAL", new TextObject(string.Format("啟稟{0}，原軍中【{1}】{2}，請求歸隊！", OfficialPositionUtilities.GetHeroSGTitle(oneToOneConversationHero), heroActiveMilitaryOP.Name, Hero.MainHero.EncyclopediaLinkWithName), null), false);
						result = true;
					}
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_confirm_player_rejoin", "op_player_request_rejoin_to_general", "op_general_confirm_player_rejoin", "{=xxxxx}辛苦了！前番我軍不敵對手，軍中將士多有失散。今日足下克服萬難歸軍，實在是雪中送炭！我會著人與軍中司馬說明，此番重新歸隊，當記爾【中等功】一份！請回賬歇息，隨軍行進！", null, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_confirm_rejoin", "op_general_confirm_player_rejoin", "hero_leave", "{=xxxxx}遵命！", null, delegate()
			{
				Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
				TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(oneToOneConversationHero.PartyBelongedTo.Party, true);
				TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty = null;
				TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.Nil;
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				heroActiveOfficialPosition.ApplyMeritChange(100);
				MBInformationManager.AddQuickInformation(new TextObject("因為重新歸隊，記【中等功】一次，兌功勛【100】。", null), 0, null, "");
				TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_ENROLL_TO_OTHER_GENERAL);
				TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_TO_WAIT_FOR_BELONGING_PARTY_REJOIN);
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_request_transfer_to_general", "hero_main_options", "op_player_request_transfer_to_general", "{PLAYER_REQUEST_TRANSFER_TO_GENERAL}", delegate()
			{
				bool flag = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_CAN_ENROLL_TO_OTHER_GENERAL);
				bool result;
				if (flag)
				{
					HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
					OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
					Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
					bool flag2 = oneToOneConversationHero == TKCampaign.Current.PlayerCampSystem.GetPlayerLatestEnrolledPartyLeader();
					if (flag2)
					{
						result = false;
					}
					else
					{
						bool flag3 = oneToOneConversationHero == null || !oneToOneConversationHero.IsLord || oneToOneConversationHero.Clan == null || oneToOneConversationHero.Clan.Kingdom == null || oneToOneConversationHero.Clan.Kingdom.Name.ToString() != heroActiveOfficialPosition.Force;
						if (flag3)
						{
							result = false;
						}
						else
						{
							Hero playerLatestEnrolledPartyLeader = TKCampaign.Current.PlayerCampSystem.GetPlayerLatestEnrolledPartyLeader();
							MBTextManager.SetTextVariable("PLAYER_REQUEST_TRANSFER_TO_GENERAL", new TextObject(string.Format("啟稟{0}，小人原效力於{1}{2}帳下，任【{3}】一職。近日{4}中軍潰敗，兵將互不相識，若要重整旗鼓，恐尚需時日！因此小人請求暫入{5}帳下聽命，請求應允！", new object[]
							{
								OfficialPositionUtilities.GetHeroSGTitle(oneToOneConversationHero),
								playerLatestEnrolledPartyLeader.EncyclopediaLinkWithName,
								OfficialPositionUtilities.GetHeroSGTitle(playerLatestEnrolledPartyLeader),
								heroMilitaryOP.Name,
								OfficialPositionUtilities.GetHeroSGTitle(playerLatestEnrolledPartyLeader),
								OfficialPositionUtilities.GetHeroSGTitle(oneToOneConversationHero)
							}), null), false);
							result = true;
						}
					}
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_general_confirm_player_transfer", "op_player_request_transfer_to_general", "op_general_confirm_player_transfer", "{GENERAL_RESPONSE_TO_PLAYER_TRANSFER}", delegate()
			{
				Hero playerLatestEnrolledPartyLeader = TKCampaign.Current.PlayerCampSystem.GetPlayerLatestEnrolledPartyLeader();
				MBTextManager.SetTextVariable("GENERAL_RESPONSE_TO_PLAYER_TRANSFER", new TextObject(string.Format("閣下既然心系我軍大業，我又怎會不允？儘管放心，{0}{1}那邊我自會派人去分說，你且放心在我帳下聽命！", playerLatestEnrolledPartyLeader.EncyclopediaLinkWithName, OfficialPositionUtilities.GetHeroSGTitle(playerLatestEnrolledPartyLeader)), null), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_confirm_transfer", "op_general_confirm_player_transfer", "hero_leave", "{=xxxxx}多謝{" + DialogConstants.NpcTitle + "}", null, delegate()
			{
				Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
				TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(oneToOneConversationHero.PartyBelongedTo.Party, true);
				TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.Nil;
				TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty = null;
				TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_ENROLL_TO_OTHER_GENERAL);
				TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_TO_WAIT_FOR_BELONGING_PARTY_REJOIN);
			}, 200, null, null);
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0007F7C4 File Offset: 0x0007D9C4
		private void menu_player_in_camp_main_on_init(MenuCallbackArgs args)
		{
			bool flag = ((args != null) ? args.MenuContext : null) == null;
			if (flag)
			{
				TKLog.Instance.Error("args或MenuContext为null，初始化失败");
			}
			else
			{
				try
				{
					args.MenuContext.SetBackgroundMeshName("empire_arena");
					bool flag2 = TKCampaign.Current != null;
					if (flag2)
					{
						OfficialPositionJunXuGuanBehavior junXuGuan = TKCampaign.Current.JunXuGuan;
						if (junXuGuan != null)
						{
							junXuGuan.RevokeHunterForArmySession();
						}
						OfficialPositionJunXuGuanBehavior junXuGuan2 = TKCampaign.Current.JunXuGuan;
						if (junXuGuan2 != null)
						{
							junXuGuan2.RevokeRepairWeaponArmorSession();
						}
						OfficialPositionJunSiMaBehavior junSiMa = TKCampaign.Current.JunSiMa;
						if (junSiMa != null)
						{
							junSiMa.RevokePlayerVacation();
						}
						OfficialPositionJunSiMaBehavior junSiMa2 = TKCampaign.Current.JunSiMa;
						if (junSiMa2 != null)
						{
							junSiMa2.RevokeAsSentryEncounterSession();
						}
						OfficialPositionJunSiMaBehavior junSiMa3 = TKCampaign.Current.JunSiMa;
						if (junSiMa3 != null)
						{
							junSiMa3.RevokeTrainingInCampSession();
						}
						OfficialPositionEnrollPartyBehavior playerCampSystem = TKCampaign.Current.PlayerCampSystem;
						bool flag3 = playerCampSystem == null;
						if (flag3)
						{
							TKLog.Instance.Error("PlayerCampSystem为null，初始化失败");
						}
						else
						{
							PartyBase playerCurrentEnrolledParty = playerCampSystem.GetPlayerCurrentEnrolledParty();
							bool flag4 = playerCurrentEnrolledParty == null;
							if (flag4)
							{
								TKLog.Instance.Warning("玩家当前无参军部队，跳过后续初始化");
							}
							else
							{
								MobileParty mobileParty = playerCurrentEnrolledParty.MobileParty;
								bool flag5 = mobileParty == null;
								if (flag5)
								{
									TKLog.Instance.Error("参军部队的MobileParty为null");
									this.ShowDefaultErrorInquiry(playerCampSystem);
								}
								else
								{
									Hero leaderHero = mobileParty.LeaderHero;
									Hero owner = mobileParty.Owner;
									bool flag6 = leaderHero != null;
									OfficialPosition officialPosition;
									if (flag6)
									{
										OfficialPositionCoreBehavior officialPositionSystem = TKCampaign.Current.OfficialPositionSystem;
										officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveMilitaryOP(leaderHero) : null);
									}
									else
									{
										bool flag7 = owner != null;
										if (!flag7)
										{
											TKLog.Instance.Error("部队领袖和所有者均为null，触发部队解散逻辑");
											this.HandlePartyLeaderAndOwnerNull(playerCampSystem);
											return;
										}
										mobileParty.ChangePartyLeader(owner);
										leaderHero = mobileParty.LeaderHero;
										OfficialPositionCoreBehavior officialPositionSystem2 = TKCampaign.Current.OfficialPositionSystem;
										officialPosition = ((officialPositionSystem2 != null) ? officialPositionSystem2.GetHeroActiveMilitaryOP(owner) : null);
										TKLog.Instance.Warning<TextObject>("部队领袖为null，已重置为所有者{0}", owner.Name);
									}
									bool flag8 = officialPosition != null && leaderHero != null;
									if (flag8)
									{
										MBTextManager.SetTextVariable("PARTY_IDENTITY", string.Format("{0} {1}", officialPosition.Name, leaderHero.Name), false);
									}
									else
									{
										MBTextManager.SetTextVariable("PARTY_IDENTITY", "未知将领", false);
										TKLog.Instance.Warning("：部队将领官职为null，使用默认名称");
									}
									PartyBase partyToFollow = playerCampSystem.PartyToFollow;
									bool flag9 = partyToFollow != null && partyToFollow.MobileParty != null;
									if (flag9)
									{
										MobileParty mobileParty2 = partyToFollow.MobileParty;
										bool flag10 = mobileParty2.Army != null && mobileParty2.AttachedTo != null;
										string mobilePartyBehaviorText;
										if (flag10)
										{
											mobilePartyBehaviorText = CampaignUIHelper.GetMobilePartyBehaviorText(mobileParty2.Army.LeaderParty);
										}
										else
										{
											mobilePartyBehaviorText = CampaignUIHelper.GetMobilePartyBehaviorText(mobileParty2);
										}
										MBTextManager.SetTextVariable("PARTY_TARGET", mobilePartyBehaviorText, false);
									}
									else
									{
										MBTextManager.SetTextVariable("PARTY_TARGET", "无作战目标", false);
										TKLog.Instance.Warning("PartyToFollow为null，使用默认作战目标");
									}
									OfficialPositionCoreBehavior officialPositionSystem3 = TKCampaign.Current.OfficialPositionSystem;
									bool flag11 = officialPositionSystem3 == null;
									if (flag11)
									{
										TKLog.Instance.Error("OfficialPositionSystem为null，跳过玩家官职设置");
										this.SetDefaultPlayerOpVariables();
									}
									else
									{
										Hero mainHero = Hero.MainHero;
										CharacterObject playerCharacter = CharacterObject.PlayerCharacter;
										bool flag12 = mainHero == null || ((playerCharacter != null) ? playerCharacter.HeroObject : null) == null;
										if (flag12)
										{
											TKLog.Instance.Warning("玩家英雄对象为null，使用默认官职信息");
											this.SetDefaultPlayerOpVariables();
										}
										else
										{
											HeroOfficialPosition heroActiveOfficialPosition = officialPositionSystem3.GetHeroActiveOfficialPosition(playerCharacter.HeroObject);
											OfficialPosition heroActiveMilitaryOP = officialPositionSystem3.GetHeroActiveMilitaryOP(mainHero);
											MBTextManager.SetTextVariable("PLAYER_OP_ARMY", ((heroActiveMilitaryOP != null) ? heroActiveMilitaryOP.Name.ToString() : null) ?? "无官职", false);
											MBTextManager.SetTextVariable("PLAYER_OP_MERIT", ((heroActiveOfficialPosition != null) ? heroActiveOfficialPosition.Merit.ToString() : null) ?? "0", false);
											MBTextManager.SetTextVariable("PLAYER_OP_SALARY", ((heroActiveMilitaryOP != null) ? heroActiveMilitaryOP.DailyWage.ToString() : null) ?? "0", false);
										}
									}
									MBTextManager.SetTextVariable("PLAYER_ENROLL_DAY", playerCampSystem.EnrollTotalDay.ToString(), false);
									bool flag13 = Campaign.Current != null;
									if (flag13)
									{
										Campaign.Current.TimeControlMode = 0;
									}
									TKLog.Instance.Debug("军营主菜单初始化成功");
								}
							}
						}
					}
					else
					{
						TKLog.Instance.Warning("TKCampaign.Current为null，跳过Flags移除");
					}
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error("menu_player_in_camp_main_on_init执行异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
					InformationManager.ShowInquiry(new InquiryData("菜单初始化失败", "军营菜单加载出错，已自动恢复默认状态，不影响后续游戏", true, false, GameTexts.FindText("str_done", null).ToString(), string.Empty, delegate()
					{
						PlayerEncounter.Finish(true);
					}, null, "", 0f, null, null, null), true, false);
				}
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0007FCCC File Offset: 0x0007DECC
		private void HandlePartyLeaderAndOwnerNull(OfficialPositionEnrollPartyBehavior playerCampSystem)
		{
			OfficialPositionEnrollPartyBehavior playerCampSystem2 = playerCampSystem;
			Hero hero = (playerCampSystem2 != null) ? playerCampSystem2.GetPlayerLatestEnrolledPartyLeader() : null;
			string str = (hero != null) ? OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(hero) : "前任将领";
			InformationManager.ShowInquiry(new InquiryData("所部解散", str + "另有要职，所属部队已解散，我等可另投他军。", true, false, GameTexts.FindText("str_done", null).ToString(), string.Empty, delegate()
			{
				OfficialPositionEnrollPartyBehavior playerCampSystem3 = playerCampSystem;
				if (playerCampSystem3 != null)
				{
					playerCampSystem3.PlayerChangeEnrolledParty(null, true);
				}
				OfficialPositionEnrollPartyBehavior playerCampSystem4 = playerCampSystem;
				if (playerCampSystem4 != null)
				{
					playerCampSystem4.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_ENROLL_TO_OTHER_GENERAL);
				}
				PlayerEncounter.Finish(true);
			}, null, "", 0f, null, null, null), true, false);
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0007FD59 File Offset: 0x0007DF59
		private void SetDefaultPlayerOpVariables()
		{
			MBTextManager.SetTextVariable("PLAYER_OP_ARMY", "无官职", false);
			MBTextManager.SetTextVariable("PLAYER_OP_MERIT", "0", false);
			MBTextManager.SetTextVariable("PLAYER_OP_SALARY", "0", false);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0007FD90 File Offset: 0x0007DF90
		private void ShowDefaultErrorInquiry(OfficialPositionEnrollPartyBehavior playerCampSystem)
		{
			InformationManager.ShowInquiry(new InquiryData("部队信息异常", "当前参军部队信息出错，已自动退出该部队，可重新参军", true, false, GameTexts.FindText("str_done", null).ToString(), string.Empty, delegate()
			{
				OfficialPositionEnrollPartyBehavior playerCampSystem2 = playerCampSystem;
				if (playerCampSystem2 != null)
				{
					playerCampSystem2.PlayerChangeEnrolledParty(null, true);
				}
				PlayerEncounter.Finish(true);
			}, null, "", 0f, null, null, null), true, false);
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0007FDF4 File Offset: 0x0007DFF4
		private bool menu_option_player_in_camp_main_find_general_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 18;
			bool flag = this.hasPlayerMetWithGeneralFirstTime;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = Campaign.Current.GetCampaignBehavior<PlayerPromotionIssueBehavior>().CanPlayerMeetWithGeneral();
				if (flag2)
				{
					result = true;
				}
				else
				{
					TextObject textObject = null;
					result = this.CanPlayerReportToGeneralAskForPromotion(TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader, ref textObject);
				}
			}
			return result;
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0007FE4C File Offset: 0x0007E04C
		private void menu_player_in_camp_main_on_tick(MenuCallbackArgs args, CampaignTime campaignTime)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
			if (flag)
			{
				TextObject text = args.MenuContext.GameMenu.GetText();
				bool flag2 = TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty.Army != null && TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty.AttachedTo != null;
				if (flag2)
				{
					text.SetTextVariable("PARTY_TARGET", CampaignUIHelper.GetMobilePartyBehaviorText(TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty.Army.LeaderParty));
				}
				else
				{
					text.SetTextVariable("PARTY_TARGET", CampaignUIHelper.GetMobilePartyBehaviorText(TKCampaign.Current.PlayerCampSystem.PartyToFollow.MobileParty));
				}
			}
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0007FF1E File Offset: 0x0007E11E
		private void menu_option_player_in_camp_main_find_general_on_consequence(MenuCallbackArgs args)
		{
			ConversationHelper.MeetSomeoneOfTheTargetParty(TKCampaign.Current.PlayerCampSystem.PartyToFollow, PartyOfficer.General);
			this.hasPlayerMetWithGeneralFirstTime = true;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0007FF40 File Offset: 0x0007E140
		private void menu_option_player_in_camp_main_find_junxuguan_on_consequence(MenuCallbackArgs args)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_CLAIM_ENROLL_WEAPONS_ARMORS) || TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_GET_INTRODUCE_FROM_JUNXUGUAN);
			if (flag)
			{
				ConversationHelper.MeetSomeoneOfTheTargetParty(TKCampaign.Current.PlayerCampSystem.PartyToFollow, PartyOfficer.JunXuGuan);
			}
			else
			{
				GameMenu.SwitchToMenu("camp_junxuguan");
			}
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0007FFA4 File Offset: 0x0007E1A4
		private void menu_option_player_in_camp_main_find_junsima_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("camp_junsima");
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0007FFB4 File Offset: 0x0007E1B4
		private bool menu_option_op_as_soldier_back_to_self_camp_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 18;
			return true;
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0007FFCF File Offset: 0x0007E1CF
		private void game_menu_leave_on_consequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Finish(true);
			GameMenu.ExitToLast();
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x0007FFE0 File Offset: 0x0007E1E0
		private bool menu_option_player_in_camp_main_leave_party_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 16;
			bool flag = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).IsMediumLevelMilitaryOP() && !OfficialPositionUtilities.IsHeroZhuGong(TKCampaign.Current.PlayerCampSystem.GetPlayerLatestEnrolledPartyLeader());
				if (flag2)
				{
					result = true;
				}
				else
				{
					bool flag3 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).IsHighLevelMilitaryOP();
					result = flag3;
				}
			}
			return result;
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00080075 File Offset: 0x0007E275
		private void menu_option_player_in_camp_main_leave_party_on_consequence(MenuCallbackArgs args)
		{
			TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(null, true);
			PlayerEncounter.Finish(true);
			GameMenu.ExitToLast();
			EnrollPartyAction.Revoke();
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x000800A0 File Offset: 0x0007E2A0
		private bool conversation_op_general_enlist_ask_on_condition()
		{
			bool flag = this.EnrollPartyTalkWith == EnrollPartyTalkWith.General;
			if (flag)
			{
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				bool flag2 = TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty != null && !TKCampaign.Current.PlayerCampSystem.HasPlayerCompletedEnrollParty() && TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() == null && CharacterObject.OneToOneConversationCharacter != null && oneToOneConversationCharacter.IsHero;
				if (flag2)
				{
					Hero heroObject = oneToOneConversationCharacter.HeroObject;
					bool flag3 = !heroObject.IsPartyLeader || heroObject.PartyBelongedTo == null;
					if (flag3)
					{
						return false;
					}
					TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty = heroObject.PartyBelongedTo.Party;
					bool flag4 = this.EnrollPartyIntroType == EnrollPartyIntro.Nil;
					if (flag4)
					{
						return false;
					}
					bool flag5 = this.EnrollPartyIntroType == EnrollPartyIntro.BeginAsLowLevelMilitary;
					if (flag5)
					{
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero);
						OfficialPosition heroActiveMilitaryOP2 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(heroObject.Clan.Kingdom.Leader);
						TextObject textObject = null;
						bool flag6 = !heroObject.IsClanLeader;
						if (flag6)
						{
							textObject = new TextObject("吾乃是{FORCE_LEADER_NAME_WITH_OP}帐下，{GENERAL_NAME_WITH_OP}。方才军中司马有报，说有壮士意欲投军。未知足下有何本事？", null);
							textObject.SetTextVariable("FORCE_LEADER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Leader));
							textObject.SetTextVariable("GENERAL_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject));
						}
						else
						{
							bool flag7 = heroObject.IsClanLeader && !heroObject.IsKingdomLeader;
							if (flag7)
							{
								textObject = new TextObject("本将是{FORCE_LEADER_NAME_WITH_OP}治下，{GENERAL_NAME_WITH_OP}。方才军中司马有报，说有壮士意欲投军。只是不知足下有何本事？", null);
								textObject.SetTextVariable("FORCE_LEADER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Kingdom.Leader));
								textObject.SetTextVariable("GENERAL_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject));
							}
						}
						MBTextManager.SetTextVariable("ENROLL_GREETING", textObject.ToString(), false);
						return true;
					}
					bool flag8 = this.EnrollPartyIntroType == EnrollPartyIntro.BeginAsMediumLevelMilitary;
					if (flag8)
					{
						OfficialPosition heroActiveMilitaryOP3 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero);
						OfficialPosition heroActiveMilitaryOP4 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(heroObject.Clan.Kingdom.Leader);
						TextObject textObject2 = null;
						bool flag9 = !heroObject.IsClanLeader;
						if (flag9)
						{
							textObject2 = new TextObject("{GENERAL_WELCOME}吾乃是{FORCE_LEADER_NAME_WITH_OP}帐下，{GENERAL_NAME_WITH_OP}。未知阁下今日军中到访，有何见教？", null);
							textObject2.SetTextVariable("FORCE_LEADER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Leader));
							textObject2.SetTextVariable("GENERAL_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject));
							textObject2.SetTextVariable("GENERAL_WELCOME", string.Format("這不是{0}一地的名士{1}嗎？幸會！", Hero.MainHero.HomeSettlement.EncyclopediaLinkWithName, Hero.MainHero.EncyclopediaLinkWithName));
						}
						else
						{
							bool isClanLeader = heroObject.IsClanLeader;
							if (isClanLeader)
							{
								textObject2 = new TextObject("阁下莫非是{Player_HomeSettlement}一地的名士{Player_Name}？", null);
								MBTextManager.SetTextVariable("Player_HomeSettlement", Hero.MainHero.HomeSettlement.EncyclopediaLinkWithName, false);
								MBTextManager.SetTextVariable("Player_Name", Hero.MainHero.EncyclopediaLinkWithName, false);
							}
						}
						MBTextManager.SetTextVariable("ENROLL_GREETING", textObject2.ToString(), false);
						return true;
					}
					bool flag10 = this.EnrollPartyIntroType == EnrollPartyIntro.BeginAsHighLevelMilitary;
					if (flag10)
					{
						OfficialPosition heroActiveMilitaryOP5 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero);
						OfficialPosition heroActiveMilitaryOP6 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(heroObject.Clan.Kingdom.Leader);
						TextObject textObject3 = null;
						bool flag11 = !heroObject.IsClanLeader;
						if (flag11)
						{
							textObject3 = new TextObject("{GENERAL_WELCOME}吾乃是{FORCE_LEADER_NAME_WITH_OP}帐下，{GENERAL_NAME_WITH_OP}。未知阁下今日军中到访，有何要事？", null);
							textObject3.SetTextVariable("FORCE_LEADER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject.Clan.Leader));
							textObject3.SetTextVariable("GENERAL_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject));
							textObject3.SetTextVariable("GENERAL_WELCOME", string.Format("阁下莫非是远近闻名的名士{0}？幸會！", Hero.MainHero.EncyclopediaLinkWithName));
						}
						else
						{
							bool isClanLeader2 = heroObject.IsClanLeader;
							if (isClanLeader2)
							{
								textObject3 = new TextObject(string.Format("哎呀呀！这不是闻名遐迩的{0}吗？今日竟然有幸相见！来人！快快摆宴侍候！", Hero.MainHero.EncyclopediaLinkWithName), null);
							}
						}
						MBTextManager.SetTextVariable("ENROLL_GREETING", textObject3.ToString(), false);
						return true;
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x000804EF File Offset: 0x0007E6EF
		private void conversation_op_player_enlist_no_on_consequence()
		{
			this.ResetPlayerEnrollSession();
			PlayerEncounter.Finish(true);
			GameMenu.ExitToLast();
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00080508 File Offset: 0x0007E708
		private bool conversation_op_offer_player_worst_official_position_on_condition()
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			uint level = heroActiveMilitaryOP.Level;
			uint num = level;
			bool result;
			if (num != 0U)
			{
				result = false;
			}
			else
			{
				uint num2 = uint.Parse(Hero.MainHero.Clan.Tier.ToString());
				uint num3 = 0U;
				bool flag = PartyBase.MainParty.NumberOfRegularMembers >= 20;
				if (flag)
				{
					num3 = 1U;
				}
				else
				{
					bool flag2 = PartyBase.MainParty.NumberOfRegularMembers >= 45;
					if (flag2)
					{
						num3 = 2U;
					}
					else
					{
						bool flag3 = PartyBase.MainParty.NumberOfRegularMembers >= 75;
						if (flag3)
						{
							num3 = 3U;
						}
						else
						{
							bool flag4 = PartyBase.MainParty.NumberOfRegularMembers >= 110;
							if (flag4)
							{
								num3 = 4U;
							}
						}
					}
				}
				uint num4 = num2 + num3;
				OfficialPosition randomMilitaryOpAtLevel = TKCampaign.Current.OfficialPositionSystem.GetRandomMilitaryOpAtLevel(Hero.MainHero, num4);
				bool flag5 = randomMilitaryOpAtLevel != null;
				if (flag5)
				{
					TKLog.Instance.Debug(string.Format("玩家的初始军中职位：InitialLevel={0}，初始职位={1}", num4, randomMilitaryOpAtLevel.Name));
					this.cacheMilitaryOPToBePromotedTo = randomMilitaryOpAtLevel;
					MBTextManager.SetTextVariable("INITIAL_OP", randomMilitaryOpAtLevel.Name, false);
					result = true;
				}
				else
				{
					TKLog.Instance.Debug(string.Format("玩家的初始军中职位无法被选出。InitialLevel={0}", num4));
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00080664 File Offset: 0x0007E864
		private bool conversation_op_player_enlist_player_to_buy_official_position_on_condition()
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(CharacterObject.PlayerCharacter.HeroObject);
			List<OfficialPosition> upperLevelMilitaryOPsPromotableByJunSiMa = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByJunSiMa(heroActiveMilitaryOP, true, 2U);
			return upperLevelMilitaryOPsPromotableByJunSiMa != null && upperLevelMilitaryOPsPromotableByJunSiMa.Count > 0;
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x000806BC File Offset: 0x0007E8BC
		private bool conversation_op_player_enlist_consider_buy_higher_official_position_on_condition()
		{
			List<OfficialPosition> upperLevelMilitaryOPsPromotableByJunSiMa = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByJunSiMa(this.cacheMilitaryOPToBePromotedTo, true, 2U);
			bool flag = upperLevelMilitaryOPsPromotableByJunSiMa == null || upperLevelMilitaryOPsPromotableByJunSiMa.Count <= 0;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				ConversationSentence.SetObjectsToRepeatOver(upperLevelMilitaryOPsPromotableByJunSiMa, upperLevelMilitaryOPsPromotableByJunSiMa.Count);
				result = true;
			}
			return result;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x00080710 File Offset: 0x0007E910
		private bool conversation_op_player_enlist_choose_buy_official_position_on_condition()
		{
			OfficialPosition officialPosition = ConversationSentence.CurrentProcessedRepeatObject as OfficialPosition;
			bool flag = officialPosition != null;
			bool result;
			if (flag)
			{
				TextObject selectedRepeatLine = ConversationSentence.SelectedRepeatLine;
				string text = "BUY_OP";
				TextObject name = officialPosition.Name;
				selectedRepeatLine.SetTextVariable(text, ((name != null) ? name.ToString() : null) + string.Format(" {0}", (long)((ulong)(officialPosition.Level * 1000U) + (ulong)((long)(officialPosition.MeritNeeded * 100)))) + "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">");
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x00080790 File Offset: 0x0007E990
		private bool conversation_op_player_enlist_choose_buy_official_position_on_clickable_condition(out TextObject explanation)
		{
			OfficialPosition officialPosition = ConversationSentence.CurrentProcessedRepeatObject as OfficialPosition;
			bool flag = officialPosition != null;
			if (flag)
			{
				int num = (int)(officialPosition.Level * 1000U + (uint)(officialPosition.MeritNeeded * 100));
				bool flag2 = num > Hero.MainHero.Gold;
				if (flag2)
				{
					explanation = new TextObject("囊中羞涩，不足以购得官职...", null);
					return false;
				}
			}
			explanation = TextObject.Empty;
			return true;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x000807FC File Offset: 0x0007E9FC
		private void conversation_op_player_enlist_choose_buy_official_position_on_consequence()
		{
			OfficialPosition officialPosition = ConversationSentence.SelectedRepeatObject as OfficialPosition;
			ILogger instance = TKLog.Instance;
			string str = "你选择了购买这个官位：";
			TextObject name = officialPosition.Name;
			instance.Debug(str + ((name != null) ? name.ToString() : null));
			TKCampaign.Current.OfficialPositionSystem.HeroJoinForceWithInitialMilitaryOp(Hero.MainHero, TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero, TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero.Clan.Kingdom.Name.ToString(), officialPosition, 0);
			int num = (int)(officialPosition.Level * 1000U + (uint)(officialPosition.MeritNeeded * 100));
			GiveGoldAction.ApplyForCharacterToParty(Hero.MainHero, TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty, num, false);
			string str2 = "你购买了 ";
			TextObject name2 = officialPosition.Name;
			MBInformationManager.AddQuickInformation(new TextObject(str2 + ((name2 != null) ? name2.ToString() : null) + " 職位", null), 0, null, "");
			this.HasOfficial = true;
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x00080900 File Offset: 0x0007EB00
		private bool conversation_op_player_enlist_done_on_condition()
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty != null;
			bool result;
			if (flag)
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero);
				MBTextManager.SetTextVariable("PARTY_IDENTITY", heroActiveMilitaryOP.Name.ToString() + TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero.EncyclopediaLinkWithName.ToString(), false);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0008098C File Offset: 0x0007EB8C
		private void conversation_op_player_enlist_done_on_consequence()
		{
			this.TkEndMercenaryService();
			this.EnrollPartyTalkWith = EnrollPartyTalkWith.Nil;
			TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty, true);
			bool flag = !this._hasPlayerEnlistedInKingdom.Contains(TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().LeaderHero.Clan.Kingdom);
			if (flag)
			{
				TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_TO_CLAIM_ENROLL_WEAPONS_ARMORS);
				this._hasPlayerEnlistedInKingdom.Add(TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().LeaderHero.Clan.Kingdom);
			}
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_COMPLETE_ENROLL);
			this.HasOfficial = true;
			ChangeKingdomAction.ApplyByJoinToKingdom(Hero.MainHero.Clan, TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().LeaderHero.Clan.Kingdom, true);
			TKCampaign.Current.OfficialPositionSystem.HeroJoinForce(Hero.MainHero, TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().LeaderHero.Clan.Kingdom.Name.ToString());
			this.ResetPlayerEnrollSession();
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		private bool conversation_op_junxuguan_camp_hello_on_condition()
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNXUGUAN) && !TKCampaign.Current.PlayerCampSystem.IsInBattle && CharacterObject.OneToOneConversationCharacter == TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_CLAIM_ENROLL_WEAPONS_ARMORS);
			bool result;
			if (flag)
			{
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.Name, false);
				MBTextManager.SetTextVariable("PLAYER_AGE", OfficialPositionUtilities.NumToChinese((int)Hero.MainHero.Age), false);
				string text = "PLAYER_BIRTH_PLACE";
				TextObject encyclopediaLinkWithName = Hero.MainHero.HomeSettlement.EncyclopediaLinkWithName;
				MBTextManager.SetTextVariable(text, ((encyclopediaLinkWithName != null) ? encyclopediaLinkWithName.ToString() : null) + "郡人氏", false);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x00080BAC File Offset: 0x0007EDAC
		private void conversation_op_player_camp_receive_set_from_junxuguan_on_consequence()
		{
			ItemRoster enrollOrPromoteWeaponsArmorSet = JunXuGuanHelper.GetEnrollOrPromoteWeaponsArmorSet();
			InventoryManager.OpenScreenAsReceiveItems(enrollOrPromoteWeaponsArmorSet, new TextObject("领取入伍甲胄", null), null);
			TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_TO_CLAIM_ENROLL_WEAPONS_ARMORS);
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_TO_GET_INTRODUCE_FROM_JUNXUGUAN);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00080C00 File Offset: 0x0007EE00
		private bool conversation_op_junxuguan_camp_hello2_on_condition()
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNXUGUAN) && !TKCampaign.Current.PlayerCampSystem.IsInBattle && CharacterObject.OneToOneConversationCharacter == TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_GET_INTRODUCE_FROM_JUNXUGUAN);
			bool result;
			if (flag)
			{
				MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.Name, false);
				TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_TO_GET_INTRODUCE_FROM_JUNXUGUAN);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00080CAC File Offset: 0x0007EEAC
		private bool CanPlayerAskForPromotion()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = ((heroActiveOfficialPosition != null) ? heroActiveOfficialPosition.GovernedByHero : null) == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = heroActiveOfficialPosition.GovernedByHero == CharacterObject.OneToOneConversationCharacter.HeroObject;
				if (flag2)
				{
					OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
					List<OfficialPosition> upperLevelMilitaryOPsPromotableByJunSiMa = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByJunSiMa(heroActiveMilitaryOP, true, 1U);
					bool flag3 = upperLevelMilitaryOPsPromotableByJunSiMa == null || upperLevelMilitaryOPsPromotableByJunSiMa.Count <= 0;
					if (flag3)
					{
						bool flag4 = OfficialPositionUtilities.IsHeroGeneral(heroActiveOfficialPosition.GovernedByHero);
						if (flag4)
						{
							MBTextManager.SetTextVariable("PLAYER_ASK_FOR_PROMOTION", "稟將軍，關於屬下的軍中職務一事，希望能有所調動。", false);
						}
						bool flag5 = OfficialPositionUtilities.IsHeroDuDu(heroActiveOfficialPosition.GovernedByHero);
						if (flag5)
						{
							MBTextManager.SetTextVariable("PLAYER_ASK_FOR_PROMOTION", "稟都督，關於屬下的軍職一事，希望能有所調動。", false);
						}
						bool flag6 = OfficialPositionUtilities.IsHeroZhuGong(heroActiveOfficialPosition.GovernedByHero);
						if (flag6)
						{
							MBTextManager.SetTextVariable("PLAYER_ASK_FOR_PROMOTION", "稟主公，關於屬下的軍職一事，希望能有所調動。", false);
						}
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00080DC0 File Offset: 0x0007EFC0
		private bool op_player_report_to_general_on_condition()
		{
			Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
			bool flag;
			if (heroObject != null)
			{
				Clan clan = heroObject.Clan;
				if (clan != null && clan.Kingdom != null && Clan.PlayerClan.Kingdom != null)
				{
					flag = (heroObject.Clan.Kingdom == Clan.PlayerClan.Kingdom);
					goto IL_47;
				}
			}
			flag = false;
			IL_47:
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3 = this.CanPlayerAskForPromotion() || this.CanPlayerAskForTown() || this.CanPlayerExchangeMeritForInfluence() || this.CanPlayerAskForMergingBack();
				if (flag3)
				{
					bool flag4 = OfficialPositionUtilities.IsHeroGeneral(CharacterObject.OneToOneConversationCharacter.HeroObject);
					if (flag4)
					{
						MBTextManager.SetTextVariable("PLAYER_REPORT_TO_GENERAL", "稟将军，属下有事相商。", false);
					}
					bool flag5 = OfficialPositionUtilities.IsHeroDuDu(CharacterObject.OneToOneConversationCharacter.HeroObject);
					if (flag5)
					{
						MBTextManager.SetTextVariable("PLAYER_REPORT_TO_GENERAL", "参见都督，末将有事相商。", false);
					}
					bool flag6 = OfficialPositionUtilities.IsHeroZhuGong(CharacterObject.OneToOneConversationCharacter.HeroObject);
					if (flag6)
					{
						MBTextManager.SetTextVariable("PLAYER_REPORT_TO_GENERAL", "拜见主公！末将有事稟报。", false);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00080EC8 File Offset: 0x0007F0C8
		private bool op_general_listen_to_player_start_on_condition()
		{
			MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero), false);
			return true;
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00080EF4 File Offset: 0x0007F0F4
		private bool op_general_listen_to_player_ask_for_promotion_cannot_on_condition()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition == null || heroActiveOfficialPosition.GovernedByHero == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = OfficialPositionUtilities.IsHeroGeneral(heroActiveOfficialPosition.GovernedByHero);
				if (flag2)
				{
					bool flag3 = Campaign.Current.GetCampaignBehavior<PlayerPromotionIssueBehavior>().GetPlayerMilitaryOPToBePromoted() != null;
					if (flag3)
					{
						MBTextManager.SetTextVariable("GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_CANNOT", new TextObject("原来是此事。{PLAYER_TITLE}，本将近日已将汝之军中骁勇故事奏于{DUDU_TITLE}。今日将军之使者恰好抵达，汝可于军帐中与吾商议此事。", null), false);
						MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero), false);
						MBTextManager.SetTextVariable("DUDU_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(heroActiveOfficialPosition.GovernedByHero.Clan.Leader), false);
					}
					else
					{
						MBTextManager.SetTextVariable("GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_CANNOT", new TextObject("原来是此事。{PLAYER_TITLE}，汝虽为军中骁锐，然若欲更进一筹，尚需上奏于{DUDU_TITLE}以待裁夺。目下你我二人交情尚浅，待日后互增信任，本将自会遣使呈报{DUDU_TITLE}。意下如何？", null), false);
						MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero), false);
						MBTextManager.SetTextVariable("DUDU_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(heroActiveOfficialPosition.GovernedByHero.Clan.Leader), false);
					}
				}
				else
				{
					bool flag4 = OfficialPositionUtilities.IsHeroDuDu(heroActiveOfficialPosition.GovernedByHero);
					if (flag4)
					{
						bool flag5 = Campaign.Current.GetCampaignBehavior<PlayerPromotionIssueBehavior>().GetPlayerMilitaryOPToBePromoted() != null;
						if (flag5)
						{
							MBTextManager.SetTextVariable("GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_CANNOT", new TextObject("原来是此事。{PLAYER_TITLE}，今日主公之使者恰好抵达，汝可于军帐中与我商议此事。", null), false);
							MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero), false);
							MBTextManager.SetTextVariable("DUDU_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(heroActiveOfficialPosition.GovernedByHero.Clan.Leader), false);
						}
						else
						{
							MBTextManager.SetTextVariable("GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_CANNOT", new TextObject("原来是此事。{PLAYER_TITLE}，汝虽为吾帐下之骁将，然若欲更进一筹，尚需上奏于{ZHUGONG_TITLE}以待裁夺。目下你我二人交情尚浅，待日后互增信任，本将自会遣使呈报{ZHUGONG_TITLE}。意下如何？", null), false);
							MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero), false);
							MBTextManager.SetTextVariable("ZHUGONG_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(heroActiveOfficialPosition.GovernedByHero.Clan.Kingdom.Leader), false);
						}
					}
					else
					{
						bool flag6 = OfficialPositionUtilities.IsHeroZhuGong(heroActiveOfficialPosition.GovernedByHero);
						if (flag6)
						{
							MBTextManager.SetTextVariable("GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_CANNOT", new TextObject("{PLAYER_TITLE}之心意我已知之。目下时机未到，还望将军耐心等待。", null), false);
							MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero), false);
						}
					}
				}
				result = !this.op_general_listen_to_player_ask_for_promotion_give_option_on_condition();
			}
			return result;
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x00081128 File Offset: 0x0007F328
		private bool op_general_listen_to_player_ask_for_promotion_give_option_on_condition()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = ((heroActiveOfficialPosition != null) ? heroActiveOfficialPosition.GovernedByHero : null) == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				HashSet<OfficialPosition> hashSet = this.CanPlayerAskForFurtherPromotionFrom(heroActiveOfficialPosition);
				bool flag2 = hashSet == null || hashSet.Count <= 0;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = OfficialPositionUtilities.IsHeroGeneral(heroActiveOfficialPosition.GovernedByHero);
					if (flag3)
					{
						MBTextManager.SetTextVariable("GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_GIVE_OPTION", new TextObject("原来如此。在最近的几次战斗中，阁下作战勇猛，指挥得当，军中司马俱都记载下来，并与我陈说了。未知阁下有意于哪一个军中职务？", null), false);
						ConversationSentence.SetObjectsToRepeatOver(hashSet.ToList<OfficialPosition>(), hashSet.Count);
						result = true;
					}
					else
					{
						bool flag4 = OfficialPositionUtilities.IsHeroDuDu(heroActiveOfficialPosition.GovernedByHero);
						if (flag4)
						{
							MBTextManager.SetTextVariable("GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_GIVE_OPTION", new TextObject("原来是此事！以阁下现在的军中威望，确实也堪当更高的重任了！依本督看来，阁下已经可以胜任这些军中职务，不知意下如何？", null), false);
							ConversationSentence.SetObjectsToRepeatOver(hashSet.ToList<OfficialPosition>(), hashSet.Count);
							result = true;
						}
						else
						{
							bool flag5 = OfficialPositionUtilities.IsHeroZhuGong(heroActiveOfficialPosition.GovernedByHero);
							if (flag5)
							{
								MBTextManager.SetTextVariable("GENERAL_LISTEN_TO_PLAYER_ASK_FOR_PROMOTION_GIVE_OPTION", new TextObject("嗯...{PLAYER_TITLE}之心意我已知，眼下正有这几处要职尚有空缺，不知意下如何？", null), false);
								MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero), false);
								ConversationSentence.SetObjectsToRepeatOver(hashSet.ToList<OfficialPosition>(), hashSet.Count);
								result = true;
							}
							else
							{
								result = false;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x00081268 File Offset: 0x0007F468
		private HashSet<OfficialPosition> CanPlayerAskForFurtherPromotionFrom(HeroOfficialPosition playerOp)
		{
			bool flag = ((playerOp != null) ? playerOp.GovernedByHero : null) == null;
			HashSet<OfficialPosition> result;
			if (flag)
			{
				result = new HashSet<OfficialPosition>();
			}
			else
			{
				OfficialPosition playerCourtOp = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				HashSet<OfficialPosition> hashSet = null;
				bool flag2 = OfficialPositionUtilities.IsHeroGeneral(playerOp.GovernedByHero);
				if (flag2)
				{
					hashSet = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByGeneral(playerCourtOp, true, 1U).ToHashSet<OfficialPosition>();
				}
				else
				{
					bool flag3 = OfficialPositionUtilities.IsHeroDuDu(playerOp.GovernedByHero);
					if (flag3)
					{
						hashSet = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByDuDu(playerCourtOp, true, 1U).ToHashSet<OfficialPosition>();
					}
					else
					{
						bool flag4 = OfficialPositionUtilities.IsHeroZhuGong(playerOp.GovernedByHero);
						if (flag4)
						{
							hashSet = (from op in TKCampaign.Current.Military.GetKingdomAllUnlockedOpList(Clan.PlayerClan.Kingdom)
							where op.Level == playerCourtOp.Level + 1U
							select op).ToHashSet<OfficialPosition>();
							hashSet = hashSet.Union(TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByDuDu(playerCourtOp, true, 1U).ToHashSet<OfficialPosition>()).ToHashSet<OfficialPosition>();
							hashSet.RemoveWhere((OfficialPosition op) => op.ID == "sg_op_biebusima");
						}
					}
				}
				Dictionary<OfficialPosition, Hero> allCourtOfficialPosition2HeroAsDict = TKCampaign.Current.Military.GetAllCourtOfficialPosition2HeroAsDict(Clan.PlayerClan.Kingdom);
				foreach (KeyValuePair<OfficialPosition, Hero> keyValuePair in allCourtOfficialPosition2HeroAsDict)
				{
					bool flag5 = hashSet != null && hashSet.Contains(keyValuePair.Key) && keyValuePair.Value != null;
					if (flag5)
					{
						hashSet.Remove(keyValuePair.Key);
					}
				}
				result = hashSet;
			}
			return result;
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0008144C File Offset: 0x0007F64C
		private bool op_general_offer_player_promotion_option_on_condition()
		{
			OfficialPosition officialPosition = ConversationSentence.CurrentProcessedRepeatObject as OfficialPosition;
			bool flag = officialPosition != null;
			bool result;
			if (flag)
			{
				ConversationSentence.SelectedRepeatLine.SetTextVariable("PROMOTION_OPTION", officialPosition.Name);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x00081490 File Offset: 0x0007F690
		private void op_general_offer_player_promotion_option_on_consequence()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = ((heroActiveOfficialPosition != null) ? heroActiveOfficialPosition.GovernedByHero : null) == null;
			if (!flag)
			{
				TKLog.Instance.Debug("选择晋升官位:");
				OfficialPosition officialPosition = ConversationSentence.SelectedRepeatObject as OfficialPosition;
				ILogger instance = TKLog.Instance;
				string str = "你选择了晋升至这个官位：";
				TextObject name = officialPosition.Name;
				instance.Debug(str + ((name != null) ? name.ToString() : null));
				bool flag2 = TKCampaign.Current.PlayerCampSystem.IsPlayerLeadingOwnArmy();
				bool flag3 = flag2 && !officialPosition.CanPlayerControlHimself;
				if (flag3)
				{
					this.cacheMilitaryOPToBePromotedTo = officialPosition;
					this.toWarnPlayerCannotLeadAlone = true;
				}
				else
				{
					TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, heroActiveOfficialPosition.GovernedByHero, heroActiveOfficialPosition.GovernedByHero.Clan.Kingdom.ToString(), officialPosition, OfficialPositionPromoteReason.MERIT, true);
				}
			}
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0008157C File Offset: 0x0007F77C
		private bool op_general_offer_player_promotion_option_on_clickable_condition(out TextObject hint)
		{
			OfficialPosition officialPosition = ConversationSentence.CurrentProcessedRepeatObject as OfficialPosition;
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = officialPosition != null && heroActiveOfficialPosition != null;
			bool result;
			if (flag)
			{
				bool flag2 = heroActiveOfficialPosition.Merit >= officialPosition.MeritNeeded;
				if (flag2)
				{
					hint = TextObject.Empty;
					result = true;
				}
				else
				{
					hint = new TextObject(string.Format("尚欠缺军功{0}点。", officialPosition.MeritNeeded - heroActiveOfficialPosition.Merit), null);
					result = false;
				}
			}
			else
			{
				hint = TextObject.Empty;
				result = false;
			}
			return result;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x00081614 File Offset: 0x0007F814
		private bool op_general_offer_player_promotion_option_cancel_on_condition()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition == null || heroActiveOfficialPosition.GovernedByHero == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = OfficialPositionUtilities.IsHeroGeneral(heroActiveOfficialPosition.GovernedByHero);
				if (flag2)
				{
					MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_GENERAL, false);
					result = true;
				}
				else
				{
					bool flag3 = OfficialPositionUtilities.IsHeroDuDu(heroActiveOfficialPosition.GovernedByHero);
					if (flag3)
					{
						MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_DUDU, false);
						result = true;
					}
					else
					{
						bool flag4 = OfficialPositionUtilities.IsHeroZhuGong(heroActiveOfficialPosition.GovernedByHero);
						if (flag4)
						{
							MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_ZHUGONG, false);
							result = true;
						}
						else
						{
							result = false;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x000816C8 File Offset: 0x0007F8C8
		private bool op_general_confirm_player_promotion_on_condition()
		{
			bool flag = this.toWarnPlayerCannotLeadAlone;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				MBTextManager.SetTextVariable("PROMOTED_OP", TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).Name, false);
				result = true;
			}
			return result;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x00081710 File Offset: 0x0007F910
		private bool op_player_thank_general_for_promotion_on_condition()
		{
			bool flag = !this.hasPlayerEverLeadAlone && TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).CanPlayerControlHimself;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = !this.hasPlayerEverTouchPolitics && TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).CanPlayerInPolitics;
				result = !flag2;
			}
			return result;
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0008177B File Offset: 0x0007F97B
		private void op_player_receive_promotion_reward_on_consequence()
		{
			TKCampaign.Current.OfficialPositionSystem.GivePlayerPromotionReward();
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x00081790 File Offset: 0x0007F990
		private void op_player_complete_promotion()
		{
			TKCampaign.Current.OfficialPositionSystem.CompletePlayerPromotion(CharacterObject.OneToOneConversationCharacter.HeroObject.PartyBelongedTo.Party);
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				PlayerEncounter.Finish(false);
			}
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x000817D8 File Offset: 0x0007F9D8
		private bool op_general_hint_player_promotion_cannot_lead_alone_on_condition()
		{
			return this.toWarnPlayerCannotLeadAlone;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x000817FC File Offset: 0x0007F9FC
		private void op_player_thank_general_for_hint_cannot_lead_alone_yes_on_consequence()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition == null || heroActiveOfficialPosition.GovernedByHero == null;
			if (!flag)
			{
				TKLog.Instance.Debug(string.Format("晋升至官位:{0}", this.cacheMilitaryOPToBePromotedTo.Name));
				TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, heroActiveOfficialPosition.GovernedByHero, heroActiveOfficialPosition.GovernedByHero.Clan.Kingdom.ToString(), this.cacheMilitaryOPToBePromotedTo, OfficialPositionPromoteReason.MERIT, true);
				this.cacheMilitaryOPToBePromotedTo = null;
				this.toWarnPlayerCannotLeadAlone = false;
				TKCampaign.Current.JunSiMa.RevokePlayerVacation();
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x000818AC File Offset: 0x0007FAAC
		private bool op_player_thank_general_for_promotion_continue_on_condition()
		{
			return !this.hasPlayerEverLeadAlone && TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).CanPlayerControlHimself;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x000818EB File Offset: 0x0007FAEB
		private void op_player_thank_general_for_hint_of_lead_alone_on_consequence()
		{
			this.hasPlayerEverLeadAlone = true;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x000818F8 File Offset: 0x0007FAF8
		private bool op_player_thank_general_for_promotion_continue_2_on_condition()
		{
			return !this.hasPlayerEverTouchPolitics && TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).CanPlayerInPolitics;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x00081937 File Offset: 0x0007FB37
		private void op_player_thank_general_for_hint_of_touch_politics_on_consequence()
		{
			this.hasPlayerEverTouchPolitics = true;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x00081944 File Offset: 0x0007FB44
		private void op_player_confirm_merge_party_on_consequence()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = ((heroActiveOfficialPosition != null) ? heroActiveOfficialPosition.GovernedByHero : null) == null;
			if (!flag)
			{
				TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(heroActiveOfficialPosition.GovernedByHero.PartyBelongedTo.Party, true);
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				bool flag2 = heroActiveMilitaryOP.IsLowLevelMilitaryOP() && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_LEAVE_CAMP_FOR_VACATION);
				if (flag2)
				{
					TKCampaign.Current.JunSiMa.RevokePlayerVacation();
				}
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x000819E8 File Offset: 0x0007FBE8
		private bool CanPlayerReportToGeneral(Hero hero, ref TextObject generalTitle)
		{
			bool flag = hero != null;
			if (flag)
			{
				bool flag2 = OfficialPositionUtilities.IsHeroGeneral(hero);
				if (flag2)
				{
					generalTitle = new TextObject("稟將軍，屬下有事相商。", null);
					return true;
				}
				bool flag3 = OfficialPositionUtilities.IsHeroDuDu(hero);
				if (flag3)
				{
					generalTitle = new TextObject("參見都督，末將有事相商。", null);
					return true;
				}
				bool flag4 = OfficialPositionUtilities.IsHeroZhuGong(hero);
				if (flag4)
				{
					generalTitle = new TextObject("拜見主公！末將有事稟報。", null);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00081A5C File Offset: 0x0007FC5C
		private bool CanPlayerReportToGeneralAskForPromotion(Hero hero, ref TextObject generalTitle)
		{
			bool flag = hero != null;
			if (flag)
			{
				bool flag2 = OfficialPositionUtilities.IsHeroGeneral(hero);
				if (flag2)
				{
					List<OfficialPosition> upperLevelMilitaryOPsPromotableByGeneral = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByGeneral(TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(CharacterObject.PlayerCharacter.HeroObject), true, 1U);
					bool flag3 = upperLevelMilitaryOPsPromotableByGeneral != null && upperLevelMilitaryOPsPromotableByGeneral.Count > 0;
					if (flag3)
					{
						generalTitle = new TextObject("稟將軍，關於屬下的軍中職務一事，希望能有所調動。", null);
						return true;
					}
					return false;
				}
				else
				{
					bool flag4 = OfficialPositionUtilities.IsHeroDuDu(hero);
					if (flag4)
					{
						List<OfficialPosition> upperLevelMilitaryOPsPromotableByDuDu = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByDuDu(TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(CharacterObject.PlayerCharacter.HeroObject), true, 1U);
						bool flag5 = upperLevelMilitaryOPsPromotableByDuDu != null && upperLevelMilitaryOPsPromotableByDuDu.Count > 0;
						if (flag5)
						{
							generalTitle = new TextObject("稟都督，關於屬下的軍職一事，希望能有所調動。", null);
							return true;
						}
						return false;
					}
					else
					{
						bool flag6 = OfficialPositionUtilities.IsHeroZhuGong(hero);
						if (flag6)
						{
							List<OfficialPosition> upperLevelMilitaryOPsPromotableByZhuGong = TKCampaign.Current.OfficialPositionSystem.GetUpperLevelMilitaryOPsPromotableByZhuGong(TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(CharacterObject.PlayerCharacter.HeroObject), true, 1U);
							bool flag7 = upperLevelMilitaryOPsPromotableByZhuGong != null && upperLevelMilitaryOPsPromotableByZhuGong.Count > 0;
							if (flag7)
							{
								generalTitle = new TextObject("稟主公，關於屬下的軍職一事，希望能有所調動。", null);
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00081BB4 File Offset: 0x0007FDB4
		private void ResetPlayerEnrollSession()
		{
			TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty = null;
			TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.Nil;
			this.EnrollPartyTalkWith = EnrollPartyTalkWith.Nil;
			this.EnrollPartyIntroType = EnrollPartyIntro.Nil;
			this.IsMeetingDone = false;
			OfficialPositionMenuDialoguesBehavior.PlayerEnrollDialogTransientCollection = default(PlayerEnrollDialogTransientCollection);
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x00081C04 File Offset: 0x0007FE04
		private void TkEndMercenaryService()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			Hero hero = null;
			bool flag = Hero.OneToOneConversationHero != null;
			if (flag)
			{
				hero = Hero.OneToOneConversationHero;
			}
			else
			{
				bool flag2 = heroActiveOfficialPosition != null;
				if (flag2)
				{
					hero = heroActiveOfficialPosition.GovernedByHero;
				}
			}
			bool flag3 = hero != null && Hero.MainHero.Clan.Kingdom == hero.Clan.Kingdom;
			if (flag3)
			{
				Hero.MainHero.Clan.EndMercenaryService(false);
			}
			else
			{
				bool isUnderMercenaryService = Clan.PlayerClan.IsUnderMercenaryService;
				if (isUnderMercenaryService)
				{
					Hero.MainHero.Clan.EndMercenaryService(true);
				}
			}
			GainKingdomInfluenceAction.ApplyForJoiningFaction(Hero.MainHero, Campaign.Current.Models.VassalRewardsModel.InfluenceReward);
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00081CD4 File Offset: 0x0007FED4
		private bool CanPlayerAskForTown()
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			return heroActiveMilitaryOP != null && heroActiveMilitaryOP.IsHighLevelMilitaryOP() && OfficialPositionUtilities.IsHeroZhuGong(CharacterObject.OneToOneConversationCharacter.HeroObject);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00081D24 File Offset: 0x0007FF24
		private int GetPlayerAskForTownMeritNeeded()
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			int lowestGeneralLevelOpLevel = TKCampaign.Current.OfficialPositionSystem.GetLowestGeneralLevelOpLevel();
			int num = Hero.MainHero.Clan.Settlements.Count((Settlement x) => x.IsTown);
			int num2 = Math.Max(0, num * (int)(1000U - 100U * (heroActiveMilitaryOP.Level - (uint)lowestGeneralLevelOpLevel)));
			int num3 = (int)(2000U - 100U * (heroActiveMilitaryOP.Level - (uint)lowestGeneralLevelOpLevel));
			return num2 + num3;
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00081DC4 File Offset: 0x0007FFC4
		private bool CanPlayerExchangeMeritForInfluence()
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			return heroActiveMilitaryOP.IsHighLevelMilitaryOP() && OfficialPositionUtilities.IsHeroZhuGong(CharacterObject.OneToOneConversationCharacter.HeroObject);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x00081E10 File Offset: 0x00080010
		private int GetInfluenceByMerit(int merit)
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			int highestGeneralLevelOpLevel = TKCampaign.Current.OfficialPositionSystem.GetHighestGeneralLevelOpLevel();
			int lowestGeneralLevelOpLevel = TKCampaign.Current.OfficialPositionSystem.GetLowestGeneralLevelOpLevel();
			float num = (float)((ulong)heroActiveMilitaryOP.Level - (ulong)((long)lowestGeneralLevelOpLevel)) / (float)(highestGeneralLevelOpLevel - lowestGeneralLevelOpLevel);
			num *= 0.65f;
			return (int)((float)merit * (1f + num) / 10f);
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x00081E84 File Offset: 0x00080084
		private bool CanPlayerAskForMergingBack()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition == null || heroActiveOfficialPosition.GovernedByHero == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = Settlement.CurrentSettlement != null;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = TKCampaign.Current.PlayerCampSystem.IsPlayerLeadingOwnArmy() && CharacterObject.OneToOneConversationCharacter.HeroObject == heroActiveOfficialPosition.GovernedByHero;
					if (flag3)
					{
						bool flag4 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_WAIT_FOR_BELONGING_PARTY_REJOIN);
						if (flag4)
						{
							return false;
						}
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
						bool flag5 = !heroActiveMilitaryOP.IsHighLevelMilitaryOP();
						if (flag5)
						{
							return true;
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00081F50 File Offset: 0x00080150
		private static string GetLocalizationID(string id)
		{
			return string.Format(OfficialPositionMenuDialoguesBehavior.TextObjectLocalizationPrefix, id);
		}

		// Token: 0x04000680 RID: 1664
		private bool hasPlayerMetWithGeneralFirstTime;

		// Token: 0x04000681 RID: 1665
		private bool hasPlayerEverLeadAlone;

		// Token: 0x04000682 RID: 1666
		private bool hasPlayerEverTouchPolitics;

		// Token: 0x04000683 RID: 1667
		private List<Kingdom> _hasPlayerEnlistedInKingdom = new List<Kingdom>();

		// Token: 0x04000684 RID: 1668
		private Settlement settlementToGiveToPlayer;

		// Token: 0x04000685 RID: 1669
		private OfficialPosition cacheMilitaryOPToBePromotedTo;

		// Token: 0x04000686 RID: 1670
		private bool toWarnPlayerCannotLeadAlone;

		// Token: 0x04000687 RID: 1671
		public EnrollPartyTalkWith EnrollPartyTalkWith;

		// Token: 0x04000688 RID: 1672
		public EnrollPartyIntro EnrollPartyIntroType;

		// Token: 0x04000689 RID: 1673
		public bool IsMeetingDone;

		// Token: 0x0400068A RID: 1674
		public bool HasOfficial;

		// Token: 0x0400068B RID: 1675
		private static PlayerEnrollDialogTransientCollection PlayerEnrollDialogTransientCollection;

		// Token: 0x0400068C RID: 1676
		private static string TextObjectLocalizationPrefix = "opc_enroll_{0}";
	}
}
