using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001C2 RID: 450
	public static class CampaignOfficialPositionNobleBehaviorExtension
	{
		// Token: 0x06000E78 RID: 3704 RVA: 0x000868A8 File Offset: 0x00084AA8
		public static OfficialPositionNobleBehavior NobleOPComponent(this Campaign campaign)
		{
			bool flag = campaign == null;
			OfficialPositionNobleBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<OfficialPositionNobleBehavior>();
			}
			return result;
		}
	}
}
