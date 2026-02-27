using System;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Election
{
	// Token: 0x02000188 RID: 392
	public class AbolishOfficialPositionDecisionOutcome : DecisionOutcome
	{
		// Token: 0x06000BE2 RID: 3042 RVA: 0x0006DAD7 File Offset: 0x0006BCD7
		public AbolishOfficialPositionDecisionOutcome(OfficialPosition opToAbolish, bool shouldAbolishOP)
		{
			this.OPToAbolish = opToAbolish;
			this.ShouldAbolishOP = shouldAbolishOP;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0006DAF0 File Offset: 0x0006BCF0
		public override TextObject GetDecisionDescription()
		{
			bool shouldAbolishOP = this.ShouldAbolishOP;
			TextObject result;
			if (shouldAbolishOP)
			{
				result = new TextObject(string.Format("{{=*}}官职：{0}，应当被废除。", this.OPToAbolish.Name), null);
			}
			else
			{
				result = new TextObject(string.Format("{{=*}}官职：{0}，不应当被废除。", this.OPToAbolish.Name), null);
			}
			return result;
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0006DB48 File Offset: 0x0006BD48
		public override ImageIdentifier GetDecisionImageIdentifier()
		{
			return null;
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0006DB5C File Offset: 0x0006BD5C
		public override string GetDecisionLink()
		{
			return null;
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0006DB70 File Offset: 0x0006BD70
		public override TextObject GetDecisionTitle()
		{
			TextObject textObject = new TextObject("{=kakxnaN5}{?SUPPORT}Yes{?}No{\\?}", null);
			textObject.SetTextVariable("SUPPORT", this.ShouldAbolishOP ? 1 : 0);
			return textObject;
		}

		// Token: 0x0400057A RID: 1402
		[SaveableField(100)]
		public readonly OfficialPosition OPToAbolish;

		// Token: 0x0400057B RID: 1403
		[SaveableField(101)]
		public readonly bool ShouldAbolishOP;
	}
}
