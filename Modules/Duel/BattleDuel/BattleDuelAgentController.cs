using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel
{
	// Token: 0x0200023F RID: 575
	public class BattleDuelAgentController : AgentController
	{
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x000B1900 File Offset: 0x000AFB00
		// (set) Token: 0x0600128D RID: 4749 RVA: 0x000B1908 File Offset: 0x000AFB08
		public Agent Enemy
		{
			get
			{
				return this._enemy;
			}
			set
			{
				this._enemy = value;
				bool flag = this._enemy == null;
				if (flag)
				{
					base.Owner.SetTargetAgent(null);
				}
				else
				{
					base.Owner.SetTargetAgent(this._enemy.IsActive() ? this._enemy : null);
				}
			}
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x000B195B File Offset: 0x000AFB5B
		public override void OnInitialize()
		{
			base.OnInitialize();
			this._battleDuelMissionLogic = base.Mission.GetMissionBehavior<BattleDuelMissionLogic>();
			this.Formation = base.Owner.Formation;
			base.Owner.Formation = null;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x000B1994 File Offset: 0x000AFB94
		public void Update()
		{
			bool flag = this._battleDuelMissionLogic.IsInDuel && base.Owner.IsAIControlled && this.Enemy != null;
			if (flag)
			{
			}
			bool returnFormation = this.ReturnFormation;
			if (returnFormation)
			{
				bool flag2 = !base.Owner.IsActive();
				if (flag2)
				{
					this.ReturnFormation = false;
				}
				else
				{
					bool flag3 = !base.Owner.IsAIControlled;
					if (flag3)
					{
						this.ReturnFormation = false;
						base.Owner.Formation = this.Formation;
					}
					else
					{
						bool flag4 = false;
						bool flag5 = this.Formation == null;
						if (flag5)
						{
							flag4 = true;
						}
						else
						{
							Vec3 groundVec = this.Formation.QuerySystem.MedianPosition.GetGroundVec3();
							float num = base.Owner.Position.Distance(groundVec);
							bool flag6 = num < 10f;
							if (flag6)
							{
								flag4 = true;
								base.Owner.Formation = this.Formation;
							}
							else
							{
								WorldPosition worldPosition;
								worldPosition..ctor(base.Mission.Scene, groundVec);
								base.Owner.DisableScriptedMovement();
								base.Owner.ClearTargetFrame();
								base.Owner.SetScriptedPosition(ref worldPosition, false, 0);
							}
						}
						bool flag7 = flag4;
						if (flag7)
						{
							this.ReturnFormation = false;
							base.Owner.DisableScriptedMovement();
							base.Owner.ClearTargetFrame();
						}
					}
				}
			}
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x000B1B0B File Offset: 0x000AFD0B
		public void MoveToFormation()
		{
			this.ReturnFormation = true;
		}

		// Token: 0x04000867 RID: 2151
		private Agent _enemy;

		// Token: 0x04000868 RID: 2152
		public bool ReturnFormation;

		// Token: 0x04000869 RID: 2153
		public Formation Formation;

		// Token: 0x0400086A RID: 2154
		private BattleDuelMissionLogic _battleDuelMissionLogic;

		// Token: 0x0400086B RID: 2155
		private BattleDuelAgentController.DuelAgentState _state;

		// Token: 0x020003BD RID: 957
		public enum DuelAgentState
		{
			// Token: 0x04000D8B RID: 3467
			None,
			// Token: 0x04000D8C RID: 3468
			RidingToPlayer,
			// Token: 0x04000D8D RID: 3469
			StartRiding,
			// Token: 0x04000D8E RID: 3470
			Riding,
			// Token: 0x04000D8F RID: 3471
			RidingAtWrongSide,
			// Token: 0x04000D90 RID: 3472
			SwordDuel
		}
	}
}
