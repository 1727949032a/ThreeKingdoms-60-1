using System;
using System.Collections.Generic;
using System.Linq;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.KingdomDecisionSystem.Config;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.KingdomDecisionSystem.CampaignBehaviors
{
	// Token: 0x020001EB RID: 491
	public class ThreeKingdomsDecisionProposalBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000F9C RID: 3996 RVA: 0x00099DC8 File Offset: 0x00097FC8
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.SessionLaunched));
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.DailyTickClan));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTick));
			CampaignEvents.MakePeace.AddNonSerializedListener(this, new Action<IFaction, IFaction, MakePeaceAction.MakePeaceDetail>(this.OnPeaceMade));
			CampaignEvents.WarDeclared.AddNonSerializedListener(this, new Action<IFaction, IFaction, DeclareWarAction.DeclareWarDetail>(this.OnWarDeclared));
			CampaignEvents.KingdomDestroyedEvent.AddNonSerializedListener(this, new Action<Kingdom>(this.OnKingdomDestroyed));
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x00099E80 File Offset: 0x00098080
		private void DailyTickClan(Clan clan)
		{
			bool isEliminated = clan.IsEliminated;
			if (!isEliminated)
			{
				bool flag = clan == Clan.PlayerClan || clan.TotalStrength <= 0f;
				if (!flag)
				{
					bool isBanditFaction = clan.IsBanditFaction;
					if (!isBanditFaction)
					{
						bool flag2 = clan.Kingdom == null;
						if (!flag2)
						{
							bool flag3 = clan.Influence < 100f;
							if (!flag3)
							{
								bool flag4 = this.ShouldSkipDecision(clan);
								if (!flag4)
								{
									Dictionary<string, float> decisionWeightBasedOnPersonality = this.GetDecisionWeightBasedOnPersonality(clan.Leader);
									float randomFloat = MBRandom.RandomFloat;
									bool flag5 = randomFloat < decisionWeightBasedOnPersonality["Peace"];
									KingdomDecision kingdomDecision;
									if (flag5)
									{
										kingdomDecision = this.GetRandomPeaceDecision(clan);
									}
									else
									{
										bool flag6 = randomFloat < decisionWeightBasedOnPersonality["Peace"] + decisionWeightBasedOnPersonality["War"];
										if (flag6)
										{
											kingdomDecision = this.GetRandomWarDecision(clan);
										}
										else
										{
											bool flag7 = randomFloat < decisionWeightBasedOnPersonality["Peace"] + decisionWeightBasedOnPersonality["War"] + decisionWeightBasedOnPersonality["Policy"];
											if (flag7)
											{
												kingdomDecision = this.GetRandomPolicyDecision(clan);
											}
											else
											{
												kingdomDecision = this.GetRandomAnnexationDecision(clan);
											}
										}
									}
									this.AddNewKingdomDecision(kingdomDecision, clan);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x00099FC4 File Offset: 0x000981C4
		private bool ShouldSkipDecision(Clan clan)
		{
			bool flag = clan.Leader == null || clan.Kingdom == null || clan.IsBanditFaction || clan.IsEliminated || clan.TotalStrength <= 0f;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(clan.Leader);
				bool flag2 = heroActiveMilitaryOP == null;
				if (flag2)
				{
					result = true;
				}
				else
				{
					int num = (int)(100U - 6U * heroActiveMilitaryOP.Level);
					bool flag3 = MBRandom.RandomInt(0, 100) <= num;
					result = flag3;
				}
			}
			return result;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0009A05C File Offset: 0x0009825C
		private Dictionary<string, float> GetDecisionWeightBasedOnPersonality(Hero leader)
		{
			float num = 1f;
			float num2 = 1f;
			float num3 = 1f;
			float num4 = 1f;
			bool flag = leader.GetTraitLevel(DefaultTraits.Valor) < 0;
			if (flag)
			{
				num2 -= (float)Math.Abs(leader.GetTraitLevel(DefaultTraits.Valor)) * 0.2f;
				num += (float)Math.Abs(leader.GetTraitLevel(DefaultTraits.Valor)) * 0.2f;
			}
			else
			{
				num2 += (float)leader.GetTraitLevel(DefaultTraits.Valor) * 0.2f;
			}
			bool flag2 = leader.GetTraitLevel(DefaultTraits.Mercy) < 0;
			if (flag2)
			{
				num2 += (float)Math.Abs(leader.GetTraitLevel(DefaultTraits.Mercy)) * 0.2f;
			}
			else
			{
				num += (float)leader.GetTraitLevel(DefaultTraits.Mercy) * 0.2f;
			}
			bool flag3 = leader.GetTraitLevel(DefaultTraits.Honor) < 0;
			if (flag3)
			{
				num4 += (float)Math.Abs(leader.GetTraitLevel(DefaultTraits.Honor)) * 0.2f;
			}
			else
			{
				num3 += (float)leader.GetTraitLevel(DefaultTraits.Honor) * 0.1f;
				num2 += (float)leader.GetTraitLevel(DefaultTraits.Honor) * 0.1f;
			}
			bool flag4 = leader.GetTraitLevel(DefaultTraits.Calculating) < 0;
			if (flag4)
			{
				num2 += (float)Math.Abs(leader.GetTraitLevel(DefaultTraits.Calculating)) * 0.15f;
				num4 += (float)Math.Abs(leader.GetTraitLevel(DefaultTraits.Calculating)) * 0.1f;
			}
			else
			{
				num3 += (float)leader.GetTraitLevel(DefaultTraits.Calculating) * 0.2f;
				num4 -= (float)leader.GetTraitLevel(DefaultTraits.Calculating) * 0.1f;
			}
			float num5 = num + num2 + num3 + num4;
			num /= num5;
			num2 /= num5;
			num3 /= num5;
			num4 /= num5;
			return new Dictionary<string, float>
			{
				{
					"Peace",
					num
				},
				{
					"War",
					num2
				},
				{
					"Policy",
					num3
				},
				{
					"Other",
					num4
				}
			};
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0009A260 File Offset: 0x00098460
		private KingdomDecision GetRandomPolicyDecision(Clan clan)
		{
			KingdomDecision kingdomDecision = null;
			Kingdom kingdom = clan.Kingdom;
			bool flag = kingdom.UnresolvedDecisions.FirstOrDefault((KingdomDecision x) => x is KingdomPolicyDecision) != null;
			KingdomDecision result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = clan.Influence < 200f;
				if (flag2)
				{
					result = null;
				}
				else
				{
					PolicyObject randomElement = Extensions.GetRandomElement<PolicyObject>(PolicyObject.All);
					bool flag3 = kingdom.ActivePolicies.Contains(randomElement);
					bool flag4 = this.ConsiderPolicy(clan, kingdom, randomElement, flag3);
					if (flag4)
					{
						kingdomDecision = new KingdomPolicyDecision(clan, randomElement, flag3);
					}
					result = kingdomDecision;
				}
			}
			return result;
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0009A304 File Offset: 0x00098504
		private bool ConsiderPolicy(Clan clan, Kingdom kingdom, PolicyObject policy, bool invert)
		{
			int influenceCostOfPolicyProposalAndDisavowal = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfPolicyProposalAndDisavowal(clan);
			bool flag = clan.Influence < (float)influenceCostOfPolicyProposalAndDisavowal;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				KingdomPolicyDecision kingdomPolicyDecision = new KingdomPolicyDecision(clan, policy, invert);
				bool flag2 = kingdomPolicyDecision.CalculateSupport(clan) > 50f;
				if (flag2)
				{
					float kingdomSupportForDecision = this.GetKingdomSupportForDecision(kingdomPolicyDecision);
					bool flag3 = (double)MBRandom.RandomFloat < (double)kingdomSupportForDecision - 0.55;
					if (flag3)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0009A38C File Offset: 0x0009858C
		private KingdomDecision GetRandomAnnexationDecision(Clan clan)
		{
			KingdomDecision kingdomDecision = null;
			Kingdom kingdom = clan.Kingdom;
			bool flag = kingdom.UnresolvedDecisions.FirstOrDefault((KingdomDecision x) => x is KingdomPolicyDecision) != null;
			KingdomDecision result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = clan.Influence < 300f;
				if (flag2)
				{
					result = null;
				}
				else
				{
					Clan randomElement = Extensions.GetRandomElement<Clan>(kingdom.Clans);
					bool flag3 = randomElement != null && randomElement != clan && randomElement.GetRelationWithClan(clan) < -25;
					if (flag3)
					{
						bool flag4 = randomElement.Fiefs.Count == 0;
						if (flag4)
						{
							return null;
						}
						Town randomElement2 = Extensions.GetRandomElement<Town>(randomElement.Fiefs);
						bool flag5 = this.ConsiderAnnex(clan, randomElement2);
						if (flag5)
						{
							kingdomDecision = new SettlementClaimantPreliminaryDecision(clan, randomElement2.Settlement);
						}
					}
					result = kingdomDecision;
				}
			}
			return result;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0009A46C File Offset: 0x0009866C
		private bool ConsiderAnnex(Clan clan, Town targetSettlement)
		{
			int influenceCostOfAnnexation = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfAnnexation(clan);
			bool flag = clan.Influence < (float)influenceCostOfAnnexation;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				SettlementClaimantPreliminaryDecision settlementClaimantPreliminaryDecision = new SettlementClaimantPreliminaryDecision(clan, targetSettlement.Settlement);
				bool flag2 = settlementClaimantPreliminaryDecision.CalculateSupport(clan) > 50f;
				if (flag2)
				{
					float kingdomSupportForDecision = this.GetKingdomSupportForDecision(settlementClaimantPreliminaryDecision);
					bool flag3 = (double)MBRandom.RandomFloat < (double)kingdomSupportForDecision - 0.6;
					if (flag3)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x0009A4F4 File Offset: 0x000986F4
		private KingdomDecision GetRandomPeaceDecision(Clan clan)
		{
			bool flag = ((clan != null) ? clan.Kingdom : null) == null;
			KingdomDecision result;
			if (flag)
			{
				TKLog.Instance.Debug("GetRandomPeaceDecision：家族/所属王国为空，跳过和平决议生成");
				result = null;
			}
			else
			{
				Kingdom clanKingdom = clan.Kingdom;
				MBReadOnlyList<KingdomDecision> unresolvedDecisions = clanKingdom.UnresolvedDecisions;
				bool flag2;
				if (unresolvedDecisions == null)
				{
					flag2 = false;
				}
				else
				{
					flag2 = unresolvedDecisions.Any((KingdomDecision x) => x is MakePeaceKingdomDecision);
				}
				bool flag3 = flag2;
				bool flag4 = flag3;
				if (flag4)
				{
					TKLog.Instance.Debug(string.Format("GetRandomPeaceDecision：{0}已有未处理的和平决议，跳过", clanKingdom.Name));
					result = null;
				}
				else
				{
					MBReadOnlyList<Kingdom> all = Kingdom.All;
					List<Kingdom> list = ((all != null) ? (from x in all
					where x != null && !x.IsEliminated && x != clanKingdom && x.IsAtWarWith(clanKingdom) && x.RulingClan != null
					select x).ToList<Kingdom>() : null) ?? new List<Kingdom>();
					bool flag5 = list.Count == 0;
					if (flag5)
					{
						TKLog.Instance.Debug(string.Format("GetRandomPeaceDecision：{0}无有效交战王国，跳过", clanKingdom.Name));
						result = null;
					}
					else
					{
						Kingdom randomElement = Extensions.GetRandomElement<Kingdom>(list);
						MakePeaceKingdomDecision makePeaceKingdomDecision = null;
						bool flag6 = randomElement != null && randomElement.RulingClan != null && this.ConsiderPeace(clan, randomElement.RulingClan, clanKingdom, randomElement, out makePeaceKingdomDecision);
						bool flag7 = flag6 && makePeaceKingdomDecision != null;
						if (flag7)
						{
							Hero leader = clan.Leader;
							string text;
							if (leader == null)
							{
								text = null;
							}
							else
							{
								TextObject name = leader.Name;
								text = ((name != null) ? name.ToString() : null);
							}
							string text2 = text;
							TextObject name2 = clanKingdom.Name;
							string text3 = (name2 != null) ? name2.ToString() : null;
							TextObject name3 = randomElement.Name;
							string text4 = (name3 != null) ? name3.ToString() : null;
							bool flag8 = text3 == null || text4 == null;
							if (flag8)
							{
								result = null;
							}
							else
							{
								TKLog.Instance.Debug(string.Concat(new string[]
								{
									"和平协议被提出：",
									text3,
									"势力的",
									text2,
									"提议向",
									text4,
									"势力提出和平协议。"
								}));
								result = makePeaceKingdomDecision;
							}
						}
						else
						{
							TKLog.Instance.Debug(string.Format("GetRandomPeaceDecision：{0}无法生成有效和平决议", clanKingdom.Name));
							result = null;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0009A72C File Offset: 0x0009892C
		private bool ConsiderPeace(Clan proposingClan, Clan opposingClan, Kingdom kingdom, IFaction opposingFaction, out MakePeaceKingdomDecision decision)
		{
			decision = null;
			int influenceCostOfProposingPeace = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfProposingPeace(proposingClan);
			bool flag = proposingClan.Influence < (float)influenceCostOfProposingPeace;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				float num = MBRandom.RandomFloat + 0.5f;
				int num2 = new PeaceBarterable(proposingClan.Leader, kingdom, opposingFaction, CampaignTime.Years(num)).GetValueForFaction(opposingFaction);
				int num3 = -num2;
				bool flag2 = proposingClan.MapFaction == Hero.MainHero.MapFaction && opposingFaction is Kingdom;
				if (flag2)
				{
					foreach (Clan clan in ((Kingdom)opposingFaction).Clans)
					{
						bool flag3 = clan.Leader != clan.MapFaction.Leader;
						if (flag3)
						{
							int valueForFaction = new PeaceBarterable(clan.Leader, kingdom, opposingFaction, CampaignTime.Years(num)).GetValueForFaction(clan);
							bool flag4 = valueForFaction < num2;
							if (flag4)
							{
								num2 = valueForFaction;
							}
						}
					}
					num3 = -num2;
				}
				else
				{
					num3 += 30000;
				}
				bool flag5 = opposingFaction is Clan && num3 < 0;
				if (flag5)
				{
					num3 = 0;
				}
				float num4 = 0.5f;
				bool flag6 = opposingFaction == Hero.MainHero.MapFaction;
				if (flag6)
				{
					PeaceBarterable peaceBarterable = new PeaceBarterable(proposingClan.MapFaction.Leader, kingdom, opposingFaction, CampaignTime.Years(num));
					int num5 = peaceBarterable.GetValueForFaction(proposingClan.MapFaction);
					int num6 = 0;
					int num7 = 1;
					bool flag7 = proposingClan.MapFaction is Kingdom;
					if (flag7)
					{
						foreach (Clan clan2 in ((Kingdom)proposingClan.MapFaction).Clans)
						{
							bool flag8 = clan2.Leader != clan2.MapFaction.Leader;
							if (flag8)
							{
								int valueForFaction2 = peaceBarterable.GetValueForFaction(clan2);
								bool flag9 = valueForFaction2 < num5;
								if (flag9)
								{
									num5 = valueForFaction2;
								}
								num6 += valueForFaction2;
								num7++;
							}
						}
					}
					float num8 = (float)num6 / (float)num7;
					int num9 = (int)(0.65f * num8 + 0.35f * (float)num5);
					bool flag10 = num9 > num3;
					if (flag10)
					{
						num3 = num9;
						num4 = 0.2f;
					}
				}
				int num10 = num3;
				bool flag11 = num3 > -5000 && num3 < 5000;
				if (flag11)
				{
					num3 = 0;
				}
				int dailyTributeForValue = Campaign.Current.Models.DiplomacyModel.GetDailyTributeForValue(num3);
				decision = new MakePeaceKingdomDecision(proposingClan, opposingFaction, dailyTributeForValue, true);
				bool flag12 = decision.CalculateSupport(proposingClan) > 5f;
				if (flag12)
				{
					float kingdomSupportForDecision = this.GetKingdomSupportForDecision(decision);
					bool flag13 = MBRandom.RandomFloat < 2f * (kingdomSupportForDecision - num4);
					if (flag13)
					{
						bool flag14 = opposingFaction == Hero.MainHero.MapFaction;
						if (flag14)
						{
							num3 = num10 + 15000;
							bool flag15 = num3 > -5000 && num3 < 5000;
							if (flag15)
							{
								num3 = 0;
							}
							int dailyTributeForValue2 = Campaign.Current.Models.DiplomacyModel.GetDailyTributeForValue(num3);
							decision = new MakePeaceKingdomDecision(proposingClan, opposingFaction, dailyTributeForValue2, true);
						}
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0009AAA8 File Offset: 0x00098CA8
		private KingdomDecision GetRandomWarDecision(Clan clan)
		{
			KingdomDecision kingdomDecision = null;
			bool flag = ((clan != null) ? clan.Kingdom : null) == null;
			KingdomDecision result;
			if (flag)
			{
				TKLog.Instance.Debug("家族/所属王国为空，跳过开战决议生成");
				result = null;
			}
			else
			{
				Kingdom kingdom = clan.Kingdom;
				MBReadOnlyList<KingdomDecision> unresolvedDecisions = kingdom.UnresolvedDecisions;
				bool flag2;
				if (unresolvedDecisions == null)
				{
					flag2 = false;
				}
				else
				{
					flag2 = unresolvedDecisions.Any((KingdomDecision x) => x is DeclareWarDecision);
				}
				bool flag3 = flag2;
				bool flag4 = flag3;
				if (flag4)
				{
					TKLog.Instance.Debug(string.Format("{0}已有未处理的开战决议，跳过", kingdom.Name));
					result = null;
				}
				else
				{
					List<Kingdom> list = new List<Kingdom>();
					bool flag5 = Kingdom.All != null;
					if (flag5)
					{
						foreach (Kingdom kingdom2 in Kingdom.All)
						{
							bool flag6 = kingdom2 == null || kingdom2.IsEliminated || kingdom2 == kingdom;
							if (!flag6)
							{
								bool flag7 = kingdom2.IsAtWarWith(kingdom);
								if (!flag7)
								{
									StanceLink stanceWith = kingdom2.GetStanceWith(kingdom);
									bool flag8 = stanceWith == null;
									if (!flag8)
									{
										bool flag9 = stanceWith.PeaceDeclarationDate.ElapsedDaysUntilNow > 20f;
										if (flag9)
										{
											list.Add(kingdom2);
										}
									}
								}
							}
						}
					}
					bool flag10 = list.Count == 0;
					if (flag10)
					{
						TKLog.Instance.Debug(string.Format("{0}无符合条件的开战目标王国，跳过", kingdom.Name));
						result = null;
					}
					else
					{
						Kingdom randomElement = Extensions.GetRandomElement<Kingdom>(list);
						bool flag11 = randomElement != null && this.ConsiderWar(clan, kingdom, randomElement);
						if (flag11)
						{
							Hero leader = clan.Leader;
							string text;
							if (leader == null)
							{
								text = null;
							}
							else
							{
								TextObject name = leader.Name;
								text = ((name != null) ? name.ToString() : null);
							}
							string text2 = text;
							TextObject name2 = kingdom.Name;
							string text3 = (name2 != null) ? name2.ToString() : null;
							TextObject name3 = randomElement.Name;
							string text4 = (name3 != null) ? name3.ToString() : null;
							bool flag12 = text2 == null || text3 == null || text4 == null;
							if (flag12)
							{
								string text5 = string.Concat(new string[]
								{
									"名称字段为空，拒绝生成开战决议！\n- 家族领主名称：",
									text2 ?? "空",
									" \n- 所属王国名称：",
									text3 ?? "空",
									" \n- 目标王国名称：",
									text4 ?? "空"
								});
								TKLog.Instance.Error(text5);
								return null;
							}
							TKLog.Instance.Information(string.Concat(new string[]
							{
								"开战提议被提出：",
								text3,
								"势力的",
								text2,
								"提议向",
								text4,
								"势力提出开战！"
							}));
							kingdomDecision = new DeclareWarDecision(clan, randomElement);
						}
						else
						{
							TKLog.Instance.Debug(string.Format("{0}无法向{1}势力发起开战提议", kingdom.Name, (randomElement != null) ? randomElement.Name : null));
						}
						result = kingdomDecision;
					}
				}
			}
			return result;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0009ADB0 File Offset: 0x00098FB0
		private bool ConsiderWar(Clan clan, Kingdom kingdom, IFaction otherFaction)
		{
			int num = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfProposingWar(clan) / 2;
			bool flag = clan.Influence < (float)num;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = otherFaction is Kingdom;
				if (flag2)
				{
					int kingdomNowAtWarCount = this.GetKingdomNowAtWarCount(kingdom);
					bool flag3 = kingdomNowAtWarCount >= PerSaveSettings<KingdomDecisionMCMUISettings>.Instance.MaxAtWarWith;
					if (flag3)
					{
						return false;
					}
					int kingdomNowAtWarCount2 = this.GetKingdomNowAtWarCount(otherFaction as Kingdom);
					bool flag4 = kingdomNowAtWarCount2 >= PerSaveSettings<KingdomDecisionMCMUISettings>.Instance.MaxBeAtWarWith;
					if (flag4)
					{
						return false;
					}
				}
				DeclareWarDecision declareWarDecision = new DeclareWarDecision(clan, otherFaction);
				bool flag5 = declareWarDecision.CalculateSupport(clan) > 50f;
				if (flag5)
				{
					float kingdomSupportForDecision = this.GetKingdomSupportForDecision(declareWarDecision);
					bool flag6 = MBRandom.RandomFloat < 1.4f * kingdomSupportForDecision - 0.55f;
					if (flag6)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0009AE98 File Offset: 0x00099098
		private float GetKingdomSupportForDecision(KingdomDecision decision)
		{
			return new KingdomElection(decision).GetLikelihoodForOutcome(0);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0009AEB8 File Offset: 0x000990B8
		private void AddNewKingdomDecision(KingdomDecision kingdomDecision, Clan clan)
		{
			bool flag = kingdomDecision != null;
			if (flag)
			{
				bool flag2 = this._kingdomDecisionsList == null;
				if (flag2)
				{
					this._kingdomDecisionsList = new List<KingdomDecision>();
				}
				bool flag3 = false;
				bool flag4 = kingdomDecision is MakePeaceKingdomDecision && ((MakePeaceKingdomDecision)kingdomDecision).FactionToMakePeaceWith == Hero.MainHero.MapFaction;
				if (flag4)
				{
					foreach (KingdomDecision kingdomDecision2 in this._kingdomDecisionsList)
					{
						MakePeaceKingdomDecision makePeaceKingdomDecision = kingdomDecision2 as MakePeaceKingdomDecision;
						bool flag5 = makePeaceKingdomDecision != null;
						if (flag5)
						{
							bool flag6 = (makePeaceKingdomDecision.Kingdom == Hero.MainHero.MapFaction && makePeaceKingdomDecision.FactionToMakePeaceWith == clan.Kingdom && makePeaceKingdomDecision.TriggerTime.IsFuture) || (makePeaceKingdomDecision.Kingdom == clan.Kingdom && makePeaceKingdomDecision.FactionToMakePeaceWith == Hero.MainHero.MapFaction && makePeaceKingdomDecision.TriggerTime.IsFuture);
							if (flag6)
							{
								flag3 = true;
								break;
							}
						}
					}
				}
				bool flag7 = !flag3;
				if (flag7)
				{
					bool flag8 = false;
					foreach (KingdomDecision kingdomDecision3 in this._kingdomDecisionsList)
					{
						DeclareWarDecision declareWarDecision = kingdomDecision3 as DeclareWarDecision;
						if (declareWarDecision == null)
						{
							goto IL_18D;
						}
						DeclareWarDecision declareWarDecision2 = kingdomDecision as DeclareWarDecision;
						if (declareWarDecision2 == null || declareWarDecision.FactionToDeclareWarOn != declareWarDecision2.FactionToDeclareWarOn || declareWarDecision.ProposerClan.MapFaction != declareWarDecision2.ProposerClan.MapFaction)
						{
							goto IL_18D;
						}
						bool flag9 = true;
						IL_1D6:
						bool flag10 = flag9;
						if (flag10)
						{
							flag8 = true;
							break;
						}
						continue;
						IL_18D:
						MakePeaceKingdomDecision makePeaceKingdomDecision2 = kingdomDecision3 as MakePeaceKingdomDecision;
						if (makePeaceKingdomDecision2 == null)
						{
							goto IL_1D2;
						}
						MakePeaceKingdomDecision makePeaceKingdomDecision3 = kingdomDecision as MakePeaceKingdomDecision;
						if (makePeaceKingdomDecision3 == null || makePeaceKingdomDecision2.FactionToMakePeaceWith != makePeaceKingdomDecision3.FactionToMakePeaceWith)
						{
							goto IL_1D2;
						}
						flag9 = (makePeaceKingdomDecision2.ProposerClan.MapFaction == makePeaceKingdomDecision3.ProposerClan.MapFaction);
						IL_1D3:
						goto IL_1D6;
						IL_1D2:
						flag9 = false;
						goto IL_1D3;
					}
					bool flag11 = !flag8;
					if (flag11)
					{
						this._kingdomDecisionsList.Add(kingdomDecision);
						clan.Kingdom.AddDecision(kingdomDecision, false);
					}
				}
			}
			else
			{
				this.UpdateKingdomDecisions(clan.Kingdom);
			}
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0009B11C File Offset: 0x0009931C
		private void AddKingdomDecision(KingdomDecision decision, Clan proposerClan)
		{
			bool flag = this._kingdomDecisionsList == null;
			if (flag)
			{
				this._kingdomDecisionsList = new List<KingdomDecision>();
			}
			bool flag2 = this._kingdomDecisionsList.Any((KingdomDecision existingDecision) => existingDecision.Equals(decision));
			bool flag3 = !flag2;
			if (flag3)
			{
				this._kingdomDecisionsList.Add(decision);
				new KingdomElection(decision).StartElectionWithoutPlayer();
				proposerClan.Kingdom.AddDecision(decision, false);
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0009B1AC File Offset: 0x000993AC
		private void HourlyTick()
		{
			bool flag = Clan.PlayerClan.Kingdom != null;
			if (flag)
			{
				this.UpdateKingdomDecisions(Clan.PlayerClan.Kingdom);
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0009B1E0 File Offset: 0x000993E0
		private void DailyTick()
		{
			bool flag = this._kingdomDecisionsList != null;
			if (flag)
			{
				int count = this._kingdomDecisionsList.Count;
				int num = 0;
				for (int i = 0; i < count; i++)
				{
					bool flag2 = this._kingdomDecisionsList[i - num].TriggerTime.ElapsedDaysUntilNow > 15f;
					if (flag2)
					{
						this._kingdomDecisionsList.RemoveAt(i - num);
						num++;
					}
				}
			}
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0009B25D File Offset: 0x0009945D
		private void OnKingdomDestroyed(Kingdom kingdom)
		{
			this.UpdateKingdomDecisions(kingdom);
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0009B268 File Offset: 0x00099468
		public void UpdateKingdomDecisions(Kingdom kingdom)
		{
			List<KingdomDecision> list = new List<KingdomDecision>();
			List<KingdomDecision> list2 = new List<KingdomDecision>();
			foreach (KingdomDecision kingdomDecision in kingdom.UnresolvedDecisions)
			{
				bool flag = kingdomDecision.ShouldBeCancelled();
				if (flag)
				{
					list.Add(kingdomDecision);
				}
				else
				{
					bool flag2 = kingdomDecision.TriggerTime.IsPast && !kingdomDecision.NeedsPlayerResolution;
					if (flag2)
					{
						list2.Add(kingdomDecision);
					}
				}
			}
			foreach (KingdomDecision kingdomDecision2 in list)
			{
				kingdom.RemoveDecision(kingdomDecision2);
				bool flag3;
				if (!kingdomDecision2.DetermineChooser().Leader.IsHumanPlayerCharacter)
				{
					flag3 = kingdomDecision2.DetermineSupporters().Any((Supporter supporter) => supporter.IsPlayer);
				}
				else
				{
					flag3 = true;
				}
				bool flag4 = flag3;
				CampaignEventDispatcher.Instance.OnKingdomDecisionCancelled(kingdomDecision2, flag4);
			}
			foreach (KingdomDecision kingdomDecision3 in list2)
			{
				new KingdomElection(kingdomDecision3).StartElectionWithoutPlayer();
			}
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0009B3EC File Offset: 0x000995EC
		private void OnWarDeclared(IFaction side1Faction, IFaction side2Faction, DeclareWarAction.DeclareWarDetail detail)
		{
			this.HandleDiplomaticChangeBetweenFactions(side1Faction, side2Faction);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0009B3F8 File Offset: 0x000995F8
		private void OnPeaceMade(IFaction side1Faction, IFaction side2Faction, MakePeaceAction.MakePeaceDetail detail)
		{
			this.HandleDiplomaticChangeBetweenFactions(side1Faction, side2Faction);
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0009B404 File Offset: 0x00099604
		private void HandleDiplomaticChangeBetweenFactions(IFaction side1Faction, IFaction side2Faction)
		{
			bool flag = side1Faction.IsKingdomFaction && side2Faction.IsKingdomFaction;
			if (flag)
			{
				this.UpdateKingdomDecisions((Kingdom)side1Faction);
				this.UpdateKingdomDecisions((Kingdom)side2Faction);
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0009B444 File Offset: 0x00099644
		public int GetKingdomNowAtWarCount(Kingdom kingdom)
		{
			return (from otherKingdom in Kingdom.All
			where otherKingdom != kingdom && kingdom.IsAtWarWith(otherKingdom)
			select otherKingdom).Count<Kingdom>();
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0009B47E File Offset: 0x0009967E
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<KingdomDecision>>("_kingdomDecisionsList", ref this._kingdomDecisionsList);
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0009B493 File Offset: 0x00099693
		private void SessionLaunched(CampaignGameStarter starter)
		{
		}

		// Token: 0x0400073A RID: 1850
		private List<KingdomDecision> _kingdomDecisionsList;
	}
}
