using System;
using System.Collections.Generic;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.SaveSystem
{
	// Token: 0x0200008A RID: 138
	public class CustomTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x060002EE RID: 750 RVA: 0x00029FF1 File Offset: 0x000281F1
		public CustomTypeDefiner() : base(522222)
		{
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0002A000 File Offset: 0x00028200
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(SettlementWeights), 1, null);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0002A016 File Offset: 0x00028216
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(Dictionary<string, SettlementWeights>));
		}
	}
}
