using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData
{
	// Token: 0x02000136 RID: 310
	public abstract class OfficialPositionInquiryData : InquiryData
	{
		// Token: 0x0400035F RID: 863
		public bool IsPropose;

		// Token: 0x04000360 RID: 864
		public string DefaultInputText;

		// Token: 0x04000361 RID: 865
		public Kingdom Kingdom;

		// Token: 0x04000362 RID: 866
		public Dictionary<string, int> AvailableOfficialPositionLevelDict;

		// Token: 0x04000363 RID: 867
		public Dictionary<string, OfficialPosition> CourtOfficialPositionDict;
	}
}
