using System;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000029 RID: 41
	[HarmonyPatch(typeof(HeroKnownInformationCampaignBehavior), "OnAgentJoinedConversation")]
	public static class HeroKnownInformationConversationPatch
	{
		// Token: 0x060000AA RID: 170 RVA: 0x0000EEA8 File Offset: 0x0000D0A8
		[HarmonyPrefix]
		private static bool Prefix(IAgent agent)
		{
			bool result;
			try
			{
				bool flag = agent == null;
				if (flag)
				{
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Debug("[HeroKnownInformationConversation] agent 为 null，跳过对话信息处理");
					}
					result = false;
				}
				else
				{
					bool flag2 = agent.Character == null;
					if (flag2)
					{
						ILogger instance2 = TKLog.Instance;
						if (instance2 != null)
						{
							instance2.Debug("[HeroKnownInformationConversation] agent.Character 为 null，跳过对话信息处理");
						}
						result = false;
					}
					else
					{
						CharacterObject characterObject = agent.Character as CharacterObject;
						bool flag3 = characterObject == null;
						if (flag3)
						{
							ILogger instance3 = TKLog.Instance;
							if (instance3 != null)
							{
								instance3.Debug("[HeroKnownInformationConversation] agent.Character 不是 CharacterObject 类型，跳过处理");
							}
							result = false;
						}
						else
						{
							bool flag4 = characterObject.Name == null;
							if (flag4)
							{
								ILogger instance4 = TKLog.Instance;
								if (instance4 != null)
								{
									instance4.Debug("[HeroKnownInformationConversation] character.Name 为 null，跳过对话信息处理");
								}
								result = false;
							}
							else
							{
								bool flag5 = characterObject.IsHero && characterObject.HeroObject == null;
								if (flag5)
								{
									ILogger instance5 = TKLog.Instance;
									if (instance5 != null)
									{
										instance5.Debug("[HeroKnownInformationConversation] character.IsHero 为 true 但 HeroObject 为 null，跳过对话信息处理");
									}
									result = false;
								}
								else
								{
									ILogger instance6 = TKLog.Instance;
									if (instance6 != null)
									{
										instance6.Debug(string.Format("[HeroKnownInformationConversation] 处理有效对话：{0}", characterObject.Name));
									}
									result = true;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance7 = TKLog.Instance;
				if (instance7 != null)
				{
					instance7.Error("[HeroKnownInformationConversation] 前置检查异常: " + ex.Message + "\n" + ex.StackTrace);
				}
				result = false;
			}
			return result;
		}
	}
}
