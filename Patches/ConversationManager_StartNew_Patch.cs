using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Conversation;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000019 RID: 25
	[HarmonyPatch(typeof(ConversationManager), "StartNew")]
	public class ConversationManager_StartNew_Patch
	{
		// Token: 0x06000089 RID: 137 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		private static bool Prefix(ConversationManager __instance, int startingToken, bool setActionsInstantly)
		{
			bool flag = __instance.OneToOneConversationCharacter == null;
			bool result;
			if (flag)
			{
				TKLog.Instance.Debug("ConversationManager.StartNew: OneToOneConversationCharacter is null, aborting conversation");
				result = false;
			}
			else
			{
				bool flag2 = __instance.ConversationAgents == null || __instance.ConversationAgents.Count == 0;
				if (flag2)
				{
					TKLog.Instance.Debug("ConversationManager.StartNew: No conversation agents, aborting conversation");
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}
	}
}
