using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000CD RID: 205
	public class SpecialityImpartBehavior : CampaignBehaviorBase
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x0004429C File Offset: 0x0004249C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000442B7 File Offset: 0x000424B7
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, int>>(base.GetType().Name + "_specialityImpartedCount", ref this._specialityImpartedCount);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x000442DC File Offset: 0x000424DC
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogAndGameMenus(campaignGameStarter);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000442E8 File Offset: 0x000424E8
		private void AddDialogAndGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddPlayerLine("op_player_ask_impart_speciality", "hero_main_options", "op_general_impart_speciality_ask", "{GENERAL_NAME}，我想请求你传授我特性之技艺。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = this.CanAskForImpartSpeciality(heroObject) && (heroObject.Clan == null || !heroObject.Clan.IsAtWarWith(Clan.PlayerClan)) && heroObject.Specialities() != null && heroObject.Specialities().Count > 0;
				bool result;
				if (flag)
				{
					MBTextManager.SetTextVariable("GENERAL_NAME", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(heroObject), false);
					ConversationSentence.SetObjectsToRepeatOver(heroObject.Specialities().ToList<HeroSpeciality>(), 5);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, null, 195, null, null);
			campaignGameStarter.AddDialogLine("op_general_impart_speciality_ask_rejected_by_general_1st", "op_general_impart_speciality_ask", "op_player_ack_rejection", "{PLAYER_NAME}，你我相交尚浅，特性传授一事，不如日后再说吧。[ib:normal2]", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = this.IsRelationshipNotEnoughFor1stSpeciality(heroObject);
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
			}, null, 195, null);
			campaignGameStarter.AddDialogLine("op_general_impart_speciality_ask_rejected_by_general_2nd", "op_general_impart_speciality_ask", "op_player_ack_rejection", "{PLAYER_NAME}，特性传授一事，向来损耗神驰。你我二人可多多共事，待日后时机成熟时，我可再次授以机密。[ib:normal2]", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = this.IsRelationshipNotEnoughFor2ndSpeciality(heroObject);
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
			}, null, 195, null);
			campaignGameStarter.AddPlayerLine("op_player_ack_rejection", "op_player_ack_rejection", "lord_start", "{=xxxx}多有冒昧，下次再来请教。", null, null, 194, null, null);
			campaignGameStarter.AddDialogLine("op_general_impart_speciality_ask_rejected_by_general_3rd", "op_general_impart_speciality_ask", "op_player_ack_rejection_no_more", "{PLAYER_NAME}，我知你好学成性，只不过特性技艺一事，你应当纳众家之言，以广耳目，可不能偏信我一家之言。[ib:normal][if:happy]", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = this.IsMoreThanTwoImpartCount(heroObject);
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
			}, null, 195, null);
			campaignGameStarter.AddPlayerLine("op_player_ack_rejection_no_more", "op_player_ack_rejection_no_more", "lord_start", "{=xxxx}多谢{GENERAL_AS_FRIEND}提醒，我当另寻高人，博采众长。", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = !heroObject.IsFemale && heroObject.Age > Hero.MainHero.Age;
				if (flag)
				{
					MBTextManager.SetTextVariable("GENERAL_AS_FRIEND", "兄长", false);
				}
				else
				{
					bool flag2 = !heroObject.IsFemale && heroObject.Age <= Hero.MainHero.Age;
					if (flag2)
					{
						MBTextManager.SetTextVariable("GENERAL_AS_FRIEND", "贤弟", false);
					}
					else
					{
						bool flag3 = heroObject.IsFemale && heroObject.Age > Hero.MainHero.Age;
						if (flag3)
						{
							MBTextManager.SetTextVariable("GENERAL_AS_FRIEND", "姊姊", false);
						}
						else
						{
							bool flag4 = heroObject.IsFemale && heroObject.Age <= Hero.MainHero.Age;
							if (flag4)
							{
								MBTextManager.SetTextVariable("GENERAL_AS_FRIEND", "小妹", false);
							}
						}
					}
				}
				return true;
			}, null, 194, null, null);
			campaignGameStarter.AddDialogLine("op_general_impart_speciality_ask", "op_general_impart_speciality_ask", "op_player_choose_speciality_option", "你我相交匪浅，区区特性之传授，不值一提。尽管道来，{PLAYER_NAME}你对哪一个特性感兴趣？[ib:normal2][if:happy]", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = this.CanHeroImpart1stSpeciality(heroObject) || this.CanHeroImpart2ndSpeciality(heroObject);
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
			}, null, 195, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_player_choose_speciality_option", "op_player_choose_speciality_option", "op_player_choose_speciality_done", "{=xxxx}特性：{SPECIALITY_NAME}", "其他特性...", "op_general_impart_speciality_ask", delegate()
			{
				HeroSpeciality heroSpeciality = ConversationSentence.CurrentProcessedRepeatObject as HeroSpeciality;
				ConversationSentence.SelectedRepeatLine.SetTextVariable("SPECIALITY_NAME", heroSpeciality.Speciality.Name);
				return true;
			}, delegate()
			{
				HeroSpeciality specialityChoosen = ConversationSentence.SelectedRepeatObject as HeroSpeciality;
				this._specialityChoosen = specialityChoosen;
			}, 195, delegate(out TextObject explanation)
			{
				HeroSpeciality specialityChoosen = ConversationSentence.CurrentProcessedRepeatObject as HeroSpeciality;
				bool flag = Hero.MainHero.Specialities().Any((HeroSpeciality playerSP) => playerSP.Speciality == specialityChoosen.Speciality);
				bool result;
				if (flag)
				{
					explanation = new TextObject("你早已习得此特性。", null);
					result = false;
				}
				else
				{
					explanation = TextObject.Empty;
					result = true;
				}
				return result;
			});
			campaignGameStarter.AddPlayerLine("op_player_choose_speciality_option_cancel", "op_player_choose_speciality_option", "hero_leave", "{=xxxx}今日有些困乏了，改日再来得授技艺。", null, null, 194, null, null);
			campaignGameStarter.AddDialogLine("op_general_impart_speciality_ack", "op_player_choose_speciality_done", "op_player_impart_speciality_thank", "原来如此，是对特性【{SPECIALITY_NAME}】感兴趣吗？我这就传授与你！[ib:normal][if:happy]", delegate()
			{
				MBTextManager.SetTextVariable("SPECIALITY_NAME", this._specialityChoosen.Speciality.Name, false);
				return true;
			}, null, 195, null);
			campaignGameStarter.AddPlayerLine("op_player_impart_speciality_thank_re_choose", "op_player_impart_speciality_thank", "op_general_impart_speciality_ask", "{=xxxx}机会难得，我得在做思考...", null, null, 194, null, null);
			campaignGameStarter.AddPlayerLine("op_player_impart_speciality_thank", "op_player_impart_speciality_thank", "lord_start", "{=xxxx}如此，便多谢{GENERAL_NAME}了！", null, delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				int maxLevel = 10;
				TKCampaign.Current.SpecialitySystem.AddSpeciality(Hero.MainHero, this._specialityChoosen.Speciality.ID, maxLevel, 1, 0);
				this.NewSpecialityImparted(heroObject);
				MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0}，我已将特性【{1}】传授与你。希望对你日后之鸿途有所助益！", Hero.MainHero.Name, this._specialityChoosen.Speciality.Name), null), 300, heroObject.CharacterObject, "");
				this._specialityChoosen = null;
			}, 195, null, null);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0004455C File Offset: 0x0004275C
		private bool IsRelationshipNotEnoughFor1stSpeciality(Hero hero)
		{
			return this.GetHeroImpartedCount(hero) == 0 && !this.CanHeroImpart1stSpeciality(hero);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00044584 File Offset: 0x00042784
		private bool IsRelationshipNotEnoughFor2ndSpeciality(Hero hero)
		{
			return this.GetHeroImpartedCount(hero) == 1 && !this.CanHeroImpart2ndSpeciality(hero);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000445B0 File Offset: 0x000427B0
		private bool IsMoreThanTwoImpartCount(Hero hero)
		{
			return this.GetHeroImpartedCount(hero) == 2;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000445CC File Offset: 0x000427CC
		private bool CanAskForImpartSpeciality(Hero hero)
		{
			float relationWithPlayer = hero.GetRelationWithPlayer();
			return relationWithPlayer >= 20f;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x000445F0 File Offset: 0x000427F0
		private bool CanHeroImpart1stSpeciality(Hero hero)
		{
			float relationWithPlayer = hero.GetRelationWithPlayer();
			return this.GetHeroImpartedCount(hero) == 0 && relationWithPlayer >= 45f;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0004462C File Offset: 0x0004282C
		private bool CanHeroImpart2ndSpeciality(Hero hero)
		{
			float relationWithPlayer = hero.GetRelationWithPlayer();
			int heroImpartedCount = this.GetHeroImpartedCount(hero);
			return heroImpartedCount == 1 && relationWithPlayer >= 75f;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0004466C File Offset: 0x0004286C
		private void NewSpecialityImparted(Hero hero)
		{
			int num;
			bool flag = !this._specialityImpartedCount.TryGetValue(hero, out num);
			if (flag)
			{
				this._specialityImpartedCount[hero] = 1;
			}
			else
			{
				num = (this._specialityImpartedCount[hero] = num + 1);
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000446B4 File Offset: 0x000428B4
		private int GetHeroImpartedCount(Hero hero)
		{
			bool flag = this._specialityImpartedCount.ContainsKey(hero);
			int result;
			if (flag)
			{
				result = this._specialityImpartedCount[hero];
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x04000234 RID: 564
		private HeroSpeciality _specialityChoosen;

		// Token: 0x04000235 RID: 565
		private Dictionary<Hero, int> _specialityImpartedCount = new Dictionary<Hero, int>();
	}
}
