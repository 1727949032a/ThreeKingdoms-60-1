using System;
using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TKAudioSystem
{
	// Token: 0x0200007E RID: 126
	internal static class ConsoleCommands
	{
		// Token: 0x060002B7 RID: 695 RVA: 0x00028FBC File Offset: 0x000271BC
		[CommandLineFunctionality.CommandLineArgumentFunction("print_all_sound", "tkaudio")]
		public static string PrintAllSound(List<string> strings)
		{
			return "test";
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00028FD4 File Offset: 0x000271D4
		[CommandLineFunctionality.CommandLineArgumentFunction("agent_make_voice", "tkaudio")]
		public static string AgentMakeVoice(List<string> strings)
		{
			bool flag = Mission.Current == null;
			string result;
			if (flag)
			{
				result = "Current mission does not exist.";
			}
			else
			{
				bool flag2 = Agent.Main == null;
				if (flag2)
				{
					result = "Current Agent.Main is null";
				}
				else
				{
					bool flag3 = strings.Count == 0;
					if (flag3)
					{
						result = "Please write the arguments in the correct format. Correct format is: 'killAgent [voiceType]'";
					}
					else
					{
						Agent.Main.MakeVoice(new SkinVoiceManager.SkinVoiceType(strings[0]), 2);
						result = "done";
					}
				}
			}
			return result;
		}
	}
}
