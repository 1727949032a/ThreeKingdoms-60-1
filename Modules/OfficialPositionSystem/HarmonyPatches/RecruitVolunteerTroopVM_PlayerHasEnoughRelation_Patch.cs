using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Recruitment;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200017C RID: 380
	[HarmonyPatch(typeof(RecruitVolunteerTroopVM))]
	public class RecruitVolunteerTroopVM_PlayerHasEnoughRelation_Patch
	{
		// Token: 0x06000BA3 RID: 2979 RVA: 0x0006AD1C File Offset: 0x00068F1C
		[HarmonyPostfix]
		[HarmonyPatch("PlayerHasEnoughRelation", 2)]
		public static void Postfix(RecruitVolunteerTroopVM __instance)
		{
			bool flag = Clan.PlayerClan.Kingdom == null;
			if (flag)
			{
				CharacterObject privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<RecruitVolunteerTroopVM, CharacterObject>(__instance, "_character");
				bool flag2 = privateFieldValue != null && privateFieldValue.Tier > 3;
				if (flag2)
				{
					TKReflectionHelper.SetPrivateFieldValue<RecruitVolunteerTroopVM, bool>(__instance, "_playerHasEnoughRelation", false);
					__instance.OnPropertyChangedWithValue(false, "PlayerHasEnoughRelation");
				}
			}
		}
	}
}
