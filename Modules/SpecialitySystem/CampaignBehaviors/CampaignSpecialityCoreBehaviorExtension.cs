using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000C7 RID: 199
	public static class CampaignSpecialityCoreBehaviorExtension
	{
		// Token: 0x060004A0 RID: 1184 RVA: 0x00041394 File Offset: 0x0003F594
		public static SpecialityCoreBehavior SpecialitySystem(this Campaign campaign)
		{
			bool flag = campaign == null;
			SpecialityCoreBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<SpecialityCoreBehavior>();
			}
			return result;
		}
	}
}
