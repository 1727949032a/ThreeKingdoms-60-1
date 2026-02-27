using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.CultureFeats
{
	// Token: 0x02000251 RID: 593
	public class YiguCulturalFeats
	{
		// Token: 0x0600131A RID: 4890 RVA: 0x000B5BC8 File Offset: 0x000B3DC8
		public YiguCulturalFeats()
		{
			this.RegisterAll();
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x000B5BDC File Offset: 0x000B3DDC
		// (set) Token: 0x0600131C RID: 4892 RVA: 0x000B5C0B File Offset: 0x000B3E0B
		public static YiguCulturalFeats Instance
		{
			get
			{
				bool flag = YiguCulturalFeats._instance == null;
				if (flag)
				{
					YiguCulturalFeats._instance = new YiguCulturalFeats();
				}
				return YiguCulturalFeats._instance;
			}
			internal set
			{
				YiguCulturalFeats._instance = value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x000B5C14 File Offset: 0x000B3E14
		public static FeatObject YongliangCavalryCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yongliangCavalryCostFeat;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x000B5C30 File Offset: 0x000B3E30
		public static FeatObject YongliangCaravanCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yongliangCaravanCostFeat;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x000B5C4C File Offset: 0x000B3E4C
		public static FeatObject YongliangAnimalProductionFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yongliangAnimalProductionFeat;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x000B5C68 File Offset: 0x000B3E68
		public static FeatObject YongliangDesertImmunityFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yongliangDesertImmunityFeat;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x000B5C84 File Offset: 0x000B3E84
		public static FeatObject YongliangTaxPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yongliangTaxPenaltyFeat;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x000B5CA0 File Offset: 0x000B3EA0
		public static FeatObject JizhouShieldWallDamageFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jizhouShieldWallDamageFeat;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x000B5CBC File Offset: 0x000B3EBC
		public static FeatObject JizhouVillageGrowthFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jizhouVillageGrowthFeat;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x000B5CD8 File Offset: 0x000B3ED8
		public static FeatObject JizhouTradePenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jizhouTradePenaltyFeat;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x000B5CF4 File Offset: 0x000B3EF4
		public static FeatObject JizhouNightSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jizhouNightSpeedFeat;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x000B5D10 File Offset: 0x000B3F10
		public static FeatObject JizhouWageIncreaseFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jizhouWageIncreaseFeat;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x000B5D2C File Offset: 0x000B3F2C
		public static FeatObject YouzhouCavalryCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._youzhouCavalryCostFeat;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x000B5D48 File Offset: 0x000B3F48
		public static FeatObject YouzhouGarrisonWageFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._youzhouGarrisonWageFeat;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x000B5D64 File Offset: 0x000B3F64
		public static FeatObject YouzhouArmyInfluenceFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._youzhouArmyInfluenceFeat;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x000B5D80 File Offset: 0x000B3F80
		public static FeatObject YouzhouSnowImmunityFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._youzhouSnowImmunityFeat;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x000B5D9C File Offset: 0x000B3F9C
		public static FeatObject YouzhouVillageGrowthPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._youzhouVillageGrowthPenaltyFeat;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x000B5DB8 File Offset: 0x000B3FB8
		public static FeatObject YuzhouCaravanCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yuzhouCaravanCostFeat;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x000B5DD4 File Offset: 0x000B3FD4
		public static FeatObject YuzhouArmySummonInfluenceFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yuzhouArmySummonInfluenceFeat;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x000B5DF0 File Offset: 0x000B3FF0
		public static FeatObject YuzhouDecisionPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yuzhouDecisionPenaltyFeat;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x000B5E0C File Offset: 0x000B400C
		public static FeatObject YuzhouTaxPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yuzhouTaxPenaltyFeat;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x000B5E28 File Offset: 0x000B4028
		public static FeatObject JingzhouArcherCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jingzhouArcherCostFeat;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x000B5E44 File Offset: 0x000B4044
		public static FeatObject JingzhouGovernInfluenceFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jingzhouGovernInfluenceFeat;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x000B5E60 File Offset: 0x000B4060
		public static FeatObject JingzhouForestSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jingzhouForestSpeedFeat;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x000B5E7C File Offset: 0x000B407C
		public static FeatObject JingzhouConstructionPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jingzhouConstructionPenaltyFeat;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x000B5E98 File Offset: 0x000B4098
		public static FeatObject YangzhouArcherCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yangzhouArcherCostFeat;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x000B5EB4 File Offset: 0x000B40B4
		public static FeatObject YangzhouVillageProductionFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yangzhouVillageProductionFeat;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x000B5ED0 File Offset: 0x000B40D0
		public static FeatObject YangzhouForestSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yangzhouForestSpeedFeat;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x000B5EEC File Offset: 0x000B40EC
		public static FeatObject YangzhouDecisionPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yangzhouDecisionPenaltyFeat;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x000B5F08 File Offset: 0x000B4108
		public static FeatObject YizhouInfantryCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yizhouInfantryCostFeat;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x000B5F24 File Offset: 0x000B4124
		public static FeatObject YizhouForestSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yizhouForestSpeedFeat;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x000B5F40 File Offset: 0x000B4140
		public static FeatObject YizhouMilitiaProductionFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yizhouMilitiaProductionFeat;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x000B5F5C File Offset: 0x000B415C
		public static FeatObject YizhouConstructionPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yizhouConstructionPenaltyFeat;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x000B5F78 File Offset: 0x000B4178
		public static FeatObject YanzhouInfantryCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yanzhouInfantryCostFeat;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x000B5F94 File Offset: 0x000B4194
		public static FeatObject YanzhouVillageProductionFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yanzhouVillageProductionFeat;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x000B5FB0 File Offset: 0x000B41B0
		public static FeatObject YanzhouTaxBonusFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yanzhouTaxBonusFeat;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x000B5FCC File Offset: 0x000B41CC
		public static FeatObject YanzhouArmySummonInfluenceFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._yanzhouArmySummonInfluenceFeat;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x000B5FE8 File Offset: 0x000B41E8
		public static FeatObject JiaozhouCavalryCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jiaozhouCavalryCostFeat;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x000B6004 File Offset: 0x000B4204
		public static FeatObject JiaozhouVillageGrowthFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jiaozhouVillageGrowthFeat;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x000B6020 File Offset: 0x000B4220
		public static FeatObject JiaozhouVillageProductionFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jiaozhouVillageProductionFeat;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x000B603C File Offset: 0x000B423C
		public static FeatObject JiaozhouTaxPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jiaozhouTaxPenaltyFeat;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x000B6058 File Offset: 0x000B4258
		public static FeatObject JiaozhouArmySummonInfluenceFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._jiaozhouArmySummonInfluenceFeat;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x000B6074 File Offset: 0x000B4274
		public static FeatObject XuzhouTaxPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._xuzhouTaxPenaltyFeat;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x000B6090 File Offset: 0x000B4290
		public static FeatObject XuzhouCaravanIncome
		{
			get
			{
				return YiguCulturalFeats.Instance._xuzhouCaravanIncome;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x000B60AC File Offset: 0x000B42AC
		public static FeatObject XuzhouCaravanSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._xuzhouCaravanSpeedFeat;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x000B60C8 File Offset: 0x000B42C8
		public static FeatObject XuzhouInfantryCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._xuzhouInfantryCostFeat;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x000B60E4 File Offset: 0x000B42E4
		public static FeatObject XuzhouDesertSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._xuzhouDesertSpeedFeat;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x000B6100 File Offset: 0x000B4300
		public static FeatObject XuzhouMountedSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._xuzhouMountedSpeedFeat;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600134B RID: 4939 RVA: 0x000B611C File Offset: 0x000B431C
		public static FeatObject BingzhouVillageProductionFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._bingzhouVillageProductionFeat;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600134C RID: 4940 RVA: 0x000B6138 File Offset: 0x000B4338
		public static FeatObject BingzhouCaravanSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._bingzhouCaravanSpeedFeat;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x000B6154 File Offset: 0x000B4354
		public static FeatObject BingzhougCavalryCostFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._bingzhougCavalryCostFeat;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600134E RID: 4942 RVA: 0x000B6170 File Offset: 0x000B4370
		public static FeatObject BingzhouPartyWageFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._bingzhouPartyWageFeat;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x000B618C File Offset: 0x000B438C
		public static FeatObject BingzhouSnowSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._bingzhouSnowSpeedFeat;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x000B61A8 File Offset: 0x000B43A8
		public static FeatObject BingzhouTaxPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._bingzhouTaxPenaltyFeat;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x000B61C4 File Offset: 0x000B43C4
		public static FeatObject SiliInfluenceGetFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._siliInfluenceGetFeat;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001352 RID: 4946 RVA: 0x000B61E0 File Offset: 0x000B43E0
		public static FeatObject SiliTaxPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._siliTaxPenaltyFeat;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x000B61FC File Offset: 0x000B43FC
		public static FeatObject SiliGarrisonNumFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._siliGarrisonNumFeat;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x000B6218 File Offset: 0x000B4418
		public static FeatObject SiliPartyNumFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._siliPartyNumFeat;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x000B6234 File Offset: 0x000B4434
		public static FeatObject SiliPartyWageFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._siliPartyWageFeat;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x000B6250 File Offset: 0x000B4450
		public static FeatObject SiliLoyaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._siliLoyaltyFeat;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x000B626C File Offset: 0x000B446C
		public static FeatObject QingzhouTaxPenaltyFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._qingzhouTaxPenaltyFeat;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x000B6288 File Offset: 0x000B4488
		public static FeatObject QingzhouSecurityFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._qingzhouSecurityFeat;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x000B62A4 File Offset: 0x000B44A4
		public static FeatObject QingzhouForestSpeedFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._qingzhouForestSpeedFeat;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x000B62C0 File Offset: 0x000B44C0
		public static FeatObject QingzhouArmySummonInfluenceFeat
		{
			get
			{
				return YiguCulturalFeats.Instance._qingzhouArmySummonInfluenceFeat;
			}
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x000B62DC File Offset: 0x000B44DC
		private FeatObject Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<FeatObject>(new FeatObject(stringId));
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x000B6304 File Offset: 0x000B4504
		private void RegisterAll()
		{
			this._yongliangCavalryCostFeat = this.Create("yongliang_cavalry_cost");
			this._yongliangCaravanCostFeat = this.Create("yongliang_caravan_cost");
			this._yongliangAnimalProductionFeat = this.Create("yongliang_animal_production");
			this._yongliangDesertImmunityFeat = this.Create("yongliang_desert_immunity");
			this._yongliangTaxPenaltyFeat = this.Create("yongliang_tax_penalty");
			this._jizhouShieldWallDamageFeat = this.Create("jizhou_shield_wall_damage");
			this._jizhouVillageGrowthFeat = this.Create("jizhou_village_growth");
			this._jizhouTradePenaltyFeat = this.Create("jizhou_trade_penalty");
			this._jizhouNightSpeedFeat = this.Create("jizhou_night_speed");
			this._jizhouWageIncreaseFeat = this.Create("jizhou_wage_increase");
			this._youzhouCavalryCostFeat = this.Create("youzhou_cavalry_cost");
			this._youzhouGarrisonWageFeat = this.Create("youzhou_garrison_wage");
			this._youzhouArmyInfluenceFeat = this.Create("youzhou_army_influence");
			this._youzhouSnowImmunityFeat = this.Create("youzhou_snow_immunity");
			this._youzhouVillageGrowthPenaltyFeat = this.Create("youzhou_village_growth_penalty");
			this._yuzhouCaravanCostFeat = this.Create("yuzhou_caravan_cost");
			this._yuzhouArmySummonInfluenceFeat = this.Create("yuzhou_army_summon_influence");
			this._yuzhouDecisionPenaltyFeat = this.Create("yuzhou_decision_penalty");
			this._yuzhouTaxPenaltyFeat = this.Create("yuzhou_tax_penalty");
			this._jingzhouArcherCostFeat = this.Create("jingzhou_archer_cost");
			this._jingzhouGovernInfluenceFeat = this.Create("jingzhou_govern_influence");
			this._jingzhouForestSpeedFeat = this.Create("jingzhou_forest_speed");
			this._jingzhouConstructionPenaltyFeat = this.Create("jingzhou_construction_penalty");
			this._yangzhouArcherCostFeat = this.Create("yangzhou_archer_cost");
			this._yangzhouVillageProductionFeat = this.Create("yangzhou_village_production");
			this._yangzhouForestSpeedFeat = this.Create("yangzhou_forest_speed");
			this._yangzhouDecisionPenaltyFeat = this.Create("yangzhou_decision_penalty");
			this._yizhouInfantryCostFeat = this.Create("yizhou_infantry_cost");
			this._yizhouForestSpeedFeat = this.Create("yizhou_forest_speed");
			this._yizhouMilitiaProductionFeat = this.Create("yizhou_militia_production");
			this._yizhouConstructionPenaltyFeat = this.Create("yizhou_construction_penalty");
			this._yanzhouInfantryCostFeat = this.Create("yanzhou_infantry_cost");
			this._yanzhouVillageProductionFeat = this.Create("yanzhou_village_production");
			this._yanzhouTaxBonusFeat = this.Create("yanzhou_tax_bonus");
			this._yanzhouArmySummonInfluenceFeat = this.Create("yanzhou_army_summon_influence");
			this._jiaozhouCavalryCostFeat = this.Create("jiaozhou_cavalry_cost");
			this._jiaozhouVillageGrowthFeat = this.Create("jiaozhou_village_growth");
			this._jiaozhouVillageProductionFeat = this.Create("jiaozhou_village_production");
			this._jiaozhouTaxPenaltyFeat = this.Create("jiaozhou_tax_penalty");
			this._jiaozhouArmySummonInfluenceFeat = this.Create("jiaozhou_army_summon_influence");
			this._xuzhouTaxPenaltyFeat = this.Create("xuzhou_Tax_Penalty");
			this._xuzhouCaravanIncome = this.Create("xuzhou_Caravan_Income");
			this._xuzhouCaravanSpeedFeat = this.Create("xuzhou_Caravan_Speed");
			this._xuzhouInfantryCostFeat = this.Create("xuzhou_Infantry_Cost");
			this._xuzhouDesertSpeedFeat = this.Create("xuzhou_Desert_Speed");
			this._xuzhouMountedSpeedFeat = this.Create("xuzhou_Forest_Speed");
			this._siliInfluenceGetFeat = this.Create("sili_Influence_Get");
			this._siliTaxPenaltyFeat = this.Create("sili_Tax_Penalty");
			this._siliGarrisonNumFeat = this.Create("sili_Garrison_Num");
			this._siliPartyNumFeat = this.Create("sili_Party_Num");
			this._siliPartyWageFeat = this.Create("sili_Party_Wage");
			this._siliLoyaltyFeat = this.Create("sili_Loyalty");
			this._bingzhouVillageProductionFeat = this.Create("bingzhou_Village_Production");
			this._bingzhouCaravanSpeedFeat = this.Create("bingzhou_Caravan_Speed");
			this._bingzhougCavalryCostFeat = this.Create("bingzhoug_Cavalry_Cost");
			this._bingzhouPartyWageFeat = this.Create("bingzhou_Party_Wage");
			this._bingzhouSnowSpeedFeat = this.Create("bingzhou_Snow_Speed");
			this._bingzhouTaxPenaltyFeat = this.Create("bingzhou_Tax_Penalty");
			this._qingzhouTaxPenaltyFeat = this.Create("qingzhou_Tax_Penalty");
			this._qingzhouSecurityFeat = this.Create("qingzhou_Security");
			this._qingzhouForestSpeedFeat = this.Create("qingzhou_Forest_Speed");
			this._qingzhouArmySummonInfluenceFeat = this.Create("qingzhou_Army_Summon_Influence");
			this.InitializeAll();
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x000B6738 File Offset: 0x000B4938
		private void InitializeAll()
		{
			this._yongliangCavalryCostFeat.Initialize("{=!}yongliang_cavalry_cost", "{=Description1}招募和升级骑兵、弩兵的费用-10％。", -0.1f, true, 1);
			this._yongliangCaravanCostFeat.Initialize("{=!}yongliang_caravan_cost", "{=Description2}组建商队花费-30％。", -0.3f, true, 1);
			this._yongliangAnimalProductionFeat.Initialize("{=!}yongliang_animal_production", "{=Description3}雍凉文化的村庄：马匹、骡子、牛、羊产出+25％。", 0.25f, true, 1);
			this._yongliangDesertImmunityFeat.Initialize("{=!}yongliang_desert_immunity", "{=Description4}免疫沙漠地形损耗与速度惩罚。", 0f, true, 0);
			this._yongliangTaxPenaltyFeat.Initialize("{=!}yongliang_tax_penalty", "{=Description5}城镇税收-20％。", -0.2f, false, 1);
			this._jizhouShieldWallDamageFeat.Initialize("{=!}jizhou_shield_wall_damage", "{=Description6}队伍中士兵结成盾墙、散阵时所受伤害-10％。", -0.1f, true, 1);
			this._jizhouVillageGrowthFeat.Initialize("{=!}jizhou_village_growth", "{=Description7}村庄户数增长+20％。", 0.2f, true, 1);
			this._jizhouTradePenaltyFeat.Initialize("{=!}jizhou_trade_penalty", "{=Description8}贸易惩罚-10％。", -0.1f, true, 1);
			this._jizhouNightSpeedFeat.Initialize("{=!}jizhou_night_speed", "{=Description9}在夜晚行军时速度惩罚-30％。", -0.3f, true, 1);
			this._jizhouWageIncreaseFeat.Initialize("{=!}jizhou_wage_increase", "{=Description10}部队每日薪资+10％。", 0.1f, false, 1);
			this._youzhouCavalryCostFeat.Initialize("{=!}youzhou_cavalry_cost", "{=Description11}招募和升级骑兵、弩兵的费用-10％。", -0.1f, true, 1);
			this._youzhouGarrisonWageFeat.Initialize("{=!}youzhou_garrison_wage", "{=Description12}驻军薪资-20％。", -0.2f, true, 1);
			this._youzhouArmyInfluenceFeat.Initialize("{=!}youzhou_army_influence", "{=Description13}在军团中获得的影响力+25％。", 0.25f, true, 1);
			this._youzhouSnowImmunityFeat.Initialize("{=!}youzhou_snow_immunity", "{=Description14}免疫雪地速度惩罚与损耗。", 0f, true, 0);
			this._youzhouVillageGrowthPenaltyFeat.Initialize("{=!}youzhou_village_growth_penalty", "{=Description15}村庄户数增长速度-20％。", -0.2f, false, 1);
			this._yuzhouCaravanCostFeat.Initialize("{=!}yuzhou_caravan_cost", "{=Description16}组建商队花费-30％。", -0.3f, true, 1);
			this._yuzhouArmySummonInfluenceFeat.Initialize("{=!}yuzhou_army_summon_influence", "{=Description17}召集军团所需要的影响力-20％。", -0.2f, true, 1);
			this._yuzhouDecisionPenaltyFeat.Initialize("{=!}yuzhou_decision_penalty", "{=Description18}主公决策造成的关系惩罚-20％。", -0.2f, true, 1);
			this._yuzhouTaxPenaltyFeat.Initialize("{=!}yuzhou_tax_penalty", "{=Description19}城镇税收-20％。", -0.2f, false, 1);
			this._jingzhouArcherCostFeat.Initialize("{=!}jingzhou_archer_cost", "{=Description20}招募和升级弓兵的费用-10％。", -0.1f, true, 1);
			this._jingzhouGovernInfluenceFeat.Initialize("{=!}jingzhou_govern_influence", "{=Description21}主公影响力获取增加10％。", 0.1f, true, 1);
			this._jingzhouForestSpeedFeat.Initialize("{=!}jingzhou_forest_speed", "{=Description22}在森林地形的速度惩罚-50％、视野+15％。", 0.15f, true, 1);
			this._jingzhouConstructionPenaltyFeat.Initialize("{=!}jingzhou_construction_penalty", "{=Description23}都城中设施建设速度-10％。", -0.1f, false, 1);
			this._yangzhouArcherCostFeat.Initialize("{=!}yangzhou_archer_cost", "{=Description24}招募和升级弓兵的费用-10％。", -0.1f, true, 1);
			this._yangzhouVillageProductionFeat.Initialize("{=!}yangzhou_village_production", "{=Description25}所属村庄小麦、鱼、生丝、大枣产出+25％。", 0.25f, true, 1);
			this._yangzhouForestSpeedFeat.Initialize("{=!}yangzhou_forest_speed", "{=Description26}经过森林时的速度惩罚-50％。", -0.5f, true, 1);
			this._yangzhouDecisionPenaltyFeat.Initialize("{=!}yangzhou_decision_penalty", "{=Description27}主公决策造成的关系惩罚+20％。", 0.2f, false, 1);
			this._yizhouInfantryCostFeat.Initialize("{=!}yizhou_infantry_cost", "{=Description28}招募和升级步兵的费用-10％。", -0.1f, true, 1);
			this._yizhouForestSpeedFeat.Initialize("{=!}yizhou_forest_speed", "{=Description29}在森林地形的速度惩罚-50％、视野+15％。", 0.15f, true, 1);
			this._yizhouMilitiaProductionFeat.Initialize("{=!}yizhou_militia_production", "{=Description30}城镇民兵产出+1。", 1f, true, 0);
			this._yizhouConstructionPenaltyFeat.Initialize("{=!}yizhou_construction_penalty", "{=Description31}都城中设施建设速度-10％。", -0.1f, false, 1);
			this._yanzhouInfantryCostFeat.Initialize("{=!}yanzhou_infantry_cost", "{=Description32}招募和升级步兵的费用-10％。", -0.1f, true, 1);
			this._yanzhouVillageProductionFeat.Initialize("{=!}yanzhou_village_production", "{=Description33}兖州文化的村庄：小麦、鱼、铁矿石、粘土矿产出+25％。", 0.25f, true, 1);
			this._yanzhouTaxBonusFeat.Initialize("{=!}yanzhou_tax_bonus", "{=Description34}城镇税收+10％。", 0.1f, true, 1);
			this._yanzhouArmySummonInfluenceFeat.Initialize("{=!}yanzhou_army_summon_influence", "{=Description35}召集军团所需要的影响力+20％。", 0.2f, false, 1);
			this._jiaozhouVillageGrowthFeat.Initialize("{=!}jiaozhou_village_growth", "{=Description37}村庄户数增长+10％。", 0.1f, true, 1);
			this._jiaozhouVillageProductionFeat.Initialize("{=!}jiaozhou_village_production", "{=Description38}交州文化的村庄：小麦、鱼、铁矿石、粘土矿产出+25％。", 0.25f, true, 1);
			this._jiaozhouTaxPenaltyFeat.Initialize("{=!}jiaozhou_tax_penalty", "{=Description39}城镇税收-10％。", -0.1f, false, 1);
			this._jiaozhouArmySummonInfluenceFeat.Initialize("{=!}jiaozhou_army_summon_influence", "{=Description40}召集军团所需要的影响力+20％。", 0.2f, false, 1);
			this._jiaozhouCavalryCostFeat.Initialize("{=!}jiaozhou_cavalry_cost", "{=Description36}招募和升级骑兵的费用+25％。", 0.25f, false, 1);
			this._xuzhouTaxPenaltyFeat.Initialize("{=!}xuzhou_tax_penalty", "{=Description40}城镇税收+15％。", 0.1f, true, 1);
			this._xuzhouCaravanIncome.Initialize("{=!}xuzhou_Caravan_Income", "{=Description63}商队收入+25％。", 0.25f, true, 1);
			this._xuzhouCaravanSpeedFeat.Initialize("{=!}xuzhou_tax_penalty", "{=Description41}商队移速+10％。", 0.1f, true, 1);
			this._xuzhouInfantryCostFeat.Initialize("{=!}xuzhou_tax_penalty", "{=Description42}招募和升级步兵费用-20％。", 0.2f, true, 1);
			this._xuzhouDesertSpeedFeat.Initialize("{=!}xuzhou_Desert_Speed", "{=Description44}在沙漠地形的速度惩罚+10％。", 0.1f, false, 1);
			this._xuzhouMountedSpeedFeat.Initialize("{=!}xuzhou_Forest_Speed", "{=Description45}在森林地形的速度惩罚+10％。", 0.1f, false, 1);
			this._siliInfluenceGetFeat.Initialize("{=!}sili_Influence_Get", "{=Description46}影响力获取+20％。", 0.2f, true, 1);
			this._siliTaxPenaltyFeat.Initialize("{=!}sili_Tax_Penalty", "{=Description47}城镇税收+10％。", 0.1f, true, 1);
			this._siliGarrisonNumFeat.Initialize("{=!}sili_Garrison_Num", "{=Description48}城镇驻军容量+30。", 30f, true, 1);
			this._siliPartyNumFeat.Initialize("{=!}sili_Party_Num", "{=Description49}派系每提升1级，部队容量额外+5。", 5f, true, 1);
			this._siliPartyWageFeat.Initialize("{=!}sili_Party_Wage", "{=Description50}部队每日薪资+15％。", 0.15f, false, 1);
			this._siliLoyaltyFeat.Initialize("{=!}sili_Loyalty", "{=Description51}城镇忠诚度下降速度提高10％。", -0.1f, false, 1);
			this._bingzhouVillageProductionFeat.Initialize("{=!}bingzhou_Village_Production", "{=Description52}并州文化的村庄：马匹，毛皮产出+25％。", 0.15f, true, 1);
			this._bingzhouCaravanSpeedFeat.Initialize("{=!}bingzhou_Caravan_Speed", "{=Description53}商队移速-10％。", 0.1f, true, 1);
			this._bingzhougCavalryCostFeat.Initialize("{=!}bingzhoug_Cavalry_Cost", "{=Description54}招募和升级骑兵的费用-30％。", -0.3f, true, 1);
			this._bingzhouPartyWageFeat.Initialize("{=!}bingzhou_Party_Wage", "{=Description55}部队每日薪资-10％。", -0.1f, true, 1);
			this._bingzhouSnowSpeedFeat.Initialize("{=!}bingzhou_Snow_Speed", "{=Description56}在雪地和沙漠地形的速度惩罚-50％。", -0.5f, true, 1);
			this._bingzhouTaxPenaltyFeat.Initialize("{=!}bingzhou_Tax_Penalty", "{=Description57}城镇税收-10％。", -0.1f, false, 1);
			this._qingzhouTaxPenaltyFeat.Initialize("{=!}qingzhou_Tax_Penalty", "{=Description58}城镇税收+10％。", 0.1f, true, 1);
			this._qingzhouSecurityFeat.Initialize("{=!}qingzhou_Security", "{=Description59}城镇治安度提升+10％。", 0.1f, true, 1);
			this._qingzhouForestSpeedFeat.Initialize("{=!}qingzhou_Forest_Speed", "{=Description61}森林行军移速惩罚+10％。", 0.1f, false, 1);
			this._qingzhouArmySummonInfluenceFeat.Initialize("{=!}qingzhou_Army_Summon_Influence", "{=Description62}召集军团所需要的影响力+10％。", 0.1f, false, 1);
		}

		// Token: 0x040008B8 RID: 2232
		private FeatObject _jingzhouArcherCostFeat;

		// Token: 0x040008B9 RID: 2233
		private FeatObject _jingzhouConstructionPenaltyFeat;

		// Token: 0x040008BA RID: 2234
		private FeatObject _jingzhouForestSpeedFeat;

		// Token: 0x040008BB RID: 2235
		private FeatObject _jingzhouGovernInfluenceFeat;

		// Token: 0x040008BC RID: 2236
		private FeatObject _jizhouNightSpeedFeat;

		// Token: 0x040008BD RID: 2237
		private FeatObject _jizhouShieldWallDamageFeat;

		// Token: 0x040008BE RID: 2238
		private FeatObject _jizhouTradePenaltyFeat;

		// Token: 0x040008BF RID: 2239
		private FeatObject _jizhouVillageGrowthFeat;

		// Token: 0x040008C0 RID: 2240
		private FeatObject _jizhouWageIncreaseFeat;

		// Token: 0x040008C1 RID: 2241
		private FeatObject _yangzhouArcherCostFeat;

		// Token: 0x040008C2 RID: 2242
		private FeatObject _yangzhouDecisionPenaltyFeat;

		// Token: 0x040008C3 RID: 2243
		private FeatObject _yangzhouForestSpeedFeat;

		// Token: 0x040008C4 RID: 2244
		private FeatObject _yangzhouVillageProductionFeat;

		// Token: 0x040008C5 RID: 2245
		private FeatObject _yanzhouArmySummonInfluenceFeat;

		// Token: 0x040008C6 RID: 2246
		private FeatObject _yanzhouInfantryCostFeat;

		// Token: 0x040008C7 RID: 2247
		private FeatObject _yanzhouTaxBonusFeat;

		// Token: 0x040008C8 RID: 2248
		private FeatObject _yanzhouVillageProductionFeat;

		// Token: 0x040008C9 RID: 2249
		private FeatObject _yizhouConstructionPenaltyFeat;

		// Token: 0x040008CA RID: 2250
		private FeatObject _yizhouForestSpeedFeat;

		// Token: 0x040008CB RID: 2251
		private FeatObject _yizhouInfantryCostFeat;

		// Token: 0x040008CC RID: 2252
		private FeatObject _yizhouMilitiaProductionFeat;

		// Token: 0x040008CD RID: 2253
		private FeatObject _yongliangAnimalProductionFeat;

		// Token: 0x040008CE RID: 2254
		private FeatObject _yongliangCaravanCostFeat;

		// Token: 0x040008CF RID: 2255
		private FeatObject _yongliangCavalryCostFeat;

		// Token: 0x040008D0 RID: 2256
		private FeatObject _yongliangDesertImmunityFeat;

		// Token: 0x040008D1 RID: 2257
		private FeatObject _yongliangTaxPenaltyFeat;

		// Token: 0x040008D2 RID: 2258
		private FeatObject _youzhouArmyInfluenceFeat;

		// Token: 0x040008D3 RID: 2259
		private FeatObject _youzhouCavalryCostFeat;

		// Token: 0x040008D4 RID: 2260
		private FeatObject _youzhouGarrisonWageFeat;

		// Token: 0x040008D5 RID: 2261
		private FeatObject _youzhouSnowImmunityFeat;

		// Token: 0x040008D6 RID: 2262
		private FeatObject _youzhouVillageGrowthPenaltyFeat;

		// Token: 0x040008D7 RID: 2263
		private FeatObject _yuzhouArmySummonInfluenceFeat;

		// Token: 0x040008D8 RID: 2264
		private FeatObject _yuzhouCaravanCostFeat;

		// Token: 0x040008D9 RID: 2265
		private FeatObject _yuzhouDecisionPenaltyFeat;

		// Token: 0x040008DA RID: 2266
		private FeatObject _yuzhouTaxPenaltyFeat;

		// Token: 0x040008DB RID: 2267
		private FeatObject _jiaozhouCavalryCostFeat;

		// Token: 0x040008DC RID: 2268
		private FeatObject _jiaozhouVillageGrowthFeat;

		// Token: 0x040008DD RID: 2269
		private FeatObject _jiaozhouVillageProductionFeat;

		// Token: 0x040008DE RID: 2270
		private FeatObject _jiaozhouTaxPenaltyFeat;

		// Token: 0x040008DF RID: 2271
		private FeatObject _jiaozhouArmySummonInfluenceFeat;

		// Token: 0x040008E0 RID: 2272
		private FeatObject _xuzhouTaxPenaltyFeat;

		// Token: 0x040008E1 RID: 2273
		private FeatObject _xuzhouCaravanIncome;

		// Token: 0x040008E2 RID: 2274
		private FeatObject _xuzhouCaravanSpeedFeat;

		// Token: 0x040008E3 RID: 2275
		private FeatObject _xuzhouInfantryCostFeat;

		// Token: 0x040008E4 RID: 2276
		private FeatObject _xuzhouDesertSpeedFeat;

		// Token: 0x040008E5 RID: 2277
		private FeatObject _xuzhouMountedSpeedFeat;

		// Token: 0x040008E6 RID: 2278
		private FeatObject _bingzhouVillageProductionFeat;

		// Token: 0x040008E7 RID: 2279
		private FeatObject _bingzhouCaravanSpeedFeat;

		// Token: 0x040008E8 RID: 2280
		private FeatObject _bingzhougCavalryCostFeat;

		// Token: 0x040008E9 RID: 2281
		private FeatObject _bingzhouPartyWageFeat;

		// Token: 0x040008EA RID: 2282
		private FeatObject _bingzhouSnowSpeedFeat;

		// Token: 0x040008EB RID: 2283
		private FeatObject _bingzhouTaxPenaltyFeat;

		// Token: 0x040008EC RID: 2284
		private FeatObject _siliInfluenceGetFeat;

		// Token: 0x040008ED RID: 2285
		private FeatObject _siliTaxPenaltyFeat;

		// Token: 0x040008EE RID: 2286
		private FeatObject _siliGarrisonNumFeat;

		// Token: 0x040008EF RID: 2287
		private FeatObject _siliPartyNumFeat;

		// Token: 0x040008F0 RID: 2288
		private FeatObject _siliPartyWageFeat;

		// Token: 0x040008F1 RID: 2289
		private FeatObject _siliLoyaltyFeat;

		// Token: 0x040008F2 RID: 2290
		private FeatObject _qingzhouTaxPenaltyFeat;

		// Token: 0x040008F3 RID: 2291
		private FeatObject _qingzhouSecurityFeat;

		// Token: 0x040008F4 RID: 2292
		private FeatObject _qingzhouForestSpeedFeat;

		// Token: 0x040008F5 RID: 2293
		private FeatObject _qingzhouArmySummonInfluenceFeat;

		// Token: 0x040008F6 RID: 2294
		private static YiguCulturalFeats _instance;
	}
}
