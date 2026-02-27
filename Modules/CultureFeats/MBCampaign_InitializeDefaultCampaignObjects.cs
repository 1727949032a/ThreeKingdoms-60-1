using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.CultureFeats
{
	// Token: 0x02000250 RID: 592
	[HarmonyPatch(typeof(Campaign))]
	public class MBCampaign_InitializeDefaultCampaignObjects
	{
		// Token: 0x06001318 RID: 4888 RVA: 0x000B5B92 File Offset: 0x000B3D92
		[HarmonyPostfix]
		[HarmonyPatch("InitializeDefaultCampaignObjects")]
		public static void Postfix()
		{
			YiguCulturalFeats.Instance = new YiguCulturalFeats();
			TKLog.Instance.Information(string.Format("{0} initialized.", YiguCulturalFeats.Instance.GetType()));
		}
	}
}
