using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x0200000B RID: 11
	public static class MBHelper
	{
		// Token: 0x06000047 RID: 71 RVA: 0x000097D4 File Offset: 0x000079D4
		public static void DisplayMessage(string msg, Color? color = null)
		{
			MBHelper.DisplayMessage(new TextObject(msg, null), color);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000097E4 File Offset: 0x000079E4
		public static void DisplayMessage(TextObject msg, Color? color = null)
		{
			InformationManager.DisplayMessage(new InformationMessage(msg.ToString(), (color == null) ? Color.White : color.Value));
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000980F File Offset: 0x00007A0F
		public static void AddQuickInformation(string msg, BasicCharacterObject character = null)
		{
			MBHelper.AddQuickInformation(new TextObject(msg, null), 0, character, "");
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00009825 File Offset: 0x00007A25
		public static void AddQuickInformation(TextObject message, int extraTimeInMs = 0, BasicCharacterObject announcerCharacter = null, string soundEventPath = "")
		{
			MBInformationManager.AddQuickInformation(message, extraTimeInMs, announcerCharacter, soundEventPath);
		}
	}
}
