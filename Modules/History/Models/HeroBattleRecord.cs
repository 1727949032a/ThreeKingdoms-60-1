using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.History.Models
{
	// Token: 0x02000212 RID: 530
	public class HeroBattleRecord
	{
		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x000A8E44 File Offset: 0x000A7044
		// (set) Token: 0x0600118B RID: 4491 RVA: 0x000A8E4C File Offset: 0x000A704C
		[SaveableProperty(1)]
		public CampaignTime RecordTime { get; set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x000A8E55 File Offset: 0x000A7055
		// (set) Token: 0x0600118D RID: 4493 RVA: 0x000A8E5D File Offset: 0x000A705D
		[SaveableProperty(2)]
		public string RecordContent { get; set; }
	}
}
