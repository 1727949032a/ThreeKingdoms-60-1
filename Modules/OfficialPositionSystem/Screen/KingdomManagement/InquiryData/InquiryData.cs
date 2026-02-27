using System;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData
{
	// Token: 0x02000135 RID: 309
	public abstract class InquiryData
	{
		// Token: 0x04000358 RID: 856
		public string TitleText;

		// Token: 0x04000359 RID: 857
		public bool IsAffirmativeOptionShown;

		// Token: 0x0400035A RID: 858
		public bool IsNegativeOptionShown;

		// Token: 0x0400035B RID: 859
		public string AffirmativeText;

		// Token: 0x0400035C RID: 860
		public string NegativeText;

		// Token: 0x0400035D RID: 861
		public string SoundEventPath;

		// Token: 0x0400035E RID: 862
		public Action NegativeAction;
	}
}
