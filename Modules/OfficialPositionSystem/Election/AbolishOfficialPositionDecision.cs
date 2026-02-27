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
	// Token: 0x02000187 RID: 391
	public class AbolishOfficialPositionDecision : KingdomDecision
	{
		// Token: 0x06000BD1 RID: 3025 RVA: 0x0006D4E9 File Offset: 0x0006B6E9
		public AbolishOfficialPositionDecision(Clan proposerClan, OfficialPosition opToAbolish, Hero opCurrentNpc, OfficialPosition governedByOP, Hero governedByNpc, int influenceCost, Action<OfficialPosition, Hero, OfficialPosition, Hero, int> onAbolishOfficialPositionDecisionApproved) : base(proposerClan)
		{
			this.OPToAbolish = opToAbolish;
			this.OPCurrentNpc = opCurrentNpc;
			this.GoverenedBy = governedByOP;
			this.GoverenedByNpc = governedByNpc;
			this._influenceCost = influenceCost;
			this._onAbolishOfficialPositionDecisionApproved = onAbolishOfficialPositionDecisionApproved;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0006D524 File Offset: 0x0006B724
		public override void ApplyChosenOutcome(DecisionOutcome chosenOutcome)
		{
			bool shouldAbolishOP = ((AbolishOfficialPositionDecisionOutcome)chosenOutcome).ShouldAbolishOP;
			bool flag = shouldAbolishOP;
			if (flag)
			{
				this._onAbolishOfficialPositionDecisionApproved(this.OPToAbolish, this.OPCurrentNpc, this.GoverenedBy, this.GoverenedByNpc, this._influenceCost);
				bool flag2 = base.ProposerClan.Leader != this.OPCurrentNpc && this.OPCurrentNpc != null;
				if (flag2)
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.ProposerClan.Leader, this.OPCurrentNpc, (int)(-this.OPToAbolish.Level * 2U), true);
				}
				bool flag3 = base.ProposerClan.Leader != this.GoverenedByNpc && this.GoverenedByNpc != null;
				if (flag3)
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.ProposerClan.Leader, this.GoverenedByNpc, (int)(-(int)this.OPToAbolish.Level), true);
				}
			}
			foreach (Supporter supporter in chosenOutcome.SupporterList)
			{
				bool flag4 = shouldAbolishOP;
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

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0006D698 File Offset: 0x0006B898
		public override void ApplySecondaryEffects(MBReadOnlyList<DecisionOutcome> possibleOutcomes, DecisionOutcome chosenOutcome)
		{
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0006D69C File Offset: 0x0006B89C
		public override Clan DetermineChooser()
		{
			return Clan.PlayerClan.Kingdom.RulingClan;
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0006D6BD File Offset: 0x0006B8BD
		public override IEnumerable<DecisionOutcome> DetermineInitialCandidates()
		{
			yield return new AbolishOfficialPositionDecisionOutcome(this.OPToAbolish, true);
			yield return new AbolishOfficialPositionDecisionOutcome(this.OPToAbolish, false);
			yield break;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0006D6D0 File Offset: 0x0006B8D0
		public override void DetermineSponsors(MBReadOnlyList<DecisionOutcome> possibleOutcomes)
		{
			foreach (DecisionOutcome decisionOutcome in possibleOutcomes)
			{
				bool shouldAbolishOP = ((AbolishOfficialPositionDecisionOutcome)decisionOutcome).ShouldAbolishOP;
				if (shouldAbolishOP)
				{
					decisionOutcome.SetSponsor(base.ProposerClan);
				}
				else
				{
					base.AssignDefaultSponsor(decisionOutcome);
				}
			}
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0006D748 File Offset: 0x0006B948
		public override float DetermineSupport(Clan clan, DecisionOutcome possibleOutcome)
		{
			bool shouldAbolishOP = ((AbolishOfficialPositionDecisionOutcome)possibleOutcome).ShouldAbolishOP;
			bool flag = clan.Heroes.Contains(this.OPCurrentNpc);
			int num;
			if (flag)
			{
				bool isClanLeader = this.OPCurrentNpc.IsClanLeader;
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
				bool flag2 = clan.Heroes.Contains(this.GoverenedByNpc);
				if (flag2)
				{
					bool isClanLeader2 = this.OPCurrentNpc.IsClanLeader;
					if (isClanLeader2)
					{
						num = 30;
					}
					else
					{
						num = 40;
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

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0006D804 File Offset: 0x0006BA04
		public override TextObject GetChooseDescription()
		{
			return new TextObject(string.Format("{{=*}}作为一方诸侯，你需要决定是否废除官职：{0}。", this.OPToAbolish.Name), null);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0006D834 File Offset: 0x0006BA34
		public override TextObject GetChooseTitle()
		{
			return new TextObject(string.Format("{{=*}}废除官职：{0}", this.OPToAbolish.Name), null);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0006D864 File Offset: 0x0006BA64
		public override TextObject GetChosenOutcomeText(DecisionOutcome chosenOutcome, KingdomDecision.SupportStatus supportStatus, bool isShortVersion = false)
		{
			bool shouldAbolishOP = ((AbolishOfficialPositionDecisionOutcome)chosenOutcome).ShouldAbolishOP;
			TextObject result;
			if (shouldAbolishOP)
			{
				bool flag = base.IsSingleClanDecision();
				if (flag)
				{
					result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已决定废除廷臣官职：{0}。", this.OPToAbolish.Name), null);
				}
				else
				{
					bool flag2 = supportStatus == 1;
					if (flag2)
					{
						result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已决定废除廷臣官职：{0}。", this.OPToAbolish.Name), null);
					}
					else
					{
						bool flag3 = supportStatus == 2;
						if (flag3)
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已决定废除廷臣官职：{0}。", this.OPToAbolish.Name), null);
						}
						else
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已决定废除廷臣官职：{0}。", this.OPToAbolish.Name), null);
						}
					}
				}
			}
			else
			{
				bool flag4 = base.IsSingleClanDecision();
				if (flag4)
				{
					result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定废除廷臣官职：{0}。", this.OPToAbolish.Name), null);
				}
				else
				{
					bool flag5 = supportStatus == 1;
					if (flag5)
					{
						result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定废除廷臣官职：{0}。", this.OPToAbolish.Name), null);
					}
					else
					{
						bool flag6 = supportStatus == 2;
						if (flag6)
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定废除廷臣官职：{0}。", this.OPToAbolish.Name), null);
						}
						else
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定废除廷臣官职：{0}。", this.OPToAbolish.Name), null);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0006D9CC File Offset: 0x0006BBCC
		public override TextObject GetGeneralTitle()
		{
			return new TextObject(string.Format("{{=*}}废除官职：{0}", this.OPToAbolish.Name), null);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0006D9FC File Offset: 0x0006BBFC
		public override int GetProposalInfluenceCost()
		{
			return this._influenceCost;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0006DA14 File Offset: 0x0006BC14
		public override DecisionOutcome GetQueriedDecisionOutcome(MBReadOnlyList<DecisionOutcome> possibleOutcomes)
		{
			return possibleOutcomes.FirstOrDefault((DecisionOutcome t) => ((AbolishOfficialPositionDecisionOutcome)t).ShouldAbolishOP);
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0006DA4C File Offset: 0x0006BC4C
		public override TextObject GetSecondaryEffects()
		{
			return TextObject.Empty;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0006DA64 File Offset: 0x0006BC64
		public override TextObject GetSupportDescription()
		{
			return new TextObject(string.Format("{{=*}}此次廷议聚焦是否废除官职：{0}。你可以表达你的倾向。", this.OPToAbolish.Name), null);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0006DA94 File Offset: 0x0006BC94
		public override TextObject GetSupportTitle()
		{
			return new TextObject(string.Format("{{=*}}表态是否赞成废除官职：{0}", this.OPToAbolish.Name), null);
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0006DAC4 File Offset: 0x0006BCC4
		public override bool IsAllowed()
		{
			return true;
		}

		// Token: 0x04000574 RID: 1396
		public readonly OfficialPosition OPToAbolish;

		// Token: 0x04000575 RID: 1397
		public readonly Hero OPCurrentNpc;

		// Token: 0x04000576 RID: 1398
		public readonly OfficialPosition GoverenedBy;

		// Token: 0x04000577 RID: 1399
		public readonly Hero GoverenedByNpc;

		// Token: 0x04000578 RID: 1400
		private readonly int _influenceCost;

		// Token: 0x04000579 RID: 1401
		private readonly Action<OfficialPosition, Hero, OfficialPosition, Hero, int> _onAbolishOfficialPositionDecisionApproved;
	}
}
