using System;
using CsvHelper.Configuration.Attributes;
using YiGu.ThreeKingdoms.Modules.Popup.Core;

namespace YiGu.ThreeKingdoms.Modules.Popup.ViewModelCollection
{
	// Token: 0x020000E5 RID: 229
	public class DialogPopupItemCSVWrapper
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00048C66 File Offset: 0x00046E66
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x00048C6E File Offset: 0x00046E6E
		[Optional]
		public string Token { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00048C77 File Offset: 0x00046E77
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x00048C7F File Offset: 0x00046E7F
		[Optional]
		public string DialogText { get; set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00048C88 File Offset: 0x00046E88
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00048C90 File Offset: 0x00046E90
		[Optional]
		public string Speakers { get; set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00048C99 File Offset: 0x00046E99
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x00048CA1 File Offset: 0x00046EA1
		[Optional]
		public string SpeakersSprites { get; set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00048CAA File Offset: 0x00046EAA
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x00048CB2 File Offset: 0x00046EB2
		[Optional]
		public string MapEventImage { get; set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00048CBB File Offset: 0x00046EBB
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00048CC3 File Offset: 0x00046EC3
		[Optional]
		public string MapLocationType { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00048CCC File Offset: 0x00046ECC
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00048CD4 File Offset: 0x00046ED4
		[Optional]
		public string MapLocationId { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00048CDD File Offset: 0x00046EDD
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00048CE5 File Offset: 0x00046EE5
		[Optional]
		public string SoundId { get; set; }

		// Token: 0x060005A1 RID: 1441 RVA: 0x00048CF0 File Offset: 0x00046EF0
		public DialogPopupItemBase ConvertWrapper()
		{
			return new DialogPopupItemBase(this.Token, this.DialogText, this.Speakers.Split(new char[]
			{
				','
			}), this.SpeakersSprites.Split(new char[]
			{
				','
			}), this.MapEventImage, this.MapLocationType, this.MapLocationId, this.SoundId);
		}

		// Token: 0x040002AA RID: 682
		public static string TokenRoot = "TempTokenRoot";
	}
}
