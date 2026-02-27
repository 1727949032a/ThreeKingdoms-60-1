using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.Issues
{
	// Token: 0x020001EC RID: 492
	public static class CampaignTKIssueManagerExtension
	{
		// Token: 0x06000FB6 RID: 4022 RVA: 0x0009B4A0 File Offset: 0x000996A0
		public static TKIssueManager TKIssueManager(this Campaign campaign)
		{
			bool flag = campaign == null;
			TKIssueManager result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<TKIssueManager>();
			}
			return result;
		}
	}
}
