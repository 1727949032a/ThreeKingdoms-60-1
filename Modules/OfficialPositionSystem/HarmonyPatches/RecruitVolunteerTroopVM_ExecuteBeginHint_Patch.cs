using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Recruitment;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200017D RID: 381
	[HarmonyPatch(typeof(RecruitVolunteerTroopVM))]
	public class RecruitVolunteerTroopVM_ExecuteBeginHint_Patch
	{
		// Token: 0x06000BA5 RID: 2981 RVA: 0x0006AD84 File Offset: 0x00068F84
		[HarmonyPostfix]
		[HarmonyPatch("ExecuteBeginHint")]
		public static void Postfix(RecruitVolunteerTroopVM __instance)
		{
			bool flag = Clan.PlayerClan.Kingdom == null;
			if (flag)
			{
				CharacterObject privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<RecruitVolunteerTroopVM, CharacterObject>(__instance, "_character");
				bool flag2 = privateFieldValue != null && privateFieldValue.Tier > 3;
				if (flag2)
				{
					List<TooltipProperty> list = new List<TooltipProperty>();
					string text = "";
					list.Add(new TooltipProperty(text, privateFieldValue.Name.ToString(), 1, false, 0));
					list.Add(new TooltipProperty(text, text, -1, false, 0));
					GameTexts.SetVariable("LEVEL", privateFieldValue.Level);
					GameTexts.SetVariable("newline", "\n");
					list.Add(new TooltipProperty(text, GameTexts.FindText("str_level_with_value", null).ToString(), 0, false, 0));
					list.Add(new TooltipProperty(text, "此刻并无官身，无法从郡县处招募正卒。", 0, false, 0));
					InformationManager.ShowTooltip(typeof(List<TooltipProperty>), new object[]
					{
						list
					});
				}
			}
		}
	}
}
