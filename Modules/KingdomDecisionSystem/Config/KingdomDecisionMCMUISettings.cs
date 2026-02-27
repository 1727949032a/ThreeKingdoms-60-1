using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v1;
using MCM.Abstractions.Base.PerSave;

namespace YiGu.ThreeKingdoms.Modules.KingdomDecisionSystem.Config
{
	// Token: 0x020001EA RID: 490
	public sealed class KingdomDecisionMCMUISettings : AttributePerSaveSettings<KingdomDecisionMCMUISettings>
	{
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x00099D79 File Offset: 0x00097F79
		public override string Id
		{
			get
			{
				return "TK_KingdomDecision";
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x00099D80 File Offset: 0x00097F80
		public override string DisplayName
		{
			get
			{
				return "列国廷议";
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x00099D87 File Offset: 0x00097F87
		public override string FolderName
		{
			get
			{
				return "列国廷议";
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x00099D8E File Offset: 0x00097F8E
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x00099D96 File Offset: 0x00097F96
		[SettingProperty("最多同时与N国开战", 1, 9, RequireRestart = false, HintText = "一个势力，最多同时主动与多少个国家开战。")]
		[SettingPropertyGroup("国之大事")]
		public int MaxAtWarWith { get; set; } = 2;

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x00099D9F File Offset: 0x00097F9F
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x00099DA7 File Offset: 0x00097FA7
		[SettingProperty("最多被N国同时宣战", 1, 9, RequireRestart = false, HintText = "一个势力，最多同时被多少个国家宣战。")]
		[SettingPropertyGroup("国之大事")]
		public int MaxBeAtWarWith { get; set; } = 3;
	}
}
