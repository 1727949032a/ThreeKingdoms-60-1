using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX;

namespace YiGu.ThreeKingdoms.Modules.Bodyguard.HarmonyPatches
{
	// Token: 0x02000268 RID: 616
	[HarmonyPatch]
	public static class ClanPartyItemVM_OnRoleAssigned
	{
		// Token: 0x060013D1 RID: 5073 RVA: 0x000BBE24 File Offset: 0x000BA024
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ClanPartyItemVM), "OnRoleAssigned")]
		private static bool Prefix(ClanPartyItemVM __instance)
		{
			ClanPartyItemVMMixin activeExtendedClanParty = Campaign.Current.BodyguardComponent().ActiveExtendedClanParty;
			bool flag = activeExtendedClanParty != null;
			if (flag)
			{
				activeExtendedClanParty.ExtendedRoles.ApplyActionOnAllItems(delegate(ExtendedClanRoleItemVM x)
				{
					x.Refresh();
				});
			}
			return true;
		}
	}
}
