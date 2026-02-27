using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Conversation;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000192 RID: 402
	[HarmonyPatch(typeof(CampaignMapConversation))]
	public class CampaignMapConversationOpenConversation
	{
		// Token: 0x06000C1D RID: 3101 RVA: 0x0006F084 File Offset: 0x0006D284
		[HarmonyPrefix]
		[HarmonyPatch("OpenConversation")]
		public static void Prefix(ConversationCharacterData playerCharacterData, ConversationCharacterData conversationPartnerData)
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("CampaignMapConversation|OpenConversation StackTrace: " + stackTrace.ToString());
		}
	}
}
