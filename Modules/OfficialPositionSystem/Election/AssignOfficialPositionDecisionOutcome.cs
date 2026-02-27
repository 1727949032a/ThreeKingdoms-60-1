using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Election
{
	// Token: 0x0200018A RID: 394
	public class AssignOfficialPositionDecisionOutcome : DecisionOutcome
	{
		// Token: 0x06000BF8 RID: 3064 RVA: 0x0006E55F File Offset: 0x0006C75F
		public AssignOfficialPositionDecisionOutcome(OfficialPosition opToAssign, Hero prevOPOwner, Hero newOPOwner, bool shouldAssignOP)
		{
			this.OPToAssign = opToAssign;
			this.PrevOPOwner = prevOPOwner;
			this.NewOPOwner = newOPOwner;
			this.ShouldAssignOP = shouldAssignOP;
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0006E588 File Offset: 0x0006C788
		public override TextObject GetDecisionDescription()
		{
			bool shouldAssignOP = this.ShouldAssignOP;
			if (shouldAssignOP)
			{
				bool flag = this.PrevOPOwner == null && this.NewOPOwner != null;
				if (flag)
				{
					return new TextObject(string.Concat(new string[]
					{
						"{=*}应当授予",
						this.NewOPOwner.Name.ToString(),
						"以【",
						this.OPToAssign.Name.ToString(),
						"】一职。"
					}), null);
				}
				bool flag2 = this.PrevOPOwner != null && this.NewOPOwner != null;
				if (flag2)
				{
					return new TextObject(string.Concat(new string[]
					{
						"{=*}应当革除",
						this.PrevOPOwner.Name.ToString(),
						"【",
						this.OPToAssign.Name.ToString(),
						"】一职，以",
						this.NewOPOwner.Name.ToString(),
						"替之。"
					}), null);
				}
				bool flag3 = this.PrevOPOwner != null && this.NewOPOwner == null;
				if (flag3)
				{
					return new TextObject(string.Concat(new string[]
					{
						"{=*}应当革除",
						this.PrevOPOwner.Name.ToString(),
						"【",
						this.OPToAssign.Name.ToString(),
						"】一职，贬为【别部司马】。"
					}), null);
				}
			}
			else
			{
				bool flag4 = this.PrevOPOwner == null && this.NewOPOwner != null;
				if (flag4)
				{
					return new TextObject(string.Concat(new string[]
					{
						"{=*}不应授予",
						this.NewOPOwner.Name.ToString(),
						"以【",
						this.OPToAssign.Name.ToString(),
						"】一职。"
					}), null);
				}
				bool flag5 = this.PrevOPOwner != null && this.NewOPOwner != null;
				if (flag5)
				{
					return new TextObject(string.Concat(new string[]
					{
						"{=*}不应以",
						this.NewOPOwner.Name.ToString(),
						"更替",
						this.PrevOPOwner.Name.ToString(),
						"【",
						this.OPToAssign.Name.ToString(),
						"】一职。"
					}), null);
				}
				bool flag6 = this.PrevOPOwner != null && this.NewOPOwner == null;
				if (flag6)
				{
					return new TextObject(string.Concat(new string[]
					{
						"{=*}不应革除",
						this.PrevOPOwner.Name.ToString(),
						"【",
						this.OPToAssign.Name.ToString(),
						"】一职。"
					}), null);
				}
			}
			return TextObject.Empty;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0006E884 File Offset: 0x0006CA84
		public override ImageIdentifier GetDecisionImageIdentifier()
		{
			return null;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0006E898 File Offset: 0x0006CA98
		public override string GetDecisionLink()
		{
			return null;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0006E8AC File Offset: 0x0006CAAC
		public override TextObject GetDecisionTitle()
		{
			TextObject textObject = new TextObject("{=kakxnaN5}{?SUPPORT}Yes{?}No{\\?}", null);
			textObject.SetTextVariable("SUPPORT", this.ShouldAssignOP ? 1 : 0);
			return textObject;
		}

		// Token: 0x04000581 RID: 1409
		[SaveableField(100)]
		public readonly OfficialPosition OPToAssign;

		// Token: 0x04000582 RID: 1410
		[SaveableField(101)]
		public Hero PrevOPOwner;

		// Token: 0x04000583 RID: 1411
		[SaveableField(102)]
		public Hero NewOPOwner;

		// Token: 0x04000584 RID: 1412
		[SaveableField(103)]
		public readonly bool ShouldAssignOP;
	}
}
