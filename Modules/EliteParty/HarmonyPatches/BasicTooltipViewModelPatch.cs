using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core.ViewModelCollection.Information;
using YiGu.ThreeKingdoms.Modules.EliteParty.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.HarmonyPatches
{
	// Token: 0x0200022F RID: 559
	public class BasicTooltipViewModelPatch
	{
		// Token: 0x06001244 RID: 4676 RVA: 0x000AF7D1 File Offset: 0x000AD9D1
		[HarmonyPostfix]
		[HarmonyPatch(3)]
		public static void Postfix_Ctor(MapInfoVM __instance)
		{
			__instance.AvailableTroopsHint = new BasicTooltipViewModel(delegate()
			{
				List<TooltipProperty> list = new List<TooltipProperty>();
				Dictionary<string, List<string>> dictionary = Campaign.Current.ElitePartySystem().TryGetPlayerPartyEliteDescription();
				bool flag = dictionary != null && dictionary.Count > 0;
				if (flag)
				{
					foreach (KeyValuePair<string, List<string>> keyValuePair in dictionary)
					{
						list.Add(new TooltipProperty(keyValuePair.Key, string.Empty, 0, false, 4096));
						foreach (string text in keyValuePair.Value)
						{
							list.Add(new TooltipProperty(string.Empty, text, 0, false, 0));
						}
					}
					list.Add(new TooltipProperty("人员状态", string.Empty, 0, false, 4096));
				}
				list.AddRange(CampaignUIHelper.GetMainPartyHealthTooltip());
				return list;
			});
		}
	}
}
