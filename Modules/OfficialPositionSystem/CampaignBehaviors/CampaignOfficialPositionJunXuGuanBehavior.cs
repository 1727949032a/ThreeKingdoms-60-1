using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001BA RID: 442
	public static class CampaignOfficialPositionJunXuGuanBehavior
	{
		// Token: 0x06000DBD RID: 3517 RVA: 0x0007B728 File Offset: 0x00079928
		public static OfficialPositionJunXuGuanBehavior JunXuGuan(this Campaign campaign)
		{
			bool flag = campaign == null;
			OfficialPositionJunXuGuanBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<OfficialPositionJunXuGuanBehavior>();
			}
			return result;
		}
	}
}
