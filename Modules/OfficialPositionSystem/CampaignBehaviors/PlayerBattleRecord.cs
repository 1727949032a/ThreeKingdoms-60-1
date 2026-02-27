using System;
using System.Collections.Generic;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001B5 RID: 437
	public class PlayerBattleRecord
	{
		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00077AA4 File Offset: 0x00075CA4
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00077AAC File Offset: 0x00075CAC
		[SaveableProperty(1)]
		public TextObject BattleType { get; set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00077AB5 File Offset: 0x00075CB5
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x00077ABD File Offset: 0x00075CBD
		[SaveableProperty(2)]
		public bool IsFirstKill { get; set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x00077AC6 File Offset: 0x00075CC6
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x00077ACE File Offset: 0x00075CCE
		[SaveableProperty(3)]
		public List<TroopRosterElementForPlayerBattleRecord> PlayerKillRecord { get; set; }
	}
}
