using System;
using System.Diagnostics;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.AIComponents
{
	// Token: 0x02000278 RID: 632
	public class BehaviorBodyguard : BehaviorComponent
	{
		// Token: 0x06001497 RID: 5271 RVA: 0x000C0832 File Offset: 0x000BEA32
		public BehaviorBodyguard(Formation formation) : base(formation)
		{
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x000C0840 File Offset: 0x000BEA40
		protected override float GetAiWeight()
		{
			return 10000f;
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x000C0858 File Offset: 0x000BEA58
		public override void TickOccasionally()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("BehaviorBodyguard|TickOccasionally: " + stackTrace.ToString());
			base.Formation.SetMovementOrder(MovementOrder.MovementOrderFollow(Agent.Main));
			base.CurrentOrder = MovementOrder.MovementOrderFollow(Agent.Main);
		}
	}
}
