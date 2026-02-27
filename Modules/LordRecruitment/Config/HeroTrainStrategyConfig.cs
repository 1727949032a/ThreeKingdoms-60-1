using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Config
{
	// Token: 0x020001E2 RID: 482
	public class HeroTrainStrategyConfig
	{
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x0008DCDD File Offset: 0x0008BEDD
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x0008DCE5 File Offset: 0x0008BEE5
		public List<CharacterObject> SolidersList { get; set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x0008DCEE File Offset: 0x0008BEEE
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x0008DCF6 File Offset: 0x0008BEF6
		public float TriggerChance { get; set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0008DCFF File Offset: 0x0008BEFF
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x0008DD07 File Offset: 0x0008BF07
		[TupleElementNames(new string[]
		{
			"Min",
			"Max"
		})]
		public Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>> ScaleCountRanges { [return: TupleElementNames(new string[]
		{
			"Min",
			"Max"
		})] get; [param: TupleElementNames(new string[]
		{
			"Min",
			"Max"
		})] set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x0008DD10 File Offset: 0x0008BF10
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x0008DD18 File Offset: 0x0008BF18
		public int ExtraLimit { get; set; }

		// Token: 0x06000F1F RID: 3871 RVA: 0x0008DD24 File Offset: 0x0008BF24
		public static HeroTrainStrategyConfig Create(List<CharacterObject> solidersList, float triggerChance, [TupleElementNames(new string[]
		{
			"Min",
			"Max"
		})] Dictionary<HeroTrainStrategyManager.TrainingStrategy, ValueTuple<int, int>> scaleRanges, int extraLimit = 0)
		{
			return new HeroTrainStrategyConfig
			{
				SolidersList = solidersList,
				TriggerChance = triggerChance,
				ScaleCountRanges = scaleRanges,
				ExtraLimit = extraLimit
			};
		}
	}
}
