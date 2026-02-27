using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue
{
	// Token: 0x020001F8 RID: 504
	public static class CampaignTKHighAuthorityIssueManagerExtension
	{
		// Token: 0x0600102F RID: 4143 RVA: 0x0009E0AC File Offset: 0x0009C2AC
		public static TKHighAuthorityIssueManager TKHighAuthorityIssueManager(this Campaign campaign)
		{
			bool flag = campaign == null;
			TKHighAuthorityIssueManager result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<TKHighAuthorityIssueManager>();
			}
			return result;
		}
	}
}
