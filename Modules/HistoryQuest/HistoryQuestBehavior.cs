using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.HistoryQuest
{
	// Token: 0x02000208 RID: 520
	public class HistoryQuestBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001107 RID: 4359 RVA: 0x000A35A0 File Offset: 0x000A17A0
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Hero>("hero_shie", ref HistoryQuestBehavior.hero_shie);
			dataStore.SyncData<Hero>("hero_wangyue", ref HistoryQuestBehavior.hero_wangyue);
			dataStore.SyncData<Hero>("hero_caiwenji", ref HistoryQuestBehavior.hero_caiwenji);
			dataStore.SyncData<bool>("isfirst_talk", ref this.isfirst_talk);
			dataStore.SyncData<bool>("is_talk_quest_01", ref this.is_talk_quest_01);
			dataStore.SyncData<bool>("is_talk_quest_02_start", ref this.is_talk_quest_02_start);
			dataStore.SyncData<bool>("is_talk_quest_03_start", ref this.is_talk_quest_03_start);
			dataStore.SyncData<bool>("is_talk_quest_03_finsh", ref this.is_talk_quest_03_finsh);
			dataStore.SyncData<bool>("is_bound_wangyue", ref this.is_bound_wangyue);
			dataStore.SyncData<int>("quest_saiwaizhige_03_win_count", ref this.quest_saiwaizhige_03_win_count);
			dataStore.SyncData<int>("quest_saiwaizhige_03_boss_win_count", ref this.quest_saiwaizhige_03_boss_win_count);
			dataStore.SyncData<bool>("is_talk_caiwenji_jiejiu", ref this.is_talk_caiwenji_jiejiu);
			dataStore.SyncData<bool>("quest_02_start", ref this.quest_02_start);
			dataStore.SyncData<bool>("is_shiedelilian", ref this.is_shiedelilian);
			dataStore.SyncData<bool>("is_talk_quest_02", ref this.is_talk_quest_02);
			dataStore.SyncData<bool>("is_spawn_boss", ref this.is_spawn_boss);
			dataStore.SyncData<bool>("is_talk_quest_01_finsh", ref this.is_talk_quest_01_finsh);
			dataStore.SyncData<bool>("is_talk_shie_add_main_hero_party", ref this.is_talk_shie_add_main_hero_party);
			dataStore.SyncData<HistoryQuest_saiwaizhige_01>("saiWaiZhiGe_01Quest", ref this.saiWaiZhiGe_01Quest);
			dataStore.SyncData<HistoryQuest_saiwaizhige_01>("saiWaiZhiGe_02Quest", ref this.saiWaiZhiGe_02Quest);
			dataStore.SyncData<HistoryQuest_saiwaizhige_01>("saiWaiZhiGe_03Quest", ref this.saiWaiZhiGe_03Quest);
			dataStore.SyncData<bool>("clan_level", ref this.clan_level);
			dataStore.SyncData<List<string>>("wangyue_bound_list", ref GameObjectUtils.WangYueBoundList);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_1", ref GameObjectUtils._wangyue_bound_random_list_1);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_2", ref GameObjectUtils._wangyue_bound_random_list_2);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_3", ref GameObjectUtils._wangyue_bound_random_list_3);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_4", ref GameObjectUtils._wangyue_bound_random_list_4);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_5", ref GameObjectUtils._wangyue_bound_random_list_5);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_6", ref GameObjectUtils._wangyue_bound_random_list_6);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_7", ref GameObjectUtils._wangyue_bound_random_list_7);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_8", ref GameObjectUtils._wangyue_bound_random_list_8);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_9", ref GameObjectUtils._wangyue_bound_random_list_9);
			dataStore.SyncData<List<string>>("wangyue_bound_random_list_10", ref GameObjectUtils._wangyue_bound_random_list_10);
			dataStore.SyncData<CampaignTime>("dongbai_info_01_time", ref this.dongbai_info_01_time);
			dataStore.SyncData<CampaignTime>("last_dongbai_info_01_time", ref this.last_dongbai_info_01_time);
			dataStore.SyncData<bool>("is_talk_first_dongbai", ref this.is_talk_first_dongbai);
			dataStore.SyncData<bool>("is_talk_first_jianmian_dongbai", ref this.is_talk_first_jianmian_dongbai);
			dataStore.SyncData<bool>("saiWaiZhiGe_dongbai_01_quest_option_1", ref this.saiWaiZhiGe_dongbai_01_quest_option_1);
			dataStore.SyncData<bool>("saiWaiZhiGe_dongbai_01_quest_option_2", ref this.saiWaiZhiGe_dongbai_01_quest_option_2);
			dataStore.SyncData<bool>("saiWaiZhiGe_dongbai_01_quest_option_3", ref this.saiWaiZhiGe_dongbai_01_quest_option_3);
			dataStore.SyncData<bool>("saiWaiZhiGe_dongbai_01_quest_option_4", ref this.saiWaiZhiGe_dongbai_01_quest_option_4);
			dataStore.SyncData<bool>("saiWaiZhiGe_dongbai_01_quest_option_5", ref this.saiWaiZhiGe_dongbai_01_quest_option_5);
			dataStore.SyncData<int>("saiWaiZhiGe_dongbai_01_haogandu", ref this.saiWaiZhiGe_dongbai_01_haogandu);
			dataStore.SyncData<int>("saiWaiZhiGe_quest_1", ref this.saiWaiZhiGe_quest_1);
			dataStore.SyncData<bool>("is_ok_quest_1_jihuo", ref this.is_ok_quest_1_jihuo);
			dataStore.SyncData<bool>("is_ok_quest_1", ref this.is_ok_quest_1);
			dataStore.SyncData<bool>("is_shieyingchangrenwu", ref this.is_shieyingchangrenwu);
			dataStore.SyncData<int>("saiWaiZhiGe_quest_2_need_time", ref this.saiWaiZhiGe_quest_2_need_time);
			dataStore.SyncData<bool>("is_dongbai_quest_ok", ref this.is_dongbai_quest_ok);
			dataStore.SyncData<int>("is_shie_quest_join_need_time", ref this.is_shie_quest_join_need_time);
			dataStore.SyncData<bool>("is_shie_quest_join", ref this.is_shie_quest_join);
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x000A3938 File Offset: 0x000A1B38
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			CampaignEvents.ClanTierIncrease.AddNonSerializedListener(this, new Action<Clan, bool>(this.ClanTierIncrease));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTick));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, new Action<Dictionary<string, int>>(this.LocationCharactersAreReadyToSpawn));
			CampaignEvents.CollectLootsEvent.AddNonSerializedListener(this, new Action<MapEvent, PartyBase, Dictionary<PartyBase, ItemRoster>, ItemRoster, MBList<TroopRosterElement>, float>(this.OnCollectLoots));
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x000A39F0 File Offset: 0x000A1BF0
		private int GetSoldierLevel(CharacterObject character)
		{
			return character.Tier;
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x000A3A0C File Offset: 0x000A1C0C
		private string GetLootItemIdBasedOnLevel(int tier)
		{
			string result;
			switch (tier)
			{
			case 1:
				result = "beifangshizulingpai";
				break;
			case 2:
				result = "beifangshizulingpai";
				break;
			case 3:
				result = "beifangshizulingpai";
				break;
			case 4:
				result = "beifangshizulingpai";
				break;
			case 5:
				result = "beifangshizulingpai";
				break;
			case 6:
				result = "beifangshizulingpai";
				break;
			case 7:
				result = "beifangshizulingpai";
				break;
			case 8:
				result = "beifangshizulingpai";
				break;
			case 9:
				result = "beifangshizulingpai";
				break;
			default:
				result = string.Empty;
				break;
			}
			return result;
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x000A3AA0 File Offset: 0x000A1CA0
		private void OnCollectLoots(MapEvent @event, PartyBase @base, Dictionary<PartyBase, ItemRoster> dictionary, ItemRoster lootedItemsForParty, MBList<TroopRosterElement> shareFromCasualties, float arg6)
		{
			foreach (TroopRosterElement troopRosterElement in shareFromCasualties)
			{
				bool flag = troopRosterElement.Character == null || (troopRosterElement.Character.Culture.StringId != "beifangshizu_bandits" && troopRosterElement.Character.Culture.StringId != "xiongnu_bandits");
				if (!flag)
				{
					int soldierLevel = this.GetSoldierLevel(troopRosterElement.Character);
					bool flag2 = !HistoryQuestBehavior.SoldierLevelToLootProbability.ContainsKey(soldierLevel);
					if (!flag2)
					{
						int num = HistoryQuestBehavior.SoldierLevelToLootProbability[soldierLevel];
						bool flag3 = MBRandom.RandomInt(0, 100) > num;
						if (!flag3)
						{
							string lootItemIdBasedOnLevel = this.GetLootItemIdBasedOnLevel(soldierLevel);
							bool flag4 = string.IsNullOrEmpty(lootItemIdBasedOnLevel);
							if (!flag4)
							{
								ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(lootItemIdBasedOnLevel);
								bool flag5 = @object != null;
								if (flag5)
								{
									lootedItemsForParty.AddToCounts(@object, 1);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x000A3BC8 File Offset: 0x000A1DC8
		private void HourlyTick()
		{
			bool flag = this.is_talk_shie_add_main_hero_party;
			if (flag)
			{
				ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_shie);
				this.is_talk_shie_add_main_hero_party = false;
			}
			bool flag2 = this.is_talk_first_jianmian_dongbai;
			if (flag2)
			{
				ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
			}
			bool flag3 = this.is_dongbai_quest_ok;
			if (flag3)
			{
				ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
			}
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x000A3C24 File Offset: 0x000A1E24
		private void ClanTierIncrease(Clan clan, bool arg2)
		{
			bool flag = clan == Clan.PlayerClan && this.isfirst_talk && !this.saiWaiZhiGe_wangyue_info_01;
			if (flag)
			{
				bool flag2 = clan.Tier != 0;
				if (flag2)
				{
					InformationManager.DisplayMessage(new InformationMessage("你从路人口中听闻北地有一群侠士，正在北地郡抵抗北方的侵扰！"));
					this.clan_level = true;
					HistoryQuestBehavior.hero_wangyue.SetHasMet();
					this.saiWaiZhiGe_wangyue_info_01 = true;
				}
			}
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x000A3C8C File Offset: 0x000A1E8C
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this.SetNewGameVariable();
			HistoryQuestBehavior.hero_dongbai = HeroCreator.CreateSpecialHero(MBObjectManager.Instance.GetObject<CharacterObject>("lord_dongbai"), null, null, null, -1);
			HistoryQuestBehavior.hero_dongbai.SetNewOccupation(31);
			HistoryQuestBehavior.hero_dongbai.SetName(new TextObject("白儿", null), new TextObject("白儿", null));
			HistoryQuestBehavior.hero_wangyue = HeroCreator.CreateSpecialHero(MBObjectManager.Instance.GetObject<CharacterObject>("sg_spc_special_npc_wangyue"), null, null, null, -1);
			HistoryQuestBehavior.hero_wangyue.SetName(new TextObject("王越", null), new TextObject("王越", null));
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x000A3D2C File Offset: 0x000A1F2C
		private void GetExchangeConditions()
		{
			this.wangyuezongshi_bound_list = new List<InquiryElement>();
			try
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				bool flag = @object == null;
				if (flag)
				{
					TKLog.Instance.Debug("[王越兑换] 未找到兑换令牌：beifangshizulingpai");
				}
				else
				{
					MobileParty mainParty = MobileParty.MainParty;
					int? num;
					if (mainParty == null)
					{
						num = null;
					}
					else
					{
						ItemRoster itemRoster = mainParty.ItemRoster;
						num = ((itemRoster != null) ? new int?(itemRoster.GetItemNumber(@object)) : null);
					}
					int? num2 = num;
					int num3 = num2.GetValueOrDefault();
					bool flag2 = num3 < 0;
					if (flag2)
					{
						num3 = 0;
					}
					bool flag3 = GameObjectUtils.WangYueBoundList == null || !GameObjectUtils.WangYueBoundList.Any<string>();
					if (flag3)
					{
						TKLog.Instance.Debug("[王越兑换] 可兑换物品列表为空");
					}
					else
					{
						foreach (string text in GameObjectUtils.WangYueBoundList)
						{
							bool flag4 = string.IsNullOrEmpty(text);
							if (!flag4)
							{
								ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>(text);
								bool flag5 = object2 == null;
								if (flag5)
								{
									TKLog.Instance.Debug("[王越兑换] 未找到物品：" + text);
								}
								else
								{
									int num4;
									bool flag6 = !HistoryQuestBehavior.ExchangeItemConfig.TryGetValue(text, out num4);
									if (flag6)
									{
										TKLog.Instance.Debug("[王越兑换] 物品" + text + "未配置兑换所需令牌数量");
									}
									else
									{
										bool flag7 = num3 >= num4;
										string[] array = new string[8];
										array[0] = "需要";
										array[1] = num4.ToString();
										array[2] = "个";
										int num5 = 3;
										TextObject name = @object.Name;
										array[num5] = ((name != null) ? name.ToString() : null);
										array[4] = "。你现在拥有";
										array[5] = num3.ToString();
										array[6] = "个";
										int num6 = 7;
										TextObject name2 = @object.Name;
										array[num6] = ((name2 != null) ? name2.ToString() : null);
										TextObject textObject = new TextObject(string.Concat(array), null);
										bool flag8 = object2.Name != null;
										if (flag8)
										{
											this.wangyuezongshi_bound_list.Add(new InquiryElement(object2, object2.Name.ToString(), new ImageIdentifier(object2, ""), flag7, textObject.ToString()));
										}
									}
								}
							}
						}
						TKLog.Instance.Debug(string.Format("[王越兑换] 成功加载{0}个可兑换物品", this.wangyuezongshi_bound_list.Count));
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[王越兑换] 获取兑换条件异常：" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x000A3FF8 File Offset: 0x000A21F8
		private void SetNewGameVariable()
		{
			this.isfirst_talk = true;
			this.is_talk_quest_01 = false;
			this.is_talk_quest_02_start = false;
			this.is_talk_quest_03_start = false;
			this.is_talk_quest_03_finsh = false;
			this.is_bound_wangyue = false;
			this.quest_saiwaizhige_03_win_count = 0;
			this.quest_saiwaizhige_03_boss_win_count = 0;
			this.is_talk_caiwenji_jiejiu = false;
			this.quest_02_start = false;
			this.is_shiedelilian = false;
			this.is_talk_quest_02 = false;
			this.is_spawn_boss = false;
			this.clan_level = false;
			this.is_talk_shie_add_main_hero_party = false;
			this.is_talk_quest_01_finsh = false;
			this.is_talk_first_dongbai = false;
			this.is_talk_first_jianmian_dongbai = false;
			this.saiWaiZhiGe_dongbai_01_quest_option_1 = false;
			this.saiWaiZhiGe_dongbai_01_quest_option_2 = false;
			this.saiWaiZhiGe_dongbai_01_quest_option_3 = false;
			this.saiWaiZhiGe_dongbai_01_quest_option_4 = false;
			this.saiWaiZhiGe_dongbai_01_quest_option_5 = false;
			this.saiWaiZhiGe_dongbai_01_haogandu = 0;
			this.saiWaiZhiGe_wangyue_info_01 = false;
			this.saiWaiZhiGe_wangyue_info_start = false;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x000A40BC File Offset: 0x000A22BC
		private void DailyTick()
		{
			bool flag = this.is_talk_quest_02_start;
			if (flag)
			{
				this.saiWaiZhiGe_quest_2_need_time++;
			}
			bool flag2 = this.is_talk_quest_02_start && this.saiWaiZhiGe_quest_2_need_time > MBRandom.RandomInt(40, 70);
			if (flag2)
			{
				string text = "王越的信";
				string text2 = "小友，蔡文姬已经被抓，我需要你的帮助，速来见我";
				InquiryData inquiryData = new InquiryData(text, text2, true, false, "马上起程！", null, delegate()
				{
					bool flag7 = HistoryQuestBehavior.hero_shie.PartyBelongedTo == MobileParty.MainParty;
					if (!flag7)
					{
						InformationManager.DisplayMessage(new InformationMessage("我得将史阿召回来，商量一下！"));
					}
				}, null, "", 0f, null, null, null);
				InformationManager.ShowInquiry(inquiryData, true, false);
				this.is_talk_quest_02_start = false;
				this.quest_02_start = true;
				Settlement settlement = Settlement.Find("city_sili_henanyin_luoyang");
				HistoryQuestBehavior.hero_caiwenji = HeroCreator.CreateSpecialHero(MBObjectManager.Instance.GetObject<CharacterObject>("sg_spc_special_npc_caiwenji"), settlement, null, null, 20);
				HistoryQuestBehavior.hero_caiwenji.SetHasMet();
				HistoryQuestBehavior.hero_caiwenji.SetNewOccupation(31);
				HistoryQuestBehavior.hero_caiwenji.SetName(new TextObject("蔡文姬", null), new TextObject("蔡文姬", null));
			}
			bool flag3 = this.is_shie_quest_join;
			if (flag3)
			{
				this.is_shie_quest_join_need_time++;
			}
			bool flag4 = this.is_shie_quest_join_need_time > MBRandom.RandomInt(7, 25) && this.is_shie_quest_join;
			if (flag4)
			{
				bool flag5 = HistoryQuestBehavior.hero_shie.Occupation != 16;
				if (flag5)
				{
					HistoryQuestBehavior.hero_shie.SetNewOccupation(16);
				}
				EndCaptivityAction.ApplyByEscape(HistoryQuestBehavior.hero_shie, Hero.MainHero);
				HistoryQuestBehavior.hero_shie.ChangeState(1);
				AddCompanionAction.Apply(Clan.PlayerClan, HistoryQuestBehavior.hero_shie);
				AddHeroToPartyAction.Apply(HistoryQuestBehavior.hero_shie, MobileParty.MainParty, true);
				this.is_shie_quest_join = false;
				bool flag6 = this.is_shiedelilian;
				if (flag6)
				{
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Athletics, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Bow, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Charm, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Crafting, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Crossbow, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Engineering, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Leadership, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Medicine, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.OneHanded, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Riding, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Roguery, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Scouting, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Steward, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Tactics, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Throwing, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Trade, 50, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.TwoHanded, 50, true);
					InformationManager.DisplayMessage(new InformationMessage("史阿经过磨砺，获得了【全技能+50】。", Colors.Green));
				}
				else
				{
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Athletics, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Bow, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Charm, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Crafting, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Crossbow, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Engineering, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Leadership, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Medicine, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.OneHanded, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Riding, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Roguery, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Scouting, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Steward, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Tactics, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Throwing, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.Trade, 20, true);
					HistoryQuestBehavior.hero_shie.HeroDeveloper.ChangeSkillLevel(DefaultSkills.TwoHanded, 20, true);
					InformationManager.DisplayMessage(new InformationMessage("史阿经过磨砺，获得了【全技能+20】。", Colors.Green));
				}
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x000A45EB File Offset: 0x000A27EB
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddDialogs(starter);
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x000A45F8 File Offset: 0x000A27F8
		private void AddDialogs(CampaignGameStarter starter)
		{
			starter.AddDialogLine("talk_wangyue_start_00", "start", "talk_wangyue_start_00_out", "道逢乡里人，家中有阿谁？遥看是君家，松柏冢累累”。松柏冢累累……唉！此世道，何薄于苍生！", () => this.isfirst_talk && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null);
			starter.AddPlayerLine("talk_wangyue_start_01", "talk_wangyue_start_00_out", "talk_wangyue_start_01_out", "大丈夫不为国家效力，反而在此长叹，何故？", () => this.isfirst_talk && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_start_02", "talk_wangyue_start_01_out", "talk_wangyue_start_02_out", "尔何许人也？素不相识，何故出言相讥？", null, null, 100, null);
			string text = "talk_wangyue_start_03";
			string text2 = "talk_wangyue_start_02_out";
			string text3 = "talk_wangyue_start_03_out";
			string str = "在下";
			Hero mainHero = Hero.MainHero;
			starter.AddPlayerLine(text, text2, text3, str + ((mainHero != null) ? mainHero.ToString() : null) + "大汉人士。\r\n本欲效力于阵前，戮力杀贼以报社稷。奈何势单力薄，流落于此。今胡虏猖獗，百姓流离，在下正欲招募敢战之士，组建部曲，以御边患。方才见壮士独自借酒长叹，故而相问，实无冒犯之意。", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_start_04", "talk_wangyue_start_03_out", "talk_wangyue_start_04_out", "阁下既是心怀社稷之人，失敬。某姓王名越，世居兖州，举孝廉入仕。今上为陈留王时，以我为傅。后蒙今上信任，从车骑将军北击匈奴左贤王，力战有功，拜为建章监，监诸骑，统南军期门虎贲。后迫于朝中争斗、佞臣弄权，不得已远离庙堂，行游侠之事。此地多有匈奴袭扰，百姓苦不堪言，我便散尽家资，自募乡勇，以抗胡虏。", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_start_05", "talk_wangyue_start_04_out", "talk_wangyue_start_05_out", "王将军之名，如雷贯耳。今日得见，幸甚！鄙虽不才，愿携部众，助王将军一臂之力，护一方安宁。", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_start_06", "talk_wangyue_start_05_out", "talk_wangyue_start_06_out", "善！此地乃是北地郡，多有小股匈奴游骑出没。现在急需一队人马，杀散匈奴哨骑。", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_start_07", "talk_wangyue_start_06_out", "talk_wangyue_start_07_out", "在下愿往。", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_start_08", "talk_wangyue_start_07_out", "talk_wangyue_start_08_out", "匈奴多擅骑射，汉军素以硬弩、突骑制之。奈何我等私募之卒，勇则勇耳，却无精骑快马。吾近日练得劲弩一队，今交予汝。\r\n另长剑一柄，漆盾一张赠予。\r\n切记，杀败敌军，速回此地相见，定当另有重谢。", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_start_09", "talk_wangyue_start_08_out", "close_window", "敬受命。", null, delegate()
			{
				this.Startquest_01();
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("sg_western_crossbow_t4");
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("lz_hj_chushi_2");
				ItemObject object3 = MBObjectManager.Instance.GetObject<ItemObject>("sg_shield_008_a");
				MobileParty.MainParty.AddElementToMemberRoster(@object, 20, false);
				MobileParty.MainParty.ItemRoster.AddToCounts(object2, 1);
				MobileParty.MainParty.ItemRoster.AddToCounts(object3, 1);
				InformationManager.DisplayMessage(new InformationMessage("你获得了【素装八面汉剑】*1，【汉漆面盾】*1，以及20名部曲弩手。", Colors.Green));
			}, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_quest_01_01", "start", "talk_wangyue_quest_01_01_out", "晚辈有礼了！", () => this.is_talk_quest_01 && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_01_02", "talk_wangyue_quest_01_01_out", "talk_wangyue_quest_01_02_out", "如何，可将令牌凑齐？", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_01_03", "talk_wangyue_quest_01_02_out", "close_window", "吾还在努力！", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_dongbai_quest_02", "talk_wangyue_dongbai_quest_01_out", "talk_wangyue_dongbai_quest_02_out", "那是我早年间救下的一个女娃，她深受战乱之苦，内有心结。如果你能打开她的心结，我自有厚报。", null, delegate()
			{
			}, 100, null);
			starter.AddPlayerLine("talk_wangyue_dongbai_quest_03", "talk_wangyue_dongbai_quest_02_out", "close_window", "我且试上一试。", null, delegate()
			{
				HistoryQuestBehavior.hero_dongbai.SetHasMet();
				this.is_talk_first_jianmian_dongbai = true;
			}, 100, null, null);
			starter.AddDialogLine("talk_wangyue_dongbai_quest_03", "start", "talk_wangyue_dongbai_quest_03_out", "白儿见过壮士", delegate()
			{
				bool flag = this.is_talk_first_jianmian_dongbai && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_dongbai.CharacterObject;
				bool result;
				if (flag)
				{
					this.is_talk_first_jianmian_dongbai = false;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_dongbai_quest_04", "talk_wangyue_dongbai_quest_03_out", "talk_wangyue_dongbai_quest_04_out", "白儿？果然名如其人，清新脱俗", null, null, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_dongbai_quest_05", "talk_wangyue_dongbai_quest_04_out", "talk_wangyue_dongbai_quest_05_out", "在下乃受王将军所托，希望能解你心结。", null, null, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_dongbai_quest_06", "talk_wangyue_dongbai_quest_05_out", "close_window", "哦？你个登徒浪子，还想解我心结？", null, new ConversationSentence.OnConsequenceDelegate(this.Start_dongbai_quest_01), 100, null, null);
			starter.AddPlayerLine("talk_wangyue_quest_01_finsh_01", "start", "talk_wangyue_quest_01_finsh_01_out", "幸不辱命！我部已击败匈奴游骑，特来奉上信物。", () => this.is_talk_quest_01_finsh && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_01_finsh_02", "talk_wangyue_quest_01_finsh_01_out", "talk_wangyue_quest_01_finsh_02_out", "壮士言而有信，智勇兼备，百姓之幸也。\r\n我有骏马一匹，赠与壮士。壮士仍需勤练兵马，研习战阵，早晚必有大用。\r\n待汝兵马整备，再来此地与某商议大事。", null, delegate()
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("saddle_horse");
				MobileParty.MainParty.ItemRoster.AddToCounts(@object, 1);
				InformationManager.DisplayMessage(new InformationMessage("你获得了【北地旅行马】*1。", Colors.Green));
			}, 100, null);
			starter.AddDialogLine("talk_wangyue_start_01_finsh_03", "talk_wangyue_quest_01_finsh_02_out", "talk_wangyue_quest_01_finsh_03_out", "壮士，乱世之中，若是能有得力之人辅助，必能成就功业。\r\n我有门下弟子名唤史阿，自幼习武，有勇略，力扼虎，射命中。\r\n壮士如若不弃，可令其效命于左右，多加历练。", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_01_finsh_04", "talk_wangyue_quest_01_finsh_03_out", "close_window", "唯。在下感念将军之青睐，必待之如兄弟，与之共进退。", null, delegate()
			{
				Settlement settlement = Settlement.Find("city_sili_henanyin_luoyang");
				HistoryQuestBehavior.hero_shie = HeroCreator.CreateSpecialHero(MBObjectManager.Instance.GetObject<CharacterObject>("sg_spc_special_npc_shie"), settlement, null, null, 20);
				HistoryQuestBehavior.hero_shie.SetName(new TextObject("史阿", null), new TextObject("史阿", null));
				HistoryQuestBehavior.hero_shie.SetHasMet();
				this.is_talk_shie_add_main_hero_party = true;
				this.is_talk_quest_01_finsh = false;
			}, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_quest_02_start_01", "start", "talk_wangyue_quest_02_start_01_out", "将军！", () => this.is_talk_quest_02_start && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_02_start_02", "talk_wangyue_quest_02_start_01_out", "talk_wangyue_quest_02_start_02_out", "壮士，闯荡天下，一定要多加小心啊！", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_02_start_03", "talk_wangyue_quest_02_start_02_out", "close_window", "晚辈谨记！", null, null, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_01", "start", "talk_wangyue_quest_03_01_out", "将军，何事惊慌？", () => this.is_talk_quest_02 && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_02", "talk_wangyue_quest_03_01_out", "talk_wangyue_quest_03_02_out", "昔日在朝中，我有一故交蔡邕蔡中郎，其女单名琰，表字昭姬。此女有大儒之才、名士之学，词赋有雕龙画虎之技，音律有听声辨弦之能……", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_03", "talk_wangyue_quest_03_02_out", "talk_wangyue_quest_03_03_out", "才女昭姬（蔡文姬）之名，素有耳闻，不愧当世奇女子！可惜无缘一睹这位蔡夫人风采。", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_04", "talk_wangyue_quest_03_03_out", "talk_wangyue_quest_03_04_out", "此次匈奴叩关雁门，将其掳掠，困于匈奴左贤王处。\r\n我分身乏术，竟无可靠之人可率劲卒前往营救。", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_05", "talk_wangyue_quest_03_04_out", "talk_wangyue_quest_03_05_out", "某虽不才，愿意一试！这边带本部人马前去营救！", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_06", "talk_wangyue_quest_03_05_out", "talk_wangyue_quest_03_06_out", "壮士真豪杰也！我替故友伯喈兄（蔡邕）在此多谢壮士。\r\n匈奴逐水草而居，素无定所，壮士须铲除其羽翼部队，方能寻得王庭所在。请壮士即刻出雁门关，铲除附近四队【匈奴控弦精锐】。功成之后，速来北地郡酒馆相会。此去万险，务必小心。", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_07", "talk_wangyue_quest_03_06_out", "talk_wangyue_quest_03_07_out", "无妨。敌若以数百人来袭，请为将军破之；若以数十骑袭扰，请为将军吞之。此去定不辱命！", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_08", "talk_wangyue_quest_03_07_out", "talk_wangyue_quest_03_08_out", "我数月间练就精骑一队，皆擅骑射，今交予壮士，可助你一臂之力。", null, null, 100, null);
			starter.AddDialogLine("talk_wangyue_quest_03_09", "talk_wangyue_quest_03_08_out", "talk_wangyue_quest_03_09_out", "另外，吾观史阿跟你久经战阵，颇有磨炼，已有多得，吾让他去密地进修，看是否能修身桎梏", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_10", "talk_wangyue_quest_03_09_out", "close_window", "如此甚好，昭姬之事，我定竭尽全力。", null, delegate()
			{
				MobileParty.MainParty.MemberRoster.AddToCounts(HistoryQuestBehavior.hero_shie.CharacterObject, -1, false, 0, 0, true, -1);
				RemoveCompanionAction.ApplyByFire(HistoryQuestBehavior.hero_shie.Clan, HistoryQuestBehavior.hero_shie);
				HistoryQuestBehavior.hero_shie.ChangeState(2);
				this.Startquest_03();
				this.is_talk_quest_03_start = true;
				this.is_talk_quest_02_start = false;
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("sg_eastern_mounted_mercenary_t5");
				MobileParty.MainParty.AddElementToMemberRoster(@object, 20, false);
				InformationManager.DisplayMessage(new InformationMessage("你获得了20名墨家游侠。", Colors.Green));
			}, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_start_01", "start", "talk_wangyue_quest_03_start_01_out", "前辈！", () => this.is_talk_quest_03_start && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_start_02", "talk_wangyue_quest_03_start_01_out", "talk_wangyue_quest_03_start_02_out", "怎么，有文姬的消息了吗？", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_start_03", "talk_wangyue_quest_03_start_02_out", "close_window", "晚辈还在搜寻中！", null, delegate()
			{
			}, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_finsh_01", "start", "talk_wangyue_quest_03_finsh_01_out", "王将军，在下已击败左贤王所部护卫，营救蔡夫人归来！", () => this.is_talk_quest_03_finsh && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_finsh_02", "talk_wangyue_quest_03_finsh_01_out", "talk_wangyue_quest_03_finsh_02_out", "（抚掌大笑）壮哉！壮士有勇有谋，能从容于三军阵前。王某佩服之至。不知壮士有何打算？", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_finsh_03", "talk_wangyue_quest_03_finsh_02_out", "talk_wangyue_quest_03_finsh_03_out", "我当提三尺剑，率本部人马，灭胡虏，平祸乱，匡正天下，为苍生立命，还大汉以太平，此吾生之大愿也。", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_finsh_04", "talk_wangyue_quest_03_finsh_03_out", "close_window", "好！好！我本朝堂之臣，也曾有志于天下。如今见你如此志向，他日必能成就功业。望你襄大义，行义举，还天下以太平！\r\n另外，吾这有一些珍宝，壮士可以凭借抵御胡虏的凭证(北方氏族令牌)，来我这兑换。", null, delegate()
			{
				this.is_talk_quest_03_finsh = false;
				this.is_bound_wangyue = true;
				this.is_shie_quest_join = true;
			}, 100, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_01", "start", "talk_wangyue_zongshi_bound_01_out", "前辈好久不见！", () => this.is_bound_wangyue && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId), null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_zongshi_bound_02", "talk_wangyue_zongshi_bound_01_out", "talk_wangyue_zongshi_bound_02_out", "小友，此来何事？", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_item_01", "talk_wangyue_zongshi_bound_02_out", "talk_wangyue_zongshi_bound_item_01_out", "兑换特殊物品", null, delegate()
			{
				this.GetExchangeConditions();
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("选择要兑换的物品", "", this.wangyuezongshi_bound_list, true, 1, 1, "确定", "取消", delegate(List<InquiryElement> selectedItem)
				{
					bool flag = selectedItem.Count > 0;
					if (flag)
					{
						int num = 0;
						ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
						ItemObject itemObject = (ItemObject)selectedItem[0].Identifier;
						ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
						MobileParty.MainParty.ItemRoster.AddToCounts(object2, 1);
						string stringId = object2.StringId;
						string text7 = stringId;
						uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text7);
						if (num2 <= 2333949949U)
						{
							if (num2 <= 1254464115U)
							{
								if (num2 <= 351904072U)
								{
									if (num2 <= 239859177U)
									{
										if (num2 != 151381037U)
										{
											if (num2 != 225815524U)
											{
												if (num2 == 239859177U)
												{
													if (text7 == "lz_horse_dilu_2_xw")
													{
														GameObjectUtils.WangYueBoundList.Remove("lz_horse_dilu_2_xw");
														GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_dilu_2_xw");
														num = 250;
													}
												}
											}
											else if (text7 == "lz_zhaoyun_01")
											{
												GameObjectUtils.WangYueBoundList.Remove("lz_zhaoyun_01");
												GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_zhaoyun_01");
												num = 400;
											}
										}
										else if (text7 == "lz_horse_lvbu")
										{
											GameObjectUtils.WangYueBoundList.Remove("lz_horse_lvbu");
											GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_horse_lvbu");
											num = 300;
										}
									}
									else if (num2 != 251327247U)
									{
										if (num2 != 260041628U)
										{
											if (num2 == 351904072U)
											{
												if (text7 == "lz_horse_jingzhou_01")
												{
													GameObjectUtils.WangYueBoundList.Remove("lz_horse_jingzhou_01");
													GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_jingzhou_01");
													num = 250;
												}
											}
										}
										else if (text7 == "lz_bow_jiang_xw")
										{
											GameObjectUtils.WangYueBoundList.Remove("lz_bow_jiang_xw");
											GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_bow_jiang_xw");
											num = 300;
										}
									}
									else if (text7 == "lz_horse_zhongyuan_01")
									{
										GameObjectUtils.WangYueBoundList.Remove("lz_horse_zhongyuan_01");
										GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_zhongyuan_01");
										num = 250;
									}
								}
								else if (num2 <= 579441608U)
								{
									if (num2 != 484333371U)
									{
										if (num2 != 568868459U)
										{
											if (num2 == 579441608U)
											{
												if (text7 == "sg_ar_c01_g001_body")
												{
													GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g001_body");
													GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c01_g001_body");
													num = 300;
												}
											}
										}
										else if (text7 == "sg_ar_c01_g002_body")
										{
											GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g002_body");
											GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g002_body");
											num = 400;
										}
									}
									else if (text7 == "lz_lvbu_01")
									{
										GameObjectUtils.WangYueBoundList.Remove("lz_lvbu_01");
										GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_lvbu_01");
										num = 400;
									}
								}
								else if (num2 <= 1081866649U)
								{
									if (num2 != 790905687U)
									{
										if (num2 == 1081866649U)
										{
											if (text7 == "sg_ar_c01_g002_head")
											{
												GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g002_head");
												GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g002_head");
												num = 400;
											}
										}
									}
									else if (text7 == "sg_ar_c01_g002_leg_civilian")
									{
										GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g002_leg_civilian");
										GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_ar_c01_g002_leg_civilian");
										num = 500;
									}
								}
								else if (num2 != 1108425126U)
								{
									if (num2 == 1254464115U)
									{
										if (text7 == "sg_ar_c05_g004_head")
										{
											GameObjectUtils.WangYueBoundList.Remove("sg_ar_c05_g004_head");
											GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g004_head");
											num = 300;
										}
									}
								}
								else if (text7 == "sg_ar_c01_g006_shoulder_lb")
								{
									GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g006_shoulder_lb");
									GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_ar_c01_g006_shoulder_lb");
									num = 500;
								}
							}
							else if (num2 <= 1906577343U)
							{
								if (num2 <= 1340222941U)
								{
									if (num2 != 1295517551U)
									{
										if (num2 != 1317260939U)
										{
											if (num2 == 1340222941U)
											{
												if (text7 == "sg_ar_c01_g002_leg")
												{
													GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g002_leg");
													GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g002_leg");
													num = 400;
												}
											}
										}
										else if (text7 == "sg_ar_c01_g015_shoulder")
										{
											GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g015_shoulder");
											GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g015_shoulder");
											num = 400;
										}
									}
									else if (text7 == "sg_ar_c05_g002_arm")
									{
										GameObjectUtils.WangYueBoundList.Remove("sg_ar_c05_g002_arm");
										GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g002_arm");
										num = 300;
									}
								}
								else if (num2 <= 1649128243U)
								{
									if (num2 != 1486904910U)
									{
										if (num2 == 1649128243U)
										{
											if (text7 == "lz_arrow_jiang_xw")
											{
												GameObjectUtils.WangYueBoundList.Remove("lz_arrow_jiang_xw");
												GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_arrow_jiang_xw");
												num = 300;
											}
										}
									}
									else if (text7 == "sg_ar_c01_g010_body")
									{
										GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g010_body");
										GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c01_g010_body");
										num = 300;
									}
								}
								else if (num2 != 1675472682U)
								{
									if (num2 == 1906577343U)
									{
										if (text7 == "sg_ar_c01_g015_arm")
										{
											GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g015_arm");
											GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g015_arm");
											num = 400;
										}
									}
								}
								else if (text7 == "lz_lvwen_01")
								{
									GameObjectUtils.WangYueBoundList.Remove("lz_lvwen_01");
									GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_lvwen_01");
									num = 300;
								}
							}
							else if (num2 <= 2086676672U)
							{
								if (num2 != 2017773497U)
								{
									if (num2 != 2018360192U)
									{
										if (num2 == 2086676672U)
										{
											if (text7 == "lz_horse_zhaoyun")
											{
												GameObjectUtils.WangYueBoundList.Remove("lz_horse_zhaoyun");
												GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_horse_zhaoyun");
												num = 300;
											}
										}
									}
									else if (text7 == "sg_ar_c05_g003_head")
									{
										GameObjectUtils.WangYueBoundList.Remove("sg_ar_c05_g003_head");
										GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g003_head");
										num = 300;
									}
								}
								else if (text7 == "sg_ar_c05_g002_leg")
								{
									GameObjectUtils.WangYueBoundList.Remove("sg_ar_c05_g002_leg");
									GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g002_leg");
									num = 300;
								}
							}
							else if (num2 <= 2329682656U)
							{
								if (num2 != 2202034304U)
								{
									if (num2 == 2329682656U)
									{
										if (text7 == "elephent")
										{
											GameObjectUtils.WangYueBoundList.Remove("elephent");
											GameObjectUtils._wangyue_bound_random_list_2.Remove("elephent");
											num = 800;
										}
									}
								}
								else if (text7 == "lz_caocao_01")
								{
									GameObjectUtils.WangYueBoundList.Remove("lz_caocao_01");
									GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_caocao_01");
									num = 400;
								}
							}
							else if (num2 != 2333043800U)
							{
								if (num2 == 2333949949U)
								{
									if (text7 == "lz_hanjian_01")
									{
										GameObjectUtils.WangYueBoundList.Remove("lz_hanjian_01");
										GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_hanjian_01");
										num = 250;
									}
								}
							}
							else if (text7 == "sg_ar_c01_g007_arm")
							{
								GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g007_arm");
								GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c01_g007_arm");
								num = 300;
							}
						}
						else if (num2 <= 3182888608U)
						{
							if (num2 <= 2600141518U)
							{
								if (num2 <= 2498252700U)
								{
									if (num2 != 2348607500U)
									{
										if (num2 != 2469450884U)
										{
											if (num2 == 2498252700U)
											{
												if (text7 == "lz_liubei_01")
												{
													GameObjectUtils.WangYueBoundList.Remove("lz_liubei_01");
													GameObjectUtils._wangyue_bound_random_list_1.Remove("lz_liubei_01");
													num = 9500;
												}
											}
										}
										else if (text7 == "lz_sunce_01")
										{
											GameObjectUtils.WangYueBoundList.Remove("lz_sunce_01");
											GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_sunce_01");
											num = 300;
										}
									}
									else if (text7 == "lz_bow_jiang")
									{
										GameObjectUtils.WangYueBoundList.Remove("lz_bow_jiang");
										GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_bow_jiang");
										num = 400;
									}
								}
								else if (num2 != 2557794841U)
								{
									if (num2 != 2581053394U)
									{
										if (num2 == 2600141518U)
										{
											if (text7 == "lz_horse_dilu")
											{
												GameObjectUtils.WangYueBoundList.Remove("lz_horse_dilu");
												GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_horse_dilu");
												num = 300;
											}
										}
									}
									else if (text7 == "lz_changji_01")
									{
										GameObjectUtils.WangYueBoundList.Remove("lz_changji_01");
										GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_changji_01");
										num = 250;
									}
								}
								else if (text7 == "sg_ar_c05_g006_head")
								{
									GameObjectUtils.WangYueBoundList.Remove("sg_ar_c05_g006_head");
									GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g006_head");
									num = 300;
								}
							}
							else if (num2 <= 2741348459U)
							{
								if (num2 != 2682297799U)
								{
									if (num2 != 2718870695U)
									{
										if (num2 == 2741348459U)
										{
											if (text7 == "sg_ar_c01_g002_head_civilian")
											{
												GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g002_head_civilian");
												GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_ar_c01_g002_head_civilian");
												num = 500;
											}
										}
									}
									else if (text7 == "lz_guanyu_01_xw")
									{
										GameObjectUtils.WangYueBoundList.Remove("lz_guanyu_01_xw");
										GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_guanyu_01_xw");
										num = 250;
									}
								}
								else if (text7 == "lz_horse_lvbu_xw")
								{
									GameObjectUtils.WangYueBoundList.Remove("lz_horse_lvbu_xw");
									GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_lvbu_xw");
									num = 250;
								}
							}
							else if (num2 <= 3059025631U)
							{
								if (num2 != 2890830325U)
								{
									if (num2 == 3059025631U)
									{
										if (text7 == "lz_horse_youzhou")
										{
											GameObjectUtils.WangYueBoundList.Remove("lz_horse_youzhou");
											GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_youzhou");
											num = 250;
										}
									}
								}
								else if (text7 == "lz_dadao_01")
								{
									GameObjectUtils.WangYueBoundList.Remove("lz_dadao_01");
									GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_dadao_01");
									num = 250;
								}
							}
							else if (num2 != 3116049737U)
							{
								if (num2 == 3182888608U)
								{
									if (text7 == "lz_zhangfei_01")
									{
										GameObjectUtils.WangYueBoundList.Remove("lz_zhangfei_01");
										GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_zhangfei_01");
										num = 400;
									}
								}
							}
							else if (text7 == "lz_changqiang_01")
							{
								GameObjectUtils.WangYueBoundList.Remove("lz_changqiang_01");
								GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_changqiang_01");
								num = 250;
							}
						}
						else if (num2 <= 3919048455U)
						{
							if (num2 <= 3325503409U)
							{
								if (num2 != 3251632681U)
								{
									if (num2 != 3325104328U)
									{
										if (num2 == 3325503409U)
										{
											if (text7 == "lz_arrow_jiang")
											{
												GameObjectUtils.WangYueBoundList.Remove("lz_arrow_jiang");
												GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_arrow_jiang");
												num = 400;
											}
										}
									}
									else if (text7 == "lz_horse_zhaoyun_xw")
									{
										GameObjectUtils.WangYueBoundList.Remove("lz_horse_zhaoyun_xw");
										GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_zhaoyun_xw");
										num = 250;
									}
								}
								else if (text7 == "sg_S_SOL002_1002_kjwz")
								{
									GameObjectUtils.WangYueBoundList.Remove("sg_S_SOL002_1002_kjwz");
									GameObjectUtils._wangyue_bound_random_list_5.Remove("sg_S_SOL002_1002_kjwz");
									num = 250;
								}
							}
							else if (num2 <= 3712055387U)
							{
								if (num2 != 3683047970U)
								{
									if (num2 == 3712055387U)
									{
										if (text7 == "sg_ar_c05_g002_shoulder")
										{
											GameObjectUtils.WangYueBoundList.Remove("sg_ar_c05_g002_shoulder");
											GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g002_shoulder");
											num = 300;
										}
									}
								}
								else if (text7 == "lz_horse_dilu_xw")
								{
									GameObjectUtils.WangYueBoundList.Remove("lz_horse_dilu_xw");
									GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_dilu_xw");
									num = 250;
								}
							}
							else if (num2 != 3726578112U)
							{
								if (num2 == 3919048455U)
								{
									if (text7 == "sg_ar_c08_004_shoulder")
									{
										GameObjectUtils.WangYueBoundList.Remove("sg_ar_c08_004_shoulder");
										GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c08_004_shoulder");
										num = 300;
									}
								}
							}
							else if (text7 == "sg_ar_c01_g005_shoulder")
							{
								GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g005_shoulder");
								GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c01_g005_shoulder");
								num = 300;
							}
						}
						else if (num2 <= 4080476493U)
						{
							if (num2 != 4018462829U)
							{
								if (num2 != 4080009190U)
								{
									if (num2 == 4080476493U)
									{
										if (text7 == "lz_guanyu_01")
										{
											GameObjectUtils.WangYueBoundList.Remove("lz_guanyu_01");
											GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_guanyu_01");
											num = 400;
										}
									}
								}
								else if (text7 == "lz_xuhuang_01")
								{
									GameObjectUtils.WangYueBoundList.Remove("lz_xuhuang_01");
									GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_xuhuang_01");
									num = 250;
								}
							}
							else if (text7 == "lz_huanshoudao_01")
							{
								GameObjectUtils.WangYueBoundList.Remove("lz_huanshoudao_01");
								GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_huanshoudao_01");
								num = 250;
							}
						}
						else if (num2 <= 4231494135U)
						{
							if (num2 != 4083225137U)
							{
								if (num2 == 4231494135U)
								{
									if (text7 == "sg_ar_c05_g002_body")
									{
										GameObjectUtils.WangYueBoundList.Remove("sg_ar_c05_g002_body");
										GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g002_body");
										num = 300;
									}
								}
							}
							else if (text7 == "sg_ar_c01_g002_body_civilian")
							{
								GameObjectUtils.WangYueBoundList.Remove("sg_ar_c01_g002_body_civilian");
								GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_ar_c01_g002_body_civilian");
								num = 500;
							}
						}
						else if (num2 != 4270053264U)
						{
							if (num2 == 4289195418U)
							{
								if (text7 == "lz_horse_southwest_01")
								{
									GameObjectUtils.WangYueBoundList.Remove("lz_horse_southwest_01");
									GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_southwest_01");
									num = 250;
								}
							}
						}
						else if (text7 == "lz_chengpu_01")
						{
							GameObjectUtils.WangYueBoundList.Remove("lz_chengpu_01");
							GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_chengpu_01");
							num = 300;
						}
						MobileParty.MainParty.ItemRoster.AddToCounts(@object, -num);
						string str3 = "恭喜你，花费了";
						string str4 = num.ToString();
						string str5 = "个令牌,兑换了";
						TextObject name2 = object2.Name;
						InformationManager.DisplayMessage(new InformationMessage(str3 + str4 + str5 + ((name2 != null) ? name2.ToString() : null), Colors.Green));
					}
				}, null, "", false), false, false);
				this.wangyuezongshi_bound_list = new List<InquiryElement>();
			}, 4, null, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_item_02_a", "talk_wangyue_zongshi_bound_02_out", "close_window", "抽奖一次", null, delegate()
			{
				this.wangyue_lottery();
			}, 3, delegate(out TextObject explanation)
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				int itemNumber = MobileParty.MainParty.ItemRoster.GetItemNumber(@object);
				bool flag = itemNumber >= 1;
				bool result;
				if (flag)
				{
					explanation = new TextObject("花费一个" + @object.Name.ToString() + "进行抽奖！", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要一个" + @object.Name.ToString() + "才能进行抽奖！", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_item_02_b", "talk_wangyue_zongshi_bound_02_out", "close_window", "抽奖五次", null, delegate()
			{
				for (int i = 0; i < 5; i++)
				{
					this.wangyue_lottery();
				}
			}, 3, delegate(out TextObject explanation)
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				int itemNumber = MobileParty.MainParty.ItemRoster.GetItemNumber(@object);
				bool flag = itemNumber >= 5;
				bool result;
				if (flag)
				{
					explanation = new TextObject("花费五个" + @object.Name.ToString() + "进行抽奖！", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要五个" + @object.Name.ToString() + "才能进行抽奖！", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_item_02_c", "talk_wangyue_zongshi_bound_02_out", "close_window", "抽奖十次", null, delegate()
			{
				for (int i = 0; i < 10; i++)
				{
					this.wangyue_lottery();
				}
			}, 3, delegate(out TextObject explanation)
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				int itemNumber = MobileParty.MainParty.ItemRoster.GetItemNumber(@object);
				bool flag = itemNumber >= 10;
				bool result;
				if (flag)
				{
					explanation = new TextObject("花费十个" + @object.Name.ToString() + "进行抽奖！", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要十个" + @object.Name.ToString() + "才能进行抽奖！", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_item_03", "talk_wangyue_zongshi_bound_item_01_out", "close_window", "希望你能好生使用", null, delegate()
			{
			}, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_solider_01", "talk_wangyue_zongshi_bound_02_out", "talk_wangyue_zongshi_bound_solider_01_out", "请求门下弟子支援", null, delegate()
			{
			}, 3, null, null);
			starter.AddDialogLine("talk_wangyue_zongshi_bound_solider_02", "talk_wangyue_zongshi_bound_solider_01_out", "talk_wangyue_zongshi_bound_solider_02_out", "哦，您需要几名弟子支援？", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_solider_03_1", "talk_wangyue_zongshi_bound_solider_02_out", "close_window", "一名", null, delegate()
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("wangyuedizi_001");
				MobileParty mainParty = MobileParty.MainParty;
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				mainParty.AddElementToMemberRoster(@object, 1, false);
				mainParty.ItemRoster.AddToCounts(object2, -1);
				string str3 = "你使用了1个";
				TextObject name2 = object2.Name;
				InformationManager.DisplayMessage(new InformationMessage(str3 + ((name2 != null) ? name2.ToString() : null) + "招募了1个门下弟子！"));
			}, 100, delegate(out TextObject explanation)
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("wangyuedizi_001");
				MobileParty mainParty = MobileParty.MainParty;
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				bool flag = mainParty.MemberRoster.GetTroopCount(@object) < 21 && mainParty.ItemRoster.GetItemNumber(object2) > 0;
				bool result;
				if (flag)
				{
					explanation = new TextObject("你需要1个令牌，并且队伍中的门下弟子少于20", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("令牌不足或者队伍中的弟子超过上限", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_solider_03_2", "talk_wangyue_zongshi_bound_solider_02_out", "close_window", "五名", null, delegate()
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("wangyuedizi_001");
				MobileParty mainParty = MobileParty.MainParty;
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				mainParty.AddElementToMemberRoster(@object, 5, false);
				mainParty.ItemRoster.AddToCounts(object2, -5);
				string str3 = "你使用了5个";
				TextObject name2 = object2.Name;
				InformationManager.DisplayMessage(new InformationMessage(str3 + ((name2 != null) ? name2.ToString() : null) + "招募了5个门下弟子！"));
			}, 100, delegate(out TextObject explanation)
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("wangyuedizi_001");
				MobileParty mainParty = MobileParty.MainParty;
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				bool flag = mainParty.MemberRoster.GetTroopCount(@object) < 21 && mainParty.ItemRoster.GetItemNumber(object2) > 4;
				bool result;
				if (flag)
				{
					explanation = new TextObject("你需要5个令牌，并且队伍中的门下弟子少于20", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("令牌不足或者队伍中的弟子超过上限", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_solider_03_3", "talk_wangyue_zongshi_bound_solider_02_out", "close_window", "十名", null, delegate()
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("wangyuedizi_001");
				MobileParty mainParty = MobileParty.MainParty;
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				mainParty.AddElementToMemberRoster(@object, 10, false);
				mainParty.ItemRoster.AddToCounts(object2, -10);
				string str3 = "你使用了10个";
				TextObject name2 = object2.Name;
				InformationManager.DisplayMessage(new InformationMessage(str3 + ((name2 != null) ? name2.ToString() : null) + "招募了10个门下弟子！"));
			}, 100, delegate(out TextObject explanation)
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("wangyuedizi_001");
				MobileParty mainParty = MobileParty.MainParty;
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				bool flag = mainParty.MemberRoster.GetTroopCount(@object) < 21 && mainParty.ItemRoster.GetItemNumber(object2) > 9;
				bool result;
				if (flag)
				{
					explanation = new TextObject("你需要10个令牌，并且队伍中的门下弟子少于20", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("令牌不足或者队伍中的弟子超过上限", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_solider_03_4", "talk_wangyue_zongshi_bound_solider_02_out", "close_window", "还是算了吧", null, delegate()
			{
			}, 100, null, null);
			starter.AddPlayerLine("talk_wangyue_zongshi_bound_item_04", "talk_wangyue_zongshi_bound_02_out", "close_window", "还是算了吧", null, delegate()
			{
			}, 1, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_end_01", "start", "talk_wangyue_quest_03_end_01_out", "“身执略兮入西关，历险阻兮之羌蛮。”  \r\n“山谷眇兮路曼曼，眷东顾兮但悲叹。”", () => this.is_talk_caiwenji_jiejiu && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_caiwenji.CharacterObject, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_end_02", "talk_wangyue_quest_03_end_01_out", "talk_wangyue_quest_03_end_02_out", "尊驾可是昭姬蔡夫人？", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_end_03", "talk_wangyue_quest_03_end_02_out", "talk_wangyue_quest_03_end_03_out", "正是。感念壮士搭救，却不知壮士姓名？", null, null, 100, null);
			string text4 = "talk_wangyue_quest_03_end_04";
			string text5 = "talk_wangyue_quest_03_end_03_out";
			string text6 = "talk_wangyue_quest_03_end_04_out";
			string str2 = "在下";
			TextObject name = Hero.MainHero.Name;
			starter.AddPlayerLine(text4, text5, text6, str2 + ((name != null) ? name.ToString() : null) + "，奉王越将军之命，前来营救蔡夫人，请夫人速速上马，我等护送夫人重返汉土。", null, null, 100, null, null);
			starter.AddDialogLine("talk_wangyue_quest_03_end_05", "talk_wangyue_quest_03_end_04_out", "talk_wangyue_quest_03_end_05_out", "琰被掳至今，毡裹为裳，羯羶为味；流离千里，陷身干戈。无日无夜不思我乡土，而悲喜无人与共者，凡百余日。\r\n前些日，闻听壮士披坚执锐，杀散胡虏，护得百姓周全。今又幸得壮士远涉关外，历经艰险，使琰不至于委身于殊俗、客死于他乡。此恩没齿难忘！", null, null, 100, null);
			starter.AddPlayerLine("talk_wangyue_quest_03_end_06", "talk_wangyue_quest_03_end_05_out", "close_window", "人生于天地之间，若能提三尺青锋剑，效嫖姚校尉之故事，亦不枉此生！在下所为，乃分内之事，夫人不必言谢！\r\n此处形势危急，我等速速归去，回报王将军。", null, delegate()
			{
				this.is_talk_caiwenji_jiejiu = false;
				HistoryQuestBehavior.hero_caiwenji.SetNewOccupation(16);
				EndCaptivityAction.ApplyByEscape(HistoryQuestBehavior.hero_caiwenji, Hero.MainHero);
				HistoryQuestBehavior.hero_caiwenji.ChangeState(1);
				AddHeroToPartyAction.Apply(HistoryQuestBehavior.hero_caiwenji, MobileParty.MainParty, true);
				AddCompanionAction.Apply(Clan.PlayerClan, HistoryQuestBehavior.hero_caiwenji);
			}, 100, null, null);
			starter.AddDialogLine("talk_shie_01", "start", "talk_shie_01_out", "（拱手施礼）兄长在上，请受史阿一拜。", () => this.is_talk_shie_add_main_hero_party && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_shie.CharacterObject, null, 100, null);
			starter.AddPlayerLine("talk_shie_02", "talk_shie_01_out", "talk_shie_02_out", "不必多礼。我等习得武艺，当用诸实战。战阵之中，刀剑无情，你我须得进退与共才是。", null, null, 100, null, null);
			starter.AddDialogLine("talk_shie_03", "talk_shie_02_out", "close_window", "谨遵教诲。余自幼又苦练骑射之法，然却不曾效力于军阵。还需跟随兄长多多历练。", null, delegate()
			{
				this.is_talk_shie_add_main_hero_party = false;
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				heroObject.SetHasMet();
				EndCaptivityAction.ApplyByEscape(heroObject, Hero.MainHero);
				bool flag = heroObject.Occupation != 16;
				if (flag)
				{
					heroObject.SetNewOccupation(16);
				}
				heroObject.ChangeState(1);
				AddCompanionAction.Apply(Clan.PlayerClan, heroObject);
				AddHeroToPartyAction.Apply(heroObject, MobileParty.MainParty, true);
				HistoryQuestBehavior.hero_shie = heroObject;
				this.Startquest_02();
			}, 100, null);
			starter.AddDialogLine("talk_quest_dongbai_01", "start", "talk_quest_dongbai_01_out", "你虽知我叫白儿，可知道我到底是谁？", delegate()
			{
				bool flag = this.saiWaiZhiGe_dongbai_01_quest_option_1 && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_dongbai.CharacterObject;
				bool result;
				if (flag)
				{
					this.dongbai_info_01_time = CampaignTime.Now + CampaignTime.Hours(MBRandom.RandomFloatRanged(10f, 26f));
					this.last_dongbai_info_01_time = CampaignTime.Now;
					this.saiWaiZhiGe_dongbai_01_quest_option_1 = false;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 100, null);
			starter.AddPlayerLine("talk_quest_dongbai_01_a", "talk_quest_dongbai_01_out", "talk_quest_dongbai_10_out", "我知道，你是已故董太师的孙女，董白。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_haogandu += 20;
				this.saiWaiZhiGe_dongbai_01_quest_option_2 = true;
			}, 100, null, null);
			starter.AddPlayerLine("talk_quest_dongbai_01_b", "talk_quest_dongbai_01_out", "talk_quest_dongbai_10_out", "你是谁并不重要，重要的是你现在还活着。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_quest_option_2 = true;
			}, 100, null, null);
			starter.AddDialogLine("talk_quest_dongbai_02", "start", "talk_quest_dongbai_03_out", "有些人认为王允、吕布是英雄，但在我看来他们就是害我全家的逆贼，你认为他们该当何罪？", delegate()
			{
				bool flag = this.saiWaiZhiGe_dongbai_01_quest_option_2 && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_dongbai.CharacterObject;
				bool result;
				if (flag)
				{
					this.saiWaiZhiGe_dongbai_01_quest_option_2 = false;
					this.last_dongbai_info_01_time = CampaignTime.Now;
					this.dongbai_info_01_time = CampaignTime.Now + CampaignTime.Hours(MBRandom.RandomFloatRanged(10f, 26f));
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 100, null);
			starter.AddPlayerLine("talk_quest_dongbai_02_a", "talk_quest_dongbai_03_out", "talk_quest_dongbai_10_out", "成王败寇，谈论此事毫无意义。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_quest_option_2 = false;
				this.saiWaiZhiGe_dongbai_01_quest_option_3 = true;
			}, 100, null, null);
			starter.AddPlayerLine("talk_quest_dongbai_02_b", "talk_quest_dongbai_03_out", "talk_quest_dongbai_10_out", "从董氏角度来看，他们确是弑主篡逆。但你看这城中百姓，或许你知道还有另一个答案。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_haogandu += 20;
				this.saiWaiZhiGe_dongbai_01_quest_option_2 = false;
				this.saiWaiZhiGe_dongbai_01_quest_option_3 = true;
			}, 100, null, null);
			starter.AddDialogLine("talk_quest_dongbai_03", "start", "talk_quest_dongbai_05_out", "我如今孤身一人，苟活于世，又有何意义？", delegate()
			{
				bool flag = this.saiWaiZhiGe_dongbai_01_quest_option_3 && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_dongbai.CharacterObject;
				bool result;
				if (flag)
				{
					this.saiWaiZhiGe_dongbai_01_quest_option_3 = false;
					this.last_dongbai_info_01_time = CampaignTime.Now;
					this.dongbai_info_01_time = CampaignTime.Now + CampaignTime.Hours(MBRandom.RandomFloatRanged(10f, 26f));
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 100, null);
			starter.AddPlayerLine("talk_quest_dongbai_03_a", "talk_quest_dongbai_05_out", "talk_quest_dongbai_10_out", "活着本身就是意义，我可以保护你。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_quest_option_3 = false;
				this.saiWaiZhiGe_dongbai_01_quest_option_4 = true;
			}, 100, null, null);
			starter.AddPlayerLine("talk_quest_dongbai_03_b", "talk_quest_dongbai_05_out", "talk_quest_dongbai_10_out", "董氏的血脉由你延续。并且，你不是孤身一人，你还有关心你的人，也有你值得关心的人，你的人生可以由你重新定义。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_haogandu += 20;
				this.saiWaiZhiGe_dongbai_01_quest_option_3 = false;
				this.saiWaiZhiGe_dongbai_01_quest_option_4 = true;
			}, 100, null, null);
			starter.AddDialogLine("talk_quest_dongbai_04", "start", "talk_quest_dongbai_07_out", "你……为何跟我说这些。这乱世我又能做些什么呢？", delegate()
			{
				bool flag = this.saiWaiZhiGe_dongbai_01_quest_option_4 && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_dongbai.CharacterObject;
				bool result;
				if (flag)
				{
					this.saiWaiZhiGe_dongbai_01_quest_option_4 = false;
					this.last_dongbai_info_01_time = CampaignTime.Now;
					this.dongbai_info_01_time = CampaignTime.Now + CampaignTime.Hours(MBRandom.RandomFloatRanged(10f, 26f));
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 100, null);
			starter.AddPlayerLine("talk_quest_dongbai_04_a", "talk_quest_dongbai_07_out", "talk_quest_dongbai_10_out", "我只是一时恻隐，你未来的路，由你自己选择。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_quest_option_4 = false;
				this.saiWaiZhiGe_dongbai_01_quest_option_5 = true;
			}, 100, null, null);
			starter.AddPlayerLine("talk_quest_dongbai_04_b", "talk_quest_dongbai_07_out", "talk_quest_dongbai_10_out", "我是因为不愿见一个无辜的生命成为政治斗争余烬后的牺牲品。至于未来，我希望你先学会生存，再学会抉择。我会教你在这乱世中安身立命的本事。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_haogandu += 20;
				this.saiWaiZhiGe_dongbai_01_quest_option_4 = false;
				this.saiWaiZhiGe_dongbai_01_quest_option_5 = true;
			}, 100, null, null);
			starter.AddDialogLine("talk_quest_dongbai_05", "start", "talk_quest_dongbai_09_out", "这世上我已无人可依。我该如何……相信你？", delegate()
			{
				bool flag = this.saiWaiZhiGe_dongbai_01_quest_option_5 && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_dongbai.CharacterObject;
				bool result;
				if (flag)
				{
					this.saiWaiZhiGe_dongbai_01_quest_option_5 = false;
					this.last_dongbai_info_01_time = CampaignTime.Now;
					this.dongbai_info_01_time = CampaignTime.Now + CampaignTime.Hours(MBRandom.RandomFloatRanged(10f, 26f));
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 100, null);
			starter.AddPlayerLine("talk_quest_dongbai_05_a", "talk_quest_dongbai_09_out", "talk_quest_dongbai_10_out", "时间会证明一切，我会用行动表示我的诚意。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_quest_option_5 = false;
			}, 100, null, null);
			starter.AddPlayerLine("talk_quest_dongbai_05_b", "talk_quest_dongbai_09_out", "talk_quest_dongbai_10_out", "你不需要立刻相信我。你可以怀疑，可以观察。把我所做的每一件事，都看作是我的答案。", null, delegate()
			{
				this.saiWaiZhiGe_dongbai_01_haogandu += 20;
				this.saiWaiZhiGe_dongbai_01_quest_option_5 = false;
			}, 100, null, null);
			starter.AddDialogLine("talk_quest_dongbai_06", "talk_quest_dongbai_10_out", "close_window", "容我考虑考虑。", null, delegate()
			{
				this.is_dongbai_quest_ok = true;
			}, 100, null);
			starter.AddDialogLine("talk_quest_dongbai_ok_1", "start", "talk_quest_dongbai_ok_1_out", "我独自思考了良久，回忆了我们这段时间的冒险，我想，我找到了想要的答案！", () => this.is_dongbai_quest_ok && CharacterObject.OneToOneConversationCharacter == HistoryQuestBehavior.hero_dongbai.CharacterObject, null, 100, null);
			starter.AddDialogLine("talk_quest_dongbai_ok_2", "talk_quest_dongbai_ok_1_out", "close_window", "妾身董白，愿意跟随少侠，匡扶天下，竭尽全力！", null, delegate()
			{
				this.is_dongbai_quest_ok = false;
				AddCompanionAction.Apply(Clan.PlayerClan, HistoryQuestBehavior.hero_dongbai);
				AddHeroToPartyAction.Apply(HistoryQuestBehavior.hero_dongbai, MobileParty.MainParty, true);
				HistoryQuestBehavior.hero_dongbai.SetNewOccupation(3);
			}, 100, null);
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x000A549C File Offset: 0x000A369C
		private void wangyue_lottery()
		{
			try
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				List<InquiryElement> list = new List<InquiryElement>();
				ItemObject itemObject = new ItemObject();
				ItemObject itemObject2 = new ItemObject();
				int num = MBRandom.RandomInt(0, 1000);
				bool flag = num == 1 && GameObjectUtils._wangyue_bound_random_list_1 != null;
				if (flag)
				{
					foreach (string text in GameObjectUtils._wangyue_bound_random_list_1)
					{
						itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text);
						list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
					}
					itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
					string stringId = itemObject.StringId;
					string a = stringId;
					if (a == "lz_liubei_01")
					{
						GameObjectUtils._wangyue_bound_random_list_1.Remove("lz_liubei_01");
					}
				}
				else
				{
					bool flag2 = num > 1 && num <= 10 && GameObjectUtils._wangyue_bound_random_list_2 != null;
					if (flag2)
					{
						foreach (string text2 in GameObjectUtils._wangyue_bound_random_list_2)
						{
							itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text2);
							list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
						}
						itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
						string stringId2 = itemObject.StringId;
						string a2 = stringId2;
						if (!(a2 == "sg_ar_c01_g002_head_civilian"))
						{
							if (!(a2 == "sg_ar_c01_g006_shoulder_lb"))
							{
								if (!(a2 == "sg_S_SOL002_1002_kjwz"))
								{
									if (!(a2 == "sg_ar_c01_g002_body_civilian"))
									{
										if (!(a2 == "sg_ar_c01_g002_leg_civilian"))
										{
											if (a2 == "elephent")
											{
												GameObjectUtils._wangyue_bound_random_list_2.Remove("elephent");
											}
										}
										else
										{
											GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_ar_c01_g002_leg_civilian");
										}
									}
									else
									{
										GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_ar_c01_g002_body_civilian");
									}
								}
								else
								{
									GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_S_SOL002_1002_kjwz");
								}
							}
							else
							{
								GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_ar_c01_g006_shoulder_lb");
							}
						}
						else
						{
							GameObjectUtils._wangyue_bound_random_list_2.Remove("sg_ar_c01_g002_head_civilian");
						}
					}
					else
					{
						bool flag3 = num > 10 && num <= 40 && GameObjectUtils._wangyue_bound_random_list_3 != null;
						if (flag3)
						{
							foreach (string text3 in GameObjectUtils._wangyue_bound_random_list_3)
							{
								itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text3);
								list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
							}
							itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
							string stringId3 = itemObject.StringId;
							string text4 = stringId3;
							uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text4);
							if (num2 <= 1340222941U)
							{
								if (num2 <= 568868459U)
								{
									if (num2 != 225815524U)
									{
										if (num2 != 484333371U)
										{
											if (num2 == 568868459U)
											{
												if (text4 == "sg_ar_c01_g002_body")
												{
													GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g002_body");
												}
											}
										}
										else if (text4 == "lz_lvbu_01")
										{
											GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_lvbu_01");
										}
									}
									else if (text4 == "lz_zhaoyun_01")
									{
										GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_zhaoyun_01");
									}
								}
								else if (num2 != 1081866649U)
								{
									if (num2 != 1317260939U)
									{
										if (num2 == 1340222941U)
										{
											if (text4 == "sg_ar_c01_g002_leg")
											{
												GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g002_leg");
											}
										}
									}
									else if (text4 == "sg_ar_c01_g015_shoulder")
									{
										GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g015_shoulder");
									}
								}
								else if (text4 == "sg_ar_c01_g002_head")
								{
									GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g002_head");
								}
							}
							else if (num2 <= 2348607500U)
							{
								if (num2 != 1906577343U)
								{
									if (num2 != 2202034304U)
									{
										if (num2 == 2348607500U)
										{
											if (text4 == "lz_bow_jiang")
											{
												GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_bow_jiang");
											}
										}
									}
									else if (text4 == "lz_caocao_01")
									{
										GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_caocao_01");
									}
								}
								else if (text4 == "sg_ar_c01_g015_arm")
								{
									GameObjectUtils._wangyue_bound_random_list_3.Remove("sg_ar_c01_g015_arm");
								}
							}
							else if (num2 != 3182888608U)
							{
								if (num2 != 3325503409U)
								{
									if (num2 == 4080476493U)
									{
										if (text4 == "lz_guanyu_01")
										{
											GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_guanyu_01");
										}
									}
								}
								else if (text4 == "lz_arrow_jiang")
								{
									GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_arrow_jiang");
								}
							}
							else if (text4 == "lz_zhangfei_01")
							{
								GameObjectUtils._wangyue_bound_random_list_3.Remove("lz_zhangfei_01");
							}
						}
						else
						{
							bool flag4 = num > 40 && num <= 90 && GameObjectUtils._wangyue_bound_random_list_4 != null;
							if (flag4)
							{
								foreach (string text5 in GameObjectUtils._wangyue_bound_random_list_4)
								{
									itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text5);
									list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
								}
								itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
								string stringId4 = itemObject.StringId;
								string text6 = stringId4;
								uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text6);
								if (num2 <= 2018360192U)
								{
									if (num2 <= 1295517551U)
									{
										if (num2 <= 260041628U)
										{
											if (num2 != 151381037U)
											{
												if (num2 == 260041628U)
												{
													if (text6 == "lz_bow_jiang_xw")
													{
														GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_bow_jiang_xw");
													}
												}
											}
											else if (text6 == "lz_horse_lvbu")
											{
												GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_horse_lvbu");
											}
										}
										else if (num2 != 579441608U)
										{
											if (num2 != 1254464115U)
											{
												if (num2 == 1295517551U)
												{
													if (text6 == "sg_ar_c05_g002_arm")
													{
														GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g002_arm");
													}
												}
											}
											else if (text6 == "sg_ar_c05_g004_head")
											{
												GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g004_head");
											}
										}
										else if (text6 == "sg_ar_c01_g001_body")
										{
											GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c01_g001_body");
										}
									}
									else if (num2 <= 1649128243U)
									{
										if (num2 != 1486904910U)
										{
											if (num2 == 1649128243U)
											{
												if (text6 == "lz_arrow_jiang_xw")
												{
													GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_arrow_jiang_xw");
												}
											}
										}
										else if (text6 == "sg_ar_c01_g010_body")
										{
											GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c01_g010_body");
										}
									}
									else if (num2 != 1675472682U)
									{
										if (num2 != 2017773497U)
										{
											if (num2 == 2018360192U)
											{
												if (text6 == "sg_ar_c05_g003_head")
												{
													GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g003_head");
												}
											}
										}
										else if (text6 == "sg_ar_c05_g002_leg")
										{
											GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g002_leg");
										}
									}
									else if (text6 == "lz_lvwen_01")
									{
										GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_lvwen_01");
									}
								}
								else if (num2 <= 2600141518U)
								{
									if (num2 <= 2333043800U)
									{
										if (num2 != 2086676672U)
										{
											if (num2 == 2333043800U)
											{
												if (text6 == "sg_ar_c01_g007_arm")
												{
													GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c01_g007_arm");
												}
											}
										}
										else if (text6 == "lz_horse_zhaoyun")
										{
											GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_horse_zhaoyun");
										}
									}
									else if (num2 != 2469450884U)
									{
										if (num2 != 2557794841U)
										{
											if (num2 == 2600141518U)
											{
												if (text6 == "lz_horse_dilu")
												{
													GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_horse_dilu");
												}
											}
										}
										else if (text6 == "sg_ar_c05_g006_head")
										{
											GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g006_head");
										}
									}
									else if (text6 == "lz_sunce_01")
									{
										GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_sunce_01");
									}
								}
								else if (num2 <= 3726578112U)
								{
									if (num2 != 3712055387U)
									{
										if (num2 == 3726578112U)
										{
											if (text6 == "sg_ar_c01_g005_shoulder")
											{
												GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c01_g005_shoulder");
											}
										}
									}
									else if (text6 == "sg_ar_c05_g002_shoulder")
									{
										GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g002_shoulder");
									}
								}
								else if (num2 != 3919048455U)
								{
									if (num2 != 4231494135U)
									{
										if (num2 == 4270053264U)
										{
											if (text6 == "lz_chengpu_01")
											{
												GameObjectUtils._wangyue_bound_random_list_4.Remove("lz_chengpu_01");
											}
										}
									}
									else if (text6 == "sg_ar_c05_g002_body")
									{
										GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c05_g002_body");
									}
								}
								else if (text6 == "sg_ar_c08_004_shoulder")
								{
									GameObjectUtils._wangyue_bound_random_list_4.Remove("sg_ar_c08_004_shoulder");
								}
							}
							else
							{
								bool flag5 = num > 90 && num <= 160 && GameObjectUtils._wangyue_bound_random_list_5 != null;
								if (flag5)
								{
									foreach (string text7 in GameObjectUtils._wangyue_bound_random_list_5)
									{
										itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text7);
										list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
									}
									itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
									string stringId5 = itemObject.StringId;
									string text8 = stringId5;
									uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text8);
									if (num2 <= 2890830325U)
									{
										if (num2 <= 2333949949U)
										{
											if (num2 <= 251327247U)
											{
												if (num2 != 239859177U)
												{
													if (num2 == 251327247U)
													{
														if (text8 == "lz_horse_zhongyuan_01")
														{
															GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_zhongyuan_01");
														}
													}
												}
												else if (text8 == "lz_horse_dilu_2_xw")
												{
													GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_dilu_2_xw");
												}
											}
											else if (num2 != 351904072U)
											{
												if (num2 == 2333949949U)
												{
													if (text8 == "lz_hanjian_01")
													{
														GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_hanjian_01");
													}
												}
											}
											else if (text8 == "lz_horse_jingzhou_01")
											{
												GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_jingzhou_01");
											}
										}
										else if (num2 <= 2682297799U)
										{
											if (num2 != 2581053394U)
											{
												if (num2 == 2682297799U)
												{
													if (text8 == "lz_horse_lvbu_xw")
													{
														GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_lvbu_xw");
													}
												}
											}
											else if (text8 == "lz_changji_01")
											{
												GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_changji_01");
											}
										}
										else if (num2 != 2718870695U)
										{
											if (num2 == 2890830325U)
											{
												if (text8 == "lz_dadao_01")
												{
													GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_dadao_01");
												}
											}
										}
										else if (text8 == "lz_guanyu_01_xw")
										{
											GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_guanyu_01_xw");
										}
									}
									else if (num2 <= 3325104328U)
									{
										if (num2 <= 3116049737U)
										{
											if (num2 != 3059025631U)
											{
												if (num2 == 3116049737U)
												{
													if (text8 == "lz_changqiang_01")
													{
														GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_changqiang_01");
													}
												}
											}
											else if (text8 == "lz_horse_youzhou")
											{
												GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_youzhou");
											}
										}
										else if (num2 != 3251632681U)
										{
											if (num2 == 3325104328U)
											{
												if (text8 == "lz_horse_zhaoyun_xw")
												{
													GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_zhaoyun_xw");
												}
											}
										}
										else if (text8 == "sg_S_SOL002_1002_kjwz")
										{
											GameObjectUtils._wangyue_bound_random_list_5.Remove("sg_S_SOL002_1002_kjwz");
										}
									}
									else if (num2 <= 4018462829U)
									{
										if (num2 != 3683047970U)
										{
											if (num2 == 4018462829U)
											{
												if (text8 == "lz_huanshoudao_01")
												{
													GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_huanshoudao_01");
												}
											}
										}
										else if (text8 == "lz_horse_dilu_xw")
										{
											GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_dilu_xw");
										}
									}
									else if (num2 != 4080009190U)
									{
										if (num2 == 4289195418U)
										{
											if (text8 == "lz_horse_southwest_01")
											{
												GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_horse_southwest_01");
											}
										}
									}
									else if (text8 == "lz_xuhuang_01")
									{
										GameObjectUtils._wangyue_bound_random_list_5.Remove("lz_xuhuang_01");
									}
								}
								else
								{
									bool flag6 = num > 160 && num <= 260 && GameObjectUtils._wangyue_bound_random_list_6 != null;
									if (flag6)
									{
										foreach (string text9 in GameObjectUtils._wangyue_bound_random_list_6)
										{
											itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text9);
											list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
										}
										itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
									}
									else
									{
										bool flag7 = num > 260 && num <= 410 && GameObjectUtils._wangyue_bound_random_list_7 != null;
										if (flag7)
										{
											foreach (string text10 in GameObjectUtils._wangyue_bound_random_list_7)
											{
												itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text10);
												list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
											}
											itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
										}
										else
										{
											bool flag8 = num > 410 && num <= 640 && GameObjectUtils._wangyue_bound_random_list_8 != null;
											if (flag8)
											{
												foreach (string text11 in GameObjectUtils._wangyue_bound_random_list_8)
												{
													itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text11);
													list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
												}
												itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
											}
											else
											{
												bool flag9 = num > 640 && num <= 970 && GameObjectUtils._wangyue_bound_random_list_9 != null;
												if (flag9)
												{
													foreach (string text12 in GameObjectUtils._wangyue_bound_random_list_9)
													{
														itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text12);
														list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
													}
													itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
												}
												else
												{
													foreach (string text13 in GameObjectUtils._wangyue_bound_random_list_10)
													{
														itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text13);
														list.Add(new InquiryElement(itemObject, itemObject.Name.ToString(), new ImageIdentifier(itemObject, "")));
													}
													itemObject2 = MBObjectManager.Instance.GetObject<ItemObject>(itemObject.StringId);
												}
											}
										}
									}
								}
							}
						}
					}
				}
				MobileParty.MainParty.ItemRoster.AddToCounts(itemObject2, 1);
				MobileParty.MainParty.ItemRoster.AddToCounts(@object, -1);
				string str = "恭喜你，花费了1个";
				TextObject name = @object.Name;
				string str2 = (name != null) ? name.ToString() : null;
				string str3 = " 抽到了";
				TextObject name2 = itemObject2.Name;
				InformationManager.DisplayMessage(new InformationMessage(str + str2 + str3 + ((name2 != null) ? name2.ToString() : null), Colors.Green));
			}
			catch
			{
				InformationManager.DisplayMessage(new InformationMessage("恭喜你，抽到了北方氏族令牌", Colors.Green));
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x000A68D0 File Offset: 0x000A4AD0
		private void Start_dongbai_quest_01()
		{
			Hero questGiver = HistoryQuestBehavior.hero_dongbai;
			HistoryQuest_saiwaizhige_dongbai_01 historyQuest_saiwaizhige_dongbai_ = new HistoryQuest_saiwaizhige_dongbai_01("history_quest_03", questGiver, CampaignTime.DaysFromNow(1000f), 0);
			this.saiWaiZhiGe_dongbai_01_quest_option_1 = true;
			this.is_talk_first_dongbai = true;
			historyQuest_saiwaizhige_dongbai_.StartQuest();
			this.last_dongbai_info_01_time = CampaignTime.Now + CampaignTime.Hours(MBRandom.RandomFloatRanged(120f, 180f));
			this.saiWaiZhiGe_wangyue_info_start = true;
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x000A693C File Offset: 0x000A4B3C
		private void Startquest_03()
		{
			for (int i = 0; i < 4; i++)
			{
				Clan clan = (from x in Clan.All
				where x.StringId == "xiongnu_bandits"
				select x).FirstOrDefault<Clan>();
				PartyTemplateObject defaultPartyTemplate = clan.DefaultPartyTemplate;
				Settlement settlement = Settlement.Find("village_bingzhou_shangjun_guizi");
				this.is_talk_quest_02 = false;
				MobileParty mobileParty = BanditPartyComponent.CreateLooterParty("xiongnuBanditParty_1", clan, settlement, false);
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("xiongnu_sol_003");
				mobileParty.SetCustomName(new TextObject("匈奴控弦精锐", null));
				mobileParty.AddElementToMemberRoster(@object, MBRandom.RandomInt(25, 50), false);
				mobileParty.InitializeMobilePartyAroundPosition(defaultPartyTemplate, settlement.GatePosition, 100f, 0f, -1);
				mobileParty.Ai.SetMovePatrolAroundSettlement(settlement);
				mobileParty.SetPartyUsedByQuest(true);
			}
			Hero questGiver = HistoryQuestBehavior.hero_wangyue;
			HistoryQuest_saiwaizhige_03 historyQuest_saiwaizhige_ = new HistoryQuest_saiwaizhige_03("history_quest_03", questGiver, CampaignTime.DaysFromNow(1000f), 0);
			historyQuest_saiwaizhige_.StartQuest();
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x000A6A50 File Offset: 0x000A4C50
		private void Startquest_02()
		{
			Hero questGiver = HistoryQuestBehavior.hero_wangyue;
			HistoryQuest_saiwaizhige_02 historyQuest_saiwaizhige_ = new HistoryQuest_saiwaizhige_02("history_quest_02", questGiver, CampaignTime.DaysFromNow(1000f), 0);
			historyQuest_saiwaizhige_.StartQuest();
			this.is_talk_quest_02_start = true;
			this.is_talk_quest_01_finsh = false;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x000A6A90 File Offset: 0x000A4C90
		private void Startquest_01()
		{
			Hero questGiver = HistoryQuestBehavior.hero_wangyue;
			HistoryQuest_saiwaizhige_01 historyQuest_saiwaizhige_ = new HistoryQuest_saiwaizhige_01("history_quest_01", questGiver, CampaignTime.DaysFromNow(1000f), 0);
			historyQuest_saiwaizhige_.StartQuest();
			this.is_talk_quest_01 = true;
			this.isfirst_talk = false;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x000A6AD0 File Offset: 0x000A4CD0
		private void LocationCharactersAreReadyToSpawn(Dictionary<string, int> dictionary)
		{
			Settlement settlement = Settlement.Find("city_yongliang_beidi_fuping");
			bool flag = settlement == null;
			if (!flag)
			{
				bool flag2 = MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId) == null;
				if (!flag2)
				{
					bool flag3 = settlement.IsTown && CampaignMission.Current != null;
					bool flag4 = flag3 && this.clan_level;
					if (flag4)
					{
						Location location = CampaignMission.Current.Location;
						bool flag5 = Hero.MainHero.CurrentSettlement == settlement && CampaignMission.Current != null;
						bool flag6 = flag5 && location.StringId == "tavern";
						if (flag6)
						{
							location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreateNpcWangYue), settlement.Culture, 1, 1);
						}
					}
				}
			}
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x000A6BA0 File Offset: 0x000A4DA0
		private LocationCharacter CreateNpcWangYue(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(HistoryQuestBehavior.hero_wangyue.StringId);
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(@object.Race, "_settlement");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(25, 35)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common", true, relation, null, true, false, null, false, false, true);
		}

		// Token: 0x04000798 RID: 1944
		private static readonly Dictionary<int, int> SoldierLevelToLootProbability = new Dictionary<int, int>
		{
			{
				3,
				10
			},
			{
				4,
				15
			},
			{
				5,
				20
			},
			{
				6,
				25
			},
			{
				7,
				30
			},
			{
				8,
				40
			},
			{
				9,
				50
			}
		};

		// Token: 0x04000799 RID: 1945
		private static readonly Dictionary<string, int> ExchangeItemConfig = new Dictionary<string, int>
		{
			{
				"lz_liubei_01",
				9500
			},
			{
				"elephent",
				800
			},
			{
				"sg_ar_c01_g002_head_civilian",
				500
			},
			{
				"sg_ar_c01_g006_shoulder_lb",
				500
			},
			{
				"sg_ar_c01_g002_body_civilian",
				500
			},
			{
				"sg_ar_c01_g002_leg_civilian",
				500
			},
			{
				"lz_lvbu_01",
				400
			},
			{
				"lz_guanyu_01",
				400
			},
			{
				"lz_caocao_01",
				400
			},
			{
				"lz_zhaoyun_01",
				400
			},
			{
				"lz_zhangfei_01",
				400
			},
			{
				"sg_ar_c01_g015_shoulder",
				400
			},
			{
				"sg_ar_c01_g002_head",
				400
			},
			{
				"sg_ar_c01_g002_body",
				400
			},
			{
				"sg_ar_c01_g015_arm",
				400
			},
			{
				"sg_ar_c01_g002_leg",
				400
			},
			{
				"lz_bow_jiang",
				400
			},
			{
				"lz_arrow_jiang",
				400
			},
			{
				"lz_lvwen_01",
				300
			},
			{
				"lz_chengpu_01",
				300
			},
			{
				"lz_sunce_01",
				300
			},
			{
				"sg_ar_c05_g004_head",
				300
			},
			{
				"sg_ar_c05_g003_head",
				300
			},
			{
				"sg_ar_c05_g006_head",
				300
			},
			{
				"sg_ar_c01_g005_shoulder",
				300
			},
			{
				"sg_ar_c08_004_shoulder",
				300
			},
			{
				"sg_ar_c05_g002_shoulder",
				300
			},
			{
				"sg_ar_c01_g001_body",
				300
			},
			{
				"sg_ar_c01_g010_body",
				300
			},
			{
				"sg_ar_c05_g002_body",
				300
			},
			{
				"sg_ar_c01_g007_arm",
				300
			},
			{
				"sg_ar_c05_g002_arm",
				300
			},
			{
				"sg_ar_c05_g002_leg",
				300
			},
			{
				"lz_bow_jiang_xw",
				300
			},
			{
				"lz_arrow_jiang_xw",
				300
			},
			{
				"lz_horse_lvbu",
				300
			},
			{
				"lz_horse_dilu",
				300
			},
			{
				"lz_horse_zhaoyun",
				300
			},
			{
				"lz_xuhuang_01",
				250
			},
			{
				"lz_guanyu_01_xw",
				250
			},
			{
				"lz_changji_01",
				250
			},
			{
				"lz_changqiang_01",
				250
			},
			{
				"lz_dadao_01",
				250
			},
			{
				"lz_hanjian_01",
				250
			},
			{
				"lz_huanshoudao_01",
				250
			},
			{
				"lz_horse_jingzhou_01",
				250
			},
			{
				"lz_horse_southwest_01",
				250
			},
			{
				"lz_horse_youzhou",
				250
			},
			{
				"lz_horse_zhongyuan_01",
				250
			},
			{
				"sg_S_SOL002_1002_kjwz",
				250
			},
			{
				"lz_horse_dilu_2_xw",
				250
			},
			{
				"lz_horse_dilu_xw",
				250
			},
			{
				"lz_horse_lvbu_xw",
				250
			},
			{
				"lz_horse_zhaoyun_xw",
				250
			}
		};

		// Token: 0x0400079A RID: 1946
		public bool clan_level;

		// Token: 0x0400079B RID: 1947
		public static Hero hero_shie;

		// Token: 0x0400079C RID: 1948
		public static Hero hero_wangyue;

		// Token: 0x0400079D RID: 1949
		public static Hero hero_caiwenji;

		// Token: 0x0400079E RID: 1950
		public static Hero hero_dongbai;

		// Token: 0x0400079F RID: 1951
		public bool isfirst_talk;

		// Token: 0x040007A0 RID: 1952
		public bool is_talk_quest_01;

		// Token: 0x040007A1 RID: 1953
		public bool is_talk_quest_02_start;

		// Token: 0x040007A2 RID: 1954
		public bool is_talk_quest_03_start;

		// Token: 0x040007A3 RID: 1955
		public bool is_talk_quest_03_finsh;

		// Token: 0x040007A4 RID: 1956
		public bool is_bound_wangyue;

		// Token: 0x040007A5 RID: 1957
		public int quest_saiwaizhige_03_win_count;

		// Token: 0x040007A6 RID: 1958
		public int quest_saiwaizhige_03_boss_win_count;

		// Token: 0x040007A7 RID: 1959
		public bool is_talk_caiwenji_jiejiu;

		// Token: 0x040007A8 RID: 1960
		public bool quest_02_start;

		// Token: 0x040007A9 RID: 1961
		public bool is_shiedelilian;

		// Token: 0x040007AA RID: 1962
		public bool is_talk_quest_02;

		// Token: 0x040007AB RID: 1963
		public bool is_spawn_boss;

		// Token: 0x040007AC RID: 1964
		public bool is_talk_quest_01_finsh;

		// Token: 0x040007AD RID: 1965
		public bool is_talk_shie_add_main_hero_party;

		// Token: 0x040007AE RID: 1966
		public bool is_talk_first_dongbai;

		// Token: 0x040007AF RID: 1967
		public bool is_talk_first_jianmian_dongbai;

		// Token: 0x040007B0 RID: 1968
		public bool saiWaiZhiGe_dongbai_01_quest_option_1;

		// Token: 0x040007B1 RID: 1969
		public bool saiWaiZhiGe_dongbai_01_quest_option_2;

		// Token: 0x040007B2 RID: 1970
		public bool saiWaiZhiGe_dongbai_01_quest_option_3;

		// Token: 0x040007B3 RID: 1971
		public bool saiWaiZhiGe_dongbai_01_quest_option_4;

		// Token: 0x040007B4 RID: 1972
		public bool saiWaiZhiGe_dongbai_01_quest_option_5;

		// Token: 0x040007B5 RID: 1973
		public int saiWaiZhiGe_dongbai_01_haogandu;

		// Token: 0x040007B6 RID: 1974
		public bool saiWaiZhiGe_wangyue_info_01;

		// Token: 0x040007B7 RID: 1975
		public bool saiWaiZhiGe_wangyue_info_start;

		// Token: 0x040007B8 RID: 1976
		public CampaignTime dongbai_info_01_time;

		// Token: 0x040007B9 RID: 1977
		public CampaignTime last_dongbai_info_01_time;

		// Token: 0x040007BA RID: 1978
		public List<InquiryElement> wangyuezongshi_bound_list = new List<InquiryElement>();

		// Token: 0x040007BB RID: 1979
		public HistoryQuest_saiwaizhige_01 saiWaiZhiGe_01Quest;

		// Token: 0x040007BC RID: 1980
		public HistoryQuest_saiwaizhige_01 saiWaiZhiGe_02Quest;

		// Token: 0x040007BD RID: 1981
		public HistoryQuest_saiwaizhige_01 saiWaiZhiGe_03Quest;

		// Token: 0x040007BE RID: 1982
		public int saiWaiZhiGe_quest_1 = 0;

		// Token: 0x040007BF RID: 1983
		public bool is_ok_quest_1_jihuo = true;

		// Token: 0x040007C0 RID: 1984
		public bool is_ok_quest_1 = false;

		// Token: 0x040007C1 RID: 1985
		public bool is_shieyingchangrenwu = true;

		// Token: 0x040007C2 RID: 1986
		public int saiWaiZhiGe_quest_2_need_time = 0;

		// Token: 0x040007C3 RID: 1987
		public bool is_dongbai_quest_ok = false;

		// Token: 0x040007C4 RID: 1988
		public int is_shie_quest_join_need_time = 0;

		// Token: 0x040007C5 RID: 1989
		public bool is_shie_quest_join = false;

		// Token: 0x0200039C RID: 924
		public class HistoryQuest_saiwaizhige_01IssueTypeDefiner : SaveableTypeDefiner
		{
			// Token: 0x06001998 RID: 6552 RVA: 0x000D0A0C File Offset: 0x000CEC0C
			public HistoryQuest_saiwaizhige_01IssueTypeDefiner() : base(643482143)
			{
			}

			// Token: 0x06001999 RID: 6553 RVA: 0x000D0A1B File Offset: 0x000CEC1B
			protected override void DefineClassTypes()
			{
				base.AddClassDefinition(typeof(HistoryQuest_saiwaizhige_01), 1, null);
				base.AddClassDefinition(typeof(HistoryQuest_saiwaizhige_02), 2, null);
				base.AddClassDefinition(typeof(HistoryQuest_saiwaizhige_03), 3, null);
			}

			// Token: 0x0600199A RID: 6554 RVA: 0x000D0A57 File Offset: 0x000CEC57
			protected override void DefineContainerDefinitions()
			{
			}
		}
	}
}
