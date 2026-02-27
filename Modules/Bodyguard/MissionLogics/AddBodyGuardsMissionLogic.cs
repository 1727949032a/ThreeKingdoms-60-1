using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.Bodyguard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.MissionLogics
{
	// Token: 0x02000275 RID: 629
	public class AddBodyGuardsMissionLogic : MissionLogic
	{
		// Token: 0x06001480 RID: 5248 RVA: 0x000C008C File Offset: 0x000BE28C
		public override void OnMissionModeChange(MissionMode oldMissionMode, bool atStart)
		{
			base.OnMissionModeChange(oldMissionMode, atStart);
			bool flag = oldMissionMode == 6;
			if (flag)
			{
				bool flag2 = this._playerBodyguardBehavior == null || this._playerBodyguardBehavior.Bodyguard == null || MobileParty.MainParty.MemberRoster.GetTroopCount(this._playerBodyguardBehavior.Bodyguard) <= 0 || (from troop in MobileParty.MainParty.MemberRoster.GetTroopRoster()
				where troop.Character == this._playerBodyguardBehavior.Bodyguard
				select troop).First<TroopRosterElement>().Number <= (from troop in MobileParty.MainParty.MemberRoster.GetTroopRoster()
				where troop.Character == this._playerBodyguardBehavior.Bodyguard
				select troop).First<TroopRosterElement>().WoundedNumber;
				if (!flag2)
				{
					Team playerTeam = this.GetPlayerTeam();
					bool flag3 = playerTeam == null || playerTeam.TeamAgents == null || base.Mission == null || base.Mission.CombatType != null || base.Mission.MainAgent == null;
					if (!flag3)
					{
						this._captainOfBodyguard = null;
						this.TryFindCaptainOfBodygaurd(out this._captainOfBodyguard);
						bool flag4 = this._captainOfBodyguard == null;
						if (flag4)
						{
							this._bodyguardFormation = playerTeam.GetFormation(9);
						}
						else
						{
							bool flag5 = !this.TryFindEmptyFormation(playerTeam, this._captainOfBodyguard, out this._bodyguardFormation);
							if (flag5)
							{
								this._bodyguardFormation = playerTeam.GetFormation(9);
							}
						}
						bool flag6 = this._bodyguardFormation == null;
						if (!flag6)
						{
							List<Agent> list = (from agent in playerTeam.TeamAgents
							where agent.IsActive() && agent.Character == this._playerBodyguardBehavior.Bodyguard
							select agent).ToList<Agent>();
							foreach (Agent agent2 in list)
							{
								agent2.Formation = this._bodyguardFormation;
							}
							bool flag7 = this._bodyguardFormation.FormationIndex != 9;
							if (flag7)
							{
								this._bodyguardFormation.SetControlledByAI(false, false);
							}
							else
							{
								this._bodyguardFormation.SetMovementOrder(MovementOrder.MovementOrderFollow(base.Mission.MainAgent));
							}
						}
					}
				}
			}
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x000C02C4 File Offset: 0x000BE4C4
		public override void OnMissionTick(float dt)
		{
			bool flag = this._captainOfBodyguard == null;
			if (!flag)
			{
				bool flag2 = !this._captainOfBodyguard.IsActive() && this._bodyguardFormation != null && this._bodyguardFormation.FormationIndex != 9;
				if (flag2)
				{
					Team playerTeam = this.GetPlayerTeam();
					Formation formation = playerTeam.GetFormation(9);
					List<IFormationUnit> list = this._bodyguardFormation.Arrangement.GetAllUnits().ToList<IFormationUnit>();
					for (int i = 0; i < list.Count; i++)
					{
						(list[i] as Agent).Formation = formation;
					}
					this._bodyguardFormation = formation;
					this._bodyguardFormation.SetMovementOrder(MovementOrder.MovementOrderFollow(base.Mission.MainAgent));
				}
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x000C0394 File Offset: 0x000BE594
		private bool TryFindCaptainOfBodygaurd(out Agent agent)
		{
			Hero captainOfBodyguard = this._bodyguardBehavior.GetCaptainOfBodyguard(MobileParty.MainParty);
			bool flag = captainOfBodyguard != null;
			if (flag)
			{
				Team playerTeam = this.GetPlayerTeam();
				Agent agent2 = (from agent in playerTeam.TeamAgents
				where agent.IsActive() && agent.Character == captainOfBodyguard.CharacterObject
				select agent).FirstOrDefault<Agent>();
				bool flag2 = agent2 != null;
				if (flag2)
				{
					agent3 = agent2;
					return true;
				}
			}
			agent3 = null;
			return false;
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x000C0410 File Offset: 0x000BE610
		private bool TryFindEmptyFormation(Team team, Agent captainOfBodyguard, out Formation bodyguardFormation)
		{
			foreach (FormationClass formationClass in this._formationList)
			{
				Formation formation = team.GetFormation(formationClass);
				bool flag = formation != null;
				if (flag)
				{
					bool flag2 = formation.CountOfUnits == 0;
					if (flag2)
					{
						captainOfBodyguard.Formation = formation;
						formation.Captain = captainOfBodyguard;
						bodyguardFormation = formation;
						return true;
					}
					bool flag3 = formation.CountOfUnits == 1 && formation.GetFirstUnit() == captainOfBodyguard;
					if (flag3)
					{
						formation.Captain = captainOfBodyguard;
						bodyguardFormation = formation;
						return true;
					}
				}
			}
			bodyguardFormation = null;
			return false;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x000C04D4 File Offset: 0x000BE6D4
		private Team GetPlayerTeam()
		{
			bool flag = base.Mission.Teams == null;
			bool flag2 = flag;
			Team result;
			if (flag2)
			{
				result = null;
			}
			else
			{
				Team team = null;
				foreach (Team team2 in base.Mission.Teams)
				{
					bool flag3 = team2 != null && team2.IsPlayerTeam;
					bool flag4 = flag3;
					if (flag4)
					{
						team = team2;
					}
				}
				result = team;
			}
			return result;
		}

		// Token: 0x0400098F RID: 2447
		private Formation _bodyguardFormation;

		// Token: 0x04000990 RID: 2448
		private Agent _captainOfBodyguard;

		// Token: 0x04000991 RID: 2449
		private readonly List<FormationClass> _formationList = new List<FormationClass>
		{
			4,
			5,
			6,
			7
		};

		// Token: 0x04000992 RID: 2450
		private readonly BodyguardCoreBehavior _bodyguardBehavior = (Campaign.Current == null) ? null : Campaign.Current.GetCampaignBehavior<BodyguardCoreBehavior>();

		// Token: 0x04000993 RID: 2451
		private readonly PlayerBodyguardBehavior _playerBodyguardBehavior = (Campaign.Current == null) ? null : Campaign.Current.GetCampaignBehavior<PlayerBodyguardBehavior>();
	}
}
