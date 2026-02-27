using System;
using System.Collections.Generic;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000018 RID: 24
	[HarmonyPatch(typeof(FactionHelper), "CanPlayerOfferMercenaryService")]
	public class CanPlayerOfferMercenaryService_Patch
	{
		// Token: 0x06000087 RID: 135 RVA: 0x0000C66C File Offset: 0x0000A86C
		private static bool Prefix(Kingdom offerKingdom, out List<IFaction> playerWars, out List<IFaction> warsOfFactionToJoin, ref bool __result)
		{
			playerWars = new List<IFaction>();
			warsOfFactionToJoin = new List<IFaction>();
			bool flag = Clan.PlayerClan == null || ((offerKingdom != null) ? offerKingdom.Leader : null) == null;
			bool result;
			if (flag)
			{
				__result = false;
				result = false;
			}
			else
			{
				Campaign campaign = Campaign.Current;
				bool flag2 = ((campaign != null) ? campaign.Models : null) == null;
				if (flag2)
				{
					__result = false;
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}
	}
}
