using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Config
{
	// Token: 0x0200024A RID: 586
	internal sealed class BattleDuelConfig : AttributeGlobalSettings<BattleDuelConfig>
	{
		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x000B370F File Offset: 0x000B190F
		public override string Id
		{
			get
			{
				return "TK_BattleDuel";
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060012E3 RID: 4835 RVA: 0x000B3716 File Offset: 0x000B1916
		public override string FolderName
		{
			get
			{
				return "YiGu_Duel";
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x000B371D File Offset: 0x000B191D
		public override string FormatType
		{
			get
			{
				return "json";
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060012E5 RID: 4837 RVA: 0x000B3724 File Offset: 0x000B1924
		public override string DisplayName
		{
			get
			{
				return "战场单挑";
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x000B372B File Offset: 0x000B192B
		// (set) Token: 0x060012E7 RID: 4839 RVA: 0x000B3733 File Offset: 0x000B1933
		[SettingPropertyInteger("发起单挑时间（秒）", 0, 60, "0", Order = 1, RequireRestart = false, HintText = "允许发起单挑的时间限制")]
		[SettingPropertyGroup("接受单挑")]
		public int DuelRequestTimeLimit { get; set; } = 15;

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x000B373C File Offset: 0x000B193C
		// (set) Token: 0x060012E9 RID: 4841 RVA: 0x000B3744 File Offset: 0x000B1944
		[SettingPropertyBool("必定接受单挑", Order = 2, RequireRestart = false)]
		[SettingPropertyGroup("接受单挑")]
		public bool ForceAccept { get; set; } = false;

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x000B374D File Offset: 0x000B194D
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x000B3755 File Offset: 0x000B1955
		[SettingPropertyInteger("基础接受概率", 0, 100, "0", Order = 3, RequireRestart = false, HintText = "接受单挑的基础概率")]
		[SettingPropertyGroup("接受单挑")]
		public int AcceptBaseProbability { get; set; } = 65;

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x000B375E File Offset: 0x000B195E
		// (set) Token: 0x060012ED RID: 4845 RVA: 0x000B3766 File Offset: 0x000B1966
		[SettingPropertyFloatingInteger("角色属性影响权重", 0f, 1f, "0.00", Order = 3, RequireRestart = false, HintText = "角色属性对单挑接受概率的影响权重")]
		[SettingPropertyGroup("接受单挑")]
		public float AcceptFightingCapacityWeight { get; set; } = 0.35f;

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x000B376F File Offset: 0x000B196F
		// (set) Token: 0x060012EF RID: 4847 RVA: 0x000B3777 File Offset: 0x000B1977
		[SettingPropertyInteger("单挑时间限制（秒）", 60, 600, "0", Order = 1, RequireRestart = false, HintText = "单挑期间的时间限制")]
		[SettingPropertyGroup("单挑设置")]
		public int DuelTimeLimit { get; set; } = 240;

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x000B3780 File Offset: 0x000B1980
		// (set) Token: 0x060012F1 RID: 4849 RVA: 0x000B3788 File Offset: 0x000B1988
		[SettingPropertyInteger("胜方士气奖励", 0, 30, "0", Order = 4, RequireRestart = false)]
		[SettingPropertyGroup("单挑设置")]
		public int WinnerMoraleReward { get; set; } = 10;

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x000B3791 File Offset: 0x000B1991
		// (set) Token: 0x060012F3 RID: 4851 RVA: 0x000B3799 File Offset: 0x000B1999
		[SettingPropertyInteger("败方士气惩罚", 0, 30, "0", Order = 5, RequireRestart = false)]
		[SettingPropertyGroup("单挑设置")]
		public int LoserMoralePunish { get; set; } = 10;
	}
}
