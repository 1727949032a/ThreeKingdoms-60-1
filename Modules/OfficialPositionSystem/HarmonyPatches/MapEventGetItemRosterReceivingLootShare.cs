using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000173 RID: 371
	[HarmonyPatch(typeof(MapEvent))]
	public class MapEventGetItemRosterReceivingLootShare
	{
		// Token: 0x06000B91 RID: 2961 RVA: 0x0006A870 File Offset: 0x00068A70
		[HarmonyPostfix]
		[HarmonyPatch("GetItemRosterReceivingLootShare")]
		public static void Postfix(PartyBase party, ref ItemRoster __result)
		{
			bool flag = party != null && party == PartyBase.MainParty && !TKCampaign.Current.PlayerCampSystem.IsPlayerLeadingOwnArmy();
			if (flag)
			{
				__result = new ItemRoster();
			}
		}
	}
}
