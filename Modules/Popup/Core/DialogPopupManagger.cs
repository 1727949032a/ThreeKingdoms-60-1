using System;
using System.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.Popup.Core
{
	// Token: 0x020000EF RID: 239
	public static class DialogPopupManagger
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060005FC RID: 1532 RVA: 0x0004A41C File Offset: 0x0004861C
		// (remove) Token: 0x060005FD RID: 1533 RVA: 0x0004A450 File Offset: 0x00048650
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<string, int, BasicCharacterObject, string> FiringQuickInformation;

		// Token: 0x060005FE RID: 1534 RVA: 0x0004A484 File Offset: 0x00048684
		public static void AddQuickInformation(TextObject message, int extraTimeInMs = 0, BasicCharacterObject announcerCharacter = null, string soundEventPath = "")
		{
			Action<string, int, BasicCharacterObject, string> firingQuickInformation = DialogPopupManagger.FiringQuickInformation;
			bool flag = firingQuickInformation != null;
			if (flag)
			{
				firingQuickInformation(message.ToString(), extraTimeInMs, announcerCharacter, soundEventPath);
			}
		}
	}
}
