using System;
using System.Collections.Generic;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v1;
using MCM.Abstractions.Base.PerSave;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Config
{
	// Token: 0x020001AA RID: 426
	public sealed class OfficialPositionMCMUISettings : AttributePerSaveSettings<OfficialPositionMCMUISettings>
	{
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x0006FB34 File Offset: 0x0006DD34
		public override string Id
		{
			get
			{
				return "TK_OfficialPosition";
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x0006FB3B File Offset: 0x0006DD3B
		public override string DisplayName
		{
			get
			{
				return "拜将封侯";
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x0006FB42 File Offset: 0x0006DD42
		public override string FolderName
		{
			get
			{
				return "拜将封侯";
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0006FB4C File Offset: 0x0006DD4C
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0006FBA8 File Offset: 0x0006DDA8
		[SettingProperty("一阶士兵", 0, 500, Order = 0, RequireRestart = false, HintText = "击杀击退敌方一阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier1Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T1, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 1;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T1] = value;
				}
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x0006FBE4 File Offset: 0x0006DDE4
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x0006FC40 File Offset: 0x0006DE40
		[SettingProperty("二阶士兵", 0, 500, Order = 1, RequireRestart = false, HintText = "击杀击退敌方二阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier2Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T2, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 2;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T2] = value;
				}
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0006FC7C File Offset: 0x0006DE7C
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x0006FCD8 File Offset: 0x0006DED8
		[SettingProperty("三阶士兵", 0, 500, Order = 2, RequireRestart = false, HintText = "击杀击退敌方三阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier3Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T3, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 3;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T3] = value;
				}
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x0006FD14 File Offset: 0x0006DF14
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x0006FD70 File Offset: 0x0006DF70
		[SettingProperty("四阶士兵", 0, 500, Order = 3, RequireRestart = false, HintText = "击杀击退敌方四阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier4Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T4, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 4;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T4] = value;
				}
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0006FDAC File Offset: 0x0006DFAC
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x0006FE08 File Offset: 0x0006E008
		[SettingProperty("五阶士兵", 0, 500, Order = 4, RequireRestart = false, HintText = "击杀击退敌方五阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier5Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T5, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 5;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T5] = value;
				}
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x0006FE44 File Offset: 0x0006E044
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x0006FEA0 File Offset: 0x0006E0A0
		[SettingProperty("六阶士兵", 0, 500, Order = 5, RequireRestart = false, HintText = "击杀击退敌方六阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier6Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T6, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 6;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T6] = value;
				}
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0006FEDC File Offset: 0x0006E0DC
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x0006FF38 File Offset: 0x0006E138
		[SettingProperty("七阶士兵", 0, 500, Order = 6, RequireRestart = false, HintText = "击杀击退敌方七阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier7Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T7, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 7;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T7] = value;
				}
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0006FF74 File Offset: 0x0006E174
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x0006FFD0 File Offset: 0x0006E1D0
		[SettingProperty("八阶士兵", 0, 500, Order = 7, RequireRestart = false, HintText = "击杀击退敌方八阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier8Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T8, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 8;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T8] = value;
				}
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0007000C File Offset: 0x0006E20C
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x0007006C File Offset: 0x0006E26C
		[SettingProperty("九阶士兵", 0, 500, Order = 8, RequireRestart = false, HintText = "击杀击退敌方九阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier9Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T9, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 9;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T9] = value;
				}
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x000700AC File Offset: 0x0006E2AC
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x0007010C File Offset: 0x0006E30C
		[SettingProperty("十阶士兵", 0, 500, Order = 9, RequireRestart = false, HintText = "击杀击退敌方十阶士兵后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_Tier10Soldier
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.T10, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 10;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.T10] = value;
				}
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0007014C File Offset: 0x0006E34C
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x000701AC File Offset: 0x0006E3AC
		[SettingProperty("敌方将军", 0, 500, Order = 10, RequireRestart = false, HintText = "击杀击退敌方将军后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_General
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.General, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 11;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.General] = value;
				}
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x000701EC File Offset: 0x0006E3EC
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x0007024C File Offset: 0x0006E44C
		[SettingProperty("协助破城", 0, 500, Order = 11, RequireRestart = false, HintText = "玩家随军攻破敌方城池/关卡时，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_PlayerTroopHelpBesiege
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.PlayerTroopHelpBesiege, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 12;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.PlayerTroopHelpBesiege] = value;
				}
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0007028C File Offset: 0x0006E48C
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x000702EC File Offset: 0x0006E4EC
		[SettingProperty("率军破城", 0, 500, Order = 12, RequireRestart = false, HintText = "玩家率军攻破敌方城池/关卡时，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_PlayerLeadBesiege
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.PlayerLeadBesiege, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 13;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.PlayerLeadBesiege] = value;
				}
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x0007032C File Offset: 0x0006E52C
		// (set) Token: 0x06000C67 RID: 3175 RVA: 0x0007038C File Offset: 0x0006E58C
		[SettingProperty("日常任务", 0, 500, Order = 13, RequireRestart = false, HintText = "完成日常任务后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_CompleteTaskNormal
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.CompleteTaskNormal, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 14;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.CompleteTaskNormal] = value;
				}
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x000703CC File Offset: 0x0006E5CC
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x0007042C File Offset: 0x0006E62C
		[SettingProperty("军营任务", 0, 500, Order = 14, RequireRestart = false, HintText = "完成军营任务后，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_CompleteTaskGeneral
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.CompleteTaskGeneral, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 15;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.CompleteTaskGeneral] = value;
				}
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x0007046C File Offset: 0x0006E66C
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x000704CC File Offset: 0x0006E6CC
		[SettingProperty("首功", 0, 500, Order = 15, RequireRestart = false, HintText = "作为战场上第一个击杀击退敌军的人时，所获得的功勋值。")]
		[SettingPropertyGroup("功勋")]
		public int Remit_FirstHonor
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				bool flag;
				int num;
				if (tkcampaign == null)
				{
					flag = false;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					bool? flag2;
					if (officialPositionSystem == null)
					{
						flag2 = null;
					}
					else
					{
						Dictionary<BattleRemitType, int> battleRecordToRemitDict = officialPositionSystem.BattleRecordToRemitDict;
						flag2 = ((battleRecordToRemitDict != null) ? new bool?(battleRecordToRemitDict.TryGetValue(BattleRemitType.FirstHonor, out num)) : null);
					}
					bool? flag3 = flag2;
					flag = flag3.GetValueOrDefault();
				}
				return flag ? num : 16;
			}
			set
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				Dictionary<BattleRemitType, int> dictionary;
				if (tkcampaign == null)
				{
					dictionary = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					dictionary = ((officialPositionSystem != null) ? officialPositionSystem.BattleRecordToRemitDict : null);
				}
				Dictionary<BattleRemitType, int> dictionary2 = dictionary;
				if (dictionary2 != null)
				{
					dictionary2[BattleRemitType.FirstHonor] = value;
				}
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00070509 File Offset: 0x0006E709
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x00070511 File Offset: 0x0006E711
		[SettingProperty("大战役", 100, 3500, Order = 16, RequireRestart = false, HintText = "率领。")]
		[SettingPropertyGroup("封侯")]
		public int Epic_Battle_Threshold { get; set; } = 800;

		// Token: 0x040005FD RID: 1533
		private bool _useStandardOptionScreen = false;
	}
}
