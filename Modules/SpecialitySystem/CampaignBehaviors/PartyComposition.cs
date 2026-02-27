using System;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000C6 RID: 198
	public class PartyComposition
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x000412CA File Offset: 0x0003F4CA
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x000412D2 File Offset: 0x0003F4D2
		[SaveableProperty(1)]
		public int InfantryWeight { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x000412DB File Offset: 0x0003F4DB
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x000412E3 File Offset: 0x0003F4E3
		[SaveableProperty(2)]
		public int CommonWeight { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x000412EC File Offset: 0x0003F4EC
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x000412F4 File Offset: 0x0003F4F4
		[SaveableProperty(3)]
		public int FootArcherWeight { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x000412FD File Offset: 0x0003F4FD
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x00041305 File Offset: 0x0003F505
		[SaveableProperty(4)]
		public int ArcherWeight { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0004130E File Offset: 0x0003F50E
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x00041316 File Offset: 0x0003F516
		[SaveableProperty(5)]
		public int CavalryWeight { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0004131F File Offset: 0x0003F51F
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x00041327 File Offset: 0x0003F527
		[SaveableProperty(6)]
		public int MeleeCavalryWeight { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00041330 File Offset: 0x0003F530
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x00041338 File Offset: 0x0003F538
		[SaveableProperty(7)]
		public int TotalWeight { get; set; }

		// Token: 0x0600049F RID: 1183 RVA: 0x00041344 File Offset: 0x0003F544
		public PartyComposition()
		{
			this.InfantryWeight = 0;
			this.CommonWeight = 0;
			this.FootArcherWeight = 0;
			this.ArcherWeight = 0;
			this.CavalryWeight = 0;
			this.MeleeCavalryWeight = 0;
			this.TotalWeight = 0;
		}
	}
}
