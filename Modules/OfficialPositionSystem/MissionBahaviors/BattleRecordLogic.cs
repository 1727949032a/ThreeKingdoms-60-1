using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.MissionBahaviors
{
	// Token: 0x0200014C RID: 332
	public class BattleRecordLogic : MissionLogic
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00055938 File Offset: 0x00053B38
		public void AddNewKilledEnemyRecord(Agent defeatedEnemy)
		{
			bool flag = (defeatedEnemy.Team.IsPlayerTeam || defeatedEnemy.Team.IsPlayerAlly) && defeatedEnemy.State != 4;
			if (!flag)
			{
				bool flag2 = !this.killedEnemiesToNumberDict.ContainsKey(defeatedEnemy.Character as CharacterObject);
				if (flag2)
				{
					this.killedEnemiesToNumberDict[defeatedEnemy.Character as CharacterObject] = 1;
				}
				else
				{
					Dictionary<CharacterObject, int> dictionary = this.killedEnemiesToNumberDict;
					CharacterObject key = defeatedEnemy.Character as CharacterObject;
					Dictionary<CharacterObject, int> dictionary2 = this.killedEnemiesToNumberDict;
					CharacterObject key2 = defeatedEnemy.Character as CharacterObject;
					int num = dictionary2[key2];
					dictionary2[key2] = num + 1;
					dictionary[key] = num;
				}
			}
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x000559F0 File Offset: 0x00053BF0
		public void AddPlayerKilledEnemyRecord(Agent playerDefeatedEnemy)
		{
			bool flag = playerDefeatedEnemy.Team.IsPlayerTeam || playerDefeatedEnemy.Team.IsPlayerAlly;
			if (!flag)
			{
				bool flag2 = this.enemiesKilledByPlayerOnlySingleBattle.ContainsKey(playerDefeatedEnemy.Character as CharacterObject);
				if (flag2)
				{
					bool flag3 = playerDefeatedEnemy.State == 3;
					if (flag3)
					{
						TroopRosterElementForPlayerBattleRecord troopRosterElementForPlayerBattleRecord = this.enemiesKilledByPlayerOnlySingleBattle[playerDefeatedEnemy.Character as CharacterObject];
						int num = troopRosterElementForPlayerBattleRecord.WoundedNumber;
						troopRosterElementForPlayerBattleRecord.WoundedNumber = num + 1;
					}
					else
					{
						bool flag4 = playerDefeatedEnemy.State == 4;
						if (flag4)
						{
							TroopRosterElementForPlayerBattleRecord troopRosterElementForPlayerBattleRecord2 = this.enemiesKilledByPlayerOnlySingleBattle[playerDefeatedEnemy.Character as CharacterObject];
							int num = troopRosterElementForPlayerBattleRecord2.KilledNumber;
							troopRosterElementForPlayerBattleRecord2.KilledNumber = num + 1;
						}
					}
				}
				else
				{
					TroopRosterElementForPlayerBattleRecord troopRosterElementForPlayerBattleRecord3 = null;
					bool flag5 = playerDefeatedEnemy.State == 3;
					if (flag5)
					{
						troopRosterElementForPlayerBattleRecord3 = new TroopRosterElementForPlayerBattleRecord(playerDefeatedEnemy.Character as CharacterObject, 1, 0);
					}
					else
					{
						bool flag6 = playerDefeatedEnemy.State == 4;
						if (flag6)
						{
							troopRosterElementForPlayerBattleRecord3 = new TroopRosterElementForPlayerBattleRecord(playerDefeatedEnemy.Character as CharacterObject, 0, 1);
						}
					}
					bool flag7 = troopRosterElementForPlayerBattleRecord3 != null;
					if (flag7)
					{
						this.enemiesKilledByPlayerOnlySingleBattle[playerDefeatedEnemy.Character as CharacterObject] = troopRosterElementForPlayerBattleRecord3;
					}
				}
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00055B1C File Offset: 0x00053D1C
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			bool flag = affectedAgent.State != 4 && affectedAgent.State != 3;
			if (!flag)
			{
				bool flag2 = affectorAgent.Character != null && affectedAgent.Character != null;
				if (flag2)
				{
					PartyBase partyBase = affectorAgent.Origin.BattleCombatant as PartyBase;
					bool flag3 = partyBase == TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() || partyBase == PartyBase.MainParty;
					if (flag3)
					{
						this.AddNewKilledEnemyRecord(affectedAgent);
						bool isPlayerCharacter = affectorAgent.Character.IsPlayerCharacter;
						if (isPlayerCharacter)
						{
							this.AddPlayerKilledEnemyRecord(affectedAgent);
						}
					}
				}
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00055BB7 File Offset: 0x00053DB7
		public void SetIsPlayerFirstKill(bool isPlayerFirstKill)
		{
			this.isFirstKill = isPlayerFirstKill;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00055BC4 File Offset: 0x00053DC4
		public override void OnMissionResultReady(MissionResult missionResult)
		{
			TKLog.Official.Debug("[OPBattleLogic | HandleOnCloseMission]");
			foreach (TroopRosterElementForPlayerBattleRecord troopRosterElementForPlayerBattleRecord in this.enemiesKilledByPlayerOnlySingleBattle.Values)
			{
				ILogger official = TKLog.Official;
				string[] array = new string[6];
				array[0] = "[OPBattleLogic | HandleOnCloseMission]: 玩家擊殺：敵軍名稱=";
				int num = 1;
				TextObject name = troopRosterElementForPlayerBattleRecord.Character.Name;
				array[num] = ((name != null) ? name.ToString() : null);
				array[2] = ", 傷敵數=";
				array[3] = troopRosterElementForPlayerBattleRecord.WoundedNumber.ToString();
				array[4] = "，殺敵數=";
				array[5] = troopRosterElementForPlayerBattleRecord.KilledNumber.ToString();
				official.Debug(string.Concat(array));
			}
			foreach (KeyValuePair<CharacterObject, int> keyValuePair in this.killedEnemiesToNumberDict)
			{
				ILogger official2 = TKLog.Official;
				string str = "[OPBattleLogic | HandleOnCloseMission]: 我軍擊殺：敵軍名稱=";
				TextObject name2 = keyValuePair.Key.Name;
				official2.Debug(str + ((name2 != null) ? name2.ToString() : null) + "，殺敵數=" + keyValuePair.Value.ToString());
			}
			bool isLordsHallFight = base.Mission.GetMissionBehavior<LordsHallFightMissionController>() != null;
			Campaign.Current.GetCampaignBehavior<OfficialPositionInCampBattleBehavior>().FinalizeLastBattlePlayerRecord(base.Mission.IsFieldBattle, base.Mission.IsSiegeBattle, base.Mission.IsSallyOutBattle, isLordsHallFight, this.isFirstKill, this.enemiesKilledByPlayerOnlySingleBattle.Values.ToList<TroopRosterElementForPlayerBattleRecord>());
			Campaign.Current.JunXuGuan().FinalizeLastBattleRecord(this.killedEnemiesToNumberDict);
		}

		// Token: 0x040003F6 RID: 1014
		private Dictionary<CharacterObject, TroopRosterElementForPlayerBattleRecord> enemiesKilledByPlayerOnlySingleBattle = new Dictionary<CharacterObject, TroopRosterElementForPlayerBattleRecord>();

		// Token: 0x040003F7 RID: 1015
		private Dictionary<CharacterObject, int> killedEnemiesToNumberDict = new Dictionary<CharacterObject, int>();

		// Token: 0x040003F8 RID: 1016
		private bool isFirstKill = false;
	}
}
