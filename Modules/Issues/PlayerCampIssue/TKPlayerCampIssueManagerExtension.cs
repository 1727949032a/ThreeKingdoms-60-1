using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.Issues.PlayerCampIssue
{
	// Token: 0x020001F3 RID: 499
	public static class TKPlayerCampIssueManagerExtension
	{
		// Token: 0x06000FEE RID: 4078 RVA: 0x0009BB54 File Offset: 0x00099D54
		public static TKPlayerCampIssueManager TKPlayerCampIssueManager(this Campaign campaign)
		{
			bool flag = campaign == null;
			TKPlayerCampIssueManager result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<TKPlayerCampIssueManager>();
			}
			return result;
		}
	}
}
