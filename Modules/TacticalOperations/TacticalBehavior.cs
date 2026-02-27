using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.History;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000AB RID: 171
	public class TacticalBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600039A RID: 922 RVA: 0x0003A588 File Offset: 0x00038788
		public override void RegisterEvents()
		{
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.OnTick));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.MapEventStarted.AddNonSerializedListener(this, new Action<MapEvent, PartyBase, PartyBase>(this.MapEventStarted));
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
			CampaignEvents.HeroCreated.AddNonSerializedListener(this, new Action<Hero, bool>(this.OnHeroCreated));
			CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, new Action<MobileParty, PartyThinkParams>(this.AiHourlyTick));
			CampaignEvents.HeroGainedSkill.AddNonSerializedListener(this, new Action<Hero, SkillObject, int, bool>(this.OnHeroGainedSkill));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.OnHeroKilled));
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0003A688 File Offset: 0x00038888
		private void OnHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool arg4)
		{
			bool flag = victim != null;
			if (flag)
			{
				TacticalContext.FinishTactical(victim);
			}
			bool flag2 = killer != null;
			if (flag2)
			{
				TacticalContext.FinishTactical(killer);
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0003A6B8 File Offset: 0x000388B8
		private void WeeklyTickEvent()
		{
			bool flag = !Game.Current.CheatMode;
			if (!flag)
			{
				foreach (Hero hero in TacticalBehavior.AmbushingHero.Keys)
				{
					bool flag2 = hero.PartyBelongedTo == null;
					if (flag2)
					{
						throw new Exception("AmbushingHero has error");
					}
				}
				foreach (Hero hero2 in TacticalBehavior.LuringHero.Keys)
				{
					bool flag3 = hero2.PartyBelongedTo == null;
					if (flag3)
					{
						throw new Exception("LuringHero has error");
					}
				}
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0003A7A0 File Offset: 0x000389A0
		private void MapEventStarted(MapEvent mapEvent, PartyBase attackerParty, PartyBase defenderParty)
		{
			bool flag = mapEvent.IsPlayerMapEvent && mapEvent.IsFieldBattle;
			if (flag)
			{
				Hero leaderHero = mapEvent.AttackerSide.LeaderParty.LeaderHero;
				bool flag2 = leaderHero == null;
				if (!flag2)
				{
					TacticalContext tacticalContext;
					TacticalContext.GetTacticalContext(leaderHero, out tacticalContext);
					bool flag3 = leaderHero != null && tacticalContext.IsAmbushing;
					if (flag3)
					{
						TacticalContext.IsTacticalBattle = true;
					}
				}
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0003A804 File Offset: 0x00038A04
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			foreach (MapEventParty mapEventParty in mapEvent.PartiesOnSide(1))
			{
				this.HandleMapEventEndForParty(mapEventParty.Party.Owner);
			}
			foreach (MapEventParty mapEventParty2 in mapEvent.PartiesOnSide(0))
			{
				this.HandleMapEventEndForParty(mapEventParty2.Party.Owner);
			}
			bool isTacticalBattle = TacticalContext.IsTacticalBattle;
			if (isTacticalBattle)
			{
				TacticalContext.IsTacticalBattle = false;
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0003A8D0 File Offset: 0x00038AD0
		private void HandleMapEventEndForParty(Hero hero)
		{
			bool flag = hero == null;
			if (!flag)
			{
				TacticalContext tacticalContext;
				TacticalContext.GetTacticalContext(hero, out tacticalContext);
				bool isStart = tacticalContext.IsStart;
				if (isStart)
				{
					bool flag2 = tacticalContext.TacticalType == TacticalType.Ambush;
					if (flag2)
					{
						TacticalContext.FinishTacticalAmbush(tacticalContext, hero, false);
					}
					else
					{
						bool flag3 = tacticalContext.TacticalType == TacticalType.Lure;
						if (flag3)
						{
							TacticalContext.FinishTacticalLure(tacticalContext, hero);
						}
					}
				}
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0003A92C File Offset: 0x00038B2C
		private void OnHeroGainedSkill(Hero hero, SkillObject skill, int changeAmount, bool shouldNotify)
		{
			bool flag = skill == DefaultSkills.Tactics || skill == DefaultSkills.Leadership;
			if (flag)
			{
				TacticalContext tacticalContext;
				TacticalContext.GetTacticalContext(hero, out tacticalContext);
				float value = DefaultTacticalModel.CalculationAmbushRange(hero.GetSkillValue(DefaultSkills.Tactics), hero.GetSkillValue(DefaultSkills.Leadership));
				bool flag2 = TacticalContext.SetAmbushRange(ref tacticalContext, hero, value);
				if (flag2)
				{
					TacticalContext.Update(tacticalContext, hero);
				}
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0003A990 File Offset: 0x00038B90
		private void AiHourlyTick(MobileParty mobileParty, PartyThinkParams Params)
		{
			bool flag = mobileParty.CurrentSettlement != null || mobileParty.MapEvent != null || mobileParty.SiegeEvent != null || mobileParty == MobileParty.MainParty;
			if (!flag)
			{
				bool flag2 = mobileParty.MapFaction.IsKingdomFaction && !mobileParty.IsCaravan && (mobileParty.Army == null || mobileParty.Army.LeaderParty == mobileParty) && mobileParty.LeaderHero != null;
				if (flag2)
				{
					Hero leaderHero = mobileParty.LeaderHero;
					TacticalContext tacticalContext;
					TacticalContext.GetTacticalContext(leaderHero, out tacticalContext);
					bool isStart = tacticalContext.IsStart;
					if (isStart)
					{
						bool flag3 = TacticalBehavior.AmbushingHero.ContainsKey(leaderHero);
						if (flag3)
						{
							Params.AIBehaviorScores.Clear();
							Params.AIBehaviorScores.Add(new ValueTuple<AIBehaviorTuple, float>(new AIBehaviorTuple(null, 0, false), 1f));
						}
						else
						{
							bool flag4 = TacticalBehavior.LuringHero.ContainsKey(leaderHero);
							if (flag4)
							{
								Params.AIBehaviorScores.Clear();
								Params.AIBehaviorScores.Add(new ValueTuple<AIBehaviorTuple, float>(new AIBehaviorTuple(null, 9, false), 1f));
							}
						}
					}
					else
					{
						float num = (float)leaderHero.GetSkillValue(DefaultSkills.Tactics);
						bool flag5 = DefaultTacticalModel.CalculationLaunchTacticProbability(num + 100f);
						bool flag6 = DefaultTacticalModel.CalculationLaunchTacticProbability(num);
						bool flag7 = !flag5 && !flag6;
						if (!flag7)
						{
							float num2 = 0f;
							float num3 = 0f;
							bool flag8 = false;
							bool flag9 = false;
							MobileParty mobileParty2 = null;
							LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(mobileParty.Position2D, tacticalContext.AmbushRange + 5f);
							for (MobileParty mobileParty3 = MobileParty.FindNextLocatable(ref locatableSearchData); mobileParty3 != null; mobileParty3 = MobileParty.FindNextLocatable(ref locatableSearchData))
							{
								bool isGarrison = mobileParty3.IsGarrison;
								if (!isGarrison)
								{
									bool flag10 = mobileParty3.IsBandit || leaderHero.Clan.MapFaction.IsAtWarWith(mobileParty3.MapFaction);
									if (flag10)
									{
										num3 += mobileParty3.Party.TotalStrength;
									}
									else
									{
										bool flag11 = mobileParty3.MapFaction == mobileParty.MapFaction;
										if (flag11)
										{
											num2 += mobileParty3.Party.TotalStrength;
											bool flag12 = mobileParty3.LeaderHero == null;
											if (!flag12)
											{
												bool flag13 = TacticalBehavior.AmbushingHero.ContainsKey(mobileParty3.LeaderHero);
												if (flag13)
												{
													flag8 = true;
													mobileParty2 = mobileParty3;
												}
												bool flag14 = TacticalBehavior.LuringHero.ContainsKey(mobileParty3.LeaderHero);
												if (flag14)
												{
													flag9 = true;
												}
											}
										}
									}
								}
							}
							bool flag15 = num3 < num2 * TacticalOperationsConfig.IgnoreEnemyStrengthProportion;
							if (!flag15)
							{
								bool flag16;
								if (flag5 && flag8 && !flag9 && mobileParty2 != null)
								{
									Army army = mobileParty.Army;
									flag16 = (((army != null) ? army.TotalStrength : mobileParty.Party.TotalStrength) < num3 * TacticalOperationsConfig.MaxLureStrengthProportion);
								}
								else
								{
									flag16 = false;
								}
								bool flag17 = flag16;
								if (flag17)
								{
									TacticalContext.StartTacticalLure(tacticalContext, leaderHero, mobileParty2);
									Params.AIBehaviorScores.Clear();
									Params.AIBehaviorScores.Add(new ValueTuple<AIBehaviorTuple, float>(new AIBehaviorTuple(null, 9, false), 1f));
									bool flag18 = leaderHero.MapFaction == Hero.MainHero.MapFaction || Game.Current.CheatMode;
									if (flag18)
									{
										TextObject textObject = GameTexts.FindText("str_start_lure", null);
										textObject.SetTextVariable("ATTACKER", leaderHero.Name.ToString());
										textObject.SetTextVariable("AMBUSHER", mobileParty2.LeaderHero.Name.ToString());
										InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
									}
								}
								else
								{
									bool flag19 = flag6;
									if (flag19)
									{
										TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(mobileParty.CurrentNavigationFace);
										bool flag20 = TacticalOperationsConfig.TacticalTerrainTypes.ContainsKey(faceTerrainType);
										bool flag21 = !flag20;
										if (!flag21)
										{
											bool flag22 = SettlementHelper.FindNearestVillage((Settlement x) => x.Position2D.DistanceSquared(mobileParty.Position2D) < 9f, null) != null;
											bool flag23 = flag22;
											if (!flag23)
											{
												bool flag24 = num2 * TacticalOperationsConfig.MaxAmbushEnemyProportion > num3;
												if (flag24)
												{
													TacticalContext.StartTacticalAmbush(tacticalContext, leaderHero, mobileParty.Position2D);
													Params.AIBehaviorScores.Clear();
													Params.AIBehaviorScores.Add(new ValueTuple<AIBehaviorTuple, float>(new AIBehaviorTuple(null, 0, false), 1f));
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0003AE2C File Offset: 0x0003902C
		private void OnHeroCreated(Hero hero, bool isBornNaturally)
		{
			bool isNewGame = TacticalBehavior.IsNewGame;
			if (!isNewGame)
			{
				TacticalContext.CreateTacticalContext(hero);
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0003AE4C File Offset: 0x0003904C
		private void OnGameLoadFinished()
		{
			TacticalBehavior.AmbushingHero.Clear();
			List<Hero> list = TacticalBehavior.AllTacticalContext.Where(delegate(KeyValuePair<Hero, TacticalContext> item)
			{
				KeyValuePair<Hero, TacticalContext> keyValuePair = item;
				return keyValuePair.Value.IsStart;
			}).Select(delegate(KeyValuePair<Hero, TacticalContext> item)
			{
				KeyValuePair<Hero, TacticalContext> keyValuePair = item;
				return keyValuePair.Key;
			}).ToList<Hero>();
			foreach (Hero hero in list)
			{
				TacticalContext.FinishTactical(hero);
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0003AF00 File Offset: 0x00039100
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			TacticalBehavior.AmbushingHero.Clear();
			TacticalBehavior.AllTacticalContext.Clear();
			TacticalBehavior.IsNewGame = true;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0003AF20 File Offset: 0x00039120
		public static void OnNewGameStartBeforeHeroInitialization()
		{
			bool isNewGame = TacticalBehavior.IsNewGame;
			if (isNewGame)
			{
				foreach (Hero hero in Hero.AllAliveHeroes)
				{
					TacticalContext.CreateTacticalContext(hero);
				}
				TacticalBehavior.IsNewGame = false;
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0003AF88 File Offset: 0x00039188
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			TacticalBehavior.NextTickTime = 0f;
			TacticalBehavior.OnNewGameStartBeforeHeroInitialization();
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0003AF9C File Offset: 0x0003919C
		private void OnTick(float obj)
		{
			try
			{
				this.TacticalTick();
			}
			catch (Exception)
			{
				InformationManager.DisplayMessage(new InformationMessage("TacticalTick error"));
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0003AFDC File Offset: 0x000391DC
		public void TacticalTick()
		{
			bool flag = Campaign.CurrentTime < TacticalBehavior.NextTickTime;
			if (!flag)
			{
				TacticalBehavior.NextTickTime = Campaign.CurrentTime + TacticalBehavior.TickInterval;
				foreach (Hero hero in TacticalBehavior.AmbushingHero.Keys.ToArray<Hero>())
				{
					this.HandleAmbush(hero);
				}
				foreach (Hero hero2 in TacticalBehavior.LuringHero.Keys.ToArray<Hero>())
				{
					this.HandleLure(hero2);
				}
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0003B070 File Offset: 0x00039270
		private void HandleLure(Hero hero)
		{
			bool flag = hero.PartyBelongedTo == null || hero.PartyBelongedTo.MapEvent != null;
			if (!flag)
			{
				TacticalContext tacticalContext;
				TacticalContext.GetTacticalContext(hero, out tacticalContext);
				Hero leaderHero = tacticalContext.TargetParty.LeaderHero;
				bool flag2 = leaderHero == null;
				if (!flag2)
				{
					TacticalContext tacticalContext2;
					TacticalContext.GetTacticalContext(leaderHero, out tacticalContext2);
					bool flag3 = !tacticalContext2.IsStart;
					if (flag3)
					{
						TacticalContext.FinishTacticalLure(tacticalContext, hero);
					}
					else
					{
						bool flag4 = tacticalContext.State == TacticalState.Ready;
						if (flag4)
						{
							Vec2 lurePoint = DefaultTacticalModel.GetLurePoint(hero.PartyBelongedTo, tacticalContext.TargetParty);
							hero.PartyBelongedTo.Ai.SetMoveGoToPoint(lurePoint);
						}
					}
				}
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0003B118 File Offset: 0x00039318
		private void HandleAmbush(Hero hero)
		{
			MobileParty leaderParty = hero.PartyBelongedTo;
			bool flag = leaderParty.MapEvent != null || leaderParty == null;
			if (!flag)
			{
				TacticalContext tacticalContext;
				TacticalContext.GetTacticalContext(hero, out tacticalContext);
				bool flag2 = tacticalContext.State == TacticalState.Prepare || tacticalContext.State == TacticalState.Ready;
				if (flag2)
				{
					tacticalContext.Duration += TacticalBehavior.TickInterval;
					bool flag3 = tacticalContext.State == TacticalState.Prepare && tacticalContext.IsAmbushing;
					if (flag3)
					{
						tacticalContext.State = TacticalState.Ready;
					}
					bool flag4 = hero == Hero.MainHero && !TacticalContext.IsMainHeroAmbush && tacticalContext.State == TacticalState.Ready;
					if (flag4)
					{
						TacticalContext.IsMainHeroAmbush = true;
					}
					bool flag5 = tacticalContext.Duration >= TacticalOperationsConfig.MaxDuration || leaderParty.CurrentSettlement != null;
					if (flag5)
					{
						TacticalContext.FinishTacticalAmbush(tacticalContext, hero, true);
						return;
					}
					leaderParty.Ai.SetMoveModeHold();
					TacticalContext.Update(tacticalContext, hero);
					bool flag6 = tacticalContext.State == TacticalState.Prepare && leaderParty.Position2D != tacticalContext.TargetPoint && hero != Hero.MainHero;
					if (flag6)
					{
						leaderParty.Ai.SetMoveGoToPoint(tacticalContext.TargetPoint);
					}
				}
				float num = tacticalContext.AmbushRange;
				MobileParty enemy = null;
				LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(leaderParty.Position2D, num);
				for (MobileParty mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData); mobileParty != null; mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData))
				{
					bool flag7 = mobileParty.IsActive && !mobileParty.IsBandit && !mobileParty.IsCaravan && !mobileParty.IsVillager && mobileParty.MapEvent == null && mobileParty.SiegeEvent == null && mobileParty.CurrentSettlement == null && mobileParty.AttachedTo == null;
					if (flag7)
					{
						bool flag8 = hero.IsPartyLeader && (mobileParty.IsBandit || hero.MapFaction.IsAtWarWith(mobileParty.MapFaction)) && hero != mobileParty.LeaderHero;
						if (flag8)
						{
							float length = (mobileParty.Position2D - leaderParty.Position2D).Length;
							bool flag9 = length < num;
							if (flag9)
							{
								num = length;
								enemy = mobileParty;
							}
						}
					}
				}
				bool flag10 = enemy != null && tacticalContext.State == TacticalState.Ready;
				if (flag10)
				{
					Army army = leaderParty.Army;
					float num2 = (army != null) ? army.TotalStrength : leaderParty.Party.TotalStrength;
					Army army2 = enemy.Army;
					float num3 = (army2 != null) ? army2.TotalStrength : enemy.Party.TotalStrength;
					bool flag11 = num2 * TacticalOperationsConfig.MaxAmbushEnemyProportion > num3;
					if (flag11)
					{
						float num4 = leaderParty.Position2D.Distance(MobileParty.MainParty.Position2D);
						bool flag12 = num4 < TacticalOperationsConfig.AIIgnorePlayerMinDistance;
						if (flag12)
						{
							bool flag13 = SettlementHelper.FindNearestVillage((Settlement x) => x.Position2D.DistanceSquared(enemy.Position2D) < 9f, null) == null;
							bool flag14 = SettlementHelper.FindNearestVillage((Settlement x) => x.Position2D.DistanceSquared(leaderParty.Position2D) < 9f, null) == null;
							bool flag15 = flag13 && flag14;
							if (flag15)
							{
								this.OnAmbushEnemyComing(hero, tacticalContext, enemy);
							}
							else
							{
								TacticalContext.FinishTacticalAmbush(tacticalContext, hero, false);
							}
						}
						else
						{
							this.OnAmbushEnemyComing(hero, tacticalContext, enemy);
						}
					}
					else
					{
						bool flag16 = num2 * (TacticalOperationsConfig.MaxAmbushEnemyProportion + 0.25f + ((hero == Hero.MainHero) ? TacticalOperationsConfig.PlayerExtraAmbushEnemyProportion : 0f)) < num3;
						if (flag16)
						{
							TacticalContext.FinishTacticalAmbush(tacticalContext, hero, false);
							bool flag17 = hero.MapFaction == Hero.MainHero.MapFaction || Game.Current.CheatMode;
							if (flag17)
							{
								TextObject textObject = GameTexts.FindText("str_many_enemy", null);
								textObject.SetTextVariable("ATTACKER", hero.Name.ToString());
								InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
							}
						}
					}
				}
				else
				{
					bool flag18 = enemy != null && tacticalContext.IsStart;
					if (flag18)
					{
						bool flag19 = enemy.LeaderHero != null && !DefaultTacticalModel.CalculationAmbusProbability(hero.GetSkillValue(DefaultSkills.Tactics), enemy.LeaderHero.GetSkillValue(DefaultSkills.Tactics));
						if (flag19)
						{
							this.OnEnemyInsightAmbush(hero, tacticalContext, enemy);
						}
					}
				}
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0003B5B8 File Offset: 0x000397B8
		private void OnAmbushEnemyComing(Hero hero, TacticalContext context, MobileParty enemy)
		{
			bool flag = enemy.LeaderHero != null && !DefaultTacticalModel.CalculationAmbusProbability(hero.GetSkillValue(DefaultSkills.Tactics), enemy.LeaderHero.GetSkillValue(DefaultSkills.Tactics));
			if (flag)
			{
				this.OnEnemyInsightAmbush(hero, context, enemy);
			}
			else
			{
				bool flag2 = hero.MapFaction == Hero.MainHero.MapFaction || (enemy.LeaderHero != null && enemy.LeaderHero.MapFaction == Hero.MainHero.MapFaction) || Game.Current.CheatMode;
				if (flag2)
				{
					TextObject textObject = GameTexts.FindText("str_ambush_attack", null);
					textObject.SetTextVariable("ATTACKER", hero.Name.ToString());
					textObject.SetTextVariable("DEFENDER", enemy.Name.ToString());
					InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
					Army army = hero.PartyBelongedTo.Army;
					int rawTroopCount = (army != null) ? army.TotalRegularCount : hero.PartyBelongedTo.Party.NumberOfRegularMembers;
					Army army2 = enemy.Army;
					int rawTroopCount2 = (army2 != null) ? army2.TotalRegularCount : enemy.Party.NumberOfRegularMembers;
					string scaledTroopCount = BattleRecordHelper.GetScaledTroopCount(rawTroopCount);
					string scaledTroopCount2 = BattleRecordHelper.GetScaledTroopCount(rawTroopCount2);
					string format = "{0} VS {1}";
					object name = hero.Name;
					Hero leaderHero = enemy.LeaderHero;
					InformationManager.DisplayMessage(new InformationMessage(string.Format(format, name, ((leaderHero != null) ? leaderHero.Name : null) ?? enemy.Name)));
					InformationManager.DisplayMessage(new InformationMessage(string.Format("双方兵力：{0} VS {1} ", scaledTroopCount, scaledTroopCount2)));
				}
				hero.PartyBelongedTo.OnPartyAmbush(enemy.Party);
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0003B754 File Offset: 0x00039954
		private void OnEnemyInsightAmbush(Hero hero, TacticalContext context, MobileParty enemy)
		{
			TacticalContext.FinishTacticalAmbush(context, hero, true);
			bool flag = hero.MapFaction == Hero.MainHero.MapFaction || (enemy.LeaderHero != null && enemy.LeaderHero.MapFaction == Hero.MainHero.MapFaction) || Game.Current.CheatMode;
			if (flag)
			{
				bool flag2 = context.State == TacticalState.Prepare;
				if (flag2)
				{
					TextObject textObject = GameTexts.FindText("str_ambush_interrupt", null);
					textObject.SetTextVariable("ATTACKER", hero.Name.ToString());
					textObject.SetTextVariable("DEFENDER", enemy.LeaderHero.Name.ToString());
					InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
				}
				else
				{
					TextObject textObject2 = GameTexts.FindText("str_ambush_fail", null);
					textObject2.SetTextVariable("ATTACKER", hero.Name.ToString());
					textObject2.SetTextVariable("DEFENDER", enemy.LeaderHero.Name.ToString());
					InformationManager.DisplayMessage(new InformationMessage(textObject2.ToString()));
				}
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0003B868 File Offset: 0x00039A68
		private void AddGameMenus(CampaignGameStarter gameSystemInitializer)
		{
			gameSystemInitializer.AddGameMenu("tactical", "{=!}{ENCOUNTER_TEXT}", new OnInitDelegate(this.game_menu_tactical_on_init), 4, 0, null);
			gameSystemInitializer.AddGameMenuOption("tactical", "tactical_attack", "{=TACTICALATK}Tactical attack", new GameMenuOption.OnConditionDelegate(this.game_menu_tactical_attack_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_tactical_attack_on_consequence), false, -1, false, null);
			gameSystemInitializer.AddGameMenuOption("tactical", "let_them_go", "{=TACTICALLTG}Let them go.", new GameMenuOption.OnConditionDelegate(this.game_menu_tactical_let_them_go_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_tactical_let_them_go_on_consequence), false, -1, false, null);
			gameSystemInitializer.AddGameMenuOption("tactical", "tactical_leave", "{=TACTICALLEAVE}Leave...", new GameMenuOption.OnConditionDelegate(this.game_menu_tactical_leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_tactical_leave_on_consequence), false, -1, false, null);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0003B92C File Offset: 0x00039B2C
		private void game_menu_tactical_leave_on_consequence(MenuCallbackArgs args)
		{
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0003B930 File Offset: 0x00039B30
		private bool game_menu_tactical_leave_on_condition(MenuCallbackArgs args)
		{
			return true;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0003B943 File Offset: 0x00039B43
		private void game_menu_tactical_let_them_go_on_consequence(MenuCallbackArgs args)
		{
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0003B948 File Offset: 0x00039B48
		private bool game_menu_tactical_let_them_go_on_condition(MenuCallbackArgs args)
		{
			return true;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0003B95B File Offset: 0x00039B5B
		private void game_menu_tactical_attack_on_consequence(MenuCallbackArgs args)
		{
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0003B960 File Offset: 0x00039B60
		private bool game_menu_tactical_attack_on_condition(MenuCallbackArgs args)
		{
			return true;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0003B973 File Offset: 0x00039B73
		private void game_menu_tactical_on_init(MenuCallbackArgs args)
		{
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0003B976 File Offset: 0x00039B76
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, TacticalContext>>("AllTacticalContext", ref TacticalBehavior.AllTacticalContext);
		}

		// Token: 0x04000184 RID: 388
		public static float TickInterval = 0.5f;

		// Token: 0x04000185 RID: 389
		public static float NextTickTime;

		// Token: 0x04000186 RID: 390
		public static Dictionary<Hero, TacticalContext> AllTacticalContext = new Dictionary<Hero, TacticalContext>();

		// Token: 0x04000187 RID: 391
		public static Dictionary<Hero, TacticalContext> AmbushingHero = new Dictionary<Hero, TacticalContext>();

		// Token: 0x04000188 RID: 392
		public static Dictionary<Hero, TacticalContext> LuringHero = new Dictionary<Hero, TacticalContext>();

		// Token: 0x04000189 RID: 393
		public static bool IsNewGame;
	}
}
