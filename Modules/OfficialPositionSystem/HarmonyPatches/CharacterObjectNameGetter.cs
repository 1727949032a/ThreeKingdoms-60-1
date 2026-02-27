using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000160 RID: 352
	[HarmonyPatch(typeof(CharacterObject))]
	public class CharacterObjectNameGetter
	{
		// Token: 0x06000B63 RID: 2915 RVA: 0x000692AC File Offset: 0x000674AC
		[HarmonyPrefix]
		[HarmonyPatch("Name", 1)]
		public static bool Prefix(CharacterObject __instance, ref TextObject __result)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem != null;
			if (flag)
			{
				bool flag2 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNSIMA) && __instance == TKCampaign.Current.PlayerCampSystem.EnrollPartyJunSiMa;
				if (flag2)
				{
					__result = new TextObject("军司马", null);
					return false;
				}
				bool flag3 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNXUGUAN) && __instance == TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan;
				if (flag3)
				{
					__result = new TextObject("军需官", null);
					return false;
				}
			}
			return true;
		}
	}
}
