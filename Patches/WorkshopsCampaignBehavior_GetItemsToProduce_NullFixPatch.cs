using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200003F RID: 63
	[HarmonyPatch(typeof(WorkshopsCampaignBehavior), "GetItemsToProduce")]
	public static class WorkshopsCampaignBehavior_GetItemsToProduce_NullFixPatch
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00010B90 File Offset: 0x0000ED90
		private static bool Prefix(WorkshopsCampaignBehavior __instance, WorkshopType.Production production, Workshop workshop, out int income, ref List<EquipmentElement> __result)
		{
			bool flag = production.Outputs == null;
			bool result;
			if (flag)
			{
				__result = new List<EquipmentElement>();
				income = 0;
				result = false;
			}
			else
			{
				income = 0;
				result = true;
			}
			return result;
		}
	}
}
