using System;
using System.Reflection;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.Bank
{
	// Token: 0x0200028E RID: 654
	public static class GameMenuExtensions
	{
		// Token: 0x0600150F RID: 5391 RVA: 0x000C419C File Offset: 0x000C239C
		public static void SetDefaultText(this GameMenu gameMenu, TextObject text)
		{
			bool flag = gameMenu == null;
			if (flag)
			{
				throw new ArgumentNullException("gameMenu");
			}
			FieldInfo field = typeof(GameMenu).GetField("_defaultText", BindingFlags.Instance | BindingFlags.NonPublic);
			bool flag2 = field == null;
			if (flag2)
			{
				throw new InvalidOperationException("The field '_defaultText' was not found on type 'GameMenu'.");
			}
			field.SetValue(gameMenu, text);
		}
	}
}
