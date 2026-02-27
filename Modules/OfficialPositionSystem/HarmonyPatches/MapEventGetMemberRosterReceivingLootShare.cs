using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000172 RID: 370
	[HarmonyPatch(typeof(MapEvent))]
	public class MapEventGetMemberRosterReceivingLootShare
	{
		// Token: 0x06000B8F RID: 2959 RVA: 0x0006A828 File Offset: 0x00068A28
		[HarmonyPostfix]
		[HarmonyPatch("GetMemberRosterReceivingLootShare")]
		public static void Postfix(PartyBase party, ref TroopRoster __result)
		{
			bool flag = party != null && party == PartyBase.MainParty && !TKCampaign.Current.PlayerCampSystem.IsPlayerLeadingOwnArmy();
			if (flag)
			{
				__result = new TroopRoster(party);
			}
		}
	}
}
