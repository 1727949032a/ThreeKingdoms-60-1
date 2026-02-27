using System;
using TaleWorlds.Engine;

namespace YiGu.ThreeKingdoms.Modules.BodyCover.Models
{
	// Token: 0x0200027D RID: 637
	public class BodyCoverTexture
	{
		// Token: 0x060014A5 RID: 5285 RVA: 0x000C0FA4 File Offset: 0x000BF1A4
		public BodyCoverTexture(string id, string male, string maleTeen, string female, string femaleTeen)
		{
			this.Id = id;
			bool flag = !string.IsNullOrEmpty(male);
			if (flag)
			{
				this.Male = Texture.CheckAndGetFromResource(male);
			}
			bool flag2 = !string.IsNullOrEmpty(maleTeen);
			if (flag2)
			{
				this.MaleTeen = Texture.CheckAndGetFromResource(maleTeen);
			}
			bool flag3 = !string.IsNullOrEmpty(female);
			if (flag3)
			{
				this.Female = Texture.CheckAndGetFromResource(female);
			}
			bool flag4 = !string.IsNullOrEmpty(femaleTeen);
			if (flag4)
			{
				this.FemaleTeen = Texture.CheckAndGetFromResource(femaleTeen);
			}
		}

		// Token: 0x0400099B RID: 2459
		public string Id;

		// Token: 0x0400099C RID: 2460
		public Texture Male;

		// Token: 0x0400099D RID: 2461
		public Texture MaleTeen;

		// Token: 0x0400099E RID: 2462
		public Texture Female;

		// Token: 0x0400099F RID: 2463
		public Texture FemaleTeen;
	}
}
