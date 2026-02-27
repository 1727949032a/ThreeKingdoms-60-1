using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.Issues.Rewards;

namespace YiGu.ThreeKingdoms.Modules.Issues
{
	// Token: 0x020001EE RID: 494
	public class TKIssueManagerTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000FBC RID: 4028 RVA: 0x0009B60D File Offset: 0x0009980D
		public TKIssueManagerTypeDefiner() : base(20230720)
		{
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0009B61C File Offset: 0x0009981C
		protected override void DefineEnumTypes()
		{
			base.AddEnumDefinition(typeof(TKQuestStates), 1, null);
			base.AddEnumDefinition(typeof(TKQuestSeal), 3, null);
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0009B645 File Offset: 0x00099845
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(TKQuestBase), 2, null);
			base.AddClassDefinition(typeof(TKQuestReward), 4, null);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0009B66E File Offset: 0x0009986E
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(List<TKQuestBase>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, List<TKQuestBase>>));
			base.ConstructContainerDefinition(typeof(Queue<TKQuestReward>));
		}
	}
}
