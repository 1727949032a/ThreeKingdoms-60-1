using System;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001B2 RID: 434
	public enum PlayerEnrollPartyType
	{
		// Token: 0x04000618 RID: 1560
		Nil,
		// Token: 0x04000619 RID: 1561
		NewEnroll,
		// Token: 0x0400061A RID: 1562
		ReEnrollToForceWithLowLevelOP,
		// Token: 0x0400061B RID: 1563
		ReEnrollToForceWithMediumLevelOP,
		// Token: 0x0400061C RID: 1564
		ReEnrollToForceWithHighLevelOP,
		// Token: 0x0400061D RID: 1565
		RejoinToBelongingParty,
		// Token: 0x0400061E RID: 1566
		TransferToParty
	}
}
