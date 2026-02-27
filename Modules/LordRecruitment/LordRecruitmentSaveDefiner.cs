using System;
using System.Collections.Generic;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment
{
	// Token: 0x020001D6 RID: 470
	public class LordRecruitmentSaveDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000EF6 RID: 3830 RVA: 0x0008C01F File Offset: 0x0008A21F
		public LordRecruitmentSaveDefiner() : base(25555000)
		{
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0008C02E File Offset: 0x0008A22E
		protected override void DefineClassTypes()
		{
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0008C031 File Offset: 0x0008A231
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(Dictionary<string, List<string>>));
		}
	}
}
