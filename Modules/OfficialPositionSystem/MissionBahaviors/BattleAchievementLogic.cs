using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.MissionBahaviors
{
	// Token: 0x0200014B RID: 331
	public class BattleAchievementLogic : MissionLogic
	{
		// Token: 0x0600082D RID: 2093 RVA: 0x00054EE4 File Offset: 0x000530E4
		public BattleAchievementLogic()
		{
			this._nearbyAgentsCache = new MBList<Agent>();
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00054F34 File Offset: 0x00053134
		public override void OnDeploymentFinished()
		{
			this._playerTeamLeaderHero = this.FindLeaderHeroInBattle();
			this._isBattleSizeEnough = this.IsBattleSizeEnough();
			this._playerTeamSide = Agent.Main.Team.Side;
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00054F64 File Offset: 0x00053164
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			bool flag = affectedAgent != null && affectedAgent.Character != null && affectedAgent.Character == this._playerTeamLeaderHero;
			if (flag)
			{
				this._playerTeamLeaderHero = this.FindLeaderHeroInBattle();
			}
			this.TryCheckFlyingRiding(affectedAgent, affectorAgent, agentState, killingBlow);
			this.TryCheckArmyBattleFirstKill(affectedAgent, affectorAgent, agentState, killingBlow);
			this.TryCheckEnemyGeneralKill(affectedAgent, affectorAgent, agentState, killingBlow);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00054FC4 File Offset: 0x000531C4
		private void TryCheckFlyingRiding(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			bool flag = !this.IsMelee(killingBlow);
			if (!flag)
			{
				bool flag2 = this.ApplyUnifiedFilter(affectedAgent, affectorAgent, agentState);
				bool flag3 = !flag2;
				if (!flag3)
				{
					bool flag4 = affectorAgent.Character != null && affectorAgent.MountAgent != null;
					if (flag4)
					{
						TKLog.Instance.Debug(string.Format("相对速度：{0}", affectorAgent.MountAgent.Velocity.Length));
						bool flag5 = affectorAgent.MountAgent.Velocity.Length > this.velocityThreshold;
						if (flag5)
						{
							Vec2 asVec = affectorAgent.GetWorldPosition().AsVec2;
							base.Mission.GetNearbyAllyAgents(asVec, this.moraleAffectRadius, affectorAgent.Team, this._nearbyAgentsCache);
							foreach (Agent agent in this._nearbyAgentsCache)
							{
								AgentComponentExtensions.ChangeMorale(agent, this.moraleChange);
							}
							bool flag6 = affectorAgent.Character == CharacterObject.PlayerCharacter;
							if (flag6)
							{
								MBInformationManager.AddQuickInformation(new TextObject("飞骑杀敌，提振士气！", null), 0, null, "");
							}
						}
					}
				}
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00055124 File Offset: 0x00053324
		private bool IsMelee(KillingBlow killingBlow)
		{
			WeaponClass weaponClass = killingBlow.WeaponClass;
			WeaponClass weaponClass2 = weaponClass;
			WeaponClass weaponClass3 = weaponClass2;
			return weaponClass3 - 1 <= 5 || weaponClass3 - 8 <= 3;
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00055158 File Offset: 0x00053358
		private void TryCheckArmyBattleFirstKill(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			bool flag = this.hasFirstKillHappened;
			if (!flag)
			{
				bool flag2 = this.ApplyUnifiedFilter(affectedAgent, affectorAgent, agentState);
				bool flag3 = !flag2;
				if (!flag3)
				{
					BattleSideEnum side = affectorAgent.Team.Side;
					bool flag4 = side == this._playerTeamSide;
					if (flag4)
					{
						bool flag5 = this._playerTeamLeaderHero == null;
						if (!flag5)
						{
							PartyBase partyBase = (PartyBase)affectorAgent.Origin.BattleCombatant;
							bool flag6 = partyBase == null || partyBase.LeaderHero == null;
							if (!flag6)
							{
								bool isHero = affectorAgent.IsHero;
								if (isHero)
								{
									bool flag7 = affectorAgent.Character != this._playerTeamLeaderHero;
									if (flag7)
									{
										bool flag8 = affectorAgent == base.Mission.MainAgent;
										if (flag8)
										{
											PartyBase partyToFollow = TKCampaign.Current.PlayerCampSystem.PartyToFollow;
											bool flag9 = partyToFollow != null && partyToFollow.LeaderHero != null;
											if (flag9)
											{
												MBInformationManager.AddQuickInformation(new TextObject(string.Format("首功者，{0}麾下{1}！", partyToFollow.LeaderHero.Name, affectorAgent.Character.Name), null), 0, this._playerTeamLeaderHero, "");
												this.hasFirstKillHappened = true;
												this.TrySyncFirstKill();
											}
											else
											{
												MBInformationManager.AddQuickInformation(new TextObject(string.Format("首功者，{0}！", affectorAgent.Character.Name), null), 0, this._playerTeamLeaderHero, "");
												this.hasFirstKillHappened = true;
												this.TrySyncFirstKill();
											}
										}
										else
										{
											MBInformationManager.AddQuickInformation(new TextObject(string.Format("首功者，{0}！", affectorAgent.Character.Name), null), 0, this._playerTeamLeaderHero, "");
											this.hasFirstKillHappened = true;
										}
									}
								}
								else
								{
									MBInformationManager.AddQuickInformation(new TextObject(string.Format("首功者，{0}麾下{1}！", partyBase.LeaderHero.Name, affectorAgent.Character.Name), null), 0, this._playerTeamLeaderHero, "");
									this.hasFirstKillHappened = true;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00055360 File Offset: 0x00053560
		private bool IsBattleSizeEnough()
		{
			return base.Mission.GetMemberCountOfSide(1) > this.soldierCountPerSide && base.Mission.GetMemberCountOfSide(0) > this.soldierCountPerSide;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x000553A0 File Offset: 0x000535A0
		private Agent GetRiderAgentOfMountAgent(Agent agent)
		{
			bool flag = agent.IsMount && agent.RiderAgent != null && agent.RiderAgent.Team != null;
			Agent result;
			if (flag)
			{
				result = agent.RiderAgent;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000553E4 File Offset: 0x000535E4
		private bool ApplyUnifiedFilter(Agent affectedAgent, Agent affectorAgent, AgentState agentState)
		{
			bool flag = !this._isBattleSizeEnough || affectedAgent == null || !affectedAgent.IsHuman || affectedAgent.Team == null || affectorAgent == null || affectorAgent.Team == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool isMount = affectorAgent.IsMount;
				if (isMount)
				{
					affectorAgent = this.GetRiderAgentOfMountAgent(affectorAgent);
					bool flag2 = affectorAgent == null;
					if (flag2)
					{
						return false;
					}
				}
				bool flag3 = affectedAgent.Team.IsPlayerTeam || affectedAgent.Team.IsPlayerAlly;
				if (flag3)
				{
					result = false;
				}
				else
				{
					bool flag4 = affectedAgent.State != 4 && affectedAgent.State != 3;
					result = !flag4;
				}
			}
			return result;
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00055494 File Offset: 0x00053694
		private BasicCharacterObject FindLeaderHeroInBattle()
		{
			BasicCharacterObject result = null;
			uint num = 1U;
			bool flag = base.Mission.PlayerTeam != null;
			if (flag)
			{
				foreach (Agent agent3 in from agent in base.Mission.PlayerTeam.ActiveAgents
				where agent.Character.IsHero
				select agent)
				{
					OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP((agent3.Character as CharacterObject).HeroObject);
					bool flag2 = heroActiveMilitaryOP != null && heroActiveMilitaryOP.Level > num;
					if (flag2)
					{
						result = agent3.Character;
						num = heroActiveMilitaryOP.Level;
					}
				}
			}
			bool flag3 = base.Mission.PlayerAllyTeam != null;
			if (flag3)
			{
				foreach (Agent agent2 in from agent in base.Mission.PlayerAllyTeam.ActiveAgents
				where agent.Character.IsHero
				select agent)
				{
					OfficialPosition heroActiveMilitaryOP2 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP((agent2.Character as CharacterObject).HeroObject);
					bool flag4 = heroActiveMilitaryOP2 != null && heroActiveMilitaryOP2.Level > num;
					if (flag4)
					{
						result = agent2.Character;
						num = heroActiveMilitaryOP2.Level;
					}
				}
			}
			return result;
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0005564C File Offset: 0x0005384C
		public void TrySyncFirstKill()
		{
			BattleRecordLogic missionBehavior = base.Mission.GetMissionBehavior<BattleRecordLogic>();
			bool flag = missionBehavior != null;
			if (flag)
			{
				missionBehavior.SetIsPlayerFirstKill(true);
			}
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00055678 File Offset: 0x00053878
		private void TryCheckEnemyGeneralKill(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			bool flag = this.ApplyUnifiedFilter(affectedAgent, affectorAgent, agentState);
			bool flag2 = !flag;
			if (!flag2)
			{
				bool flag3 = !affectedAgent.IsHero;
				if (!flag3)
				{
					bool flag4 = Mission.Current.PlayerTeam == null;
					if (!flag4)
					{
						BattleSideEnum side = affectorAgent.Team.Side;
						BattleSideEnum side2 = Mission.Current.PlayerTeam.Side;
						bool flag5 = side == side2;
						if (flag5)
						{
							Hero heroObject = (affectedAgent.Character as CharacterObject).HeroObject;
							bool flag6 = this._playerTeamLeaderHero == null;
							if (!flag6)
							{
								PartyBase partyBase = (PartyBase)affectorAgent.Origin.BattleCombatant;
								bool flag7 = partyBase == null || partyBase.LeaderHero == null;
								if (!flag7)
								{
									TextObject textObject = (affectedAgent.State == 4) ? new TextObject("{=tkyyyy62}阵斩敌方{" + DialogConstants.GeneralNameWithTitle + "}", null) : new TextObject("{=tkyyyy63}杀退敌方{" + DialogConstants.GeneralNameWithTitle + "}", null);
									textObject.SetTextVariable(DialogConstants.GeneralNameWithTitle, OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject));
									bool isHero = affectorAgent.IsHero;
									if (isHero)
									{
										Hero heroObject2 = (affectorAgent.Character as CharacterObject).HeroObject;
										bool flag8 = affectorAgent.Character != this._playerTeamLeaderHero;
										if (flag8)
										{
											bool flag9 = affectorAgent == base.Mission.MainAgent;
											if (flag9)
											{
												PartyBase partyToFollow = TKCampaign.Current.PlayerCampSystem.PartyToFollow;
												bool flag10 = partyToFollow != null && partyToFollow.LeaderHero != null;
												if (flag10)
												{
													MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0}麾下{1},{2}！", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(partyToFollow.LeaderHero), OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject2), textObject), null), 0, this._playerTeamLeaderHero, "");
													ChangeRelationAction.ApplyPlayerRelation((this._playerTeamLeaderHero as CharacterObject).HeroObject, 5, true, true);
													ChangeRelationAction.ApplyPlayerRelation(partyToFollow.LeaderHero, 3, true, true);
												}
												else
												{
													MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0}{1}！", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject2), textObject), null), 0, this._playerTeamLeaderHero, "");
													ChangeRelationAction.ApplyPlayerRelation((this._playerTeamLeaderHero as CharacterObject).HeroObject, 5, true, true);
												}
											}
											else
											{
												MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0}{1}！", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(heroObject2), textObject), null), 0, this._playerTeamLeaderHero, "");
											}
										}
									}
									else
									{
										MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0}麾下{1},{2}！", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(partyBase.LeaderHero), affectorAgent.Character.Name, textObject), null), 0, this._playerTeamLeaderHero, "");
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x040003ED RID: 1005
		private readonly MBList<Agent> _nearbyAgentsCache;

		// Token: 0x040003EE RID: 1006
		private float velocityThreshold = 25f;

		// Token: 0x040003EF RID: 1007
		private float moraleAffectRadius = 6f;

		// Token: 0x040003F0 RID: 1008
		private float moraleChange = 2f;

		// Token: 0x040003F1 RID: 1009
		private bool hasFirstKillHappened = false;

		// Token: 0x040003F2 RID: 1010
		private int soldierCountPerSide = 60;

		// Token: 0x040003F3 RID: 1011
		private BasicCharacterObject _playerTeamLeaderHero;

		// Token: 0x040003F4 RID: 1012
		private bool _isBattleSizeEnough;

		// Token: 0x040003F5 RID: 1013
		private BattleSideEnum _playerTeamSide;
	}
}
