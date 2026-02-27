using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001C9 RID: 457
	[HarmonyPatch(typeof(BattleSimulation))]
	public class BattleSimulationBattleEndLogic
	{
		// Token: 0x06000EBF RID: 3775 RVA: 0x0008A084 File Offset: 0x00088284
		[HarmonyPrefix]
		[HarmonyPatch("OnReturn")]
		public static bool Prefix()
		{
			bool isInBattle = TKCampaign.Current.PlayerCampSystem.IsInBattle;
			bool result;
			if (isInBattle)
			{
				foreach (PartyBase partyBase in MapEvent.PlayerMapEvent.InvolvedParties)
				{
					bool flag = partyBase != null && partyBase.MemberRoster != null;
					if (flag)
					{
						partyBase.MemberRoster.RemoveZeroCounts();
					}
				}
				GameMenu.ActivateGameMenu("player_in_camp");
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
