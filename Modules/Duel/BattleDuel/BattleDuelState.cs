using System;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel
{
	// Token: 0x02000240 RID: 576
	public enum BattleDuelState
	{
		// Token: 0x0400086D RID: 2157
		None,
		// Token: 0x0400086E RID: 2158
		CannotDuel,
		// Token: 0x0400086F RID: 2159
		RequestPending,
		// Token: 0x04000870 RID: 2160
		RequestSent,
		// Token: 0x04000871 RID: 2161
		RequestExpired,
		// Token: 0x04000872 RID: 2162
		InDuel
	}
}
