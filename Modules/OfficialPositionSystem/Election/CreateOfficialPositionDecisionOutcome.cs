using System;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Election
{
	// Token: 0x0200018C RID: 396
	public class CreateOfficialPositionDecisionOutcome : DecisionOutcome
	{
		// Token: 0x06000C0E RID: 3086 RVA: 0x0006EDBB File Offset: 0x0006CFBB
		public CreateOfficialPositionDecisionOutcome(OfficialPosition customOPToBeCreated, bool shouldCreateNewCustomOP)
		{
			this.NewCustomOP = customOPToBeCreated;
			this.ShouldCreateNewCustomOP = shouldCreateNewCustomOP;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0006EDD4 File Offset: 0x0006CFD4
		public override TextObject GetDecisionDescription()
		{
			bool shouldCreateNewCustomOP = this.ShouldCreateNewCustomOP;
			TextObject result;
			if (shouldCreateNewCustomOP)
			{
				result = new TextObject(string.Format("{{=*}}官职：{0}，应当被设立。", this.NewCustomOP.Name), null);
			}
			else
			{
				result = new TextObject(string.Format("{{=*}}官职：{0}，不应当被设立。", this.NewCustomOP.Name), null);
			}
			return result;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0006EE2C File Offset: 0x0006D02C
		public override ImageIdentifier GetDecisionImageIdentifier()
		{
			return null;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0006EE40 File Offset: 0x0006D040
		public override string GetDecisionLink()
		{
			return null;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0006EE54 File Offset: 0x0006D054
		public override TextObject GetDecisionTitle()
		{
			TextObject textObject = new TextObject("{=kakxnaN5}{?SUPPORT}Yes{?}No{\\?}", null);
			textObject.SetTextVariable("SUPPORT", this.ShouldCreateNewCustomOP ? 1 : 0);
			return textObject;
		}

		// Token: 0x04000589 RID: 1417
		[SaveableField(100)]
		public readonly OfficialPosition NewCustomOP;

		// Token: 0x0400058A RID: 1418
		[SaveableField(101)]
		public readonly bool ShouldCreateNewCustomOP;
	}
}
