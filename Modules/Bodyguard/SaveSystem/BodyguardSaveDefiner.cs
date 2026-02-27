using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.SaveSystem
{
	// Token: 0x02000274 RID: 628
	public class BodyguardSaveDefiner : SaveableTypeDefiner
	{
		// Token: 0x0600147B RID: 5243 RVA: 0x000C005F File Offset: 0x000BE25F
		public BodyguardSaveDefiner() : base(20241130)
		{
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x000C006E File Offset: 0x000BE26E
		protected override void DefineEnumTypes()
		{
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x000C0071 File Offset: 0x000BE271
		protected override void DefineStructTypes()
		{
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x000C0074 File Offset: 0x000BE274
		protected override void DefineClassTypes()
		{
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x000C0077 File Offset: 0x000BE277
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(Dictionary<MobileParty, Hero>));
		}
	}
}
