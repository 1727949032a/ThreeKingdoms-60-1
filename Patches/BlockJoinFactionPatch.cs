using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000017 RID: 23
	[HarmonyPatch(typeof(LordConversationsCampaignBehavior), "conversation_player_want_to_join_faction_as_mercenary_or_vassal_on_condition")]
	public class BlockJoinFactionPatch
	{
		// Token: 0x06000085 RID: 133 RVA: 0x0000C64C File Offset: 0x0000A84C
		[HarmonyPrefix]
		private static bool Prefix(ref bool __result)
		{
			__result = false;
			return false;
		}
	}
}
