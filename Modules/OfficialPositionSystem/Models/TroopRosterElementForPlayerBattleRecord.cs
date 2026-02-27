using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x0200014A RID: 330
	public class TroopRosterElementForPlayerBattleRecord
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00054E8E File Offset: 0x0005308E
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00054E96 File Offset: 0x00053096
		[SaveableProperty(1)]
		public int KilledNumber { get; set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00054E9F File Offset: 0x0005309F
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x00054EA7 File Offset: 0x000530A7
		[SaveableProperty(2)]
		public int WoundedNumber { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00054EB0 File Offset: 0x000530B0
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x00054EB8 File Offset: 0x000530B8
		[SaveableProperty(3)]
		public CharacterObject Character { get; set; }

		// Token: 0x0600082C RID: 2092 RVA: 0x00054EC1 File Offset: 0x000530C1
		public TroopRosterElementForPlayerBattleRecord(CharacterObject character, int woundedNumber, int killedNum)
		{
			this.KilledNumber = killedNum;
			this.WoundedNumber = woundedNumber;
			this.Character = character;
		}
	}
}
