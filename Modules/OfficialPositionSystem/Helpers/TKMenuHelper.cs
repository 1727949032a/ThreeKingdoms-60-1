using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers
{
	// Token: 0x0200015E RID: 350
	public static class TKMenuHelper
	{
		// Token: 0x06000B5B RID: 2907 RVA: 0x00068724 File Offset: 0x00066924
		public static bool EncounterAttackCondition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 12;
			bool flag = MapEvent.PlayerMapEvent == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				MapEvent battle = PlayerEncounter.Battle;
				Settlement settlement = (battle != null) ? battle.MapEventSettlement : null;
				bool flag2 = battle != null && settlement != null && settlement.IsFortification && battle.IsSiegeAssault && PlayerSiege.PlayerSiegeEvent != null && !PlayerSiege.PlayerSiegeEvent.BesiegerCamp.IsPreparationComplete;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = battle != null && (battle.HasTroopsOnBothSides() || battle.IsSiegeAssault) && MapEvent.PlayerMapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide) != null;
					bool isWounded = Hero.MainHero.IsWounded;
					if (isWounded)
					{
						args.Tooltip = new TextObject("{=UL8za0AO}You are wounded.", null);
						args.IsEnabled = false;
					}
					result = flag3;
				}
			}
			return result;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00068800 File Offset: 0x00066A00
		public static void EncounterAttackConsequence(MenuCallbackArgs args)
		{
			MapEvent battle = PlayerEncounter.Battle;
			PartyBase leaderParty = battle.GetLeaderParty(PartyBase.MainParty.OpponentSide);
			BeHostileAction.ApplyEncounterHostileAction(PartyBase.MainParty, leaderParty);
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				Settlement mapEventSettlement = MobileParty.MainParty.MapEvent.MapEventSettlement;
				bool flag2 = mapEventSettlement != null && !battle.IsSallyOut && !battle.IsSiegeOutside;
				if (flag2)
				{
					bool isFortification = mapEventSettlement.IsFortification;
					if (isFortification)
					{
						bool isRaid = battle.IsRaid;
						if (isRaid)
						{
							PlayerEncounter.StartVillageBattleMission();
						}
						else
						{
							bool isSiegeAmbush = battle.IsSiegeAmbush;
							if (isSiegeAmbush)
							{
								PlayerEncounter.StartSiegeAmbushMission();
							}
							else
							{
								bool isSiegeAssault = battle.IsSiegeAssault;
								if (isSiegeAssault)
								{
									bool flag3 = PlayerSiege.PlayerSiegeEvent == null && PartyBase.MainParty.Side == 1;
									if (flag3)
									{
										PlayerSiege.StartPlayerSiege(MobileParty.MainParty.Party.Side, false, mapEventSettlement);
									}
									else
									{
										bool flag4 = PlayerSiege.PlayerSiegeEvent != null;
										if (flag4)
										{
											bool flag5 = !PlayerSiege.PlayerSiegeEvent.GetSiegeEventSide(Extensions.GetOppositeSide(PlayerSiege.PlayerSide)).GetInvolvedPartiesForEventType(5).Any((PartyBase party) => party.NumberOfHealthyMembers > 0);
											if (flag5)
											{
												PlayerEncounter.Update();
												return;
											}
										}
										bool flag6 = PlayerSiege.BesiegedSettlement != null && PlayerSiege.BesiegedSettlement.CurrentSiegeState == 1;
										if (flag6)
										{
											FlattenedTroopRoster priorityListForLordsHallFightMission = Campaign.Current.Models.SiegeLordsHallFightModel.GetPriorityListForLordsHallFightMission(MapEvent.PlayerMapEvent, 0, Campaign.Current.Models.SiegeLordsHallFightModel.MaxDefenderSideTroopCount);
											int num = MathF.Max(1, MathF.Min(Campaign.Current.Models.SiegeLordsHallFightModel.MaxAttackerSideTroopCount, MathF.Round((float)priorityListForLordsHallFightMission.Troops.Count<CharacterObject>() * Campaign.Current.Models.SiegeLordsHallFightModel.AttackerDefenderTroopCountRatio)));
											TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
											PartyBase partyToFollow = TKCampaign.Current.PlayerCampSystem.PartyToFollow;
											bool flag7 = partyToFollow != null;
											MobileParty mobileParty;
											if (flag7)
											{
												mobileParty = ((partyToFollow.MobileParty.Army != null) ? partyToFollow.MobileParty.Army.LeaderParty : partyToFollow.MobileParty);
												troopRoster.Add(MobileParty.MainParty.MemberRoster);
											}
											else
											{
												mobileParty = ((MobileParty.MainParty.Army != null) ? MobileParty.MainParty.Army.LeaderParty : MobileParty.MainParty);
											}
											troopRoster.Add(mobileParty.MemberRoster);
											foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
											{
												troopRoster.Add(mobileParty2.MemberRoster);
											}
											TroopRoster troopRoster2 = TroopRoster.CreateDummyTroopRoster();
											FlattenedTroopRoster flattenedTroopRoster = troopRoster.ToFlattenedRoster();
											flattenedTroopRoster.RemoveIf((FlattenedTroopRosterElement x) => x.IsWounded);
											troopRoster2.Add(MobilePartyHelper.GetStrongestAndPriorTroops(flattenedTroopRoster, num, true));
											args.MenuContext.OpenTroopSelection(troopRoster, troopRoster2, (CharacterObject character) => !character.IsPlayerCharacter, new Action<TroopRoster>(TKMenuHelper.LordsHallTroopRosterManageDone), num, num);
										}
										else
										{
											PlayerSiege.StartSiegeMission(mapEventSettlement);
										}
									}
								}
							}
						}
					}
					else
					{
						bool isVillage = mapEventSettlement.IsVillage;
						if (isVillage)
						{
							PlayerEncounter.StartVillageBattleMission();
						}
						else
						{
							bool isHideout = mapEventSettlement.IsHideout;
							if (isHideout)
							{
								CampaignMission.OpenHideoutBattleMission("sea_bandit_a", null);
							}
						}
					}
				}
				else
				{
					MapPatchData mapPatchAtPosition = Campaign.Current.MapSceneWrapper.GetMapPatchAtPosition(MobileParty.MainParty.Position2D);
					string battleSceneForMapPatch = PlayerEncounter.GetBattleSceneForMapPatch(mapPatchAtPosition);
					MissionInitializerRecord missionInitializerRecord;
					missionInitializerRecord..ctor(battleSceneForMapPatch);
					missionInitializerRecord.TerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace);
					missionInitializerRecord.DamageToPlayerMultiplier = Campaign.Current.Models.DifficultyModel.GetDamageToPlayerMultiplier();
					missionInitializerRecord.DamageToFriendsMultiplier = Campaign.Current.Models.DifficultyModel.GetPlayerTroopsReceivedDamageMultiplier();
					missionInitializerRecord.DamageFromPlayerToFriendsMultiplier = Campaign.Current.Models.DifficultyModel.GetPlayerTroopsReceivedDamageMultiplier();
					missionInitializerRecord.NeedsRandomTerrain = false;
					missionInitializerRecord.PlayingInCampaignMode = true;
					missionInitializerRecord.RandomTerrainSeed = MBRandom.RandomInt(10000);
					missionInitializerRecord.AtmosphereOnCampaign = Campaign.Current.Models.MapWeatherModel.GetAtmosphereModel(MobileParty.MainParty.GetLogicalPosition());
					missionInitializerRecord.SceneHasMapPatch = true;
					missionInitializerRecord.DecalAtlasGroup = 2;
					missionInitializerRecord.PatchCoordinates = mapPatchAtPosition.normalizedCoordinates;
					missionInitializerRecord.PatchEncounterDir = (battle.AttackerSide.LeaderParty.Position2D - battle.DefenderSide.LeaderParty.Position2D).Normalized();
					float timeOfDay = Campaign.CurrentTime % 24f;
					bool flag8 = Campaign.Current != null;
					if (flag8)
					{
						missionInitializerRecord.TimeOfDay = timeOfDay;
					}
					bool flag9 = MapEvent.PlayerMapEvent.PartiesOnSide(0).Any((MapEventParty involvedParty) => involvedParty.Party.IsMobile && involvedParty.Party.MobileParty.IsCaravan);
					bool flag10 = MapEvent.PlayerMapEvent.MapEventSettlement == null;
					bool flag11;
					if (flag10)
					{
						flag11 = MapEvent.PlayerMapEvent.PartiesOnSide(0).Any((MapEventParty involvedParty) => involvedParty.Party.IsMobile && involvedParty.Party.MobileParty.IsVillager);
					}
					else
					{
						flag11 = false;
					}
					bool flag12 = flag11;
					bool flag13 = flag9 || flag12;
					if (flag13)
					{
						CampaignMission.OpenCaravanBattleMission(missionInitializerRecord, flag9);
					}
					else
					{
						CampaignMission.OpenBattleMission(missionInitializerRecord);
					}
				}
				PlayerEncounter.StartAttackMission();
				MapEvent.PlayerMapEvent.BeginWait();
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00068DD4 File Offset: 0x00066FD4
		private static void LordsHallTroopRosterManageDone(TroopRoster selectedTroops)
		{
			MapEvent.PlayerMapEvent.ResetBattleState();
			int wallLevel = PlayerSiege.BesiegedSettlement.Town.GetWallLevel();
			CampaignMission.OpenSiegeLordsHallFightMission(PlayerSiege.BesiegedSettlement.LocationComplex.GetLocationWithId("lordshall").GetSceneName(wallLevel), selectedTroops.ToFlattenedRoster());
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00068E24 File Offset: 0x00067024
		public static void EncounterOrderAttackConsequence(MenuCallbackArgs args)
		{
			bool flag = PlayerSiege.BesiegedSettlement != null && PlayerSiege.BesiegedSettlement.CurrentSiegeState == 1;
			if (flag)
			{
				FlattenedTroopRoster priorityListForLordsHallFightMission = Campaign.Current.Models.SiegeLordsHallFightModel.GetPriorityListForLordsHallFightMission(MapEvent.PlayerMapEvent, 0, Campaign.Current.Models.SiegeLordsHallFightModel.MaxDefenderSideTroopCount);
				int num = MathF.Max(1, MathF.Min(Campaign.Current.Models.SiegeLordsHallFightModel.MaxAttackerSideTroopCount, MathF.Round((float)priorityListForLordsHallFightMission.Troops.Count<CharacterObject>() * Campaign.Current.Models.SiegeLordsHallFightModel.AttackerDefenderTroopCountRatio)));
				TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
				PartyBase partyToFollow = TKCampaign.Current.PlayerCampSystem.PartyToFollow;
				bool flag2 = partyToFollow != null;
				MobileParty mobileParty;
				if (flag2)
				{
					mobileParty = ((partyToFollow.MobileParty.Army != null) ? partyToFollow.MobileParty.Army.LeaderParty : partyToFollow.MobileParty);
					troopRoster.Add(MobileParty.MainParty.MemberRoster);
				}
				else
				{
					mobileParty = ((MobileParty.MainParty.Army != null) ? MobileParty.MainParty.Army.LeaderParty : MobileParty.MainParty);
				}
				troopRoster.Add(mobileParty.MemberRoster);
				foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
				{
					troopRoster.Add(mobileParty2.MemberRoster);
				}
				TroopRoster troopRoster2 = TroopRoster.CreateDummyTroopRoster();
				FlattenedTroopRoster flattenedTroopRoster = troopRoster.ToFlattenedRoster();
				flattenedTroopRoster.RemoveIf((FlattenedTroopRosterElement x) => x.IsWounded);
				troopRoster2.Add(MobilePartyHelper.GetStrongestAndPriorTroops(flattenedTroopRoster, num, false));
				args.MenuContext.OpenTroopSelection(troopRoster, troopRoster2, (CharacterObject character) => !character.IsPlayerCharacter, new Action<TroopRoster>(TKMenuHelper.LordsHallTroopRosterManageDoneForSimulation), num, num);
			}
			else
			{
				TKMenuHelper.EncounterOrderAttack(null);
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00069040 File Offset: 0x00067240
		private static void EncounterOrderAttack(TroopRoster selectedTroopsForPlayerSide)
		{
			MapEvent battle = PlayerEncounter.Battle;
			bool flag = PlayerSiege.PlayerSiegeEvent != null;
			if (flag)
			{
				ISiegeEventSide siegeEventSide = PlayerSiege.PlayerSiegeEvent.GetSiegeEventSide(Extensions.GetOppositeSide(PlayerSiege.PlayerSide));
				bool flag2 = siegeEventSide != null;
				if (flag2)
				{
					bool flag3 = !siegeEventSide.GetInvolvedPartiesForEventType(5).Any((PartyBase party) => party.NumberOfHealthyMembers > 0);
					if (flag3)
					{
						bool flag4 = battle != null;
						bool flag5;
						if (flag4)
						{
							flag5 = !battle.GetMapEventSide(Extensions.GetOppositeSide(battle.PlayerSide)).Parties.Any((MapEventParty party) => party.Party.NumberOfHealthyMembers > 0);
						}
						else
						{
							flag5 = true;
						}
						bool flag6 = flag5;
						if (flag6)
						{
							PlayerEncounter.Update();
							return;
						}
					}
				}
			}
			PartyBase leaderParty = battle.GetLeaderParty(PartyBase.MainParty.OpponentSide);
			MobileParty mobileParty = MobileParty.MainParty.AttachedTo ?? MobileParty.MainParty;
			SiegeEvent siegeEvent = leaderParty.SiegeEvent;
			bool flag7 = ((siegeEvent != null) ? siegeEvent.BesiegerCamp : null) != null && !leaderParty.SiegeEvent.BesiegerCamp.HasInvolvedPartyForEventType(leaderParty, 5) && mobileParty.BesiegerCamp == null;
			if (flag7)
			{
				mobileParty.BesiegerCamp = leaderParty.SiegeEvent.BesiegerCamp;
			}
			BeHostileAction.ApplyEncounterHostileAction(PartyBase.MainParty, leaderParty);
			bool flag8 = PlayerEncounter.Current != null;
			if (flag8)
			{
				GameMenu.ExitToLast();
				bool flag9 = selectedTroopsForPlayerSide != null && PlayerSiege.BesiegedSettlement != null && PlayerSiege.BesiegedSettlement.CurrentSiegeState == 1;
				if (flag9)
				{
					FlattenedTroopRoster priorityListForLordsHallFightMission = Campaign.Current.Models.SiegeLordsHallFightModel.GetPriorityListForLordsHallFightMission(MapEvent.PlayerMapEvent, 0, Campaign.Current.Models.SiegeLordsHallFightModel.MaxDefenderSideTroopCount);
					PlayerEncounter.InitSimulation(selectedTroopsForPlayerSide.ToFlattenedRoster(), priorityListForLordsHallFightMission);
				}
				else
				{
					PlayerEncounter.InitSimulation(null, null);
				}
				bool flag10 = PlayerEncounter.Current != null && PlayerEncounter.Current.BattleSimulation != null;
				if (flag10)
				{
					((MapState)Game.Current.GameStateManager.ActiveState).StartBattleSimulation();
				}
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0006926E File Offset: 0x0006746E
		private static void LordsHallTroopRosterManageDoneForSimulation(TroopRoster selectedTroops)
		{
			TKMenuHelper.EncounterOrderAttack(selectedTroops);
		}
	}
}
