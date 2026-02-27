using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x02000097 RID: 151
	public static class ExtensionMobileParty
	{
		// Token: 0x06000373 RID: 883 RVA: 0x00039D2C File Offset: 0x00037F2C
		public static void OnPartyAmbush(this MobileParty mobileParty, PartyBase defenderParty)
		{
			bool flag = defenderParty.IsMobile && defenderParty.MobileParty.ShortTermBehavior == 6 && defenderParty.MobileParty.ShortTermTargetParty == mobileParty;
			if (flag)
			{
				defenderParty.MobileParty.Ai.SetMoveModeHold();
			}
			EncounterManager.StartPartyEncounter(mobileParty.Party, defenderParty);
		}
	}
}
