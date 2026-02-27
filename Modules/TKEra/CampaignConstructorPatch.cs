using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKEra
{
	// Token: 0x0200007A RID: 122
	[HarmonyPatch(typeof(Campaign), 3, new Type[]
	{
		typeof(CampaignGameMode)
	})]
	public static class CampaignConstructorPatch
	{
		// Token: 0x060002A6 RID: 678 RVA: 0x000281D4 File Offset: 0x000263D4
		public static void Postfix(Campaign __instance, CampaignGameMode gameMode)
		{
			Type type = typeof(Campaign).Assembly.GetType("TaleWorlds.CampaignSystem.MapTimeTracker");
			bool flag = type == null;
			if (flag)
			{
				throw new Exception("无法找到类型 MapTimeTracker");
			}
			object value = TKReflectionHelper.CreateInstance(type, new object[]
			{
				CampaignConstructorPatch.TKCampaignStartTime
			});
			TKReflectionHelper.SetPrivatePropertyValue<Campaign, object>(__instance, "MapTimeTracker", value);
			TKReflectionHelper.SetPrivatePropertyValue<Campaign, CampaignTime>(__instance, "CampaignStartTime", CampaignConstructorPatch.TKCampaignStartTime);
		}

		// Token: 0x0400013A RID: 314
		public static readonly CampaignTime TKCampaignStartTime = CampaignTime.Years(194f) + CampaignTime.Weeks(1f) + CampaignTime.Hours(9f);
	}
}
