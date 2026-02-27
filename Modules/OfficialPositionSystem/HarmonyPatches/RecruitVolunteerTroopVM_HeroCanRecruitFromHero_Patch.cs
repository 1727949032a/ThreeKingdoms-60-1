using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Recruitment;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200017B RID: 379
	[HarmonyPatch(typeof(RecruitVolunteerTroopVM))]
	public class RecruitVolunteerTroopVM_HeroCanRecruitFromHero_Patch
	{
		// Token: 0x06000BA1 RID: 2977 RVA: 0x0006ACB4 File Offset: 0x00068EB4
		[HarmonyPostfix]
		[HarmonyPatch("CanBeRecruited", 2)]
		public static void Postfix(RecruitVolunteerTroopVM __instance)
		{
			bool flag = Clan.PlayerClan.Kingdom == null;
			if (flag)
			{
				CharacterObject privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<RecruitVolunteerTroopVM, CharacterObject>(__instance, "_character");
				bool flag2 = privateFieldValue != null && privateFieldValue.Tier > 3;
				if (flag2)
				{
					TKReflectionHelper.SetPrivateFieldValue<RecruitVolunteerTroopVM, bool>(__instance, "_canBeRecruited", false);
					__instance.OnPropertyChangedWithValue(false, "CanBeRecruited");
				}
			}
		}
	}
}
