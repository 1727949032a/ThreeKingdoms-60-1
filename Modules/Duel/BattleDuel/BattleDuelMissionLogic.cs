using System;
using System.Collections.Generic;
using System.Linq;
using MCM.Abstractions.Base.Global;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Config;
using YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Models;
using YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Views;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel
{
	// Token: 0x02000241 RID: 577
	public class BattleDuelMissionLogic : MissionLogic
	{
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x000B1B1E File Offset: 0x000AFD1E
		public bool IsInDuel
		{
			get
			{
				return this._duelState == BattleDuelState.InDuel;
			}
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x000B1B2C File Offset: 0x000AFD2C
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			bool flag = !base.Mission.IsFieldBattle;
			if (!flag)
			{
				this._battleDuelView = base.Mission.GetMissionBehavior<BattleDuelView>();
				this._battleDuelStateView = base.Mission.GetMissionBehavior<BattleDuelStateView>();
				this._battleDuelCameraFadeView = base.Mission.GetMissionBehavior<BattleDuelCameraFadeView>();
				this._requestTimeLimit = GlobalSettings<BattleDuelConfig>.Instance.DuelRequestTimeLimit;
				this._duelTimeLimit = GlobalSettings<BattleDuelConfig>.Instance.DuelTimeLimit;
				bool flag2 = OrderOfBattleFormationExtensions.GetHeroAgents(base.Mission.PlayerTeam).Count<Agent>() > 0 && OrderOfBattleFormationExtensions.GetHeroAgents(base.Mission.PlayerEnemyTeam).Count<Agent>() > 0;
				if (flag2)
				{
					this._missionTimer.Reset();
					InformationManager.DisplayMessage(new InformationMessage("战斗开始前 " + this._requestTimeLimit.ToString() + " 秒，可以按 ALT+Q 发起单挑。", new Color(145f, 102f, 36f, 1f)));
				}
				else
				{
					this._duelState = BattleDuelState.CannotDuel;
				}
			}
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x000B1C3C File Offset: 0x000AFE3C
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			bool flag = base.Mission.Mode != 2 || !base.Mission.IsFieldBattle || this._duelState == BattleDuelState.CannotDuel;
			if (!flag)
			{
				bool flag2 = this._duelState == BattleDuelState.None;
				if (flag2)
				{
					bool flag3 = this._missionTimer.ElapsedTime > (float)this._requestTimeLimit;
					if (flag3)
					{
						this._duelState = BattleDuelState.RequestExpired;
					}
				}
				bool flag4 = Input.IsDown(56) && Input.IsPressed(16);
				if (flag4)
				{
					bool flag5 = this._duelState == BattleDuelState.RequestPending;
					if (flag5)
					{
						InformationManager.DisplayMessage(new InformationMessage("正在申请单挑中，请等待结果。"));
					}
					else
					{
						bool flag6 = this._duelState == BattleDuelState.RequestSent;
						if (flag6)
						{
							InformationManager.DisplayMessage(new InformationMessage("已发起过单挑，无法再次发起。"));
						}
						else
						{
							bool flag7 = this._duelState == BattleDuelState.InDuel;
							if (flag7)
							{
								InformationManager.DisplayMessage(new InformationMessage("单挑正在进行中，无法发起单挑。"));
							}
							else
							{
								bool flag8 = this._duelState == BattleDuelState.RequestExpired;
								if (flag8)
								{
									InformationManager.DisplayMessage(new InformationMessage("单挑时间已过，无法发起单挑。"));
								}
								else
								{
									this._battleDuelView.ShowUI();
								}
							}
						}
					}
				}
				bool flag9 = this._duelState == BattleDuelState.RequestPending && this._missionTimer.ElapsedTime > this.ConfigTipDelay;
				if (flag9)
				{
					bool flag10 = AcceptDuelEvaluation.Evaluation(this._agentSelf, this._agentEnemy);
					if (flag10)
					{
						MBInformationManager.AddQuickInformation(new TextObject("敌方同意单挑", null), this.ConfigTipDisplayTime, null, "");
						this.StartDuel(this._agentSelf, this._agentEnemy);
					}
					else
					{
						this._duelState = BattleDuelState.RequestSent;
						MBInformationManager.AddQuickInformation(new TextObject("敌方拒绝单挑", null), this.ConfigTipDisplayTime, null, "");
					}
				}
				bool flag11 = this._duelState == BattleDuelState.InDuel;
				if (flag11)
				{
					int num = (int)((float)this._duelTimeLimit - this._missionTimer.ElapsedTime);
					bool flag12 = num <= 0;
					if (flag12)
					{
						bool isDraw = this._agentSelfScore == this._agentEnemyScore;
						bool playerWon = this._agentSelfScore > this._agentEnemyScore;
						this.OnDueEnd(true, isDraw, playerWon);
					}
					this._battleDuelStateView.SetRemainingTime(num);
				}
				BattleDuelAgentController agentSelfController = this._agentSelfController;
				if (agentSelfController != null)
				{
					agentSelfController.Update();
				}
				BattleDuelAgentController agentEnemyController = this._agentEnemyController;
				if (agentEnemyController != null)
				{
					agentEnemyController.Update();
				}
			}
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x000B1E98 File Offset: 0x000B0098
		public override void OnScoreHit(Agent affectedAgent, Agent affectorAgent, WeaponComponentData attackerWeapon, bool isBlocked, bool isSiegeEngineHit, in Blow blow, in AttackCollisionData collisionData, float damagedHp, float hitDistance, float shotDifficulty)
		{
			base.OnScoreHit(affectedAgent, affectorAgent, attackerWeapon, isBlocked, isSiegeEngineHit, ref blow, ref collisionData, damagedHp, hitDistance, shotDifficulty);
			bool flag = this._duelState != BattleDuelState.InDuel;
			if (!flag)
			{
				Agent agent = this._agentSelf.HasMount ? this._agentSelf.MountAgent : null;
				Agent agent2 = this._agentEnemy.HasMount ? this._agentEnemy.MountAgent : null;
				bool flag2 = affectedAgent != this._agentSelf && affectedAgent != agent && affectedAgent != this._agentEnemy && affectedAgent != agent2;
				if (!flag2)
				{
					bool flag3 = (affectedAgent == this._agentEnemy || affectedAgent == agent2) && (affectorAgent == this._agentSelf || affectorAgent == agent);
					if (flag3)
					{
						this._agentSelfScore += damagedHp;
						this._battleDuelStateView.SetScore(true, (int)this._agentSelfScore);
					}
					else
					{
						bool flag4 = (affectedAgent == this._agentSelf || affectedAgent == agent) && (affectorAgent == this._agentEnemy || affectorAgent == agent2);
						if (flag4)
						{
							this._agentEnemyScore += damagedHp;
							this._battleDuelStateView.SetScore(false, (int)this._agentEnemyScore);
						}
					}
				}
			}
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x000B1FCC File Offset: 0x000B01CC
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
			bool flag = this._duelState == BattleDuelState.InDuel && (affectedAgent == this._agentSelf || affectedAgent == this._agentEnemy);
			if (flag)
			{
				this.OnDueEnd(false, false, affectedAgent == this._agentEnemy);
			}
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x000B2020 File Offset: 0x000B0220
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			base.OnAgentBuild(agent, banner);
			bool flag = this._duelState != BattleDuelState.InDuel;
			if (!flag)
			{
				this.SetAudienceState(agent);
			}
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x000B2054 File Offset: 0x000B0254
		public void RequestDuel(Agent agentSelf, Agent agentEnemy)
		{
			bool flag = agentSelf == null || agentEnemy == null;
			if (!flag)
			{
				bool flag2 = this._duelState == BattleDuelState.RequestPending;
				if (!flag2)
				{
					this._agentSelf = agentSelf;
					this._agentEnemy = agentEnemy;
					this._missionTimer.Reset();
					this._duelState = BattleDuelState.RequestPending;
				}
			}
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x000B20A4 File Offset: 0x000B02A4
		private void StartDuel(Agent agentSelf, Agent agentEnemy)
		{
			this._duelState = BattleDuelState.InDuel;
			this._missionTimer.Reset();
			this._agentSelfScore = 0f;
			this._agentEnemyScore = 0f;
			this._battleDuelStateView.SetScore(true, 0);
			this._battleDuelStateView.SetScore(false, 0);
			this._battleDuelStateView.ShowUI();
			this._formationStateRecord.Clear();
			foreach (Agent audienceState in base.Mission.Agents)
			{
				this.SetAudienceState(audienceState);
			}
			agentSelf.SetAutomaticTargetSelection(false);
			agentSelf.SetTargetAgent(null);
			agentEnemy.SetAutomaticTargetSelection(false);
			agentEnemy.SetTargetAgent(null);
			this._agentSelfController = (BattleDuelAgentController)agentSelf.AddController(typeof(BattleDuelAgentController));
			this._agentEnemyController = (BattleDuelAgentController)agentEnemy.AddController(typeof(BattleDuelAgentController));
			this._agentSelfController.Enemy = agentEnemy;
			this._agentEnemyController.Enemy = agentSelf;
			this._agentPlayer = base.Mission.MainAgent;
			this._agentPlayerTeam = this._agentPlayer.Team;
			this.DisplayFormations.Clear();
			Formation formation = new Formation(agentEnemy.Team, 8);
			formation.SetControlledByAI(false, false);
			formation.AddUnit(agentEnemy);
			formation.FiringOrder = FiringOrder.FiringOrderHoldYourFire;
			this.DisplayFormations.Add(formation);
			bool flag = agentSelf != base.Mission.MainAgent;
			if (flag)
			{
				base.Mission.MainAgent.Controller = 1;
				WorldPosition worldPosition;
				worldPosition..ctor(base.Mission.Scene, new Vec3(base.Mission.MainAgent.Position.x, base.Mission.MainAgent.Position.y, base.Mission.MainAgent.Position.z, -1f));
				base.Mission.MainAgent.DisableScriptedMovement();
				base.Mission.MainAgent.ClearTargetFrame();
				base.Mission.MainAgent.SetScriptedPositionAndDirection(ref worldPosition, base.Mission.MainAgent.LookDirectionAsAngle, false, 0);
				this._battleDuelCameraFadeView.FadeSwitchCamera(delegate
				{
					this.Mission.MainAgent = agentSelf;
				});
			}
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x000B234C File Offset: 0x000B054C
		private void OnDueEnd(bool isExpired, bool isDraw, bool playerWon)
		{
			string text;
			if (isDraw)
			{
				text = "单挑结束，双方平局";
			}
			else if (playerWon)
			{
				text = "我方赢得了单挑, 敌方士气下降";
			}
			else
			{
				text = "我方输掉了单挑, 士气下降";
			}
			MBInformationManager.AddQuickInformation(new TextObject(text, null), this.ConfigTipDisplayTime, null, "");
			InformationManager.DisplayMessage(new InformationMessage(text));
			if (isExpired)
			{
				InformationManager.DisplayMessage(new InformationMessage("剩余时间已到，单挑结束"));
			}
			InformationManager.DisplayMessage(new InformationMessage(string.Format("[单挑统计] 我方分数: {0} 敌方分数: {1}", this._agentSelfScore, this._agentEnemyScore)));
			bool flag = !isDraw && this._agentPlayerTeam != null;
			if (flag)
			{
				foreach (Agent agent in base.Mission.Agents)
				{
					bool flag2 = !agent.IsActive() || agent.Team == null;
					if (!flag2)
					{
						bool flag3 = (playerWon && agent.Team.IsFriendOf(this._agentPlayerTeam)) || (!playerWon && agent.Team.IsEnemyOf(this._agentPlayerTeam));
						if (flag3)
						{
							AgentComponentExtensions.ChangeMorale(agent, (float)GlobalSettings<BattleDuelConfig>.Instance.WinnerMoraleReward);
							agent.SetWantsToYell();
						}
						else
						{
							AgentComponentExtensions.ChangeMorale(agent, (float)(-(float)GlobalSettings<BattleDuelConfig>.Instance.LoserMoralePunish));
						}
					}
				}
			}
			this._duelState = BattleDuelState.RequestSent;
			this._battleDuelStateView.HideUI();
			foreach (Team team in base.Mission.Teams)
			{
				foreach (Formation formation in team.FormationsIncludingEmpty)
				{
					bool flag4 = this._formationStateRecord.ContainsKey(formation);
					if (flag4)
					{
						this._formationStateRecord[formation].Apply(formation);
					}
				}
			}
			this._formationStateRecord.Clear();
			foreach (Agent agent2 in base.Mission.Agents)
			{
				agent2.SetAutomaticTargetSelection(true);
				agent2.SetMortalityState(0);
			}
			foreach (Formation formation2 in this.DisplayFormations)
			{
				formation2.DetachUnit(this._agentEnemy, false);
			}
			this.DisplayFormations.Clear();
			this._agentSelfController.MoveToFormation();
			this._agentEnemyController.MoveToFormation();
			bool flag5 = this._agentSelf != this._agentPlayer;
			if (flag5)
			{
				this._battleDuelCameraFadeView.FadeSwitchCamera(delegate
				{
					base.Mission.MainAgent = this._agentPlayer;
					base.Mission.MainAgent.Controller = 2;
				});
			}
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x000B26B0 File Offset: 0x000B08B0
		private void SetAudienceState(Agent agent)
		{
			bool flag = !agent.IsActive();
			if (!flag)
			{
				bool flag2 = agent == this._agentSelf || agent == this._agentEnemy;
				if (!flag2)
				{
					bool flag3 = this._agentSelf.HasMount && agent == this._agentSelf.MountAgent;
					if (!flag3)
					{
						bool flag4 = this._agentEnemy.HasMount && agent == this._agentEnemy.MountAgent;
						if (!flag4)
						{
							agent.SetAutomaticTargetSelection(false);
							agent.SetTargetAgent(null);
							agent.SetMortalityState(1);
							bool flag5 = agent.Formation != null && !this._formationStateRecord.ContainsKey(agent.Formation);
							if (flag5)
							{
								this._formationStateRecord.Add(agent.Formation, new FormationData(agent.Formation));
								agent.Formation.SetControlledByAI(false, false);
								agent.Formation.SetMovementOrder(MovementOrder.MovementOrderMove(agent.Formation.QuerySystem.MedianPosition));
								agent.Formation.FiringOrder = FiringOrder.FiringOrderHoldYourFire;
								agent.Formation.FacingOrder = FacingOrder.FacingOrderLookAtEnemy;
							}
						}
					}
				}
			}
		}

		// Token: 0x04000873 RID: 2163
		private readonly float ConfigTipDelay = 0.5f;

		// Token: 0x04000874 RID: 2164
		private readonly int ConfigTipDisplayTime = 2500;

		// Token: 0x04000875 RID: 2165
		private BattleDuelView _battleDuelView;

		// Token: 0x04000876 RID: 2166
		private BattleDuelStateView _battleDuelStateView;

		// Token: 0x04000877 RID: 2167
		private BattleDuelCameraFadeView _battleDuelCameraFadeView;

		// Token: 0x04000878 RID: 2168
		private BattleDuelState _duelState;

		// Token: 0x04000879 RID: 2169
		private BasicMissionTimer _missionTimer = new BasicMissionTimer();

		// Token: 0x0400087A RID: 2170
		private int _requestTimeLimit;

		// Token: 0x0400087B RID: 2171
		private int _duelTimeLimit;

		// Token: 0x0400087C RID: 2172
		private BattleDuelAgentController _agentSelfController;

		// Token: 0x0400087D RID: 2173
		private BattleDuelAgentController _agentEnemyController;

		// Token: 0x0400087E RID: 2174
		private Team _agentPlayerTeam;

		// Token: 0x0400087F RID: 2175
		private Agent _agentPlayer;

		// Token: 0x04000880 RID: 2176
		private Agent _agentSelf;

		// Token: 0x04000881 RID: 2177
		private Agent _agentEnemy;

		// Token: 0x04000882 RID: 2178
		private float _agentSelfScore;

		// Token: 0x04000883 RID: 2179
		private float _agentEnemyScore;

		// Token: 0x04000884 RID: 2180
		private Dictionary<Formation, FormationData> _formationStateRecord = new Dictionary<Formation, FormationData>();

		// Token: 0x04000885 RID: 2181
		public List<Formation> DisplayFormations = new List<Formation>();
	}
}
