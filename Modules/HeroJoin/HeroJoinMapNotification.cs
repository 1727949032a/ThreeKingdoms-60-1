using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.HeroJoin
{
	// Token: 0x0200021A RID: 538
	public class HeroJoinMapNotification : InformationData
	{
		// Token: 0x060011D1 RID: 4561 RVA: 0x000AD251 File Offset: 0x000AB451
		public HeroJoinMapNotification(TextObject description) : base(description)
		{
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060011D2 RID: 4562 RVA: 0x000AD25C File Offset: 0x000AB45C
		public override TextObject TitleText
		{
			get
			{
				return new TextObject("武将来投", null);
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x000AD27C File Offset: 0x000AB47C
		public override string SoundEventPath
		{
			get
			{
				return "event:/ui/notification/kingdom_decision";
			}
		}
	}
}
