using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Election
{
	// Token: 0x0200018B RID: 395
	public class CreateOfficialPositionDecision : KingdomDecision
	{
		// Token: 0x06000BFD RID: 3069 RVA: 0x0006E8E3 File Offset: 0x0006CAE3
		public CreateOfficialPositionDecision(Clan proposerClan, OfficialPosition newCustomOP, Hero assignTo, int influenceCost, Action<OfficialPosition> onCreateOfficialPositionDecisionApproved) : base(proposerClan)
		{
			this.NewCustomOP = newCustomOP;
			this.NewCustomOPAssignTo = assignTo;
			this._influenceCost = influenceCost;
			this._onCreateOfficialPositionDecisionApproved = onCreateOfficialPositionDecisionApproved;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0006E90C File Offset: 0x0006CB0C
		public override void ApplyChosenOutcome(DecisionOutcome chosenOutcome)
		{
			bool shouldCreateNewCustomOP = ((CreateOfficialPositionDecisionOutcome)chosenOutcome).ShouldCreateNewCustomOP;
			bool flag = shouldCreateNewCustomOP;
			if (flag)
			{
				this._onCreateOfficialPositionDecisionApproved(TKCampaign.Current.OfficialPositionSystem.CreateNewCustomOfficialPosition(base.ProposerClan.Kingdom, this.NewCustomOP, this.NewCustomOPAssignTo));
			}
			foreach (Supporter supporter in chosenOutcome.SupporterList)
			{
				bool flag2 = shouldCreateNewCustomOP;
				if (flag2)
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.ProposerClan.Leader, supporter.Clan.Leader, 2, true);
				}
				else
				{
					ChangeRelationAction.ApplyRelationChangeBetweenHeroes(base.ProposerClan.Leader, supporter.Clan.Leader, -1, true);
				}
			}
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0006E9EC File Offset: 0x0006CBEC
		public override void ApplySecondaryEffects(MBReadOnlyList<DecisionOutcome> possibleOutcomes, DecisionOutcome chosenOutcome)
		{
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0006E9F0 File Offset: 0x0006CBF0
		public override Clan DetermineChooser()
		{
			return Clan.PlayerClan.Kingdom.RulingClan;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0006EA11 File Offset: 0x0006CC11
		public override IEnumerable<DecisionOutcome> DetermineInitialCandidates()
		{
			yield return new CreateOfficialPositionDecisionOutcome(this.NewCustomOP, true);
			yield return new CreateOfficialPositionDecisionOutcome(this.NewCustomOP, false);
			yield break;
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0006EA24 File Offset: 0x0006CC24
		public override void DetermineSponsors(MBReadOnlyList<DecisionOutcome> possibleOutcomes)
		{
			foreach (DecisionOutcome decisionOutcome in possibleOutcomes)
			{
				bool shouldCreateNewCustomOP = ((CreateOfficialPositionDecisionOutcome)decisionOutcome).ShouldCreateNewCustomOP;
				if (shouldCreateNewCustomOP)
				{
					decisionOutcome.SetSponsor(base.ProposerClan);
				}
				else
				{
					base.AssignDefaultSponsor(decisionOutcome);
				}
			}
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0006EA9C File Offset: 0x0006CC9C
		public override float DetermineSupport(Clan clan, DecisionOutcome possibleOutcome)
		{
			bool shouldCreateNewCustomOP = ((CreateOfficialPositionDecisionOutcome)possibleOutcome).ShouldCreateNewCustomOP;
			int num = FactionManager.GetRelationBetweenClans(base.ProposerClan, clan) + 40;
			bool flag = num > MBRandom.RandomInt(0, 100);
			float result;
			if (flag)
			{
				result = 100f;
			}
			else
			{
				result = -100f;
			}
			return result;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0006EAE8 File Offset: 0x0006CCE8
		public override TextObject GetChooseDescription()
		{
			return new TextObject(string.Format("{{=*}}作为一方诸侯，你需要决定是否增设官职：{0}。", this.NewCustomOP.Name), null);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0006EB18 File Offset: 0x0006CD18
		public override TextObject GetChooseTitle()
		{
			return new TextObject(string.Format("{{=*}}增设官职：{0}", this.NewCustomOP.Name), null);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0006EB48 File Offset: 0x0006CD48
		public override TextObject GetChosenOutcomeText(DecisionOutcome chosenOutcome, KingdomDecision.SupportStatus supportStatus, bool isShortVersion = false)
		{
			bool shouldCreateNewCustomOP = ((CreateOfficialPositionDecisionOutcome)chosenOutcome).ShouldCreateNewCustomOP;
			TextObject result;
			if (shouldCreateNewCustomOP)
			{
				bool flag = base.IsSingleClanDecision();
				if (flag)
				{
					result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已决定增设新的廷臣官职：{0}。", this.NewCustomOP.Name), null);
				}
				else
				{
					bool flag2 = supportStatus == 1;
					if (flag2)
					{
						result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已决定增设新的廷臣官职：{0}。", this.NewCustomOP.Name), null);
					}
					else
					{
						bool flag3 = supportStatus == 2;
						if (flag3)
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已决定增设新的廷臣官职：{0}。", this.NewCustomOP.Name), null);
						}
						else
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已决定增设新的廷臣官职：{0}。", this.NewCustomOP.Name), null);
						}
					}
				}
			}
			else
			{
				bool flag4 = base.IsSingleClanDecision();
				if (flag4)
				{
					result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定增设新的廷臣官职：{0}。", this.NewCustomOP.Name), null);
				}
				else
				{
					bool flag5 = supportStatus == 1;
					if (flag5)
					{
						result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定增设新的廷臣官职：{0}。", this.NewCustomOP.Name), null);
					}
					else
					{
						bool flag6 = supportStatus == 2;
						if (flag6)
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定增设新的廷臣官职：{0}。", this.NewCustomOP.Name), null);
						}
						else
						{
							result = new TextObject(string.Format("{{=*}}{{RULER.NAME}}已否定增设新的廷臣官职：{0}。", this.NewCustomOP.Name), null);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0006ECB0 File Offset: 0x0006CEB0
		public override TextObject GetGeneralTitle()
		{
			return new TextObject(string.Format("{{=*}}增设官职：{0}", this.NewCustomOP.Name), null);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0006ECE0 File Offset: 0x0006CEE0
		public override int GetProposalInfluenceCost()
		{
			return this._influenceCost;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0006ECF8 File Offset: 0x0006CEF8
		public override DecisionOutcome GetQueriedDecisionOutcome(MBReadOnlyList<DecisionOutcome> possibleOutcomes)
		{
			return possibleOutcomes.FirstOrDefault((DecisionOutcome t) => ((CreateOfficialPositionDecisionOutcome)t).ShouldCreateNewCustomOP);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0006ED30 File Offset: 0x0006CF30
		public override TextObject GetSecondaryEffects()
		{
			return TextObject.Empty;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0006ED48 File Offset: 0x0006CF48
		public override TextObject GetSupportDescription()
		{
			return new TextObject(string.Format("{{=*}}此次廷议聚焦是否增设官职：{0}。你可以表达你的倾向。", this.NewCustomOP.Name), null);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0006ED78 File Offset: 0x0006CF78
		public override TextObject GetSupportTitle()
		{
			return new TextObject(string.Format("{{=*}}表态是否赞成增设官职：{0}", this.NewCustomOP.Name), null);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0006EDA8 File Offset: 0x0006CFA8
		public override bool IsAllowed()
		{
			return true;
		}

		// Token: 0x04000585 RID: 1413
		public readonly OfficialPosition NewCustomOP;

		// Token: 0x04000586 RID: 1414
		public Hero NewCustomOPAssignTo;

		// Token: 0x04000587 RID: 1415
		private readonly int _influenceCost;

		// Token: 0x04000588 RID: 1416
		private readonly Action<OfficialPosition> _onCreateOfficialPositionDecisionApproved;
	}
}
