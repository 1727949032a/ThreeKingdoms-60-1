using System;
using System.Diagnostics;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001C8 RID: 456
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoEnd
	{
		// Token: 0x06000EBD RID: 3773 RVA: 0x00089F70 File Offset: 0x00088170
		[HarmonyPostfix]
		[HarmonyPatch("DoEnd")]
		public static void Postfix()
		{
			StackTrace stackTrace = new StackTrace(true);
			ILogger instance = TKLog.Instance;
			string str = "PlayerEncounter|DoEnd StackTrace: ";
			StackTrace stackTrace2 = stackTrace;
			instance.Debug(str + ((stackTrace2 != null) ? stackTrace2.ToString() : null));
			Hero belongingPartyLeader = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader;
			bool flag = belongingPartyLeader != null && belongingPartyLeader.IsAlive && TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
			if (flag)
			{
				bool flag2 = Campaign.Current.CurrentMenuContext != null;
				if (flag2)
				{
					string stringId = Campaign.Current.CurrentMenuContext.GameMenu.StringId;
					bool flag3 = stringId == "force_supplies_village" || stringId == "force_volunteers_village" || stringId == "raiding_village";
					bool flag4 = flag3;
					if (flag4)
					{
						bool flag5 = PlayerEncounter.Current != null;
						if (flag5)
						{
							PlayerEncounter.Finish(true);
						}
					}
				}
				while (Campaign.Current.CurrentMenuContext != null)
				{
					GameMenu.ExitToLast();
				}
			}
		}
	}
}
