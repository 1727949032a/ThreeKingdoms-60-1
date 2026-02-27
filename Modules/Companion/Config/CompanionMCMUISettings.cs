using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v1;
using MCM.Abstractions.Base.PerSave;

namespace YiGu.ThreeKingdoms.Modules.Companion.Config
{
	// Token: 0x02000257 RID: 599
	public sealed class CompanionMCMUISettings : AttributePerSaveSettings<CompanionMCMUISettings>
	{
		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x000B7AE4 File Offset: 0x000B5CE4
		public override string Id
		{
			get
			{
				return "TK_Companion_Settings";
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x000B7AEB File Offset: 0x000B5CEB
		public override string DisplayName
		{
			get
			{
				return "同伴亲卫";
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x000B7AF2 File Offset: 0x000B5CF2
		public override string FolderName
		{
			get
			{
				return "同伴亲卫";
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x000B7AF9 File Offset: 0x000B5CF9
		// (set) Token: 0x06001386 RID: 4998 RVA: 0x000B7B01 File Offset: 0x000B5D01
		[SettingProperty("同伴言语间隔时长", 1, 100, Order = 0, RequireRestart = false, HintText = "同伴的战场言语之间的时间间隔。值越大，时间间隔越长。")]
		[SettingPropertyGroup("战场互动")]
		public float Companion_Talk_Cooldown { get; set; } = 8f;
	}
}
