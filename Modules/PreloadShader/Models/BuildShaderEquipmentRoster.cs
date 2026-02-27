using System;
using System.Text;

namespace YiGu.ThreeKingdoms.Modules.PreloadShader.Models
{
	// Token: 0x020000DF RID: 223
	public struct BuildShaderEquipmentRoster
	{
		// Token: 0x06000529 RID: 1321 RVA: 0x000473A8 File Offset: 0x000455A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = this.Items != null;
			if (flag)
			{
				for (int i = 0; i < this.Items.Length; i++)
				{
					stringBuilder.AppendLine(string.Format("Item{0}: {1}", i, this.Items[i]));
				}
			}
			stringBuilder.AppendLine("Head: " + this.Head);
			stringBuilder.AppendLine("Body: " + this.Body);
			stringBuilder.AppendLine("Leg: " + this.Leg);
			stringBuilder.AppendLine("Cape: " + this.Cape);
			stringBuilder.AppendLine("Gloves: " + this.Gloves);
			stringBuilder.AppendLine("Horse: " + this.Horse);
			stringBuilder.AppendLine("HorseHarness: " + this.HorseHarness);
			return stringBuilder.ToString();
		}

		// Token: 0x04000268 RID: 616
		public string[] Items;

		// Token: 0x04000269 RID: 617
		public string Head;

		// Token: 0x0400026A RID: 618
		public string Body;

		// Token: 0x0400026B RID: 619
		public string Leg;

		// Token: 0x0400026C RID: 620
		public string Cape;

		// Token: 0x0400026D RID: 621
		public string Gloves;

		// Token: 0x0400026E RID: 622
		public string Horse;

		// Token: 0x0400026F RID: 623
		public string HorseHarness;
	}
}
