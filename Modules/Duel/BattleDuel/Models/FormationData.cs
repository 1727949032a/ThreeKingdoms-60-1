using System;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Models
{
	// Token: 0x02000249 RID: 585
	public class FormationData
	{
		// Token: 0x060012E0 RID: 4832 RVA: 0x000B36A4 File Offset: 0x000B18A4
		public unsafe FormationData(Formation formation)
		{
			this.IsAIControlled = formation.IsAIControlled;
			this.MovementOrder = *formation.GetReadonlyMovementOrderReference();
			this.FacingOrder = formation.FacingOrder;
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x000B36D7 File Offset: 0x000B18D7
		public void Apply(Formation formation)
		{
			formation.SetControlledByAI(this.IsAIControlled, false);
			formation.SetMovementOrder(this.MovementOrder);
			formation.FacingOrder = this.FacingOrder;
			formation.FiringOrder = this.FiringOrder;
		}

		// Token: 0x040008A4 RID: 2212
		public bool IsAIControlled;

		// Token: 0x040008A5 RID: 2213
		public MovementOrder MovementOrder;

		// Token: 0x040008A6 RID: 2214
		public FacingOrder FacingOrder;

		// Token: 0x040008A7 RID: 2215
		public FiringOrder FiringOrder;
	}
}
