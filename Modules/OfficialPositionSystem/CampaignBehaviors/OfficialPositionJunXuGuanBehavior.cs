using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Config;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001BB RID: 443
	public class OfficialPositionJunXuGuanBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000DBF RID: 3519 RVA: 0x0007B78C File Offset: 0x0007998C
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnTick));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0007B7FA File Offset: 0x000799FA
		private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0007B805 File Offset: 0x00079A05
		private void OnGameLoaded(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0007B810 File Offset: 0x00079A10
		private void AddDialogAndGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddWaitGameMenu("camp_junxuguan", "你来到了军需官所在营帐，他似乎正与旁边的小吏沟通几日后的军粮供应问题。", delegate(MenuCallbackArgs args)
			{
				args.MenuContext.SetBackgroundMeshName("empire_tavern");
			}, new OnConditionDelegate(this.menu_option_camp_junxuguan_on_condition), null, null, 3, 0, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junxuguan", "camp_junxuguan_option_meet", "面见", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 22;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junxuguan_meet_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junxuguan", "camp_junxuguan_option_trade_for_weapon_armor", "兑换武备", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 14;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junxuguan_trade_for_weapon_armor_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junxuguan", "camp_junxuguan_option_hunting_for_food", "逡巡狩猎，以充军资", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 6;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junxuguan_hunter_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junxuguan", "camp_junxuguan_option_trade_for_weapon_armor", "协助修理武备", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 5;
				ItemRoster itemRoster = TKCampaign.Current.OfficialPositionSystem.junXuGuanItemRosterManager.ItemRoster;
				bool flag = itemRoster.Count > 0;
				return flag || MenuHelper.SetOptionProperties(args, false, true, new TextObject("此刻军中并无武备需要修理精锻。", null));
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junxuguan_repair_weapon_armor_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("camp_junxuguan", "camp_junxuguan_option_back_to_camp", "返回中军校场", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.menu_option_camp_junxuguan_back_to_camp_on_consequence), false, -1, false, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_camp_hello", "start", "op_junxuguan_camp_option", "{PLAYER_NAME}，所为何事？", delegate()
			{
				bool flag = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNXUGUAN) && !TKCampaign.Current.PlayerCampSystem.IsInBattle && !TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_CLAIM_ENROLL_WEAPONS_ARMORS) && !TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_GET_INTRODUCE_FROM_JUNXUGUAN);
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("PLAYER_NAME", Hero.MainHero.Name, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddPlayerLine("op_player_leave_junxuguan", "op_junxuguan_camp_option", "close_window", "告辞。", null, null, 199, null, null);
			campaignGameStarter.AddWaitGameMenu("camp_junxuguan_doing_hunter", "爲了保證部隊的補給，你正帶領你的小隊在軍隊周圍逡巡狩獵...", new OnInitDelegate(this.menu_junxuguan_doing_hunter_on_init), null, null, null, 3, 0, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junxuguan_doing_hunter", "menu_option_op_doing_hunter_back_to_camp", "歸營聽令", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_junxuguan_doing_hunter_back_to_camp_on_consequence), false, -1, false, null);
			campaignGameStarter.AddWaitGameMenu("camp_junxuguan_repair_weapon_armor", "你正在軍營中的鐵匠鋪幫助修理破損的武備...", new OnInitDelegate(this.menu_junxuguan_repair_weapon_armor_on_init), null, null, null, 3, 0, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("camp_junxuguan_repair_weapon_armor", "menu_option_op_doing_hunter_back_to_camp", "歸營聽令", null, new GameMenuOption.OnConsequenceDelegate(this.menu_option_junxuguan_repair_weapon_armor_back_to_camp_on_consequence), false, -1, false, null);
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0007BAC4 File Offset: 0x00079CC4
		private void OnTick(MobileParty dt)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null;
			if (flag)
			{
				bool flag2 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_HUNTER) && this.huntingStartTime.ElapsedHoursUntilNow >= (float)this.hoursForHuntingToComplete;
				if (flag2)
				{
					this.CommitExpToPlayer(new TextObject("为所部狩猎食物", null), DefaultSkills.Scouting, (float)this.hoursForHuntingToComplete * (1f + MBRandom.RandomFloat));
					bool flag3 = MBRandom.RandomFloat > 0.4f;
					if (flag3)
					{
						this.CommitExpToPlayer(new TextObject("为所部狩猎食物", null), DefaultSkills.Bow, (float)this.hoursForHuntingToComplete * (1f + MBRandom.RandomFloat));
					}
					bool flag4 = MBRandom.RandomFloat > 0.6f;
					if (flag4)
					{
						this.CommitExpToPlayer(new TextObject("为所部狩猎食物", null), DefaultSkills.Riding, (float)this.hoursForHuntingToComplete * (1f + MBRandom.RandomFloat));
					}
					bool flag5 = MBRandom.RandomFloat > 0.6f;
					if (flag5)
					{
						this.CommitExpToPlayer(new TextObject("为所部狩猎食物", null), DefaultSkills.Athletics, (float)this.hoursForHuntingToComplete * (1f + MBRandom.RandomFloat));
					}
					int num = this.huntingCombo;
					this.huntingCombo = num + 1;
					bool flag6 = num >= 4;
					if (flag6)
					{
						this.ApplyRandomRelationChangeToGovernedByHero(true);
						this.huntingCombo = 0;
					}
					this.ResetAsHunterForArmySessionData();
				}
				else
				{
					bool flag7 = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_REPAIRING_WEAPON_ARMOR) && this.repairWeaponArmorStartTime.ElapsedHoursUntilNow >= (float)this.hoursForRepairingWeaponArmorToComplete;
					if (flag7)
					{
						this.CommitExpToPlayer(new TextObject("协助修理武备", null), DefaultSkills.Crafting, (float)this.hoursForRepairingWeaponArmorToComplete * (1f + MBRandom.RandomFloat));
						bool flag8 = MBRandom.RandomFloat > 0.6f;
						if (flag8)
						{
							this.CommitExpToPlayer(new TextObject("协助修理武备", null), DefaultSkills.Engineering, (float)this.hoursForRepairingWeaponArmorToComplete * (1f + MBRandom.RandomFloat));
						}
						TKCampaign.Current.OfficialPositionSystem.junXuGuanItemRosterManager.UpgradeRandomItem();
						int num = this.repairingWeaponArmorCombo;
						this.repairingWeaponArmorCombo = num + 1;
						bool flag9 = num >= 4;
						if (flag9)
						{
							this.ApplyRandomRelationChangeToGovernedByHero(true);
							this.repairingWeaponArmorCombo = 0;
						}
						this.ResetAsRepairWeaponArmorSessionData();
					}
				}
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0007BD2C File Offset: 0x00079F2C
		private void CommitExpToPlayer(TextObject inCampAffairName, SkillObject skill, float hoursToComplete)
		{
			int skillValue = Hero.MainHero.GetSkillValue(skill);
			int num = Campaign.Current.Models.CharacterDevelopmentModel.GetXpRequiredForSkillLevel(skillValue + 1) - Campaign.Current.Models.CharacterDevelopmentModel.GetXpRequiredForSkillLevel(skillValue);
			bool flag = skillValue > 255;
			if (flag)
			{
				InformationManager.DisplayMessage(new InformationMessage(string.Format("技艺已至极限，{0}之道再难有寸进。", skill.Name), Colors.Yellow));
			}
			else
			{
				float xpMultiplier = Campaign.Current.Models.GenericXpModel.GetXpMultiplier(Hero.MainHero);
				float num2 = (float)(6 * PerSaveSettings<CongJunXingMCMUISettings>.Instance.TrainingInCamp_GainXpDifficulty);
				num2 += (float)MBRandom.RandomInt(-8, 9);
				int num3 = (int)((float)num * (hoursToComplete / xpMultiplier / num2));
				Hero.MainHero.HeroDeveloper.AddSkillXp(skill, (float)num3, false, true);
				InformationManager.DisplayMessage(new InformationMessage(string.Format("完成了一轮{0}的军需事务，获得了{1}的{2}经验。", inCampAffairName, num3, skill.Name), Colors.Green));
				float focusFactor = Hero.MainHero.HeroDeveloper.GetFocusFactor(skill);
				bool flag2 = focusFactor < 0.1f;
				if (flag2)
				{
					int num4 = this.AddTrainAtLimitCount(skill);
					bool flag3 = num4 > Hero.MainHero.GetSkillValue(skill) * PerSaveSettings<CongJunXingMCMUISettings>.Instance.TrainingInCamp_BreakSkillLimitDifficulty / 60;
					if (flag3)
					{
						Hero.MainHero.HeroDeveloper.AddFocus(skill, 1, false);
						InformationManager.DisplayMessage(new InformationMessage(string.Format("近来帮助军需官处理{0}一事颇有获益，感觉自己在{1}技艺上有所突破。", inCampAffairName, skill.Name), Colors.Green));
						this.ResetTrainAtLimitCount(skill);
					}
				}
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0007BEB4 File Offset: 0x0007A0B4
		private int AddTrainAtLimitCount(SkillObject skill)
		{
			int num;
			bool flag = !this.skill2TrainingAtLimitDict.TryGetValue(skill, out num);
			if (flag)
			{
				this.skill2TrainingAtLimitDict.Add(skill, num = 0);
			}
			Dictionary<SkillObject, int> dictionary = this.skill2TrainingAtLimitDict;
			int num2 = dictionary[skill] + 1;
			dictionary[skill] = num2;
			return num2;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0007BF0A File Offset: 0x0007A10A
		private void ResetTrainAtLimitCount(SkillObject skill)
		{
			this.skill2TrainingAtLimitDict[skill] = 0;
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0007BF1C File Offset: 0x0007A11C
		private void OnPlayerBattleEnd(MapEvent mapEventPlayerBattle)
		{
			bool flag = PartyBase.MainParty.Side == mapEventPlayerBattle.WinningSide;
			if (flag)
			{
				Random random = new Random(DateTime.UtcNow.Millisecond);
				foreach (KeyValuePair<CharacterObject, int> keyValuePair in this.killedEnemiesToNumberDict)
				{
					CharacterObject key = keyValuePair.Key;
					int value = keyValuePair.Value;
					List<Equipment> list = key.BattleEquipments.ToList<Equipment>();
					while (value-- > 0)
					{
						Equipment equipment = list[random.Next(0, list.Count)];
						int num = random.Next(0, 3);
						bool flag2 = num != 0;
						if (flag2)
						{
							int num2 = 12 / num;
							for (int i = 0; i < num; i++)
							{
								int num3 = random.Next(i * num2, (i + 1) * num2);
								EquipmentElement equipmentElement = equipment[num3];
								bool flag3 = equipmentElement.Item == null;
								if (!flag3)
								{
									bool flag4 = equipmentElement.Item.HasArmorComponent && equipmentElement.Item.ArmorComponent.ItemModifierGroup != null;
									EquipmentElement equipmentElement2;
									if (flag4)
									{
										equipmentElement2 = new EquipmentElement(equipmentElement.Item, equipmentElement.Item.ArmorComponent.ItemModifierGroup.GetRandomItemModifierLootScoreBased(), null, false);
									}
									else
									{
										bool flag5 = equipmentElement.Item.HasHorseComponent && equipmentElement.Item.HorseComponent.IsMount;
										if (flag5)
										{
											bool flag6 = equipmentElement.Item.HorseComponent.ItemModifierGroup != null;
											if (flag6)
											{
												equipmentElement2 = new EquipmentElement(equipmentElement.Item, equipmentElement.Item.HorseComponent.ItemModifierGroup.GetRandomItemModifierLootScoreBased(), null, false);
											}
											else
											{
												equipmentElement2 = new EquipmentElement(equipmentElement.Item, null, null, false);
											}
										}
										else
										{
											bool flag7 = equipmentElement.Item.HasWeaponComponent && equipmentElement.Item.WeaponComponent.ItemModifierGroup != null;
											if (flag7)
											{
												equipmentElement2 = new EquipmentElement(equipmentElement.Item, equipmentElement.Item.WeaponComponent.ItemModifierGroup.GetRandomItemModifierLootScoreBased(), null, false);
											}
											else
											{
												bool flag8 = equipmentElement.Item.HasBannerComponent && equipmentElement.Item.IsBannerItem;
												if (!flag8)
												{
													goto IL_2A7;
												}
												bool flag9 = equipmentElement.Item.BannerComponent.ItemModifierGroup != null;
												if (flag9)
												{
													equipmentElement2 = new EquipmentElement(equipmentElement.Item, equipmentElement.Item.WeaponComponent.ItemModifierGroup.GetRandomItemModifierLootScoreBased(), null, false);
												}
												else
												{
													equipmentElement2 = new EquipmentElement(equipmentElement.Item, null, null, false);
												}
											}
										}
									}
									TKCampaign.Current.OfficialPositionSystem.junXuGuanItemRosterManager.AddNewItemIntoRoster(new ItemRosterElement(equipmentElement2, 1));
								}
								IL_2A7:;
							}
						}
					}
				}
			}
			this.ClearLastBattleEnemyKillingRecord();
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0007C23C File Offset: 0x0007A43C
		private bool menu_option_camp_junxuguan_on_condition(MenuCallbackArgs args)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_CLAIM_ENROLL_WEAPONS_ARMORS) || TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_TO_GET_INTRODUCE_FROM_JUNXUGUAN);
			return !flag;
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0007C285 File Offset: 0x0007A485
		private void menu_option_camp_junxuguan_meet_on_consequence(MenuCallbackArgs args)
		{
			ConversationHelper.MeetSomeoneOfTheTargetParty(TKCampaign.Current.PlayerCampSystem.PartyToFollow, PartyOfficer.JunXuGuan);
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0007C2A0 File Offset: 0x0007A4A0
		private void menu_option_camp_junxuguan_trade_for_weapon_armor_on_consequence(MenuCallbackArgs args)
		{
			ItemRoster itemRoster = TKCampaign.Current.OfficialPositionSystem.junXuGuanItemRosterManager.ItemRoster;
			MeritTradeScreenManager.OpenScreenAsMeritTrade(itemRoster, TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty(), MeritTradeScreenManager.InventoryCategoryType.All, null);
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0007C2DB File Offset: 0x0007A4DB
		private void menu_option_camp_junxuguan_hunter_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("camp_junxuguan_doing_hunter");
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0007C2E9 File Offset: 0x0007A4E9
		private void menu_option_camp_junxuguan_repair_weapon_armor_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("camp_junxuguan_repair_weapon_armor");
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0007C2F7 File Offset: 0x0007A4F7
		private void menu_option_camp_junxuguan_back_to_camp_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("player_in_camp_main");
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0007C308 File Offset: 0x0007A508
		private void ApplyRandomRelationChangeToGovernedByHero(bool isGain)
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition == null || heroActiveOfficialPosition.GovernedByHero == null;
			if (flag)
			{
				TKLog.Official.Debug("尝试获得与所隶属将军的好感度。但玩家的官职数据不完整。");
			}
			else
			{
				bool hasMet = heroActiveOfficialPosition.GovernedByHero.HasMet;
				if (hasMet)
				{
					int num = MBRandom.RandomInt(1, 3);
					ChangeRelationAction.ApplyPlayerRelation(heroActiveOfficialPosition.GovernedByHero, isGain ? num : (-num), false, true);
				}
			}
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0007C380 File Offset: 0x0007A580
		private void menu_junxuguan_doing_hunter_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("wait_empire_village");
			this.ActivateAsHunterForArmySession();
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0007C39B File Offset: 0x0007A59B
		private void menu_option_junxuguan_doing_hunter_back_to_camp_on_consequence(MenuCallbackArgs args)
		{
			this.RevokeHunterForArmySession();
			GameMenu.SwitchToMenu("camp_junxuguan");
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0007C3B0 File Offset: 0x0007A5B0
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x0007C3C8 File Offset: 0x0007A5C8
		public int Hunting_MinHour
		{
			get
			{
				return this._hunting_MinHour;
			}
			internal set
			{
				this._hunting_MinHour = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0007C3D4 File Offset: 0x0007A5D4
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x0007C3EC File Offset: 0x0007A5EC
		public int Hunting_MaxHour
		{
			get
			{
				return this._hunting_MaxHour;
			}
			internal set
			{
				this._hunting_MaxHour = value;
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0007C3F8 File Offset: 0x0007A5F8
		private int GetRandomHuntingHour()
		{
			bool flag = this.Hunting_MinHour >= this.Hunting_MaxHour;
			int result;
			if (flag)
			{
				result = this.Hunting_MaxHour;
			}
			else
			{
				result = MBRandom.RandomInt(this.Hunting_MinHour, this.Hunting_MaxHour);
			}
			return result;
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0007C43B File Offset: 0x0007A63B
		private void ActivateAsHunterForArmySession()
		{
			this.ResetAsHunterForArmySessionData();
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_HUNTER);
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0007C45C File Offset: 0x0007A65C
		private void ResetAsHunterForArmySessionData()
		{
			this.hoursForHuntingToComplete = this.GetRandomHuntingHour();
			this.huntingStartTime = CampaignTime.Now;
			TKLog.Instance.Debug(string.Format("軍司馬 | 開始狩獵 | 此刻时间：周{0} {1}时", this.huntingStartTime.GetDayOfWeek, this.huntingStartTime.GetHourOfDay));
			TKLog.Instance.Debug(string.Format("軍司馬 | 開始狩獵 | 預計狩獵所需耗用時辰：{0}", this.hoursForHuntingToComplete));
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0007C4D6 File Offset: 0x0007A6D6
		public void RevokeHunterForArmySession()
		{
			TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_HUNTER);
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0007C4EE File Offset: 0x0007A6EE
		private void menu_junxuguan_repair_weapon_armor_on_init(MenuCallbackArgs args)
		{
			this.ActivateAsRepairWeaponArmorSession();
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0007C4F8 File Offset: 0x0007A6F8
		private void menu_option_junxuguan_repair_weapon_armor_back_to_camp_on_consequence(MenuCallbackArgs args)
		{
			this.RevokeRepairWeaponArmorSession();
			GameMenu.SwitchToMenu("camp_junxuguan");
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x0007C510 File Offset: 0x0007A710
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x0007C528 File Offset: 0x0007A728
		public int RepairWeaponArmor_MinHour
		{
			get
			{
				return this._repairWeaponArmor_MinHour;
			}
			internal set
			{
				this._repairWeaponArmor_MinHour = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0007C534 File Offset: 0x0007A734
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x0007C54C File Offset: 0x0007A74C
		public int RepairWeaponArmor_MaxHour
		{
			get
			{
				return this._repairWeaponArmor_MaxHour;
			}
			internal set
			{
				this._repairWeaponArmor_MaxHour = value;
			}
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0007C558 File Offset: 0x0007A758
		private int GetRandomRepairWeaponArmorHour()
		{
			bool flag = this.RepairWeaponArmor_MinHour >= this.RepairWeaponArmor_MaxHour;
			int result;
			if (flag)
			{
				result = this.RepairWeaponArmor_MaxHour;
			}
			else
			{
				result = MBRandom.RandomInt(this.RepairWeaponArmor_MinHour, this.RepairWeaponArmor_MaxHour);
			}
			return result;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0007C59B File Offset: 0x0007A79B
		private void ActivateAsRepairWeaponArmorSession()
		{
			this.ResetAsRepairWeaponArmorSessionData();
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_REPAIRING_WEAPON_ARMOR);
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0007C5BC File Offset: 0x0007A7BC
		private void ResetAsRepairWeaponArmorSessionData()
		{
			this.hoursForRepairingWeaponArmorToComplete = this.GetRandomRepairWeaponArmorHour();
			this.repairWeaponArmorStartTime = CampaignTime.Now;
			TKLog.Instance.Debug(string.Format("軍司馬 | 协助修理武備 | 此刻时间：周{0} {1}时", this.huntingStartTime.GetDayOfWeek, this.huntingStartTime.GetHourOfDay));
			TKLog.Instance.Debug(string.Format("軍司馬 | 開始协助修理武備狩獵 | 預計修理所需耗用時辰：{0}", this.hoursForHuntingToComplete));
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0007C636 File Offset: 0x0007A836
		public void RevokeRepairWeaponArmorSession()
		{
			TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_REPAIRING_WEAPON_ARMOR);
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0007C64E File Offset: 0x0007A84E
		public void FinalizeLastBattleRecord(Dictionary<CharacterObject, int> enemiesKilledByMainPartyAndEnrollParty)
		{
			this.killedEnemiesToNumberDict = new Dictionary<CharacterObject, int>(enemiesKilledByMainPartyAndEnrollParty);
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0007C65D File Offset: 0x0007A85D
		public void ClearLastBattleEnemyKillingRecord()
		{
			this.killedEnemiesToNumberDict.Clear();
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0007C66C File Offset: 0x0007A86C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<SkillObject, int>>(base.GetType().Name + "_skill2TrainingAtLimitDicct", ref this.skill2TrainingAtLimitDict);
			dataStore.SyncData<CampaignTime>(base.GetType().Name + "_huntingStartTime", ref this.huntingStartTime);
			dataStore.SyncData<int>(base.GetType().Name + "_huntingCombo", ref this.huntingCombo);
			dataStore.SyncData<CampaignTime>(base.GetType().Name + "_repairWeaponArmorStartTime", ref this.repairWeaponArmorStartTime);
			dataStore.SyncData<int>(base.GetType().Name + "_repairingWeaponArmorCombo", ref this.repairingWeaponArmorCombo);
		}

		// Token: 0x0400066A RID: 1642
		private Dictionary<SkillObject, int> skill2TrainingAtLimitDict = new Dictionary<SkillObject, int>();

		// Token: 0x0400066B RID: 1643
		private CampaignTime huntingStartTime;

		// Token: 0x0400066C RID: 1644
		private int hoursForHuntingToComplete;

		// Token: 0x0400066D RID: 1645
		private int _hunting_MinHour = 4;

		// Token: 0x0400066E RID: 1646
		private int _hunting_MaxHour = 10;

		// Token: 0x0400066F RID: 1647
		private int huntingCombo;

		// Token: 0x04000670 RID: 1648
		private CampaignTime repairWeaponArmorStartTime;

		// Token: 0x04000671 RID: 1649
		private int hoursForRepairingWeaponArmorToComplete;

		// Token: 0x04000672 RID: 1650
		private int repairingWeaponArmorCombo;

		// Token: 0x04000673 RID: 1651
		private int _repairWeaponArmor_MinHour = 4;

		// Token: 0x04000674 RID: 1652
		private int _repairWeaponArmor_MaxHour = 10;

		// Token: 0x04000675 RID: 1653
		private Dictionary<CharacterObject, int> killedEnemiesToNumberDict = new Dictionary<CharacterObject, int>();
	}
}
