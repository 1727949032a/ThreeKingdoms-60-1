using System;
using System.Reflection;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x0200004C RID: 76
	public static class GameMenuOptionExtensions
	{
		// Token: 0x06000165 RID: 357 RVA: 0x0001398C File Offset: 0x00011B8C
		public static void SetText(this GameMenuOption option, TextObject text)
		{
			bool flag = option == null;
			if (flag)
			{
				throw new ArgumentNullException("option", "参数 option 不能为 null。");
			}
			bool flag2 = text == null;
			if (flag2)
			{
				throw new ArgumentNullException("text", "参数 text 不能为 null。");
			}
			FieldInfo field = typeof(GameMenuOption).GetField("<Text>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
			bool flag3 = field == null;
			if (flag3)
			{
				throw new InvalidOperationException("无法找到 Text 属性的私有字段。");
			}
			field.SetValue(option, text);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00013A00 File Offset: 0x00011C00
		public static void SetText2(this GameMenuOption option, TextObject text)
		{
			bool flag = option == null;
			if (flag)
			{
				throw new ArgumentNullException("option", "参数 option 不能为 null。");
			}
			bool flag2 = text == null;
			if (flag2)
			{
				throw new ArgumentNullException("text", "参数 text 不能为 null。");
			}
			FieldInfo field = typeof(GameMenuOption).GetField("<Text2>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
			bool flag3 = field == null;
			if (flag3)
			{
				throw new InvalidOperationException("无法找到 Text2 属性的私有字段。");
			}
			field.SetValue(option, text);
		}
	}
}
