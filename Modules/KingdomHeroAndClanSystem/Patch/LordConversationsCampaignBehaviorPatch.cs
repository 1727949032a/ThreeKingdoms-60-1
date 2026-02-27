using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.KingdomHeroAndClanSystem.Patch
{
	// Token: 0x020001E7 RID: 487
	[HarmonyPatch(typeof(LordConversationsCampaignBehavior), "conversation_hero_hire_on_condition")]
	public static class LordConversationsCampaignBehaviorPatch
	{
		// Token: 0x06000F7E RID: 3966 RVA: 0x00093374 File Offset: 0x00091574
		public static void Postfix(ref bool __result)
		{
			bool flag = Hero.OneToOneConversationHero != null;
			bool flag2 = flag;
			if (flag2)
			{
				__result = (Hero.OneToOneConversationHero != null && !Hero.OneToOneConversationHero.IsPlayerCompanion && CharacterObject.OneToOneConversationCharacter.Occupation == 16 && CharacterObject.OneToOneConversationCharacter.HeroObject.HeroState != 3 && Hero.OneToOneConversationHero.Clan == null);
			}
		}
	}
}
