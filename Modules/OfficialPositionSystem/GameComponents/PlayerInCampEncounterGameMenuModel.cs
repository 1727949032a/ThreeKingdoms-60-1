using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Companion.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.GameComponents
{
	// Token: 0x02000185 RID: 389
	public class PlayerInCampEncounterGameMenuModel : DefaultEncounterGameMenuModel
	{
		// Token: 0x06000BCC RID: 3020 RVA: 0x0006CDC0 File Offset: 0x0006AFC0
		public override string GetEncounterMenu(PartyBase attackerParty, PartyBase defenderParty, out bool startBattle, out bool joinBattle)
		{
			string encounterMenu = base.GetEncounterMenu(attackerParty, defenderParty, ref startBattle, ref joinBattle);
			bool isMeetingDone = TKCampaign.Current.OfficialPositionMenuDialogues.IsMeetingDone;
			string result;
			if (isMeetingDone)
			{
				result = "player_in_camp_meeting";
			}
			else
			{
				Hero belongingPartyLeader = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader;
				bool flag = encounterMenu == "join_encounter";
				if (flag)
				{
					bool flag2 = belongingPartyLeader != null && belongingPartyLeader.IsAlive && TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
					if (flag2)
					{
						return "player_in_camp_join_encounter";
					}
				}
				else
				{
					bool flag3 = encounterMenu == "join_siege_event";
					if (flag3)
					{
						bool flag4 = belongingPartyLeader != null && belongingPartyLeader.IsAlive && TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
						if (flag4)
						{
							return "player_in_camp_join_siege";
						}
					}
					else
					{
						bool flag5 = encounterMenu == "encounter_meeting";
						if (flag5)
						{
							bool flag6 = belongingPartyLeader != null && belongingPartyLeader.IsAlive && TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
							if (flag6)
							{
								return "player_in_camp_meeting";
							}
							bool flag7 = (!Hero.MainHero.Clan.MapFaction.IsKingdomFaction || Clan.PlayerClan.IsUnderMercenaryService) && !TKCampaign.Current.OfficialPositionSystem.IsHeroCurrentInOfficialForce(Hero.MainHero) && belongingPartyLeader == null;
							if (flag7)
							{
								PartyBase encounteredPartyBase = base.GetEncounteredPartyBase(attackerParty, defenderParty);
								bool flag8 = !encounteredPartyBase.MapFaction.IsAtWarWith(Clan.PlayerClan) && encounteredPartyBase.IsMobile && encounteredPartyBase.MobileParty.IsLordParty && encounteredPartyBase.MobileParty.LeaderHero != null && encounteredPartyBase.LeaderHero.Clan.MapFaction.IsKingdomFaction;
								if (flag8)
								{
									TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty = encounteredPartyBase;
									HeroOfficialPosition heroOfficialPositionInForce = TKCampaign.Current.OfficialPositionSystem.GetHeroOfficialPositionInForce(Hero.MainHero, encounteredPartyBase.LeaderHero.Clan.Kingdom.Name.ToString());
									bool flag9 = !TKCampaign.Current.OfficialPositionSystem.HasHeroServedAnyOfficialForce(Hero.MainHero) || heroOfficialPositionInForce == null;
									if (flag9)
									{
										TKLog.Official.Debug("[參軍事件/對話觸發]。原因：玩家不從屬於任何勢力，且沒有當前相遇部隊所屬勢力的任職經歷。");
										TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.NewEnroll;
										bool flag10 = Hero.MainHero.Clan.Tier == 1 && TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty.LeaderHero.IsKingdomLeader;
										if (flag10)
										{
											TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.JunSiMa;
											TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsSoldier;
										}
										else
										{
											bool flag11 = Hero.MainHero.Clan.Tier == 1;
											if (flag11)
											{
												TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.General;
												TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsLowLevelMilitary;
											}
											else
											{
												bool flag12 = Hero.MainHero.Clan.Tier == 2;
												if (flag12)
												{
													TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.General;
													TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsMediumLevelMilitary;
												}
												else
												{
													bool flag13 = Hero.MainHero.Clan.Tier > 2;
													if (flag13)
													{
														TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.General;
														TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsHighLevelMilitary;
													}
													else
													{
														TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.JunSiMa;
														TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsSoldier;
													}
												}
											}
										}
									}
									else
									{
										bool flag14 = heroOfficialPositionInForce != null;
										if (flag14)
										{
											OfficialPosition heroMilitaryOP = heroOfficialPositionInForce.GetHeroMilitaryOP();
											bool flag15 = heroMilitaryOP == null;
											if (flag15)
											{
												TKLog.Official.Debug("[參軍事件/對話觸發]。原因：玩家之前效力於該勢力，但沒有該勢力處的【軍中職務】。");
												TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.NewEnroll;
												TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.JunSiMa;
												TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsSoldier;
											}
											else
											{
												bool flag16 = Clan.PlayerClan.Tier == 0 && heroMilitaryOP.IsLowLevelMilitaryOP();
												if (flag16)
												{
													TKLog.Official.Debug("[參軍事件/對話觸發]。原因：玩家之前效力過該勢力，且最高只做到了【低階官職】。");
													TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.ReEnrollToForceWithLowLevelOP;
													TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.JunSiMa;
													TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsSoldier;
												}
												else
												{
													bool flag17 = heroMilitaryOP.IsLowLevelMilitaryOP();
													if (flag17)
													{
														TKLog.Official.Debug("[參軍事件/對話觸發]。原因：玩家之前效力過該勢力，且最高只做到了【低階官職】。");
														TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.ReEnrollToForceWithLowLevelOP;
														TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.General;
														TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsLowLevelMilitary;
													}
												}
												bool flag18 = heroMilitaryOP.IsMediumLevelMilitaryOP();
												if (flag18)
												{
													TKLog.Official.Debug("[參軍事件/對話觸發]。原因：玩家之前效力過該勢力，且最高做到了【中階官職】。");
													TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.ReEnrollToForceWithMediumLevelOP;
													TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.General;
													TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsLowLevelMilitary;
												}
												bool flag19 = heroMilitaryOP.IsHighLevelMilitaryOP();
												if (flag19)
												{
													TKLog.Official.Debug("[參軍事件/對話觸發]。原因：玩家之前效力過該勢力，且最高做到了【高階官職】。");
													TKCampaign.Current.PlayerCampSystem.PlayerEnrollPartyType = PlayerEnrollPartyType.ReEnrollToForceWithHighLevelOP;
													TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyTalkWith = EnrollPartyTalkWith.General;
													TKCampaign.Current.OfficialPositionMenuDialogues.EnrollPartyIntroType = EnrollPartyIntro.BeginAsLowLevelMilitary;
												}
											}
										}
									}
									return "player_in_camp_meeting";
								}
							}
						}
					}
				}
				result = encounterMenu;
			}
			return result;
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0006D324 File Offset: 0x0006B524
		public override string GetGenericStateMenu()
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.PartyToFollow != null && TKCampaign.Current.PlayerCampSystem.IsInBattle && MapEvent.PlayerMapEvent == null;
			if (flag)
			{
				bool winLastBattle = Campaign.Current.GetCampaignBehavior<PlayerInCampBehavior>().WinLastBattle;
				bool flag2 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
				if (flag2)
				{
					bool flag3 = winLastBattle;
					if (flag3)
					{
						return "camp_junsima_doing_sentry_end_battle";
					}
					return "camp_junsima_doing_sentry_end_battle_end_battle_fail";
				}
				else
				{
					bool flag4 = winLastBattle;
					if (flag4)
					{
						return "player_in_camp_battle_end";
					}
				}
			}
			bool flag5 = Campaign.Current.GetCampaignBehavior<TKCompanionCoreBehavior>().GetSoldiersCouldBePromoted().Count > 0;
			string result;
			if (flag5)
			{
				result = "menu_op_player_to_promote_soldier_to_companion";
			}
			else
			{
				bool flag6 = TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
				if (flag6)
				{
					bool flag7 = MobileParty.MainParty.MapEvent != null;
					if (!flag7)
					{
						return "player_in_camp_main";
					}
					bool flag8 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY) && Campaign.Current.GetCampaignBehavior<OfficialPositionJunSiMaBehavior>().IsInSentryBattle();
					if (flag8)
					{
						return "camp_junsima_doing_sentry_start_battle";
					}
				}
				result = base.GetGenericStateMenu();
			}
			return result;
		}
	}
}
