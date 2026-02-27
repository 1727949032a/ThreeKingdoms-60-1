using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000174 RID: 372
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounter_DoPlayerVictory_Patch
	{
		// Token: 0x06000B93 RID: 2963 RVA: 0x0006A8B4 File Offset: 0x00068AB4
		[HarmonyPrefix]
		[HarmonyPatch("DoPlayerVictory")]
		public static bool Prefix(PlayerEncounter __instance)
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition != null && heroActiveOfficialPosition.GetHeroMilitaryOP() != null && heroActiveOfficialPosition.GetHeroMilitaryOP().IsLowLevelMilitaryOP() && TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
			bool result;
			if (flag)
			{
				TKReflectionHelper.SetPrivatePropertyValue<PlayerEncounter, PlayerEncounterState>(__instance, "EncounterState", 6);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}
	}
}
