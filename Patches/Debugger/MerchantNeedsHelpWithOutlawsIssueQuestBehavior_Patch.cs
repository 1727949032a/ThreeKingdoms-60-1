using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Issues;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches.Debugger
{
	// Token: 0x02000040 RID: 64
	[HarmonyPatch(typeof(MerchantNeedsHelpWithOutlawsIssueQuestBehavior))]
	public class MerchantNeedsHelpWithOutlawsIssueQuestBehavior_Patch
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		[HarmonyPrefix]
		[HarmonyPatch("ConditionsHold")]
		public static bool Prefix(Hero issueGiver, ref bool __result)
		{
			bool flag = ((issueGiver != null) ? issueGiver.GetMapPoint() : null) != null;
			if (flag)
			{
				TKLog.Instance.Information(string.Format("{0}{1} FaceIndex = {2}|", issueGiver.StringId, issueGiver.Name, issueGiver.GetMapPoint().CurrentNavigationFace.FaceIndex));
				bool flag2 = issueGiver.GetMapPoint().CurrentNavigationFace.FaceIndex == -1;
				if (flag2)
				{
					__result = false;
					return false;
				}
			}
			return true;
		}
	}
}
