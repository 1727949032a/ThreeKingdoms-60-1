using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.PerSave;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Config
{
	// Token: 0x020001E3 RID: 483
	internal sealed class LordRecruitmentMCMUISettings : AttributePerSaveSettings<LordRecruitmentMCMUISettings>
	{
		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x0008DD64 File Offset: 0x0008BF64
		public override string Id
		{
			get
			{
				return "TK_LordRecruitment";
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0008DD6B File Offset: 0x0008BF6B
		public override string DisplayName
		{
			get
			{
				return "编练系统";
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0008DD72 File Offset: 0x0008BF72
		public override string FolderName
		{
			get
			{
				return "YiGu_LordRecruitment";
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x0008DD79 File Offset: 0x0008BF79
		// (set) Token: 0x06000F25 RID: 3877 RVA: 0x0008DD81 File Offset: 0x0008BF81
		[SettingPropertyInteger("玩家进行基础训练的时间", 1, 1000, "0", RequireRestart = false, HintText = "玩家在城中编练部队所需要的时间(小时)")]
		[SettingPropertyGroup("玩家编练时间")]
		public float Player_waitTime_change_1 { get; set; } = 24f;

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000F26 RID: 3878 RVA: 0x0008DD8A File Offset: 0x0008BF8A
		// (set) Token: 0x06000F27 RID: 3879 RVA: 0x0008DD92 File Offset: 0x0008BF92
		[SettingPropertyInteger("玩家进行高级训练的时间", 1, 1000, "0", RequireRestart = false, HintText = "玩家在城中编练部队所需要的时间(小时)")]
		[SettingPropertyGroup("玩家编练时间")]
		public float Player_waitTime_change_2 { get; set; } = 24f;

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000F28 RID: 3880 RVA: 0x0008DD9B File Offset: 0x0008BF9B
		// (set) Token: 0x06000F29 RID: 3881 RVA: 0x0008DDA3 File Offset: 0x0008BFA3
		[SettingPropertyInteger("玩家打造军械的时间", 1, 1000, "0", RequireRestart = false, HintText = "玩家在城中打造军械所需要的时间(小时)")]
		[SettingPropertyGroup("都尉府")]
		public float Player_waitTime_change_3 { get; set; } = 24f;

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0008DDAC File Offset: 0x0008BFAC
		// (set) Token: 0x06000F2B RID: 3883 RVA: 0x0008DDB4 File Offset: 0x0008BFB4
		[SettingPropertyInteger("玩家下一次可领取士兵时间", 24, 1000, "0", RequireRestart = false, HintText = "玩家下一次能在都尉府领兵所需要等待的时间(小时)")]
		[SettingPropertyGroup("都尉府")]
		public int Player_lastzhengzhaoshibinghourly { get; set; } = 148;

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x0008DDBD File Offset: 0x0008BFBD
		// (set) Token: 0x06000F2D RID: 3885 RVA: 0x0008DDC5 File Offset: 0x0008BFC5
		[SettingPropertyInteger("征募士兵的区间最小值", 5, 100, "0", RequireRestart = false, HintText = "征募士兵的最小值(1次)")]
		[SettingPropertyGroup("征募士兵配置")]
		public int zhengmushibing_min { get; set; } = 10;

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x0008DDCE File Offset: 0x0008BFCE
		// (set) Token: 0x06000F2F RID: 3887 RVA: 0x0008DDD6 File Offset: 0x0008BFD6
		[SettingPropertyInteger("征募士兵的区间最大值", 1, 100, "0", RequireRestart = false, HintText = "征募士兵的最大值(1次)")]
		[SettingPropertyGroup("征募士兵配置")]
		public int zhengmushibing_max { get; set; } = 30;
	}
}
