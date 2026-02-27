using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Bodyguard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.Companion.MissionBahaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Companion.CampaignBehaviors
{
	// Token: 0x02000259 RID: 601
	public class TKCompanionCoreBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001388 RID: 5000 RVA: 0x000B7B20 File Offset: 0x000B5D20
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
			CampaignEvents.OnMissionStartedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionStarted));
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x000B7B8E File Offset: 0x000B5D8E
		private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x000B7B99 File Offset: 0x000B5D99
		private void OnGameLoaded(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x000B7BA4 File Offset: 0x000B5DA4
		private void AddDialogAndGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenu("menu_op_player_to_promote_soldier_to_companion", "戰鬥慘烈，然而麾依然有幾名士卒存活...", delegate(MenuCallbackArgs args)
			{
				bool flag = this.soldiersCouldBePromoted.Count > 0;
				if (flag)
				{
					int index = MBRandom.RandomInt(this.soldiersCouldBePromoted.Count);
					Hero soldierPromotedToCompanion = this.soldiersCouldBePromoted[index];
					this.soldiersCouldBePromoted.RemoveAt(index);
					this.soldierPromotionDialogType = SoldierPromotionDialogType.Normal;
					ConversationHelper.MeetPromotedSoldierToCompanion(soldierPromotedToCompanion);
				}
				else
				{
					this.soldierPromotionDialogType = SoldierPromotionDialogType.Nil;
					this._isFirstSoldier = true;
					this._tempRandomHeroes = new HashSet<Hero>();
					GameMenu.ExitToLast();
				}
			}, 0, 0, null);
			campaignGameStarter.AddDialogLine("op_soldier_talk_to_player_1st", "start", "op_soldier_talk_to_player", "{=xxxxx}{PLAYER_TITLE}...我們勝了！", delegate()
			{
				bool flag = this._isFirstSoldier && this.soldierPromotionDialogType > SoldierPromotionDialogType.Nil;
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetHeroSGTitle(Hero.MainHero), false);
					this._isFirstSoldier = false;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_promote_soldier_normal_00", "op_soldier_talk_to_player", "op_player_promote_soldier_normal_00", "{=xxxxx}我知道...三軍用命，才得此勝啊...我們所部傷亡如何？", () => this.soldierPromotionDialogType == SoldierPromotionDialogType.Normal, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_soldier_talk_to_player_for_promotion_normal_00", "op_player_promote_soldier_normal_00", "op_soldier_talk_to_player_for_promotion_normal_00", "{=xxxxx}...小人剛才問得一圈，{BATTLE_LOSS}", delegate()
			{
				StringBuilder stringBuilder = new StringBuilder();
				Dictionary<CharacterObject, int> dictionary = this.soldierBattleInitManStanding;
				bool flag = dictionary != null && dictionary.Count > 0;
				if (flag)
				{
					foreach (KeyValuePair<CharacterObject, int> keyValuePair in this.soldierBattleInitManStanding)
					{
						bool flag2 = keyValuePair.Key == null;
						if (!flag2)
						{
							int num = Math.Max(0, keyValuePair.Value);
							bool flag3 = this.soldierBattleLossRecord == null;
							if (!flag3)
							{
								bool flag4 = !this.soldierBattleLossRecord.ContainsKey(keyValuePair.Key);
								if (!flag4)
								{
									SoldierBattleRecord soldierBattleRecord = this.soldierBattleLossRecord[keyValuePair.Key];
									bool isHero = keyValuePair.Key.IsHero;
									if (isHero)
									{
										CharacterObject key = keyValuePair.Key;
										string text;
										if (key == null)
										{
											text = null;
										}
										else
										{
											TextObject name = key.Name;
											text = ((name != null) ? name.ToString() : null);
										}
										string str = text;
										stringBuilder.AppendLine("軍官" + str + "陣亡。");
									}
									else
									{
										bool isSoldier = keyValuePair.Key.IsSoldier;
										if (isSoldier)
										{
											int num2 = Math.Max(0, soldierBattleRecord.Died);
											int num3 = Math.Max(0, soldierBattleRecord.Wounded);
											bool flag5 = num2 > 0;
											bool flag6 = num3 > 0;
											bool flag7 = num - num2 <= 0;
											string str2 = OfficialPositionUtilities.NumToChinese(num);
											string str3 = OfficialPositionUtilities.NumToChinese(num2);
											string str4 = OfficialPositionUtilities.NumToChinese(num3);
											string text2 = "上陣者" + str2 + "人，";
											string text3 = flag7 ? "悉數陣亡。" : ("陣亡" + str3 + "人" + (flag6 ? "，" : "。"));
											string text4 = flag6 ? ("重傷" + str4 + "人。") : string.Empty;
											CharacterObject key2 = keyValuePair.Key;
											string text5;
											if (key2 == null)
											{
												text5 = null;
											}
											else
											{
												TextObject name2 = key2.Name;
												text5 = ((name2 != null) ? name2.ToString() : null);
											}
											string text6 = text5;
											bool flag8 = flag5 || flag6;
											if (flag8)
											{
												stringBuilder.AppendLine(string.Concat(new string[]
												{
													text6,
													"小隊，",
													text2,
													flag5 ? text3 : string.Empty,
													text4
												}));
											}
										}
									}
								}
							}
						}
					}
				}
				bool flag9 = stringBuilder.Length > 0;
				if (flag9)
				{
					string text7 = "BATTLE_LOSS";
					string str5 = "我部傷亡大概是：\n\n";
					StringBuilder stringBuilder2 = stringBuilder;
					MBTextManager.SetTextVariable(text7, str5 + ((stringBuilder2 != null) ? stringBuilder2.ToString() : null), false);
					this.ClearLastBattleSoldierBattleLossRecord();
				}
				else
				{
					MBTextManager.SetTextVariable("BATTLE_LOSS", "此战虽然凶险，然唯独我等所部，全无一人阵亡抑或是受伤。此等战绩，实乃有如天助！", false);
				}
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_promote_soldier_normal_01", "op_soldier_talk_to_player_for_promotion_normal_00", "op_player_promote_soldier_normal_01", "{=xxxxx}好...我知道了...大戰之後，汝還有餘力來統計我方損失，很不錯。可報上名來。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_soldier_talk_to_player_for_promotion_normal_01", "op_player_promote_soldier_normal_01", "op_soldier_talk_to_player_for_promotion_normal_01", "{=xxxxx}稟{PLAYER_TITLE}，屬下{SOLDIER_BORN}，名喚{SOLDIER_NAME}。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				Settlement homeSettlement = heroObject.HomeSettlement;
				bool flag = homeSettlement != null;
				if (flag)
				{
					bool flag2 = homeSettlement.BoundVillages == null || heroObject.HomeSettlement.BoundVillages.Count <= 0;
					if (flag2)
					{
						MBTextManager.SetTextVariable("SOLDIER_BORN", string.Format("{0}人氏", heroObject.HomeSettlement.EncyclopediaLinkWithName), false);
					}
					else
					{
						Village village = heroObject.HomeSettlement.BoundVillages[MBRandom.RandomInt(0, heroObject.HomeSettlement.BoundVillages.Count)];
						MBTextManager.SetTextVariable("SOLDIER_BORN", string.Format("{0}下轄，{1}村人氏", heroObject.HomeSettlement.EncyclopediaLinkWithName, village.Name), false);
					}
				}
				else
				{
					MBTextManager.SetTextVariable("SOLDIER_BORN", "自幼漂泊四方，居無定所，並不知自己家鄉所在，", false);
				}
				MBTextManager.SetTextVariable("SOLDIER_NAME", string.Format("{0}", heroObject.EncyclopediaLinkWithName), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_soldier_talk_to_player_others", "start", "op_player_promote_soldier_others_00", "{=xxxxx}参见{PLAYER_TITLE}，此战实在艰难，但是我们取胜了！", delegate()
			{
				bool flag = !this._isFirstSoldier && this.soldierPromotionDialogType > SoldierPromotionDialogType.Nil;
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("PLAYER_TITLE", OfficialPositionUtilities.GetHeroSGTitle(Hero.MainHero), false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_promote_soldier_others_00", "op_player_promote_soldier_others_00", "op_player_promote_soldier_others_01", "{=xxxxx}此战凶险，幸有尔等奋力厮杀，方才取胜！汝可報上姓名。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_player_promote_soldier_others_01", "op_player_promote_soldier_others_01", "op_soldier_talk_to_player_for_promotion_normal_01", "{=xxxxx}稟{PLAYER_TITLE}，屬下{SOLDIER_BORN}，名喚{SOLDIER_NAME}。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				Settlement homeSettlement = heroObject.HomeSettlement;
				bool flag = homeSettlement != null;
				if (flag)
				{
					bool flag2 = homeSettlement.BoundVillages == null || heroObject.HomeSettlement.BoundVillages.Count <= 0;
					if (flag2)
					{
						MBTextManager.SetTextVariable("SOLDIER_BORN", string.Format("{0}人氏", heroObject.HomeSettlement.EncyclopediaLinkWithName), false);
					}
					else
					{
						Village village = heroObject.HomeSettlement.BoundVillages[MBRandom.RandomInt(0, heroObject.HomeSettlement.BoundVillages.Count)];
						MBTextManager.SetTextVariable("SOLDIER_BORN", string.Format("{0}下轄，{1}村人氏", heroObject.HomeSettlement.EncyclopediaLinkWithName, village.Name), false);
					}
				}
				else
				{
					MBTextManager.SetTextVariable("SOLDIER_BORN", "自幼漂泊四方，居無定所，並不知自己家鄉所在，", false);
				}
				MBTextManager.SetTextVariable("SOLDIER_NAME", string.Format("{0}", heroObject.EncyclopediaLinkWithName), false);
				return true;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_promote_soldier_normal_02_confirm", "op_soldier_talk_to_player_for_promotion_normal_01", "op_player_promote_soldier_normal_02_confirm", "{=xxxxx}好，從今日起，拔擢爾為吾之親隨，隨侍左右！", null, delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				heroObject.SetHasMet();
				heroObject.ChangeState(1);
				AddCompanionAction.Apply(Clan.PlayerClan, heroObject);
				AddHeroToPartyAction.Apply(heroObject, MobileParty.MainParty, true);
				TKLog.Companion.Debug(string.Format("提拔親衛成为同伴：{0}", heroObject.Name));
			}, 200, null, null);
			campaignGameStarter.AddPlayerLine("op_player_promote_soldier_normal_02_cancel", "op_soldier_talk_to_player_for_promotion_normal_01", "op_player_promote_soldier_normal_02_cancel", "{=xxxxx}好，我記住你的名字了，你且下去吧。", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_soldier_talk_to_player_for_promotion_normal_02_thank_palyer", "op_player_promote_soldier_normal_02_confirm", "close_window", "{=xxxxx}多謝{PLAYER_TITLE}！", null, null, 200, null);
			campaignGameStarter.AddDialogLine("op_soldier_talk_to_player_for_promotion_normal_02_cancelled", "op_player_promote_soldier_normal_02_cancel", "close_window", "{=xxxxx}是...小人遵命...", null, delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = this._tempRandomHeroes.Contains(heroObject);
				if (flag)
				{
					TKReflectionHelper.GetPrivateFieldValue<CampaignObjectManager, MBList<Hero>>(Campaign.Current.CampaignObjectManager, "_aliveHeroes").Remove(heroObject);
					typeof(CampaignObjectManager).GetMethod("UnregisterDeadHero", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(Campaign.Current.CampaignObjectManager, new object[]
					{
						heroObject
					});
					Campaign.Current.ObjectManager.UnregisterObject(heroObject.CharacterObject);
				}
				MobileParty.MainParty.MemberRoster.AddToCounts(TKCampaign.Current.PlayerBodyguard.Bodyguard, 1, false, 0, 0, true, -1);
				TKLog.Companion.Debug(string.Format("取消提拔親衛：{0}", heroObject.Name));
			}, 200, null);
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x000B7E0C File Offset: 0x000B600C
		private void OnPlayerBattleEnd(MapEvent mapEvent)
		{
			bool flag = PartyBase.MainParty.Side == mapEvent.WinningSide;
			if (flag)
			{
				TKLog.Companion.Debug("玩家戰鬥結束：勝利。開始【玩家提拔親衛】判定。");
				bool flag2 = this.IsLastBattleFitWithCompanionPromotion(mapEvent);
				if (flag2)
				{
					for (;;)
					{
						int num = this.numberOfSoldiersToPromote;
						this.numberOfSoldiersToPromote = num - 1;
						if (num <= 0 || Clan.PlayerClan.CompanionLimit <= Clan.PlayerClan.Companions.Count)
						{
							break;
						}
						this.PromoteBodyguardToCompanion();
					}
				}
			}
			else
			{
				TKLog.Companion.Debug("玩家戰鬥結束：敗北。無法進入【玩家提拔親衛】判定。");
			}
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x000B7EA4 File Offset: 0x000B60A4
		private void PromoteCompanionFromMemberRoster(TroopRosterElement troopRosterElement)
		{
			MobileParty.MainParty.MemberRoster.AddToCounts(troopRosterElement.Character, -1, false, 0, 0, true, -1);
			Hero hero = HeroCreator.CreateSpecialHero(troopRosterElement.Character, null, null, null, MBRandom.RandomInt(15, 36));
			this.InitializeHeroPersonalities(hero);
			this.soldiersCouldBePromoted.Add(hero);
			TKLog.Companion.Debug(string.Format("有作戰勇猛的{0}士兵可以被晉升為同伴：{1}", troopRosterElement.Character.Name, hero.Name));
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x000B7F24 File Offset: 0x000B6124
		private void InitializeHeroPersonalities(Hero hero)
		{
			Random random = new Random(DateTime.UtcNow.Millisecond);
			HashSet<TraitObject> hashSet = new HashSet<TraitObject>();
			TraitObject[] array = DefaultTraits.Personality.ToArray<TraitObject>();
			int num = 0;
			while (num++ < 4)
			{
				TraitObject item = array[random.Next(0, array.Length)];
				bool flag = !hashSet.Contains(item);
				if (flag)
				{
					hashSet.Add(item);
				}
				bool flag2 = hashSet.Count >= 3;
				if (flag2)
				{
					break;
				}
			}
			foreach (TraitObject traitObject in hashSet)
			{
				hero.SetTraitLevel(traitObject, random.Next(traitObject.MinValue, traitObject.MaxValue + 1));
			}
			hero.HeroDeveloper.InitializeHeroDeveloper(false, null);
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x000B8018 File Offset: 0x000B6218
		private bool IsLastBattleFitWithCompanionPromotion(MapEvent mapEvent)
		{
			bool flag = PartyBase.MainParty.Side == mapEvent.WinningSide;
			if (flag)
			{
				bool flag2 = this.playerSideTotalStrength / this.enemySideTotalStrength > 1.3f;
				if (flag2)
				{
					TKLog.Companion.Debug(string.Format("【玩家提拔親衛】判定：我方/敵方戰力比={0}，需求最大戰力比={1}", this.playerSideTotalStrength / this.enemySideTotalStrength, 1.3f));
					return false;
				}
				float num = 0f;
				bool flag3 = this.totalManJoinedThisBattleBothSides > 200;
				if (flag3)
				{
					num = (float)(this.totalManJoinedThisBattleBothSides / 750) / (this.playerSideTotalStrength / this.enemySideTotalStrength);
					TKLog.Companion.Debug(string.Format("【玩家提拔親衛】判定：最終觸發點={0}", num));
				}
				bool flag4 = num <= 0f;
				if (flag4)
				{
					return false;
				}
				Random random = new Random(DateTime.UtcNow.Millisecond);
				bool flag5 = Extensions.NextFloat(random) <= num;
				if (flag5)
				{
					this.numberOfSoldiersToPromote = ((num > 1f) ? int.Parse(Math.Floor((double)num).ToString()) : 1);
					TKLog.Companion.Debug(string.Format("【玩家提拔親衛】判定：最多有{0}名親衛可以被提拔。", this.numberOfSoldiersToPromote));
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x000B8174 File Offset: 0x000B6374
		private void PickARandomSoldierToPromoteToCompanion()
		{
			List<TroopRosterElement> list = new List<TroopRosterElement>();
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				TKLog.Companion.Debug(string.Format("玩家剩餘戰鬥力量：{0}, 人數={1}，受傷人數={2}", troopRosterElement.Character.Name, troopRosterElement.Number, troopRosterElement.WoundedNumber));
				bool flag = !troopRosterElement.Character.IsHero;
				if (flag)
				{
					bool flag2 = troopRosterElement.Character.Tier >= 4;
					if (flag2)
					{
						list.Add(troopRosterElement);
						TKLog.Companion.Debug(string.Format("超過{0}等階的士卒：{1}", 4, troopRosterElement.Character.Name));
					}
				}
			}
			bool flag3 = list.Count <= 0;
			if (flag3)
			{
				TKLog.Companion.Debug("麾下並沒有4等階及以上的士兵。無法提升任何士兵為親衛。");
			}
			else
			{
				Random random = new Random(DateTime.UtcNow.Millisecond);
				TroopRosterElement troopRosterElement2 = list[random.Next(0, list.Count)];
				this.PromoteCompanionFromMemberRoster(troopRosterElement2);
			}
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x000B82CC File Offset: 0x000B64CC
		private void PromoteBodyguardToCompanion()
		{
			PlayerBodyguardBehavior playerBodyguard = TKCampaign.Current.PlayerBodyguard;
			bool flag = ((playerBodyguard != null) ? playerBodyguard.Bodyguard : null) == null || playerBodyguard.GetBodyguardCount() <= 0;
			if (!flag)
			{
				MobileParty.MainParty.MemberRoster.AddToCounts(playerBodyguard.Bodyguard, -1, false, 0, 0, true, -1);
				Hero hero = this.ChooseHeroToPromote(MobileParty.MainParty);
				this.soldiersCouldBePromoted.Add(hero);
				TKLog.Companion.Debug(string.Format("有作戰勇猛的亲卫士兵{0}可以被晉升為同伴：{1}", playerBodyguard.Bodyguard.Name, hero.Name));
			}
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x000B8364 File Offset: 0x000B6564
		private Hero ChooseHeroToPromote(MobileParty mobileParty)
		{
			int num = MBRandom.RandomInt(0, 100);
			bool flag = num < 50;
			Hero result;
			if (flag)
			{
				result = this.GenerateRandomHero();
			}
			else
			{
				bool flag2 = num < 80;
				if (flag2)
				{
					result = this.ChooseCommonWandererHero(mobileParty);
				}
				else
				{
					result = this.ChooseFamousWandererHero(mobileParty);
				}
			}
			return result;
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x000B83B0 File Offset: 0x000B65B0
		private Hero GenerateRandomHero()
		{
			PlayerBodyguardBehavior playerBodyguardBehavior = TKCampaign.Current.PlayerBodyguard;
			Settlement randomElementInefficiently = Extensions.GetRandomElementInefficiently<Settlement>(from settlement in Settlement.All
			where settlement != null && settlement.Culture == playerBodyguardBehavior.Bodyguard.Culture
			select settlement);
			Hero hero2 = HeroCreator.CreateSpecialHero(playerBodyguardBehavior.Bodyguard, randomElementInefficiently, null, null, MBRandom.RandomInt(18, 36));
			int num = 5;
			ValueTuple<string, string> valueTuple = new ValueTuple<string, string>(string.Empty, string.Empty);
			while (num-- > 0)
			{
				valueTuple = TKNameHelper.GenerateName(playerBodyguardBehavior.Bodyguard.IsFemale);
				bool flag = !(from hero in Hero.AllAliveHeroes
				select hero.Name.ToString()).Contains(valueTuple.Item1);
				if (flag)
				{
					break;
				}
			}
			hero2.SetName(new TextObject(valueTuple.Item1, null), new TextObject(valueTuple.Item2, null));
			hero2.ChangeState(1);
			this.InitializeHeroPersonalities(hero2);
			TKLog.Companion.Debug(string.Format("生成武将：{0}", hero2.Name));
			this._tempRandomHeroes.Add(hero2);
			return hero2;
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x000B84EC File Offset: 0x000B66EC
		private Hero ChooseCommonWandererHero(MobileParty mobileParty)
		{
			bool flag = mobileParty == null;
			Hero result;
			if (flag)
			{
				TKLog.Companion.Debug("[ChooseCommonWandererHero]传入的MobileParty为空，直接生成随机武将");
				result = this.GenerateRandomHero();
			}
			else
			{
				HashSet<Hero> collection = (from h in Hero.AllAliveHeroes
				where this._filterWandererStringIds.Contains(h.StringId)
				select h).ToHashSet<Hero>();
				HashSet<Hero> other = LinQuick.SelectQ<TroopRosterElement, Hero>(LinQuick.WhereQ<TroopRosterElement>(mobileParty.MemberRoster.GetTroopRoster(), (TroopRosterElement h) => h.Character.IsHero), (TroopRosterElement h) => h.Character.HeroObject).ToHashSet<Hero>();
				HashSet<Hero> other2 = new HashSet<Hero>();
				Hero leaderHero = mobileParty.LeaderHero;
				bool flag2 = ((leaderHero != null) ? leaderHero.Clan : null) != null;
				if (flag2)
				{
					other2 = LinQuick.WhereQ<Hero>(mobileParty.LeaderHero.Clan.Heroes, (Hero h) => h != null && h.IsAlive).ToHashSet<Hero>();
				}
				HashSet<Hero> other3 = new HashSet<Hero>();
				Hero leaderHero2 = mobileParty.LeaderHero;
				object obj;
				if (leaderHero2 == null)
				{
					obj = null;
				}
				else
				{
					Clan clan = leaderHero2.Clan;
					obj = ((clan != null) ? clan.Kingdom : null);
				}
				bool flag3 = obj != null;
				if (flag3)
				{
					other3 = LinQuick.WhereQ<Hero>(mobileParty.LeaderHero.Clan.Kingdom.Heroes, (Hero h) => h != null && h.IsAlive).ToHashSet<Hero>();
				}
				HashSet<Hero> allExcludedHeroes = new HashSet<Hero>(collection);
				allExcludedHeroes.UnionWith(other);
				allExcludedHeroes.UnionWith(other2);
				allExcludedHeroes.UnionWith(other3);
				PlayerBodyguardBehavior playerBodyguardBehavior = TKCampaign.Current.PlayerBodyguard;
				PlayerBodyguardBehavior playerBodyguardBehavior2 = playerBodyguardBehavior;
				bool flag4 = ((playerBodyguardBehavior2 != null) ? playerBodyguardBehavior2.Bodyguard : null) == null;
				if (flag4)
				{
					TKLog.Companion.Debug("[ChooseCommonWandererHero]PlayerBodyguard或Bodyguard为空，直接生成随机武将");
					result = this.GenerateRandomHero();
				}
				else
				{
					List<Hero> list = LinQuick.WhereQ<Hero>(Hero.AllAliveHeroes, (Hero hero) => hero.Occupation == 16 && hero.IsFemale == playerBodyguardBehavior.Bodyguard.IsFemale && this.IsCommonWandererHero(hero) && !string.IsNullOrEmpty(hero.StringId) && hero.IsAlive && !hero.IsLord && !allExcludedHeroes.Contains(hero) && !this.soldiersCouldBePromoted.Contains(hero)).ToList<Hero>();
					bool flag5 = list.Count > 0;
					if (flag5)
					{
						int index = MBRandom.RandomInt(list.Count);
						Hero hero2 = list[index];
						TKLog.Companion.Debug(string.Format("[ChooseCommonWandererHero]选择在野普通武将：{0} (StringId: {1})", hero2.Name, hero2.StringId));
						result = hero2;
					}
					else
					{
						TKLog.Companion.Debug("[ChooseCommonWandererHero]未找到符合条件的在野普通武将，生成随机武将");
						result = this.GenerateRandomHero();
					}
				}
			}
			return result;
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x000B877C File Offset: 0x000B697C
		private bool IsCommonWandererHero(Hero hero)
		{
			return hero != null && CharacterSkillHelper.GetCharacterTotalSkillValue(hero.CharacterObject) <= 1800;
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x000B87AC File Offset: 0x000B69AC
		private Hero ChooseFamousWandererHero(MobileParty mobileParty)
		{
			bool flag = mobileParty == null;
			Hero result;
			if (flag)
			{
				TKLog.Companion.Debug("[ChooseFamousWandererHero]传入的MobileParty为空，直接生成随机武将");
				result = this.GenerateRandomHero();
			}
			else
			{
				HashSet<Hero> collection = (from h in Hero.AllAliveHeroes
				where this._filterWandererStringIds.Contains(h.StringId)
				select h).ToHashSet<Hero>();
				HashSet<Hero> other = (from h in mobileParty.MemberRoster.GetTroopRoster()
				where h.Character.IsHero
				select h.Character.HeroObject).ToHashSet<Hero>();
				HashSet<Hero> other2 = new HashSet<Hero>();
				Hero leaderHero = mobileParty.LeaderHero;
				bool flag2 = ((leaderHero != null) ? leaderHero.Clan : null) != null;
				if (flag2)
				{
					other2 = (from h in mobileParty.LeaderHero.Clan.Heroes
					where h.IsAlive
					select h).ToHashSet<Hero>();
				}
				HashSet<Hero> other3 = new HashSet<Hero>();
				Hero leaderHero2 = mobileParty.LeaderHero;
				object obj;
				if (leaderHero2 == null)
				{
					obj = null;
				}
				else
				{
					Clan clan = leaderHero2.Clan;
					obj = ((clan != null) ? clan.Kingdom : null);
				}
				bool flag3 = obj != null;
				if (flag3)
				{
					other3 = (from h in mobileParty.LeaderHero.Clan.Kingdom.Heroes
					where h.IsAlive
					select h).ToHashSet<Hero>();
				}
				HashSet<Hero> allExcludedHeroes = new HashSet<Hero>(collection);
				allExcludedHeroes.UnionWith(other);
				allExcludedHeroes.UnionWith(other2);
				allExcludedHeroes.UnionWith(other3);
				PlayerBodyguardBehavior playerBodyguardBehavior = TKCampaign.Current.PlayerBodyguard;
				PlayerBodyguardBehavior playerBodyguardBehavior2 = playerBodyguardBehavior;
				bool flag4 = ((playerBodyguardBehavior2 != null) ? playerBodyguardBehavior2.Bodyguard : null) == null;
				if (flag4)
				{
					TKLog.Companion.Debug("[ChooseFamousWandererHero]PlayerBodyguard或Bodyguard为空，直接生成随机武将");
					result = this.GenerateRandomHero();
				}
				else
				{
					List<Hero> list = (from hero in Hero.AllAliveHeroes
					where hero.Occupation == 16 && hero.IsFemale == playerBodyguardBehavior.Bodyguard.IsFemale && this.IsFamousWandererHero(hero) && !string.IsNullOrEmpty(hero.StringId) && hero.IsAlive && !hero.IsLord && !allExcludedHeroes.Contains(hero) && !this.soldiersCouldBePromoted.Contains(hero)
					select hero).ToList<Hero>();
					bool flag5 = list.Count > 0;
					if (flag5)
					{
						int index = new Random().Next(list.Count);
						Hero hero2 = list[index];
						TKLog.Companion.Debug(string.Format("[ChooseFamousWandererHero]选择在野名将：{0} (StringId: {1})", hero2.Name, hero2.StringId));
						result = hero2;
					}
					else
					{
						TKLog.Companion.Debug("[ChooseFamousWandererHero]未找到符合条件的在野名将，生成随机武将");
						result = this.GenerateRandomHero();
					}
				}
			}
			return result;
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x000B8A40 File Offset: 0x000B6C40
		private bool IsFamousWandererHero(Hero hero)
		{
			return hero != null && CharacterSkillHelper.GetCharacterTotalSkillValue(hero.CharacterObject) > 1800;
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x000B8A6C File Offset: 0x000B6C6C
		private void OnMissionStarted(IMission mission)
		{
			bool flag = Game.Current.GameStateManager.ActiveState is MissionState;
			if (flag)
			{
				MissionState missionState = Game.Current.GameStateManager.ActiveState as MissionState;
				bool flag2 = missionState.MissionName == "Battle" || missionState.MissionName == "AlleyFight" || missionState.MissionName == "VillageBattle" || missionState.MissionName == "SiegeMissionNoDeployment" || missionState.MissionName == "SiegeMissionWithDeployment";
				if (flag2)
				{
					CompanionBattleLogic companionBattleLogic = new CompanionBattleLogic();
					Mission.Current.AddMissionBehavior(companionBattleLogic);
					this.totalManCountThatCanFight = PartyBase.MainParty.NumberOfHealthyMembers;
					this.totalManJoinedThisBattleBothSides = MapEvent.PlayerMapEvent.GetMapEventSide(1).TroopCount + MapEvent.PlayerMapEvent.GetMapEventSide(0).TroopCount;
					TKLog.Companion.Debug(string.Format("玩家提拔親衛】判定：玩家所部人數={0}，雙方參戰總人數={1}", this.totalManCountThatCanFight, this.totalManJoinedThisBattleBothSides));
					BattleSideEnum battleSideEnum = (MapEvent.PlayerMapEvent.PlayerSide == 1) ? 1 : 0;
					BattleSideEnum battleSideEnum2 = (MapEvent.PlayerMapEvent.PlayerSide == 1) ? 0 : 1;
					this.playerSideTotalStrength = MapEvent.PlayerMapEvent.GetMapEventSide(battleSideEnum).RecalculateStrengthOfSide();
					this.enemySideTotalStrength = MapEvent.PlayerMapEvent.GetMapEventSide(battleSideEnum2).RecalculateStrengthOfSide();
					TKLog.Companion.Debug(string.Format("【玩家提拔親衛】判定：玩家側戰力={0}敵軍戰力={1}", this.playerSideTotalStrength, this.enemySideTotalStrength));
					this.RememberPlayerSoldiersInitManStanding();
				}
			}
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x000B8C10 File Offset: 0x000B6E10
		private void RememberPlayerSoldiersInitManStanding()
		{
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				this.soldierBattleInitManStanding[troopRosterElement.Character] = troopRosterElement.Number - troopRosterElement.WoundedNumber;
				TKLog.Companion.Debug(string.Format("【玩家提拔親衛】記錄：玩家所部有生力量：{0} 可戰人數={1}", troopRosterElement.Character.Name, troopRosterElement.Number - troopRosterElement.WoundedNumber));
			}
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x000B8CC0 File Offset: 0x000B6EC0
		public void FinalizeLastBattleSoldierBattleLossRecord(Dictionary<CharacterObject, SoldierBattleRecord> soldierBattleLossRecord)
		{
			this.soldierBattleLossRecord = new Dictionary<CharacterObject, SoldierBattleRecord>(soldierBattleLossRecord);
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x000B8CCF File Offset: 0x000B6ECF
		public void ClearLastBattleSoldierBattleLossRecord()
		{
			this.soldierBattleLossRecord.Clear();
			this.soldierBattleInitManStanding.Clear();
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x000B8CEC File Offset: 0x000B6EEC
		public List<Hero> GetSoldiersCouldBePromoted()
		{
			return this.soldiersCouldBePromoted;
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x000B8D04 File Offset: 0x000B6F04
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0400091C RID: 2332
		private int totalManCountThatCanFight;

		// Token: 0x0400091D RID: 2333
		private int totalManJoinedThisBattleBothSides;

		// Token: 0x0400091E RID: 2334
		private float playerSideTotalStrength;

		// Token: 0x0400091F RID: 2335
		private float enemySideTotalStrength;

		// Token: 0x04000920 RID: 2336
		private const int MinManCountToTriggerSoldierPromotionToCompanion = 200;

		// Token: 0x04000921 RID: 2337
		private const int MaxManCountToTriggerSoldierPromotionToCompanion = 750;

		// Token: 0x04000922 RID: 2338
		private const float MaxPlayerSideStrengthRatio = 1.3f;

		// Token: 0x04000923 RID: 2339
		private const int MinLevelOfSoldierFitToPromote = 4;

		// Token: 0x04000924 RID: 2340
		private int numberOfSoldiersToPromote;

		// Token: 0x04000925 RID: 2341
		private SoldierPromotionDialogType soldierPromotionDialogType;

		// Token: 0x04000926 RID: 2342
		private Dictionary<CharacterObject, int> soldierBattleInitManStanding = new Dictionary<CharacterObject, int>();

		// Token: 0x04000927 RID: 2343
		private Dictionary<CharacterObject, SoldierBattleRecord> soldierBattleLossRecord;

		// Token: 0x04000928 RID: 2344
		private List<Hero> soldiersCouldBePromoted = new List<Hero>();

		// Token: 0x04000929 RID: 2345
		private bool _isFirstSoldier = true;

		// Token: 0x0400092A RID: 2346
		private HashSet<Hero> _tempRandomHeroes = new HashSet<Hero>();

		// Token: 0x0400092B RID: 2347
		private readonly HashSet<string> _filterWandererStringIds = new HashSet<string>
		{
			"sg_spc_special_npc_wangyue",
			"lord_dongbai",
			"sg_spc_special_npc_shie",
			"sg_spc_special_npc_caiwenji",
			"main_hero_father",
			"main_hero_mother"
		};
	}
}
