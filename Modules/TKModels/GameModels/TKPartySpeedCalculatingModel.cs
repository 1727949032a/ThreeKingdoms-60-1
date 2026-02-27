using System;
using Helpers;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200006A RID: 106
	public class TKPartySpeedCalculatingModel : DefaultPartySpeedCalculatingModel
	{
		// Token: 0x0600024B RID: 587 RVA: 0x00021094 File Offset: 0x0001F294
		public override ExplainedNumber CalculateFinalSpeed(MobileParty mobileParty, ExplainedNumber finalSpeed)
		{
			bool flag = mobileParty == null;
			ExplainedNumber result;
			if (flag)
			{
				TKLog.Instance.Error("TKPartySpeedCalculatingModel: mobileParty is null");
				result = new ExplainedNumber(0f, false, null);
			}
			else
			{
				bool flag2 = mobileParty.MemberRoster == null || mobileParty.MemberRoster.Count == 0 || mobileParty.MemberRoster.TotalManCount == 0;
				if (flag2)
				{
					TKLog.Instance.Debug(string.Format("TKPartySpeedCalculatingModel: {0} 名册为空，使用基础速度计算", mobileParty.Name));
					result = new ExplainedNumber(0f, false, null);
				}
				else
				{
					try
					{
						TKCampaign tkcampaign = TKCampaign.Current;
						PartyBase partyBase;
						if (tkcampaign == null)
						{
							partyBase = null;
						}
						else
						{
							OfficialPositionEnrollPartyBehavior playerCampSystem = tkcampaign.PlayerCampSystem;
							partyBase = ((playerCampSystem != null) ? playerCampSystem.PartyToFollow : null);
						}
						PartyBase partyBase2 = partyBase;
						bool flag3 = partyBase2 != null && mobileParty.IsMainParty;
						if (flag3)
						{
							bool flag4 = partyBase2.MobileParty != null;
							if (flag4)
							{
								finalSpeed = partyBase2.MobileParty.SpeedExplained;
							}
							else
							{
								finalSpeed = base.CalculateFinalSpeed(mobileParty, finalSpeed);
								TKLog.Instance.Debug(string.Format("TKPartySpeedCalculatingModel: 主队{0}速度无效，使用最小速度", partyBase2.Name));
							}
							result = finalSpeed;
						}
						else
						{
							CustomPartyComponent customPartyComponent;
							bool flag5;
							if (mobileParty.IsCustomParty)
							{
								customPartyComponent = (mobileParty.PartyComponent as CustomPartyComponent);
								flag5 = (customPartyComponent != null);
							}
							else
							{
								flag5 = false;
							}
							bool flag6 = flag5;
							if (flag6)
							{
								bool flag7 = !MBMath.ApproximatelyEqualsTo(customPartyComponent.BaseSpeed, 0f, 1E-05f);
								if (flag7)
								{
									finalSpeed = new ExplainedNumber(customPartyComponent.BaseSpeed, false, null);
								}
							}
							TerrainType terrainType3;
							try
							{
								Campaign campaign = Campaign.Current;
								TerrainType? terrainType;
								if (campaign == null)
								{
									terrainType = null;
								}
								else
								{
									IMapScene mapSceneWrapper = campaign.MapSceneWrapper;
									terrainType = ((mapSceneWrapper != null) ? new TerrainType?(mapSceneWrapper.GetFaceTerrainType(mobileParty.CurrentNavigationFace)) : null);
								}
								TerrainType? terrainType2 = terrainType;
								terrainType3 = terrainType2.GetValueOrDefault(-1);
							}
							catch
							{
								terrainType3 = -1;
								TKLog.Instance.Debug(string.Format("TKPartySpeedCalculatingModel: {0} 获取地形类型失败，默认Unknown", mobileParty.Name));
							}
							Hero effectiveScout = mobileParty.EffectiveScout;
							bool flag8 = terrainType3 == 10;
							bool flag16;
							if (flag8)
							{
								float num = 0f;
								bool flag9 = effectiveScout != null && effectiveScout.GetPerkValue(DefaultPerks.Scouting.ForestKin);
								if (flag9)
								{
									bool flag10 = mobileParty.MemberRoster != null;
									if (flag10)
									{
										for (int i = 0; i < mobileParty.MemberRoster.Count; i++)
										{
											bool flag11 = i < 0 || i >= mobileParty.MemberRoster.Count;
											if (flag11)
											{
												break;
											}
											CharacterObject characterAtIndex = mobileParty.MemberRoster.GetCharacterAtIndex(i);
											bool flag12 = characterAtIndex == null || characterAtIndex.IsMounted;
											if (!flag12)
											{
												int elementNumber = mobileParty.MemberRoster.GetElementNumber(i);
												num += (float)Math.Max(0, elementNumber);
											}
										}
									}
								}
								float num2 = (float)Math.Max(1, mobileParty.MemberRoster.TotalManCount);
								float num3 = (num / num2 >= 0.75f) ? (-0.3f * -DefaultPerks.Scouting.ForestKin.PrimaryBonus) : -0.3f;
								bool flag13 = PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.JingzhouForestSpeedFeat) || PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.YizhouForestSpeedFeat) || PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.YangzhouForestSpeedFeat);
								bool flag14 = flag13;
								if (flag14)
								{
									num3 *= 0.5f;
								}
								bool flag15 = PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.QingzhouForestSpeedFeat) || PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.XuzhouDesertSpeedFeat);
								if (flag15)
								{
									num3 *= 1.1f;
								}
								finalSpeed.AddFactor(num3, TKPartySpeedCalculatingModel.MovingInForest);
							}
							else
							{
								flag16 = (terrainType3 == null || terrainType3 - 8 <= 1 || terrainType3 == 11);
								bool flag17 = flag16;
								if (flag17)
								{
									finalSpeed.AddFactor(-0.3f, TKPartySpeedCalculatingModel.FordEffect);
								}
								else
								{
									flag16 = (terrainType3 == 5 || terrainType3 == 7);
									bool flag18 = flag16;
									if (flag18)
									{
										bool flag19 = !PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.YongliangDesertImmunityFeat);
										if (flag19)
										{
											finalSpeed.AddFactor(-0.1f, TKPartySpeedCalculatingModel.MovingInDeserted);
										}
										bool flag20 = PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.XuzhouDesertSpeedFeat);
										if (flag20)
										{
											finalSpeed.AddFactor(1.1f, TKPartySpeedCalculatingModel.MovingInDeserted);
										}
										bool flag21 = effectiveScout != null && effectiveScout.GetPerkValue(DefaultPerks.Scouting.DesertBorn);
										if (flag21)
										{
											finalSpeed.AddFactor(DefaultPerks.Scouting.DesertBorn.PrimaryBonus, DefaultPerks.Scouting.DesertBorn.Name);
										}
									}
									else
									{
										bool flag22 = (terrainType3 == 4 || terrainType3 == 3) && effectiveScout != null && effectiveScout.GetPerkValue(DefaultPerks.Scouting.Pathfinder);
										if (flag22)
										{
											finalSpeed.AddFactor(DefaultPerks.Scouting.Pathfinder.PrimaryBonus, DefaultPerks.Scouting.Pathfinder.Name);
										}
									}
								}
							}
							bool flag23 = terrainType3 == 1;
							if (flag23)
							{
								float num4 = 0f;
								bool flag24 = effectiveScout != null && effectiveScout.GetPerkValue(DefaultPerks.Scouting.ForestKin);
								if (flag24)
								{
									for (int j = 0; j < mobileParty.MemberRoster.Count; j++)
									{
										bool flag25 = j < 0 || j >= mobileParty.MemberRoster.Count;
										if (flag25)
										{
											break;
										}
										CharacterObject characterAtIndex2 = mobileParty.MemberRoster.GetCharacterAtIndex(j);
										bool flag26 = characterAtIndex2 == null || characterAtIndex2.IsMounted;
										if (!flag26)
										{
											int elementNumber2 = mobileParty.MemberRoster.GetElementNumber(j);
											num4 += (float)Math.Max(0, elementNumber2);
										}
									}
								}
								float num5 = (float)Math.Max(1, mobileParty.MemberRoster.TotalManCount);
								float num6 = (num4 / num5 >= 0.75f) ? (-0.3f * -DefaultPerks.Scouting.MountedScouts.PrimaryBonus) : -0.3f;
								bool flag27 = PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.XuzhouMountedSpeedFeat);
								if (flag27)
								{
									num6 *= 1.1f;
								}
								bool flag28 = PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.BingzhouSnowSpeedFeat);
								if (flag28)
								{
									num6 *= 0.5f;
								}
								finalSpeed.AddFactor(num6, TKPartySpeedCalculatingModel.MovingInMounted);
							}
							MapWeatherModel.WeatherEvent weatherEvent3;
							try
							{
								Campaign campaign2 = Campaign.Current;
								MapWeatherModel.WeatherEvent? weatherEvent;
								if (campaign2 == null)
								{
									weatherEvent = null;
								}
								else
								{
									GameModels models = campaign2.Models;
									if (models == null)
									{
										weatherEvent = null;
									}
									else
									{
										MapWeatherModel mapWeatherModel = models.MapWeatherModel;
										weatherEvent = ((mapWeatherModel != null) ? new MapWeatherModel.WeatherEvent?(mapWeatherModel.GetWeatherEventInPosition(mobileParty.Position2D)) : null);
									}
								}
								MapWeatherModel.WeatherEvent? weatherEvent2 = weatherEvent;
								weatherEvent3 = weatherEvent2.GetValueOrDefault();
							}
							catch
							{
								weatherEvent3 = 0;
								TKLog.Instance.Debug(string.Format("TKPartySpeedCalculatingModel: {0} 获取天气失败，默认Clear", mobileParty.Name));
							}
							flag16 = (weatherEvent3 - 3 <= 1);
							bool flag29 = flag16 || terrainType3 == 2;
							bool flag30 = flag29 && !PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.YouzhouSnowImmunityFeat);
							if (flag30)
							{
								finalSpeed.AddFactor(-0.1f, TKPartySpeedCalculatingModel.SnowDeserted);
							}
							bool flag31 = flag29 && !PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.BingzhouSnowSpeedFeat);
							if (flag31)
							{
								finalSpeed.AddFactor(0.5f, TKPartySpeedCalculatingModel.SnowDeserted);
							}
							Campaign campaign3 = Campaign.Current;
							bool flag32 = campaign3 != null && campaign3.IsNight;
							if (flag32)
							{
								float num7 = -0.25f;
								bool flag33 = PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.JizhouNightSpeedFeat);
								if (flag33)
								{
									num7 *= 1f - YiguCulturalFeats.JizhouNightSpeedFeat.EffectBonus;
								}
								finalSpeed.AddFactor(num7, TKPartySpeedCalculatingModel.NightDeserted);
								bool flag34 = effectiveScout != null && effectiveScout.GetPerkValue(DefaultPerks.Scouting.NightRunner);
								if (flag34)
								{
									finalSpeed.AddFactor(DefaultPerks.Scouting.NightRunner.PrimaryBonus, DefaultPerks.Scouting.NightRunner.Name);
								}
							}
							else
							{
								bool flag35 = effectiveScout != null && effectiveScout.GetPerkValue(DefaultPerks.Scouting.DayTraveler);
								if (flag35)
								{
									finalSpeed.AddFactor(DefaultPerks.Scouting.DayTraveler.PrimaryBonus, DefaultPerks.Scouting.DayTraveler.Name);
								}
							}
							bool flag36 = effectiveScout != null;
							if (flag36)
							{
								PerkObject uncannyInsight = DefaultPerks.Scouting.UncannyInsight;
								CharacterObject characterObject = effectiveScout.CharacterObject;
								SkillObject scouting = DefaultSkills.Scouting;
								bool flag37 = true;
								Campaign campaign4 = Campaign.Current;
								int? num8;
								if (campaign4 == null)
								{
									num8 = null;
								}
								else
								{
									GameModels models2 = campaign4.Models;
									if (models2 == null)
									{
										num8 = null;
									}
									else
									{
										CharacterDevelopmentModel characterDevelopmentModel = models2.CharacterDevelopmentModel;
										num8 = ((characterDevelopmentModel != null) ? new int?(characterDevelopmentModel.MinSkillRequiredForEpicPerkBonus) : null);
									}
								}
								int? num9 = num8;
								PerkHelper.AddEpicPerkBonusForCharacter(uncannyInsight, characterObject, scouting, flag37, ref finalSpeed, num9.GetValueOrDefault(150));
								bool flag38 = effectiveScout.GetPerkValue(DefaultPerks.Scouting.ForcedMarch) && mobileParty.Morale > 75f;
								if (flag38)
								{
									finalSpeed.AddFactor(DefaultPerks.Scouting.ForcedMarch.PrimaryBonus, DefaultPerks.Scouting.ForcedMarch.Name);
								}
								bool flag39 = mobileParty.DefaultBehavior == 6;
								if (flag39)
								{
									MobileParty targetParty = mobileParty.TargetParty;
									bool flag40;
									if (targetParty != null)
									{
										IFaction mapFaction = targetParty.MapFaction;
										if (mapFaction != null && mapFaction.IsAtWarWith(mobileParty.MapFaction))
										{
											flag40 = effectiveScout.GetPerkValue(DefaultPerks.Scouting.Tracker);
											goto IL_8DB;
										}
									}
									flag40 = false;
									IL_8DB:
									bool flag41 = flag40;
									if (flag41)
									{
										finalSpeed.AddFactor(DefaultPerks.Scouting.Tracker.SecondaryBonus, DefaultPerks.Scouting.Tracker.Name);
									}
								}
							}
							bool flag42;
							if (mobileParty.IsCaravan)
							{
								Hero owner = mobileParty.Owner;
								flag42 = (owner != null && owner.Culture != null);
							}
							else
							{
								flag42 = false;
							}
							bool flag43 = flag42;
							if (flag43)
							{
								bool flag44 = mobileParty.Owner.Culture.HasFeat(YiguCulturalFeats.XuzhouCaravanSpeedFeat);
								if (flag44)
								{
									finalSpeed.AddFactor(YiguCulturalFeats.XuzhouCaravanSpeedFeat.EffectBonus, GameTexts.FindText("str_culture", null));
								}
								else
								{
									bool flag45 = mobileParty.Owner.Culture.HasFeat(YiguCulturalFeats.BingzhouCaravanSpeedFeat);
									if (flag45)
									{
										finalSpeed.AddFactor(YiguCulturalFeats.BingzhouCaravanSpeedFeat.EffectBonus, GameTexts.FindText("str_culture", null));
									}
								}
							}
							Army army = mobileParty.Army;
							bool flag46 = ((army != null) ? army.LeaderParty : null) != null && mobileParty.Army.LeaderParty != mobileParty && mobileParty.AttachedTo != mobileParty.Army.LeaderParty && mobileParty.Army.LeaderParty.HasPerk(DefaultPerks.Tactics.CallToArms, false);
							if (flag46)
							{
								finalSpeed.AddFactor(DefaultPerks.Tactics.CallToArms.PrimaryBonus, DefaultPerks.Tactics.CallToArms.Name);
							}
							bool flag47;
							if (partyBase2 != null)
							{
								TKCampaign tkcampaign2 = TKCampaign.Current;
								flag47 = (((tkcampaign2 != null) ? tkcampaign2.JunSiMa : null) != null);
							}
							else
							{
								flag47 = false;
							}
							bool flag48 = flag47;
							if (flag48)
							{
								bool flag49 = mobileParty == partyBase2.MobileParty;
								if (flag49)
								{
									float sentryWinningStreakSpeedBonusFactor = TKCampaign.Current.JunSiMa.GetSentryWinningStreakSpeedBonusFactor();
									finalSpeed.Add(MathF.Clamp(sentryWinningStreakSpeedBonusFactor, -1f, 1f), TKPartySpeedCalculatingModel.PlayerInCampAsSentrySpeedFactor, null);
								}
								else
								{
									bool flag50 = TKCampaign.Current.JunSiMa.IsRecentlyEncounteredEnemyMobileParty(partyBase2.MobileParty);
									if (flag50)
									{
										float enemySpeedDebuffValue = TKCampaign.Current.JunSiMa.GetEnemySpeedDebuffValue(mobileParty);
										finalSpeed.Add(MathF.Clamp(enemySpeedDebuffValue, -1f, 1f), TKPartySpeedCalculatingModel.PlayerInCampAsSentrySpeedFactor, null);
									}
								}
							}
							finalSpeed.LimitMin(this.MinimumSpeed);
							result = finalSpeed;
						}
					}
					catch (IndexOutOfRangeException ex)
					{
						ILogger instance = TKLog.Instance;
						Exception ex2 = ex;
						string format = "TKPartySpeedCalculatingModel 索引越界：{0}，名册长度：{1}";
						object arg = (mobileParty != null) ? mobileParty.Name : null;
						int? num10;
						if (mobileParty == null)
						{
							num10 = null;
						}
						else
						{
							TroopRoster memberRoster = mobileParty.MemberRoster;
							num10 = ((memberRoster != null) ? new int?(memberRoster.Count) : null);
						}
						instance.Error(ex2, string.Format(format, arg, num10));
						result = base.CalculateFinalSpeed(mobileParty, finalSpeed);
					}
					catch (DivideByZeroException ex3)
					{
						ILogger instance2 = TKLog.Instance;
						Exception ex4 = ex3;
						string format2 = "TKPartySpeedCalculatingModel 除零异常：{0}，总人数：{1}";
						object arg2 = (mobileParty != null) ? mobileParty.Name : null;
						int? num11;
						if (mobileParty == null)
						{
							num11 = null;
						}
						else
						{
							TroopRoster memberRoster2 = mobileParty.MemberRoster;
							num11 = ((memberRoster2 != null) ? new int?(memberRoster2.TotalManCount) : null);
						}
						instance2.Error(ex4, string.Format(format2, arg2, num11));
						result = base.CalculateFinalSpeed(mobileParty, finalSpeed);
					}
					catch (NullReferenceException ex5)
					{
						TKLog.Instance.Error(ex5, string.Format("TKPartySpeedCalculatingModel 空引用异常：{0}", (mobileParty != null) ? mobileParty.Name : null));
						result = base.CalculateFinalSpeed(mobileParty, finalSpeed);
					}
					catch (Exception ex6)
					{
						TKLog.Instance.Error(ex6, "TKPartySpeedCalculatingModel 通用异常：" + ex6.Message);
						result = base.CalculateFinalSpeed(mobileParty, finalSpeed);
					}
				}
			}
			return result;
		}

		// Token: 0x04000124 RID: 292
		private static readonly TextObject MovingInForest = new TextObject("{=rTFaZCdY}Forest", null);

		// Token: 0x04000125 RID: 293
		private static readonly TextObject FordEffect = new TextObject("{=NT5fwUuJ}Fording", null);

		// Token: 0x04000126 RID: 294
		private static readonly TextObject MovingInDeserted = new TextObject("{=ecUwABe2}Desert", null);

		// Token: 0x04000127 RID: 295
		private static readonly TextObject SnowDeserted = new TextObject("{=vLjgcdgB}Snow", null);

		// Token: 0x04000128 RID: 296
		private static readonly TextObject NightDeserted = new TextObject("{=fAxjyMt5}Night", null);

		// Token: 0x04000129 RID: 297
		private static readonly TextObject MovingInMounted = new TextObject("{=}山地", null);

		// Token: 0x0400012A RID: 298
		private static readonly TextObject PlayerInCampAsSentrySpeedFactor = new TextObject("哨骑先锋", null);
	}
}
