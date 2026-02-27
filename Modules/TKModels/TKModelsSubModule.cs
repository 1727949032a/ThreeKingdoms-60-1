using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.Models;
using YiGu.ThreeKingdoms.Modules.TKModels.GameModels;

namespace YiGu.ThreeKingdoms.Modules.TKModels
{
	// Token: 0x02000054 RID: 84
	internal class TKModelsSubModule : ModuleBase
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00015EF0 File Offset: 0x000140F0
		public override IEnumerable<GameModel> GameModels
		{
			get
			{
				return new List<GameModel>
				{
					new TKSettlementFoodModel(),
					new TKVolunteerModel(),
					new TKSettlementSecurityModel(),
					new TKSiegeEventModel(),
					new TKCombatSimulationModel(),
					new TKAgentApplyDamageModel(),
					new TKBattleMoraleModel(),
					new TKCharacterDevelopmentModel(),
					new TKPartySpeedCalculatingModel(),
					new TKTradeItemPriceFactorModel(),
					new TKSettlementProsperityModel(),
					new TKPartyWageModel(),
					new TKVillageProductionCalculatorModel(),
					new TKArmyManagementCalculationModel(),
					new TKPartyTroopUpgradeModel(),
					new TKSettlementTaxModel(),
					new TKSettlementMilitiaModel(),
					new TKPartyTradeModel(),
					new TKBuildingConstructionModel(),
					new TKClanPoliticsModel(),
					new TKClanTierModel(),
					new TKMobilePartyFoodConsumptionModel(),
					new TKMapDistanceModel(),
					new TKAgeModel(),
					new TKCharacterStatsModel(),
					new TKSettlementLoyaltyModel(),
					new TKPartySizeLimitModel(),
					new TKBattleRewardModel(),
					new TKSettlementGarrisonModel(),
					new TKAgentDecideKilledOrUnconsciousModel(),
					new TKPartyHealingModel(),
					new TKAgentStatCalculateModel(),
					new TKClanFinanceModel(),
					new TKDefaultPartyTrainingModel(),
					new TKAlleyModel()
				};
			}
		}
	}
}
