using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.HarmonyPatches
{
	// Token: 0x02000230 RID: 560
	public class BasicTooltipViewModelExecuteBeginHint
	{
		// Token: 0x06001246 RID: 4678 RVA: 0x000AF808 File Offset: 0x000ADA08
		[HarmonyPrefix]
		[HarmonyPatch("ExecuteBeginHint")]
		public static bool Prefix(Func<string> ____hintProperty, Func<List<TooltipProperty>> ____tooltipProperties, Action ____preBuiltTooltipCallback)
		{
			bool flag = ____hintProperty == null && ____tooltipProperties == null && ____preBuiltTooltipCallback == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = ____tooltipProperties != null;
				if (flag2)
				{
					List<TooltipProperty> list = new List<TooltipProperty>();
					list.Add(new TooltipProperty("飞熊军", "此队伍中七成皆为精锐", 0, false, 0));
					list.AddRange(____tooltipProperties());
					InformationManager.ShowTooltip(typeof(List<TooltipProperty>), new object[]
					{
						list
					});
					result = false;
				}
				else
				{
					bool flag3 = ____hintProperty != null;
					if (flag3)
					{
						string text = ____hintProperty();
						bool flag4 = !string.IsNullOrEmpty(text);
						if (flag4)
						{
							MBInformationManager.ShowHint(text);
							return false;
						}
					}
					else
					{
						bool flag5 = ____preBuiltTooltipCallback != null;
						if (flag5)
						{
							____preBuiltTooltipCallback();
						}
					}
					result = false;
				}
			}
			return result;
		}
	}
}
