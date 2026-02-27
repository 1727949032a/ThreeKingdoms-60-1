using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Election
{
	// Token: 0x02000189 RID: 393
	public class AssignOfficialPositionDecision : KingdomDecision
	{
		// Token: 0x06000BE7 RID: 3047 RVA: 0x0006DBA7 File Offset: 0x0006BDA7
		public AssignOfficialPositionDecision(Clan proposerClan, OfficialPosition opToAssign, Hero prevOPOwner, Hero newOPOwner, int influenceCost, Action<OfficialPosition, Hero, Hero, int> onAssingOfficialPositionDecisionApproved) : base(proposerClan)
		{
			this.OpToAssign = opToAssign;
			this.PrevOPOwner = prevOPOwner;
			this.NewOPOwner = newOPOwner;
			this._influenceCost = influenceCost;
			this._onAssingOfficialPositionDecisionApproved = onAssingOfficialPositionDecisionApproved;
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0006DBD8 File Offset: 0x0006BDD8
		public override void ApplyChosenOutcome(DecisionOutcome chosenOutcome)
		{
			bool shouldAssignOP = ((AssignOfficialPositionDecisionOutcome)chosenOutcome).ShouldAssignOP;
			bool flag = shouldAssignOP;
			if (flag)
			{
				this._onAssingOfficialPositionDecisionApproved(this.OpToAssign, this.PrevOPOwner, this.NewOPOwner, this._influenceCost);
				bool flag2 = base.ProposerClan.Leader != this.PrevOPOwner && this.PrevOPOwner != null;
				if (flag2)
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.ProposerClan.Leader, this.PrevOPOwner, (int)(-this.OpToAssign.Level * 2U), true);
				}
				bool flag3 = base.ProposerClan.Leader != this.NewOPOwner && this.NewOPOwner != null;
				if (flag3)
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.ProposerClan.Leader, this.NewOPOwner, (int)this.OpToAssign.Level, true);
				}
			}
			foreach (Supporter supporter in chosenOutcome.SupporterList)
			{
				bool flag4 = shouldAssignOP;
				if (flag4)
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.ProposerClan.Leader, supporter.Clan.Leader, 2, true);
				}
				else
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.ProposerClan.Leader, supporter.Clan.Leader, -1, true);
				}
			}
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0006DD44 File Offset: 0x0006BF44
		public override void ApplySecondaryEffects(MBReadOnlyList<DecisionOutcome> possibleOutcomes, DecisionOutcome chosenOutcome)
		{
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0006DD48 File Offset: 0x0006BF48
		public override Clan DetermineChooser()
		{
			return Clan.PlayerClan.Kingdom.RulingClan;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0006DD69 File Offset: 0x0006BF69
		public override IEnumerable<DecisionOutcome> DetermineInitialCandidates()
		{
			yield return new AssignOfficialPositionDecisionOutcome(this.OpToAssign, this.PrevOPOwner, this.NewOPOwner, true);
			yield return new AssignOfficialPositionDecisionOutcome(this.OpToAssign, this.PrevOPOwner, this.NewOPOwner, false);
			yield break;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0006DD7C File Offset: 0x0006BF7C
		public override void DetermineSponsors(MBReadOnlyList<DecisionOutcome> possibleOutcomes)
		{
			foreach (DecisionOutcome decisionOutcome in possibleOutcomes)
			{
				bool shouldAssignOP = ((AssignOfficialPositionDecisionOutcome)decisionOutcome).ShouldAssignOP;
				if (shouldAssignOP)
				{
					decisionOutcome.SetSponsor(base.ProposerClan);
				}
				else
				{
					base.AssignDefaultSponsor(decisionOutcome);
				}
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0006DDF4 File Offset: 0x0006BFF4
		public override float DetermineSupport(Clan clan, DecisionOutcome possibleOutcome)
		{
			bool shouldAssignOP = ((AssignOfficialPositionDecisionOutcome)possibleOutcome).ShouldAssignOP;
			bool flag = this.PrevOPOwner != null && clan.Heroes.Contains(this.PrevOPOwner);
			int num;
			if (flag)
			{
				bool isClanLeader = this.PrevOPOwner.IsClanLeader;
				if (isClanLeader)
				{
					num = 20;
				}
				else
				{
					num = 35;
				}
			}
			else
			{
				bool flag2 = this.NewOPOwner != null && clan.Heroes.Contains(this.NewOPOwner);
				if (flag2)
				{
					bool isClanLeader2 = this.NewOPOwner.IsClanLeader;
					if (isClanLeader2)
					{
						num = 75;
					}
					else
					{
						num = 60;
					}
				}
				else
				{
					num = FactionManager.GetRelationBetweenClans(base.ProposerClan, clan) + 40;
				}
			}
			bool flag3 = num > MBRandom.RandomInt(0, 100);
			float result;
			if (flag3)
			{
				result = 100f;
			}
			else
			{
				result = -100f;
			}
			return result;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0006DEC4 File Offset: 0x0006C0C4
		public override TextObject GetChooseDescription()
		{
			bool flag = this.PrevOPOwner == null && this.NewOPOwner != null;
			TextObject result;
			if (flag)
			{
				result = new TextObject(string.Concat(new string[]
				{
					"{=*}作为一方诸侯，你需要决定是否授予",
					this.NewOPOwner.Name.ToString(),
					"以【",
					this.OpToAssign.Name.ToString(),
					"】一职。"
				}), null);
			}
			else
			{
				bool flag2 = this.PrevOPOwner != null && this.NewOPOwner != null;
				if (flag2)
				{
					result = new TextObject(string.Concat(new string[]
					{
						"{=*}作为一方诸侯，你需要决定是否革除",
						this.PrevOPOwner.Name.ToString(),
						"【",
						this.OpToAssign.Name.ToString(),
						"】一职，以",
						this.NewOPOwner.Name.ToString(),
						"替之。"
					}), null);
				}
				else
				{
					bool flag3 = this.PrevOPOwner != null && this.NewOPOwner == null;
					if (flag3)
					{
						result = new TextObject(string.Concat(new string[]
						{
							"{=*}作为一方诸侯，你需要决定是否革除",
							this.PrevOPOwner.Name.ToString(),
							"【",
							this.OpToAssign.Name.ToString(),
							"】一职，贬为【别部司马】。"
						}), null);
					}
					else
					{
						result = TextObject.Empty;
					}
				}
			}
			return result;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0006E03C File Offset: 0x0006C23C
		public override TextObject GetChooseTitle()
		{
			bool flag = this.PrevOPOwner == null && this.NewOPOwner != null;
			TextObject result;
			if (flag)
			{
				result = new TextObject(string.Concat(new string[]
				{
					"{=*}授予",
					this.NewOPOwner.Name.ToString(),
					"以【",
					this.OpToAssign.Name.ToString(),
					"】一职。"
				}), null);
			}
			else
			{
				bool flag2 = this.PrevOPOwner != null && this.NewOPOwner != null;
				if (flag2)
				{
					result = new TextObject(string.Concat(new string[]
					{
						"{=*}革除",
						this.PrevOPOwner.Name.ToString(),
						"【",
						this.OpToAssign.Name.ToString(),
						"】一职，以",
						this.NewOPOwner.Name.ToString(),
						"替之。"
					}), null);
				}
				else
				{
					bool flag3 = this.PrevOPOwner != null && this.NewOPOwner == null;
					if (flag3)
					{
						result = new TextObject(string.Concat(new string[]
						{
							"{=*}革除",
							this.PrevOPOwner.Name.ToString(),
							"【",
							this.OpToAssign.Name.ToString(),
							"】一职，贬为【别部司马】。"
						}), null);
					}
					else
					{
						result = TextObject.Empty;
					}
				}
			}
			return result;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0006E1B4 File Offset: 0x0006C3B4
		public override TextObject GetChosenOutcomeText(DecisionOutcome chosenOutcome, KingdomDecision.SupportStatus supportStatus, bool isShortVersion = false)
		{
			bool shouldAssignOP = ((AssignOfficialPositionDecisionOutcome)chosenOutcome).ShouldAssignOP;
			TextObject result;
			if (shouldAssignOP)
			{
				bool flag = base.IsSingleClanDecision();
				if (flag)
				{
					result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已同意官职变动：{0}。", this.OpToAssign.Name), null);
				}
				else
				{
					bool flag2 = supportStatus == 1;
					if (flag2)
					{
						result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已同意官职变动：{0}。", this.OpToAssign.Name), null);
					}
					else
					{
						bool flag3 = supportStatus == 2;
						if (flag3)
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已同意官职变动：{0}。", this.OpToAssign.Name), null);
						}
						else
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已同意官职变动：{0}。", this.OpToAssign.Name), null);
						}
					}
				}
			}
			else
			{
				bool flag4 = base.IsSingleClanDecision();
				if (flag4)
				{
					result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定官职变动：{0}。", this.OpToAssign.Name), null);
				}
				else
				{
					bool flag5 = supportStatus == 1;
					if (flag5)
					{
						result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定官职变动：{0}。", this.OpToAssign.Name), null);
					}
					else
					{
						bool flag6 = supportStatus == 2;
						if (flag6)
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定官职变动：{0}。", this.OpToAssign.Name), null);
						}
						else
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定官职变动：{0}。", this.OpToAssign.Name), null);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0006E31C File Offset: 0x0006C51C
		public override TextObject GetGeneralTitle()
		{
			return new TextObject(string.Format("{{=*}}官职变动：{0}", this.OpToAssign.Name), null);
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0006E34C File Offset: 0x0006C54C
		public override int GetProposalInfluenceCost()
		{
			return this._influenceCost;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0006E364 File Offset: 0x0006C564
		public override DecisionOutcome GetQueriedDecisionOutcome(MBReadOnlyList<DecisionOutcome> possibleOutcomes)
		{
			return possibleOutcomes.FirstOrDefault((DecisionOutcome t) => ((AssignOfficialPositionDecisionOutcome)t).ShouldAssignOP);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0006E39C File Offset: 0x0006C59C
		public override TextObject GetSecondaryEffects()
		{
			return TextObject.Empty;
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0006E3B4 File Offset: 0x0006C5B4
		public override TextObject GetSupportDescription()
		{
			bool flag = this.PrevOPOwner == null && this.NewOPOwner != null;
			TextObject result;
			if (flag)
			{
				result = new TextObject(string.Concat(new string[]
				{
					"{=*}此次廷议聚焦于是否授予",
					this.NewOPOwner.Name.ToString(),
					"以【",
					this.OpToAssign.Name.ToString(),
					"】一职。"
				}), null);
			}
			else
			{
				bool flag2 = this.PrevOPOwner != null && this.NewOPOwner != null;
				if (flag2)
				{
					result = new TextObject(string.Concat(new string[]
					{
						"{=*}此次廷议聚焦于是否革除",
						this.PrevOPOwner.Name.ToString(),
						"【",
						this.OpToAssign.Name.ToString(),
						"】一职，并以",
						this.NewOPOwner.Name.ToString(),
						"替之一事。"
					}), null);
				}
				else
				{
					bool flag3 = this.PrevOPOwner != null && this.NewOPOwner == null;
					if (flag3)
					{
						result = new TextObject(string.Concat(new string[]
						{
							"{=*}此次廷议聚焦于是否革除",
							this.PrevOPOwner.Name.ToString(),
							"【",
							this.OpToAssign.Name.ToString(),
							"】一职一事。"
						}), null);
					}
					else
					{
						result = TextObject.Empty;
					}
				}
			}
			return result;
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0006E52C File Offset: 0x0006C72C
		public override TextObject GetSupportTitle()
		{
			return new TextObject("{=*}表态是否赞成本次官职变动。", null);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0006E54C File Offset: 0x0006C74C
		public override bool IsAllowed()
		{
			return true;
		}

		// Token: 0x0400057C RID: 1404
		public readonly OfficialPosition OpToAssign;

		// Token: 0x0400057D RID: 1405
		public readonly Hero PrevOPOwner;

		// Token: 0x0400057E RID: 1406
		public readonly Hero NewOPOwner;

		// Token: 0x0400057F RID: 1407
		private readonly int _influenceCost;

		// Token: 0x04000580 RID: 1408
		private readonly Action<OfficialPosition, Hero, Hero, int> _onAssingOfficialPositionDecisionApproved;
	}
}
