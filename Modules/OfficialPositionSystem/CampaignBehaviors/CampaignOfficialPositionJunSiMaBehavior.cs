using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001B8 RID: 440
	public static class CampaignOfficialPositionJunSiMaBehavior
	{
		// Token: 0x06000D4C RID: 3404 RVA: 0x00077AE0 File Offset: 0x00075CE0
		public static OfficialPositionJunSiMaBehavior JunSiMa(this Campaign campaign)
		{
			bool flag = campaign == null;
			OfficialPositionJunSiMaBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<OfficialPositionJunSiMaBehavior>();
			}
			return result;
		}
	}
}
