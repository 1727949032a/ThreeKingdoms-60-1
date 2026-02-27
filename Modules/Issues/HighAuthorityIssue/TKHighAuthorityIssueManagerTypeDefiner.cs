using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue
{
	// Token: 0x020001FA RID: 506
	public class TKHighAuthorityIssueManagerTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x0600104C RID: 4172 RVA: 0x0009F201 File Offset: 0x0009D401
		public TKHighAuthorityIssueManagerTypeDefiner() : base(20230513)
		{
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0009F210 File Offset: 0x0009D410
		protected override void DefineEnumTypes()
		{
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0009F213 File Offset: 0x0009D413
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(TKHighAuthorityQuestBase), 1, null);
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0009F229 File Offset: 0x0009D429
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(List<TKHighAuthorityQuestBase>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, List<TKHighAuthorityQuestBase>>));
		}
	}
}
