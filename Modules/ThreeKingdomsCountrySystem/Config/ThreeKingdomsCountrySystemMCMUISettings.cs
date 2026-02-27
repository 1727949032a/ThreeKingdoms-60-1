using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.PerSave;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.Config
{
	// Token: 0x02000093 RID: 147
	internal sealed class ThreeKingdomsCountrySystemMCMUISettings : AttributePerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600033F RID: 831 RVA: 0x00037A3C File Offset: 0x00035C3C
		public override string Id
		{
			get
			{
				return "TK_ThreeKingdomsCountrySystem";
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00037A43 File Offset: 0x00035C43
		public override string DisplayName
		{
			get
			{
				return "郡国系统";
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00037A4A File Offset: 0x00035C4A
		public override string FolderName
		{
			get
			{
				return "YiGu_ThreeKingdomsCountrySystem";
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00037A51 File Offset: 0x00035C51
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00037A59 File Offset: 0x00035C59
		[SettingPropertyBool("AI势力不需要太守，即可应用郡国效果", Order = 2, RequireRestart = false)]
		[SettingPropertyGroup("AI太守")]
		public bool AiGovernor { get; set; } = false;

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00037A62 File Offset: 0x00035C62
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00037A6A File Offset: 0x00035C6A
		[SettingPropertyInteger("设置汉室衰微的debuff的时间", 0, 1000, "0", RequireRestart = false, HintText = "东汉末年，群雄逐鹿，汉王室的威信一落千丈")]
		[SettingPropertyGroup("汉室衰微")]
		public int hanshishuaiwei_debuff_time { get; set; } = 120;

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00037A73 File Offset: 0x00035C73
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00037A7B File Offset: 0x00035C7B
		[SettingPropertyInteger("设置当前地图最大可拥有叛军家族数量", 0, 1000, "0", RequireRestart = false, HintText = "东汉末年，群雄逐鹿，叛军频出")]
		[SettingPropertyGroup("叛军家族")]
		public int RebelClan_nums { get; set; } = 15;
	}
}
