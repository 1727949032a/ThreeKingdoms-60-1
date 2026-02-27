using System;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x020000FB RID: 251
	internal class BTBuildingTypesPatch
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x0004B4D0 File Offset: 0x000496D0
		[NullableContext(1)]
		private static void Postfix(BuildingType ____buildingCastleTrainingFields, BuildingType ____buildingCastleGranary, BuildingType ____buildingCastleGardens, BuildingType ____buildingCastleMilitiaBarracks, BuildingType ____buildingSettlementTrainingFields, BuildingType ____buildingSettlementGranary, BuildingType ____buildingSettlementOrchard, BuildingType ____buildingSettlementMilitiaBarracks)
		{
			bool flag = ____buildingCastleTrainingFields != null;
			if (flag)
			{
				____buildingCastleTrainingFields.Initialize(new TextObject("{=BkTiRPT4}Training Fields", null), new TextObject("{=otWlERkc}A field for military drills that increase the daily experience gain of all garrisoned units.", null), new int[]
				{
					500,
					1000,
					1500
				}, 1, new Tuple<BuildingEffectEnum, float, float, float>[]
				{
					new Tuple<BuildingEffectEnum, float, float, float>(1, 10f, 20f, 30f)
				}, 0);
			}
			bool flag2 = ____buildingSettlementTrainingFields != null;
			if (flag2)
			{
				____buildingSettlementTrainingFields.Initialize(new TextObject("{=BkTiRPT4}Training Fields", null), new TextObject("{=otWlERkc}A field for military drills that increase the daily experience gain of all garrisoned units.", null), new int[]
				{
					2000,
					3000,
					4000
				}, 0, new Tuple<BuildingEffectEnum, float, float, float>[]
				{
					new Tuple<BuildingEffectEnum, float, float, float>(1, 10f, 20f, 30f)
				}, 0);
			}
		}
	}
}
