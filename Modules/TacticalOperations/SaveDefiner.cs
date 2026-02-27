using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000AC RID: 172
	public class SaveDefiner : SaveableTypeDefiner
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x0003B9BD File Offset: 0x00039BBD
		public SaveDefiner() : base(5866131)
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0003B9CC File Offset: 0x00039BCC
		protected override void DefineClassTypes()
		{
			base.AddStructDefinition(typeof(TacticalContext), 1, null);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0003B9E2 File Offset: 0x00039BE2
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, TacticalContext>));
		}
	}
}
