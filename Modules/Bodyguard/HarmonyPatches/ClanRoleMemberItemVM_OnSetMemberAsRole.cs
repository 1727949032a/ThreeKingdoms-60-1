using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Bodyguard.HarmonyPatches
{
	// Token: 0x02000267 RID: 615
	[HarmonyPatch]
	public static class ClanRoleMemberItemVM_OnSetMemberAsRole
	{
		// Token: 0x060013D0 RID: 5072 RVA: 0x000BBDAC File Offset: 0x000B9FAC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ClanRoleMemberItemVM), "OnSetMemberAsRole")]
		private static bool Prefix(ClanRoleMemberItemVM __instance, SkillEffect.PerkRole role)
		{
			MobileParty privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<ClanRoleMemberItemVM, MobileParty>(__instance, "_party");
			bool flag = role > 0;
			if (flag)
			{
				bool flag2 = privateFieldValue.GetHeroPerkRole(__instance.Member.HeroObject) != role;
				if (flag2)
				{
					privateFieldValue.RemoveExtendedHeroPerkRole(__instance.Member.HeroObject);
				}
			}
			else
			{
				bool flag3 = role == 0;
				if (flag3)
				{
					privateFieldValue.RemoveExtendedHeroPerkRole(__instance.Member.HeroObject);
				}
			}
			return true;
		}
	}
}
