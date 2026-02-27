using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Bodyguard.CampaignBehaviors
{
	// Token: 0x02000269 RID: 617
	public class PlayerBodyguardBehavior : CampaignBehaviorBase
	{
		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x000BBE7C File Offset: 0x000BA07C
		public CharacterObject Bodyguard
		{
			get
			{
				return this._bodyguard;
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x000BBE84 File Offset: 0x000BA084
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnSaveOverEvent.AddNonSerializedListener(this, new Action<bool, string>(this.OnSaveOver));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
			CampaignEvents.OnQuarterDailyPartyTick.AddNonSerializedListener(this, new Action<MobileParty>(this.OnQuarterDailyPartyTick));
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x000BBEF4 File Offset: 0x000BA0F4
		private void OnPlayerBattleEnd(MapEvent mapEvent)
		{
			bool flag = mapEvent != null && mapEvent.IsPlayerMapEvent && mapEvent.WinningSide != mapEvent.PlayerSide;
			if (flag)
			{
				bool flag2 = PlayerCaptivity.CaptorParty != null && this._bodyguard != null;
				if (flag2)
				{
					this._survivalsCount = LinQuick.WhereQ<MapEventParty>(mapEvent.GetMapEventSide(mapEvent.PlayerSide).Parties, (MapEventParty party) => party.Party == PartyBase.MainParty).First<MapEventParty>().Troops.Count((FlattenedTroopRosterElement unit) => unit.Troop == this._bodyguard && (unit.IsRouted || unit.IsWounded));
					this._capturedSubCommanders = (from unit in LinQuick.WhereQ<FlattenedTroopRosterElement>(LinQuick.WhereQ<MapEventParty>(mapEvent.GetMapEventSide(mapEvent.PlayerSide).Parties, (MapEventParty party) => party.Party == PartyBase.MainParty).First<MapEventParty>().Troops, (FlattenedTroopRosterElement unit) => unit.Troop.IsHero && unit.Troop.HeroObject.IsPlayerCompanion && (unit.IsWounded || unit.IsRouted))
					select unit.Troop.HeroObject).ToList<Hero>();
					bool flag3 = this.CalculateMaxHeroCountToRescue() > 0;
					if (flag3)
					{
						GameMenu.ActivateGameMenu("menu_captivity_rescue_by_bodyguard");
					}
				}
			}
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000BC048 File Offset: 0x000BA248
		private void OnQuarterDailyPartyTick(MobileParty mobileParty)
		{
			bool flag = this._survivalsCount <= 0 || this._bodyguard == null || mobileParty != MobileParty.MainParty || !MobileParty.MainParty.IsActive;
			if (!flag)
			{
				int num = Math.Min(this._survivalsCount, MBRandom.RandomInt(1, 4));
				MobileParty.MainParty.MemberRoster.AddToCounts(this._bodyguard, num, false, 0, 0, true, -1);
				this._survivalsCount -= num;
				Hero captainOfBodyguard = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(MobileParty.MainParty);
				bool flag2 = captainOfBodyguard != null && captainOfBodyguard.PartyBelongedTo == MobileParty.MainParty;
				MBInformationManager.AddQuickInformation(new TextObject(string.Format("禀将军，{0}名{1}回归了我们主队。", OfficialPositionUtilities.NumToChinese(num), this._bodyguard.Name), null), 100, flag2 ? captainOfBodyguard.CharacterObject : null, "");
			}
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x000BC12A File Offset: 0x000BA32A
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddGameMenus(campaignGameStarter);
			this.AddDialogs(campaignGameStarter);
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x000BC140 File Offset: 0x000BA340
		private void OnSaveOver(bool wasSuccessful, string saveName)
		{
			if (wasSuccessful)
			{
				this.SaveBodyguard(saveName);
			}
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x000BC160 File Offset: 0x000BA360
		private void CreateBodyguard()
		{
			string codeDataPath = PathHelper.GetCodeDataPath("bodyguard");
			bool flag = !Directory.Exists(codeDataPath);
			if (flag)
			{
				Directory.CreateDirectory(codeDataPath);
			}
			string xmlPath = codeDataPath + "/bodyguard.xml";
			CharacterObject template = this._template;
			string bodyguardCharacterId = TKCharacterObjectHelper.BodyguardCharacterId;
			string troopName = this._troopName;
			MBReadOnlyList<Equipment> equipmentList = this._equipmentList;
			Equipment battleEquipment;
			if (equipmentList == null)
			{
				battleEquipment = null;
			}
			else
			{
				battleEquipment = equipmentList.FirstOrDefault((Equipment equipment) => equipment != null && !equipment.IsCivilian);
			}
			MBReadOnlyList<Equipment> equipmentList2 = this._equipmentList;
			Equipment civilianEquipment;
			if (equipmentList2 == null)
			{
				civilianEquipment = null;
			}
			else
			{
				civilianEquipment = equipmentList2.FirstOrDefault((Equipment equipment) => equipment != null && equipment.IsCivilian);
			}
			this._bodyguard = TKCharacterObjectHelper.CreateDynamicCharacterObject(template, bodyguardCharacterId, troopName, battleEquipment, civilianEquipment, xmlPath);
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x000BC218 File Offset: 0x000BA418
		private void RenameBodyguard(string newTroopName)
		{
			bool flag = this._bodyguard != null;
			if (flag)
			{
				TKReflectionHelper.SetPrivateFieldValue<BasicCharacterObject, TextObject>(this._bodyguard, "_basicName", new TextObject(newTroopName, null));
			}
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x000BC250 File Offset: 0x000BA450
		private void SaveBodyguard(string saveName)
		{
			bool flag = this._bodyguard != null;
			if (flag)
			{
				string codeDataPath = PathHelper.GetCodeDataPath("bodyguard");
				bool flag2 = !Directory.Exists(codeDataPath);
				if (flag2)
				{
					Directory.CreateDirectory(codeDataPath);
				}
				string str = TKCharacterObjectHelper.GenerateSixUniqueCode(saveName);
				string xmlPath = codeDataPath + "/" + str + "_bodyguard.xml";
				CharacterObject bodyguard = this._bodyguard;
				bool flag3;
				if (bodyguard != null && bodyguard.StringId != null && bodyguard.Name != null)
				{
					if (this._bodyguard.AllEquipments.Any((Equipment equipment) => !equipment.IsCivilian))
					{
						flag3 = this._bodyguard.AllEquipments.Any((Equipment equipment) => equipment.IsCivilian);
						goto IL_CD;
					}
				}
				flag3 = false;
				IL_CD:
				bool flag4 = flag3;
				if (flag4)
				{
					MBReadOnlyList<Equipment> allEquipments = this._bodyguard.AllEquipments;
					Equipment equipment3;
					if (allEquipments == null)
					{
						equipment3 = null;
					}
					else
					{
						equipment3 = allEquipments.FirstOrDefault((Equipment equipment) => !equipment.IsCivilian);
					}
					Equipment battleEquipment = equipment3;
					MBReadOnlyList<Equipment> allEquipments2 = this._bodyguard.AllEquipments;
					Equipment equipment2;
					if (allEquipments2 == null)
					{
						equipment2 = null;
					}
					else
					{
						equipment2 = allEquipments2.FirstOrDefault((Equipment equipment) => equipment.IsCivilian);
					}
					Equipment civilianEquipment = equipment2;
					this._bodyguard.Serialize(this._bodyguard.StringId, this._bodyguard.Name.ToString(), battleEquipment, civilianEquipment, xmlPath);
				}
				else
				{
					TKLog.Instance.Warning("无法序列化亲卫，因为某些参数为 null");
				}
			}
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x000BC3E8 File Offset: 0x000BA5E8
		private void AddGameMenus(CampaignGameStarter gameSystemInitializer)
		{
			gameSystemInitializer.AddGameMenu("menu_captivity_rescue_by_bodyguard", "{=dJ8Yk1p0}战局不利，{BODYGUARD_NAME}提议护送你和副官从乱军中杀出撤离！", new OnInitDelegate(this.game_menu_rescue_by_guard_on_init), 0, 0, null);
			gameSystemInitializer.AddGameMenuOption("menu_captivity_rescue_by_bodyguard", "mno_bodyguard_rescue", "{=j8g12LtW}事不可为，我等一并杀出重围！", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 4;
				return true;
			}, delegate(MenuCallbackArgs <p0>)
			{
				float num = (float)this._survivalsCount;
				float bodyguardRescueHeroCost = this.GetBodyguardRescueHeroCost();
				num -= bodyguardRescueHeroCost;
				bool flag = num > 0f;
				if (flag)
				{
					PlayerCaptivity.EndCaptivity();
				}
				else
				{
					GameMenu.ExitToLast();
				}
				int num2 = 0;
				while (num2 < this._capturedSubCommanders.Count && (num -= bodyguardRescueHeroCost) > 0f)
				{
					Hero hero = this._capturedSubCommanders[num2++];
					EndCaptivityAction.ApplyByEscape(hero, null);
					hero.ChangeState(1);
					AddHeroToPartyAction.Apply(hero, MobileParty.MainParty, true);
				}
				int num3 = (int)Math.Floor((double)num);
				bool flag2 = num3 > 0;
				if (flag2)
				{
					MobileParty.MainParty.MemberRoster.AddToCounts(this._bodyguard, num3, false, num3, 0, true, -1);
				}
				this._survivalsCount = 0;
				this.StartRescueBattle();
			}, true, -1, false, null);
			gameSystemInitializer.AddGameMenuOption("menu_captivity_rescue_by_bodyguard", "mno_bodyguard_retreat", "{=h7K2l5zN}本将自有办法脱困，尔等需得周护自身，日后重聚！", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 24;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.ExitToLast();
				this.HandleRescueRetreat();
			}, true, -1, false, null);
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x000BC4A0 File Offset: 0x000BA6A0
		private int CalculateMaxHeroCountToRescue()
		{
			Hero captainOfBodyguard = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(MobileParty.MainParty);
			bool flag = captainOfBodyguard == null || !captainOfBodyguard.IsAlive;
			int result;
			if (flag)
			{
				result = this._survivalsCount / 3;
			}
			else
			{
				bool flag2 = captainOfBodyguard.GetSkillValue(DefaultSkills.Leadership) < 80;
				if (flag2)
				{
					result = this._survivalsCount / 2;
				}
				else
				{
					bool flag3 = captainOfBodyguard.GetSkillValue(DefaultSkills.Leadership) < 150;
					if (flag3)
					{
						result = (int)((double)((float)this._survivalsCount) / 1.5);
					}
					else
					{
						result = this._survivalsCount;
					}
				}
			}
			return result;
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x000BC53C File Offset: 0x000BA73C
		private float GetBodyguardRescueHeroCost()
		{
			Hero captainOfBodyguard = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(MobileParty.MainParty);
			bool flag = captainOfBodyguard == null || !captainOfBodyguard.IsAlive;
			float result;
			if (flag)
			{
				result = 3f;
			}
			else
			{
				bool flag2 = captainOfBodyguard.GetSkillValue(DefaultSkills.Leadership) < 80;
				if (flag2)
				{
					result = 2f;
				}
				else
				{
					bool flag3 = captainOfBodyguard.GetSkillValue(DefaultSkills.Leadership) < 150;
					if (flag3)
					{
						result = 1.5f;
					}
					else
					{
						result = 1f;
					}
				}
			}
			return result;
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x000BC5C4 File Offset: 0x000BA7C4
		private int GetHeroesCountNeedRescue()
		{
			return 1 + this._capturedSubCommanders.Count;
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x000BC5E4 File Offset: 0x000BA7E4
		private void game_menu_rescue_by_guard_on_init(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("BODYGUARD_NAME", this._bodyguard.Name, false);
			int heroesCountNeedRescue = this.GetHeroesCountNeedRescue();
			int number = (int)Math.Ceiling((double)((float)heroesCountNeedRescue * this.GetBodyguardRescueHeroCost()));
			args.Tooltip = new TextObject("预计会有" + OfficialPositionUtilities.NumToChinese(number) + "名亲卫葬身乱军。", null);
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x000BC642 File Offset: 0x000BA842
		private void StartRescueBattle()
		{
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x000BC645 File Offset: 0x000BA845
		private void HandleRescueRetreat()
		{
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x000BC648 File Offset: 0x000BA848
		private void AddDialogs(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddPlayerLine("companion_start_bodyguard", "hero_main_options", "companion_bodyguard_pretalk", "{=xxxx}关于亲卫营的事务...", delegate()
			{
				Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
				bool flag = oneToOneConversationHero == null;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = Campaign.Current.BodyguardComponent().IsCaptainOfBodyguard(oneToOneConversationHero, MobileParty.MainParty);
					result = flag2;
				}
				return result;
			}, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_pretalk", "companion_bodyguard_pretalk", "companion_bodyguard_options", "{=xxxx}请将军指教。", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_talk_assemble", "companion_bodyguard_options", "companion_bodyguard_try_assemble", "{=xxxx}{COMPANION_NAME}，我希望以你为亲卫统领来组建亲卫营！", delegate()
			{
				bool flag = this._bodyguard == null;
				bool result;
				if (flag)
				{
					Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
					MBTextManager.SetTextVariable("COMPANION_NAME", oneToOneConversationHero.Name, false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_reject_pick_soldier_00", "companion_bodyguard_try_assemble", "companion_bodyguard_assemble_reject_pick_soldier_01", "{=xxxx}多谢将军信任！只是现如今军中多为新募之卒，恐难堪护卫将军之重责。", () => this._bodyguard == null && !this.GetTroopsFitForBodyguard(PlayerBodyguardBehavior.MinTroopTier).Any<TroopRosterElement>(), null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_reject_pick_soldier_01", "companion_bodyguard_assemble_reject_pick_soldier_01", "companion_bodyguard_cancel_assemble", "{=xxxx}只得多加训练，兼以战遴选有能之士，方得以组建精锐以护左右。", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_cancel_assemble", "companion_bodyguard_cancel_assemble", "start", "{=xxxx}所言极是，那么此事变日后再议罢！", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_reject_exceed_limit_00", "companion_bodyguard_try_assemble", "companion_bodyguard_assemble_reject_exceed_limit_01", "{=xxxx}多谢将军信任！只是按照军制，我部尚没有资格组建亲卫。", delegate()
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				return this._bodyguard == null && this.GetTroopsFitForBodyguard(PlayerBodyguardBehavior.MinTroopTier).Count > 0 && !heroActiveMilitaryOP.IsHighLevelMilitaryOP();
			}, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_reject_exceed_limit_01", "companion_bodyguard_assemble_reject_exceed_limit_01", "companion_bodyguard_assemble_reject_exceed_limit_02", "{=xxxx}据我军军制，想要获取组建亲卫的资格，需要您至少被授予中郎将级别的廷臣官职。", null, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_reject_exceed_limit_02", "companion_bodyguard_assemble_reject_exceed_limit_02", "companion_bodyguard_assemble_reject_exceed_limit_ack", "{=xxxx}另一方面，提升将军您的家族等级，则可以帮助提升被允许的亲卫营规模。", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_assemble_reject_exceed_limit_ack", "companion_bodyguard_assemble_reject_exceed_limit_ack", "companion_bodyguard_pretalk", "{=xxxx}本将知道了，那么此事变日后再议罢！", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_ask_pick_soldier", "companion_bodyguard_try_assemble", "companion_bodyguard_assemble_pick_soldier", "{=xxxx}多谢将军信任！未知将军欲以军中何种锐卒以为亲卫？", delegate()
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				return this._bodyguard == null && this.GetTroopsFitForBodyguard(PlayerBodyguardBehavior.MinTroopTier).Count > 0 && heroActiveMilitaryOP.IsHighLevelMilitaryOP();
			}, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_assemble_pick_soldier", "companion_bodyguard_assemble_pick_soldier", "companion_bodyguard_assemble_ask_armament", "{=xxxx}待我思之...", null, delegate()
			{
				TextObject textObject = new TextObject("{=xxxx}遴选精锐", null);
				TextObject textObject2 = new TextObject("{=xxxx}选择想要提拔为亲卫的精锐之士", null);
				TextObject textObject3 = new TextObject("{=xxxx}确认", null);
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(textObject.ToString(), textObject2.ToString(), this.InquiryElementsTroopsFitForBodyGuard(PlayerBodyguardBehavior.MinTroopTier), false, 1, 1, textObject3.ToString(), null, delegate(List<InquiryElement> selectedTroops)
				{
					InquiryElement inquiryElement = selectedTroops.FirstOrDefault<InquiryElement>();
					bool flag = inquiryElement != null;
					if (flag)
					{
						this._template = (inquiryElement.Identifier as CharacterObject);
					}
				}, null, "", false), false, false);
			}, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_ask_armament", "companion_bodyguard_assemble_ask_armament", "companion_bodyguard_assemble_confirm_armament", "{=xxxx}既如此，未知亲卫营的武备制式该当如何？", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_assemble_confirm_armament", "companion_bodyguard_assemble_confirm_armament", "companion_bodyguard_armament_list_ack00", "{=xxxx}待我列出清单。", null, delegate()
			{
				this.OpenScreenAsBodyguardEquipments(PlayerBodyguardBehavior.MinTroopTierEquipmentSelection, this._template);
			}, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_armament_list_ack00", "companion_bodyguard_armament_list_ack00", "companion_bodyguard_armament_list_ack01", "{=xxxx}既如此，未知亲卫营的武备制式该当如何？", null, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_armament_list_ack01", "companion_bodyguard_armament_list_ack01", "companion_bodyguard_armament_list_ack02", "{=xxxx}了然。我亲卫营之锐卒，其武备制式如下：\n\n{BODYGUARD_ARMAMENT_LIST}", delegate()
			{
				Equipment equipment2 = this._equipmentList.FirstOrDefault((Equipment equipment) => !equipment.IsCivilian);
				bool flag = equipment2 == null;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					string text = this.GenerateBodyguardEquipmentDescription(equipment2);
					MBTextManager.SetTextVariable("BODYGUARD_ARMAMENT_LIST", text, false);
					result = true;
				}
				return result;
			}, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_armament_list_ack02", "companion_bodyguard_armament_list_ack02", "companion_bodyguard_armament_price", "{=xxxx}其常服制式如下：\n\n{BODYGUARD_ARMAMENT_LIST}", delegate()
			{
				Equipment equipment2 = this._equipmentList.First((Equipment equipment) => equipment.IsCivilian);
				string text = this.GenerateBodyguardEquipmentDescription(equipment2);
				MBTextManager.SetTextVariable("BODYGUARD_ARMAMENT_LIST", text, false);
				return true;
			}, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_armament_price", "companion_bodyguard_armament_price", "companion_bodyguard_armament_done", "{=xxxx}依照此等制式，每名亲卫之武备共需钱<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">{PER_BODYGUARD_GOLD}。", delegate()
			{
				MBTextManager.SetTextVariable("PER_BODYGUARD_GOLD", OfficialPositionUtilities.NumToChinese(this._equipmentsTotalPrice), false);
				return true;
			}, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_armament_done", "companion_bodyguard_armament_done", "companion_bodyguard_ask_name", "{=xxxx}属下即刻将此武备清单交予军需官进行记录，以待所需。", null, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_ask_name", "companion_bodyguard_ask_name", "companion_bodyguard_give_name", "{=xxxx}还有一事。\n\n请教将军我等亲卫之营号？", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_give_name", "companion_bodyguard_give_name", "companion_bodyguard_assemble_done", "{=xxxx}就叫做...", null, delegate()
			{
				InformationManager.ShowTextInquiry(new TextInquiryData("亲卫营", "组建的亲卫营命名为：", true, false, "确认", string.Empty, delegate(string bodyguardTroopName)
				{
					this._troopName = bodyguardTroopName;
				}, null, false, delegate(string name)
				{
					bool flag = name.Length <= 0;
					Tuple<bool, string> result;
					if (flag)
					{
						result = Tuple.Create<bool, string>(false, "亲卫营名号长度至少大于等于1.");
					}
					else
					{
						result = Tuple.Create<bool, string>(true, string.Empty);
					}
					return result;
				}, "", ""), true, false);
			}, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_done_00", "companion_bodyguard_assemble_done", "companion_bodyguard_assemble_done_01", "{=xxxx}还有一事。\n\n请教将军我等亲卫之营号？", null, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_done_01", "companion_bodyguard_assemble_done_01", "companion_bodyguard_assemble_choose_count_options", "{=xxxx}（抱拳）得令！属下即刻选拔可信之士，组建{BODYGUARD_NAME}营！不知将军意欲招募多少名亲卫？", delegate()
			{
				MBTextManager.SetTextVariable("BODYGUARD_NAME", this._troopName, false);
				return true;
			}, delegate()
			{
				this.CreateBodyguard();
				int bodyguardCountLimit = this.GetBodyguardCountLimit();
				bool flag = bodyguardCountLimit > 0;
				if (flag)
				{
					List<IntWrapper> list = new List<IntWrapper>();
					int i;
					for (i = 1; i <= bodyguardCountLimit; i *= 2)
					{
						list.Add(new IntWrapper
						{
							BodyguardMemberCount = i
						});
					}
					bool flag2 = bodyguardCountLimit > i / 2;
					if (flag2)
					{
						list.Add(new IntWrapper
						{
							BodyguardMemberCount = bodyguardCountLimit
						});
					}
					ConversationSentence.SetObjectsToRepeatOver(list, 5);
				}
			}, 100, null);
			campaignGameStarter.AddRepeatablePlayerLine("companion_bodyguard_assemble_choose_count_options", "companion_bodyguard_assemble_choose_count_options", "companion_bodyguard_assemble_done_02", "{=xxxx}{BODYGUARD_ENROLL_COUNT} {BODYGUARD_GOLD}", "其他数量...", "companion_bodyguard_assemble_done_01", delegate()
			{
				IntWrapper intWrapper = ConversationSentence.CurrentProcessedRepeatObject as IntWrapper;
				bool flag = intWrapper != null;
				if (flag)
				{
					ConversationSentence.SelectedRepeatLine.SetTextVariable("BODYGUARD_ENROLL_COUNT", intWrapper.BodyguardMemberCount);
					ConversationSentence.SelectedRepeatLine.SetTextVariable("BODYGUARD_GOLD", "<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">" + (this._equipmentsTotalPrice * intWrapper.BodyguardMemberCount).ToString());
				}
				return true;
			}, delegate()
			{
				IntWrapper intWrapper = ConversationSentence.SelectedRepeatObject as IntWrapper;
				bool flag = intWrapper != null;
				if (flag)
				{
					this._countToEnroll = intWrapper.BodyguardMemberCount;
				}
			}, 100, delegate(out TextObject explanation)
			{
				IntWrapper intWrapper = ConversationSentence.CurrentProcessedRepeatObject as IntWrapper;
				bool flag = intWrapper != null && this._equipmentsTotalPrice * intWrapper.BodyguardMemberCount > Hero.MainHero.Gold;
				bool result;
				if (flag)
				{
					explanation = new TextObject("军资不足以购置所需之武备。", null);
					result = false;
				}
				else
				{
					explanation = TextObject.Empty;
					result = true;
				}
				return result;
			});
			campaignGameStarter.AddPlayerLine("companion_bodyguard_assemble_choose_count_cancel", "companion_bodyguard_assemble_choose_count_options", "companion_bodyguard_pretalk", "{=xxxx}今{BODYGUARD_NAME}营新立。至于招募勇士以充亲卫营一事，可日后再议。", null, new ConversationSentence.OnConsequenceDelegate(this.CreateBodyguard), 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_assemble_done_02", "companion_bodyguard_assemble_done_02", "companion_bodyguard_assemble_done_03", "{=xxxx}遵命！", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_assemble_done_03", "companion_bodyguard_assemble_done_03", "companion_bodyguard_pretalk", "{=xxxx}{BODYGUARD_NAME}营一事就托福给你了，有劳费心。", null, delegate()
			{
				this.CreateBodyguard();
				int number = this.PickSoldiersAsBodyguard(this._countToEnroll);
				MBInformationManager.AddQuickInformation(new TextObject("从士卒中挑选了" + OfficialPositionUtilities.NumToChinese(number) + "名精锐进入了亲卫营。", null), 200, CharacterObject.OneToOneConversationCharacter, "");
			}, 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_talk_enroll", "companion_bodyguard_options", "companion_bodyguard_enroll_ask", "{=xxxx}我希望抽调军中锐卒，补充亲卫营。", delegate()
			{
				bool flag = this._bodyguard == null;
				return !flag;
			}, null, 100, null, null);
			ConversationSentence conversationSentence = campaignGameStarter.AddDialogLine("companion_bodyguard_enroll_reject", "companion_bodyguard_enroll_ask", "companion_bodyguard_enroll_reject_next", "{=xxxx}将军，{BODYGUARD_STATUS_INTRODUCE}依照军制，我等亲卫营目前的限额为{BODYGUARD_COUNT_LIMIT}人。因此暂时无法扩编。", delegate()
			{
				int bodyguardCount = this.GetBodyguardCount();
				int bodyguardCountLimit = this.GetBodyguardCountLimit();
				bool flag = bodyguardCount > 0 && bodyguardCountLimit - bodyguardCount <= 0;
				bool result;
				if (flag)
				{
					TextObject textObject = new TextObject("{=xxxx}现如今我{BODYGUARD_NAME}营编下已有亲卫{BODYGUARD_COUNT}名，", null);
					textObject.SetTextVariable("BODYGUARD_NAME", this._bodyguard.Name);
					textObject.SetTextVariable("BODYGUARD_COUNT", OfficialPositionUtilities.NumToChinese(bodyguardCount));
					MBTextManager.SetTextVariable("BODYGUARD_STATUS_INTRODUCE", textObject, false);
					MBTextManager.SetTextVariable("BODYGUARD_COUNT_LIMIT", OfficialPositionUtilities.NumToChinese(bodyguardCountLimit), false);
					result = true;
				}
				else
				{
					bool flag2 = bodyguardCount <= 0 && bodyguardCountLimit <= 0;
					if (flag2)
					{
						MBTextManager.SetTextVariable("BODYGUARD_STATUS_INTRODUCE", TextObject.Empty, false);
						MBTextManager.SetTextVariable("BODYGUARD_COUNT_LIMIT", OfficialPositionUtilities.NumToChinese(bodyguardCountLimit), false);
						result = true;
					}
					else
					{
						result = false;
					}
				}
				return result;
			}, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_enroll_reject_player_ask_why", "companion_bodyguard_enroll_reject_next", "companion_bodyguard_enroll_reject_explain", "{=xxxx}哦？如何才可以提高我等亲卫营之规模？", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_enroll_reject_explain", "companion_bodyguard_enroll_reject_explain", "companion_bodyguard_enroll_reject_player_understand", "{=xxxx}回将军，想要提高亲卫营之规模，可以通过提升家族名望，抑或是提升廷臣职位。", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_enroll_reject_player_understand", "companion_bodyguard_enroll_reject_player_understand", "companion_bodyguard_pretalk", "{=xxxx}明白了，之后再作计较罢。", null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_enroll_reject_player_ack", "companion_bodyguard_enroll_reject_next", "companion_bodyguard_pretalk", "{=xxxx}明白了，之后再作计较罢。", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_enroll_reject_not_enough_soldier", "companion_bodyguard_enroll_ask", "companion_bodyguard_enroll_reject_player_understand", "{=xxxx}回将军，此刻军中并无更多悍卒可供挑选。我等仍需训率士卒，以强军力。", delegate()
			{
				int soldiersCountFitForBodyguard = this.GetSoldiersCountFitForBodyguard();
				return soldiersCountFitForBodyguard <= 0;
			}, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_enroll_reject_not_enough_money", "companion_bodyguard_enroll_ask", "companion_bodyguard_enroll_reject_player_understand", "{=xxxx}回将军，每名亲卫之武备共需钱<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">{PER_BODYGUARD_GOLD}。\n此刻军中虽有锐卒足以担任亲卫，然军中钱财紧缺，并不足以购置亲卫之武备。", delegate()
			{
				int bodyguardCount = this.GetBodyguardCount();
				int bodyguardCountLimit = this.GetBodyguardCountLimit();
				int soldiersCountFitForBodyguard = this.GetSoldiersCountFitForBodyguard();
				bool flag = soldiersCountFitForBodyguard > 0 && bodyguardCountLimit - bodyguardCount > 0 && Hero.MainHero.Gold < this._equipmentsTotalPrice;
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("PER_BODYGUARD_GOLD", OfficialPositionUtilities.NumToChinese(this._equipmentsTotalPrice), false);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_enroll_ask_count", "companion_bodyguard_enroll_ask", "companion_bodyguard_enroll_count_options", "{=xxxx}{BODYGUARD_STATUS_INTRODUCE}依照军制，我等亲卫营目前的限额为{BODYGUARD_COUNT_LIMIT}人。未知将军此次想要遴选多少名锐卒？", delegate()
			{
				int soldiersCountFitForBodyguard = this.GetSoldiersCountFitForBodyguard();
				bool flag = soldiersCountFitForBodyguard <= 0;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					int bodyguardCount = this.GetBodyguardCount();
					int bodyguardCountLimit = this.GetBodyguardCountLimit();
					bool flag2 = bodyguardCountLimit - bodyguardCount > 0 && Hero.MainHero.Gold >= this._equipmentsTotalPrice;
					if (flag2)
					{
						TextObject textObject = new TextObject("{=xxxx}目前我{BODYGUARD_NAME}营编下共有亲卫{BODYGUARD_COUNT}名。", null);
						textObject.SetTextVariable("BODYGUARD_NAME", this._bodyguard.Name);
						textObject.SetTextVariable("BODYGUARD_COUNT", OfficialPositionUtilities.NumToChinese(bodyguardCount));
						MBTextManager.SetTextVariable("BODYGUARD_STATUS_INTRODUCE", textObject, false);
						MBTextManager.SetTextVariable("BODYGUARD_COUNT_LIMIT", OfficialPositionUtilities.NumToChinese(bodyguardCountLimit), false);
						result = true;
					}
					else
					{
						bool flag3 = bodyguardCount <= 0 && bodyguardCountLimit > 0 && Hero.MainHero.Gold >= this._equipmentsTotalPrice;
						if (flag3)
						{
							MBTextManager.SetTextVariable("BODYGUARD_STATUS_INTRODUCE", TextObject.Empty, false);
							MBTextManager.SetTextVariable("BODYGUARD_COUNT_LIMIT", OfficialPositionUtilities.NumToChinese(bodyguardCountLimit), false);
							result = true;
						}
						else
						{
							result = false;
						}
					}
				}
				return result;
			}, delegate()
			{
				int bodyguardCount = this.GetBodyguardCount();
				int bodyguardCountLimit = this.GetBodyguardCountLimit();
				int soldiersCountFitForBodyguard = this.GetSoldiersCountFitForBodyguard();
				int num = Math.Min(soldiersCountFitForBodyguard, bodyguardCountLimit - bodyguardCount);
				bool flag = num > 0;
				if (flag)
				{
					List<IntWrapper> list = new List<IntWrapper>();
					int i;
					for (i = 1; i <= num; i *= 2)
					{
						list.Add(new IntWrapper
						{
							BodyguardMemberCount = i
						});
					}
					bool flag2 = num > i / 2;
					if (flag2)
					{
						list.Add(new IntWrapper
						{
							BodyguardMemberCount = num
						});
					}
					ConversationSentence.SetObjectsToRepeatOver(list, 5);
				}
			}, 100, null);
			campaignGameStarter.AddRepeatablePlayerLine("companion_bodyguard_enroll_count_options", "companion_bodyguard_enroll_count_options", "companion_bodyguard_enroll_new_members", "{=xxxx}{BODYGUARD_ENROLL_COUNT} {BODYGUARD_GOLD}", "其他数量...", "companion_bodyguard_enroll_ask", delegate()
			{
				IntWrapper intWrapper = ConversationSentence.CurrentProcessedRepeatObject as IntWrapper;
				ConversationSentence.SelectedRepeatLine.SetTextVariable("BODYGUARD_ENROLL_COUNT", intWrapper.BodyguardMemberCount);
				ConversationSentence.SelectedRepeatLine.SetTextVariable("BODYGUARD_GOLD", "<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">" + (this._equipmentsTotalPrice * intWrapper.BodyguardMemberCount).ToString());
				return true;
			}, delegate()
			{
				IntWrapper intWrapper = ConversationSentence.SelectedRepeatObject as IntWrapper;
				this._countToEnroll = intWrapper.BodyguardMemberCount;
			}, 100, delegate(out TextObject explanation)
			{
				IntWrapper intWrapper = ConversationSentence.CurrentProcessedRepeatObject as IntWrapper;
				bool flag = this._equipmentsTotalPrice * intWrapper.BodyguardMemberCount > Hero.MainHero.Gold;
				bool result;
				if (flag)
				{
					explanation = new TextObject("军资不足以购置所需之武备。", null);
					result = false;
				}
				else
				{
					explanation = TextObject.Empty;
					result = true;
				}
				return result;
			});
			campaignGameStarter.AddDialogLine("companion_bodyguard_enroll_new_members", "companion_bodyguard_enroll_new_members", "companion_bodyguard_enroll_new_members_ack", "{=xxxx}得令！属下这就去遴选士卒，以补充{BODYGUARD_NAME}营。", delegate()
			{
				MBTextManager.SetTextVariable("BODYGUARD_NAME", this._bodyguard.Name, false);
				return true;
			}, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_enroll_new_members_ack", "companion_bodyguard_enroll_new_members_ack", "companion_bodyguard_pretalk", "{=xxxx}有劳了。", null, delegate()
			{
				this.CreateBodyguard();
				int number = this.PickSoldiersAsBodyguard(this._countToEnroll);
				MBInformationManager.AddQuickInformation(new TextObject("从士卒中挑选了" + OfficialPositionUtilities.NumToChinese(number) + "名精锐进入了亲卫营。", null), 200, CharacterObject.OneToOneConversationCharacter, "");
			}, 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_talk_rename", "companion_bodyguard_options", "companion_bodyguard_rename_troop", "{=xxxx}我希望更改亲卫营的营号。", delegate()
			{
				bool flag = this._bodyguard == null;
				return !flag;
			}, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_rename_troop_ask_new_name", "companion_bodyguard_rename_troop", "companion_bodyguard_rename_troop_think_new_name", "{=xxxx}请将军示下。", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_rename_troop_think_new_name", "companion_bodyguard_rename_troop_think_new_name", "companion_bodyguard_rename_troop_confirm", "{=xxxx}新的营号是...", null, delegate()
			{
				InformationManager.ShowTextInquiry(new TextInquiryData("亲卫营", "更改亲卫营营号为：", true, false, "确认", string.Empty, delegate(string bodyguardTroopName)
				{
					this._troopName = bodyguardTroopName;
				}, null, false, delegate(string name)
				{
					bool flag = name.Length <= 0;
					Tuple<bool, string> result;
					if (flag)
					{
						result = Tuple.Create<bool, string>(false, "亲卫营名号长度至少大于等于1.");
					}
					else
					{
						result = Tuple.Create<bool, string>(true, string.Empty);
					}
					return result;
				}, "", ""), true, false);
			}, 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_rename_troop_think_new_name", "companion_bodyguard_rename_troop_think_new_name", "companion_bodyguard_pretalk", "{=xxxx}新的营号日后再议，今日暂且作罢。", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_rename_troop_confirm", "companion_bodyguard_rename_troop_confirm", "companion_bodyguard_rename_troop_confirm_01", "{=xxxx}未知将军心中的新营号是？", null, null, 100, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_rename_troop_confirm_01", "companion_bodyguard_rename_troop_confirm_01", "companion_bodyguard_pretalk", "{=xxxx}（抱拳）多谢将军赐以新的营号！", null, delegate()
			{
				this.RenameBodyguard(this._troopName);
				this.CreateBodyguard();
			}, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_talk_update_armament", "companion_bodyguard_options", "companion_bodyguard_modify_equipments", "{=xxxx}我希望更改亲卫营的武备编制。", delegate()
			{
				bool flag = this._bodyguard == null;
				return !flag;
			}, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_modify_equipments_ask", "companion_bodyguard_modify_equipments", "companion_bodyguard_modify_equipments_ask_answer", "{=xxxx}请将军示下。", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_modify_equipments_ask_answer", "companion_bodyguard_modify_equipments_ask_answer", "companion_bodyguard_modify_equipments_action", "{=xxxx}亲卫营的新武备制式应当是...", null, delegate()
			{
				this.OpenScreenAsBodyguardEquipments(PlayerBodyguardBehavior.MinTroopTierEquipmentSelection, this._bodyguard);
			}, 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_modify_equipments_ask_answer_cancel", "companion_bodyguard_modify_equipments_ask_answer", "companion_bodyguard_pretalk", "{=xxxx}我尚未考虑周全，此时押后再议。", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_modify_equipments_action_done", "companion_bodyguard_modify_equipments_action", "companion_bodyguard_modify_equipments_done", "{=xxxx}属下已一一记录，稍后便会为我{BODYGUARD_NAME}营采购新式武备。", delegate()
			{
				MBTextManager.SetTextVariable("BODYGUARD_NAME", this._bodyguard.Name, false);
				return true;
			}, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_modify_equipments_done", "companion_bodyguard_modify_equipments_done", "companion_bodyguard_pretalk", "{=xxxx}好，就按此进行吧。", null, delegate()
			{
				bool flag = this._equipmentList != null;
				if (flag)
				{
					MBEquipmentRoster privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<BasicCharacterObject, MBEquipmentRoster>(this._bodyguard, "_equipmentRoster");
					MBList<Equipment> mblist = new MBList<Equipment>();
					mblist.AddRange(this._equipmentList);
					TKReflectionHelper.SetPrivateFieldValue<MBEquipmentRoster, MBReadOnlyList<Equipment>>(privateFieldValue, "_equipments", mblist);
					MBInformationManager.AddQuickInformation(new TextObject("亲卫营的武备制式已更改。", null), 200, CharacterObject.OneToOneConversationCharacter, "");
				}
			}, 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_talk_disband", "companion_bodyguard_options", "companion_bodyguard_disband", "{=xxxx}我希望解散亲卫营。", delegate()
			{
				bool flag = this._bodyguard == null;
				return !flag;
			}, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_disband_ask", "companion_bodyguard_disband", "companion_bodyguard_disband_answer", "{=xxxx}将军，是否真要解散我等亲卫营？", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_disband_confirm", "companion_bodyguard_disband_answer", "companion_bodyguard_disband_finalize", "{=xxxx}是的，我已经决定了。", null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_disband_cancel", "companion_bodyguard_disband_answer", "companion_bodyguard_pretalk", "{=xxxx}不，还是算了。", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("companion_bodyguard_disband_finalize", "companion_bodyguard_disband_finalize", "companion_bodyguard_pretalk", "{=xxxx}谨遵将军号令，我等即刻解散亲卫营。", null, delegate()
			{
				this.DisbandBodyguard();
				MBInformationManager.AddQuickInformation(new TextObject("亲卫营已解散。", null), 200, CharacterObject.OneToOneConversationCharacter, "");
			}, 100, null);
			campaignGameStarter.AddPlayerLine("companion_bodyguard_talk_exit", "companion_bodyguard_options", "start", "{=xxxx}我们稍后再议。", null, null, 100, null, null);
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x000BCF58 File Offset: 0x000BB158
		private void DisbandBodyguard()
		{
			bool flag = this._bodyguard != null;
			if (flag)
			{
				TroopRosterElement troopRosterElement = (from troop in MobileParty.MainParty.MemberRoster.GetTroopRoster()
				where troop.Character == this._bodyguard
				select troop).FirstOrDefault<TroopRosterElement>();
				bool flag2 = troopRosterElement.Character != null;
				if (flag2)
				{
					int num = troopRosterElement.Number;
					MobileParty.MainParty.MemberRoster.RemoveTroop(this._bodyguard, num, default(UniqueTroopDescriptor), 0);
					List<TroopRosterElement> list = (from troop in MobileParty.MainParty.MemberRoster.GetTroopRoster()
					where troop.Character.IsFemale == this._bodyguard.IsFemale && troop.Character != this._bodyguard
					orderby troop.Character.Tier descending
					select troop).Take(2).ToList<TroopRosterElement>();
					while (num > 0 && list.Count > 0)
					{
						int index = MBRandom.RandomInt(list.Count);
						TroopRosterElement troopRosterElement2 = list[index];
						MobileParty.MainParty.MemberRoster.AddToCounts(troopRosterElement2.Character, 1, false, 0, 0, true, -1);
						num--;
						bool flag3 = num <= 0;
						if (flag3)
						{
							break;
						}
					}
				}
				Campaign.Current.ObjectManager.UnregisterObject(this._bodyguard);
				this._bodyguard = null;
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x000BD0B0 File Offset: 0x000BB2B0
		private List<InquiryElement> InquiryElementsTroopsFitForBodyGuard(int minTier)
		{
			List<InquiryElement> list = new List<InquiryElement>();
			foreach (TroopRosterElement troopRosterElement in this.GetTroopsFitForBodyguard(minTier))
			{
				ImageIdentifier imageIdentifier = (troopRosterElement.Character == null) ? null : new ImageIdentifier(CharacterCode.CreateFrom(troopRosterElement.Character));
				CharacterObject[] upgradeTargets = troopRosterElement.Character.UpgradeTargets;
				bool flag = upgradeTargets.Length == 0;
				if (flag)
				{
					list.Add(new InquiryElement(troopRosterElement.Character, troopRosterElement.Character.Name.ToString() + " 等阶-" + OfficialPositionUtilities.NumToChinese(troopRosterElement.Character.Tier), imageIdentifier));
				}
			}
			return list;
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x000BD188 File Offset: 0x000BB388
		private void OpenScreenAsBodyguardEquipments(int minTier, CharacterObject bodyguardTemplate)
		{
			this._inventoryLogic = new InventoryLogic(null);
			ItemRoster itemRoster = new ItemRoster();
			IEnumerable<TroopRosterElement> troopRoster = MobileParty.MainParty.MemberRoster.GetTroopRoster();
			Func<TroopRosterElement, bool> <>9__0;
			Func<TroopRosterElement, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((TroopRosterElement troop) => troop.Character.Tier >= minTier && troop.Character != bodyguardTemplate));
			}
			foreach (TroopRosterElement troopRosterElement in troopRoster.Where(predicate))
			{
				bool flag = troopRosterElement.Character != bodyguardTemplate;
				if (flag)
				{
					Equipment equipment = troopRosterElement.Character.Equipment;
					for (int i = 0; i < 12; i++)
					{
						EquipmentElement equipmentFromSlot = equipment.GetEquipmentFromSlot(i);
						bool flag2 = equipmentFromSlot.Item != null;
						if (flag2)
						{
							itemRoster.AddToCounts(equipmentFromSlot, 1);
						}
					}
				}
			}
			ItemRoster itemRoster2 = new ItemRoster();
			TroopRoster troopRoster2 = new TroopRoster(PartyBase.MainParty);
			this._tempHeroObjectForEquipmentSelection = HeroCreator.CreateSpecialHero(bodyguardTemplate, null, Clan.PlayerClan, Clan.PlayerClan, (int)bodyguardTemplate.Age);
			this._tempHeroObjectForEquipmentSelection.SetName(new TextObject("亲卫", null), new TextObject("亲卫", null));
			TKReflectionHelper.SetPrivateFieldValue<InventoryManager, InventoryLogic>(InventoryManager.Instance, "_inventoryLogic", this._inventoryLogic);
			troopRoster2.AddToCounts(this._tempHeroObjectForEquipmentSelection.CharacterObject, 1, false, 0, 0, true, -1);
			TKBodyguardMarketData tkbodyguardMarketData = new TKBodyguardMarketData();
			InventoryManager.InventoryCategoryType inventoryCategoryType = -1;
			TextObject textObject = new TextObject("亲卫武备库", null);
			this._inventoryLogic.Initialize(itemRoster, itemRoster2, troopRoster2, false, false, this._tempHeroObjectForEquipmentSelection.CharacterObject, inventoryCategoryType, tkbodyguardMarketData, false, textObject, null, null);
			TKReflectionHelper.SetPrivateFieldValue<InventoryManager, InventoryLogic>(InventoryManager.Instance, "_inventoryLogic", this._inventoryLogic);
			InventoryManager.DoneLogicExtrasDelegate value = new InventoryManager.DoneLogicExtrasDelegate(this.InventoryDoneLogic);
			TKReflectionHelper.SetPrivateFieldValue<InventoryManager, InventoryManager.DoneLogicExtrasDelegate>(InventoryManager.Instance, "_doneLogicExtrasDelegate", value);
			InventoryState inventoryState = Game.Current.GameStateManager.CreateState<InventoryState>();
			inventoryState.InitializeLogic(this._inventoryLogic);
			Game.Current.GameStateManager.PushState(inventoryState, 0);
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x000BD3C4 File Offset: 0x000BB5C4
		private void InventoryDoneLogic()
		{
			MBInformationManager.AddQuickInformation(new TextObject("选择了亲卫的武备", null), 0, null, "");
			bool flag = this._inventoryLogic != null;
			if (flag)
			{
				this._equipmentList = Extensions.ToMBList<Equipment>(this._inventoryLogic.InitialEquipmentCharacter.AllEquipments);
				this._equipmentsTotalPrice = this.CalculateBodyguardEquipmentPrice(this._equipmentList);
			}
			this._tempHeroObjectForEquipmentSelection.ChangeState(6);
			this._tempHeroObjectForEquipmentSelection.Clan = null;
			TKReflectionHelper.GetPrivateFieldValue<CampaignObjectManager, MBList<Hero>>(Campaign.Current.CampaignObjectManager, "_aliveHeroes").Remove(this._tempHeroObjectForEquipmentSelection);
			typeof(CampaignObjectManager).GetMethod("UnregisterDeadHero", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(Campaign.Current.CampaignObjectManager, new object[]
			{
				this._tempHeroObjectForEquipmentSelection
			});
			Campaign.Current.ObjectManager.UnregisterObject(this._tempHeroObjectForEquipmentSelection.CharacterObject);
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x000BD4B0 File Offset: 0x000BB6B0
		private int CalculateBodyguardEquipmentPrice(MBReadOnlyList<Equipment> bodyguardEquipmentList)
		{
			TKBodyguardMarketData bodyguardEquipmentPriceCalculator = new TKBodyguardMarketData();
			int bodyguardEquipmentsTotalPrice = 0;
			bodyguardEquipmentList.ForEach(delegate(Equipment equipment)
			{
				for (int i = 0; i < 12; i++)
				{
					EquipmentElement equipmentFromSlot = equipment.GetEquipmentFromSlot(i);
					bool flag = equipmentFromSlot.Item != null;
					if (flag)
					{
						bodyguardEquipmentsTotalPrice += bodyguardEquipmentPriceCalculator.GetPrice(equipmentFromSlot, MobileParty.MainParty, true, PartyBase.MainParty);
					}
				}
			});
			return bodyguardEquipmentsTotalPrice;
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x000BD4F4 File Offset: 0x000BB6F4
		private List<TroopRosterElement> GetTroopsFitForBodyguard(int minTier)
		{
			return (from troop in MobileParty.MainParty.MemberRoster.GetTroopRoster()
			where troop.Character.IsSoldier && troop.Character.Tier >= minTier && troop.Character != this._bodyguard
			select troop).ToList<TroopRosterElement>();
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x000BD540 File Offset: 0x000BB740
		private int PickSoldiersAsBodyguard(int soldiersCount)
		{
			int num = 0;
			List<TroopRosterElement> list = this.GetTroopsFitForBodyguard(PlayerBodyguardBehavior.MinTroopTier);
			list = (from troop in list
			where troop.Character.IsFemale == this._bodyguard.IsFemale
			select troop).ToList<TroopRosterElement>();
			for (;;)
			{
				bool flag;
				if (soldiersCount > 0)
				{
					flag = (list.Sum((TroopRosterElement troop) => troop.Number - troop.WoundedNumber) > 0);
				}
				else
				{
					flag = false;
				}
				if (!flag)
				{
					break;
				}
				int index = MBRandom.RandomInt(list.Count);
				TroopRosterElement troopRosterElement = list[index];
				bool flag2 = troopRosterElement.Number - troopRosterElement.WoundedNumber > 0;
				if (flag2)
				{
					MobileParty.MainParty.MemberRoster.AddToCounts(troopRosterElement.Character, -1, false, 0, 0, true, -1);
					MobileParty.MainParty.MemberRoster.AddToCounts(this._bodyguard, 1, false, 0, 0, true, -1);
					soldiersCount--;
					num++;
					bool flag3 = MobileParty.MainParty.MemberRoster.GetTroopCount(troopRosterElement.Character) <= 0;
					if (flag3)
					{
						list.RemoveAt(index);
					}
				}
			}
			GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, num * this._equipmentsTotalPrice, true);
			return num;
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x000BD66C File Offset: 0x000BB86C
		public int GetBodyguardCountLimit()
		{
			int num = Clan.PlayerClan.Tier * 2;
			int num2 = Hero.MainHero.IsKingdomLeader ? 4 : 0;
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			int num3 = Math.Max(0, (int)(heroActiveMilitaryOP.Level - 8U));
			return num + num2 + num3;
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x000BD6C8 File Offset: 0x000BB8C8
		public int GetBodyguardCount()
		{
			bool flag = this._bodyguard == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				TroopRosterElement troopRosterElement = MobileParty.MainParty.MemberRoster.GetTroopRoster().FirstOrDefault((TroopRosterElement troop) => troop.Character == this._bodyguard);
				bool flag2 = troopRosterElement.Character == null;
				if (flag2)
				{
					result = 0;
				}
				else
				{
					result = troopRosterElement.Number;
				}
			}
			return result;
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x000BD724 File Offset: 0x000BB924
		private int GetSoldiersCountFitForBodyguard()
		{
			bool flag = this._bodyguard == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				List<TroopRosterElement> source = this.GetTroopsFitForBodyguard(PlayerBodyguardBehavior.MinTroopTier);
				source = (from troop in source
				where troop.Character.IsFemale == this._bodyguard.IsFemale
				select troop).ToList<TroopRosterElement>();
				result = source.Sum((TroopRosterElement troop) => troop.Number);
			}
			return result;
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x000BD790 File Offset: 0x000BB990
		private string GenerateBodyguardEquipmentDescription(Equipment equipment)
		{
			bool flag = equipment == null;
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				string text = string.Empty;
				for (int i = 0; i < 12; i++)
				{
					EquipmentElement equipmentFromSlot = equipment.GetEquipmentFromSlot(i);
					bool flag2 = equipmentFromSlot.Item != null;
					if (flag2)
					{
						string str = equipmentFromSlot.Item.Name.ToString();
						string text2;
						switch (equipmentFromSlot.Item.ItemType)
						{
						case 1:
							text2 = str + " 一匹";
							break;
						case 2:
						case 3:
						case 4:
							text2 = str + " 一柄";
							break;
						case 5:
						case 6:
						case 10:
							text2 = str + " 一袋";
							break;
						case 7:
							text2 = str + " 一面";
							break;
						case 8:
						case 9:
							text2 = str + " 一张";
							break;
						case 11:
						case 13:
						case 16:
						case 17:
						case 18:
						case 19:
						case 20:
							goto IL_14D;
						case 12:
							text2 = str + " 一顶";
							break;
						case 14:
						case 15:
							text2 = str + " 一副";
							break;
						case 21:
						case 22:
							text2 = str + " 一件";
							break;
						default:
							goto IL_14D;
						}
						IL_15D:
						bool flag3 = !string.IsNullOrEmpty(text2);
						if (flag3)
						{
							text = text + text2 + "\n";
						}
						goto IL_17E;
						IL_14D:
						text2 = str + " 一个";
						goto IL_15D;
					}
					IL_17E:;
				}
				result = text;
			}
			return result;
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x000BD934 File Offset: 0x000BBB34
		public override void SyncData(IDataStore dataStore)
		{
			bool isLoading = dataStore.IsLoading;
			if (isLoading)
			{
				this._bodyguard = CharacterObject.Find(TKCharacterObjectHelper.BodyguardCharacterId);
				bool flag = this._bodyguard != null;
				if (flag)
				{
					this._equipmentsTotalPrice = this.CalculateBodyguardEquipmentPrice(this._bodyguard.AllEquipments);
				}
			}
			dataStore.SyncData<CharacterObject>(base.GetType().Name + "_bodyguard", ref this._bodyguard);
			dataStore.SyncData<int>(base.GetType().Name + "_survivalsCount", ref this._survivalsCount);
		}

		// Token: 0x0400095C RID: 2396
		private static readonly int MinTroopTier = 7;

		// Token: 0x0400095D RID: 2397
		private static readonly int MinTroopTierEquipmentSelection = 5;

		// Token: 0x0400095E RID: 2398
		private CharacterObject _template;

		// Token: 0x0400095F RID: 2399
		private string _troopName;

		// Token: 0x04000960 RID: 2400
		private InventoryLogic _inventoryLogic;

		// Token: 0x04000961 RID: 2401
		private MBReadOnlyList<Equipment> _equipmentList;

		// Token: 0x04000962 RID: 2402
		private Hero _tempHeroObjectForEquipmentSelection;

		// Token: 0x04000963 RID: 2403
		private CharacterObject _bodyguard;

		// Token: 0x04000964 RID: 2404
		private int _countToEnroll;

		// Token: 0x04000965 RID: 2405
		private int _equipmentsTotalPrice;

		// Token: 0x04000966 RID: 2406
		private int _survivalsCount;

		// Token: 0x04000967 RID: 2407
		private List<Hero> _capturedSubCommanders;
	}
}
