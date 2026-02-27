using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000C4 RID: 196
	public static class CampaignSpecialityAiBehaviorExtension
	{
		// Token: 0x06000481 RID: 1153 RVA: 0x000402B4 File Offset: 0x0003E4B4
		public static SpecialityAiBehavior SpecialityAiComponent(this Campaign campaign)
		{
			bool flag = campaign == null;
			SpecialityAiBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<SpecialityAiBehavior>();
			}
			return result;
		}
	}
}
