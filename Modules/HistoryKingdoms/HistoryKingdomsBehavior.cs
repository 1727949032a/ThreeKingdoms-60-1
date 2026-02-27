using System;
using System.Collections.Generic;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.HistoryKingdoms
{
	// Token: 0x02000215 RID: 533
	public class HistoryKingdomsBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001199 RID: 4505 RVA: 0x000A91A8 File Offset: 0x000A73A8
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.OnWeeklyTick));
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x000A9216 File Offset: 0x000A7416
		private void OnWeeklyTick()
		{
			ThreeKingdomsKingdomHistoryManager.ExecuteKingdomHistorySystem(null, null);
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x000A9221 File Offset: 0x000A7421
		private void OnDailyTick()
		{
			this.AiKillAiLord();
			this.GameInit();
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x000A9234 File Offset: 0x000A7434
		private void AiKillAiLord()
		{
			foreach (MobileParty mobileParty in MobileParty.AllLordParties)
			{
				bool flag = ((mobileParty != null) ? mobileParty.LeaderHero : null) == null || mobileParty.Party.PrisonerHeroes == null || mobileParty == MobileParty.MainParty;
				if (!flag)
				{
					IEnumerable<CharacterObject> prisonerHeroes = mobileParty.Party.PrisonerHeroes;
					foreach (CharacterObject characterObject in prisonerHeroes)
					{
						Hero leaderHero = mobileParty.LeaderHero;
						Hero heroObject = characterObject.HeroObject;
						HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(heroObject);
						OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
						bool flag2 = MBRandom.RandomInt(0, 99) < 50 && (float)heroObject.Level < 15f && heroObject != Hero.MainHero;
						if (flag2)
						{
							float num = (float)leaderHero.GetTraitLevel(DefaultTraits.Mercy);
							float num2 = (float)leaderHero.GetTraitLevel(DefaultTraits.Valor);
							float num3 = (float)leaderHero.GetTraitLevel(DefaultTraits.Honor);
							float num4 = (float)leaderHero.GetTraitLevel(DefaultTraits.Generosity);
							float num5 = (float)leaderHero.GetTraitLevel(DefaultTraits.Calculating);
							float num6 = num + num3 + num4;
							float num7 = num2 + num5;
							bool flag3 = num6 > num7;
							if (flag3)
							{
								bool flag4 = leaderHero.GetRelation(heroObject) < 40;
								if (flag4)
								{
									KillCharacterAction.ApplyByBattle(heroObject, leaderHero, true);
								}
								else
								{
									bool flag5 = heroMilitaryOP != null && heroMilitaryOP.Level > 15f;
									if (flag5)
									{
									}
								}
							}
							else
							{
								bool flag6 = heroMilitaryOP != null && heroMilitaryOP.Level > 15f;
								if (!flag6)
								{
									bool flag7 = leaderHero.GetRelation(heroObject) < 40;
									if (flag7)
									{
										KillCharacterAction.ApplyByBattle(heroObject, leaderHero, true);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x000A9470 File Offset: 0x000A7670
		private void CheckHistoryFinishEvent()
		{
			this.SunCeEvent();
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x000A947C File Offset: 0x000A767C
		private void SunCeEvent()
		{
			bool flag = false;
			Hero hero = new Hero();
			foreach (Settlement settlement in Settlement.All)
			{
				bool flag2 = ThreeKingdomsKingdomHistoryManager.SunCeHistoryCountry.Contains(settlement.StringId) && settlement.OwnerClan.Kingdom.StringId == "sunce";
				if (flag2)
				{
					hero = settlement.OwnerClan.Kingdom.Leader;
					flag = true;
				}
			}
			bool flag3 = this._sunCeYiTongJiangDong && flag;
			if (flag3)
			{
				string str = hero.Name.ToString();
				MBInformationManager.AddQuickInformation(new TextObject(str + "已经统一江东，现在他将目光看向了中原大地！", null), 200, hero.CharacterObject, "");
				this._sunCeYiTongJiangDong = false;
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x000A956C File Offset: 0x000A776C
		private void GameInit()
		{
			bool newgame = this._newgame;
			if (newgame)
			{
				string text = "公元194年";
				string text2 = "    初平五年，神州震荡。董卓虽诛，李傕郭汜复乱长安，天子蒙尘，汉室倾颓。九州裂土，群雄并起，各怀异志。\r\n\r\n    中原烽火炽烈：曹操征徐州，吕布袭兖州，二虎相争；刘备新领徐州，四面受敌；孙策渡江东进，锐不可当；袁绍据河北，袁术霸淮南，刘表守荆州，刘璋暗益州——天下大势，分崩离析。\r\n\r\n    此诚存亡继绝之秋！\r\n\r\n    帝星飘摇，黎民泣血。社稷神器，岂容久悬？提三尺剑，立不世之功，正在此时！偏安一隅，或逐鹿中原？匡扶汉室，或开创新朝？天下纷扰，待君只手定鼎！​​";
				string correctCommand = "天下分久必合，合久必分！";
				TextInquiryData textInquiryData = new TextInquiryData(text, text2, true, false, "起兵！", null, delegate(string inputCommand)
				{
					bool flag = inputCommand == correctCommand;
					if (flag)
					{
						InformationManager.DisplayMessage(new InformationMessage("天命之人，祝你匡扶汉室或一统天下！", Colors.Red));
						Hero.MainHero.ChangeHeroGold(50000);
						HistoryKingdomsBehavior.IsSaviour = true;
					}
					else
					{
						InformationManager.DisplayMessage(new InformationMessage("看来你不是天命之人！"));
					}
				}, null, false, null, "", "");
				InformationManager.ShowTextInquiry(textInquiryData, false, false);
				this._newgame = false;
			}
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x000A95E0 File Offset: 0x000A77E0
		private void OnSettlementOwnerChanged(Settlement settlement, bool arg2, Hero hero1, Hero hero2, Hero hero3, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = settlement == null || hero2 == null || hero2.Clan == null || hero2.Clan.Kingdom == null;
			if (!flag)
			{
				bool inRebelliousState = settlement.InRebelliousState;
				if (inRebelliousState)
				{
					ThreeKingdomsKingdomHistoryManager.HistoryKingdoms(settlement, hero2);
					bool infoStart = this._infoStart;
					if (infoStart)
					{
						InquiryData inquiryData = new InquiryData("大汉朝廷崩溃", "大汉朝在经历了黄巾起义，董卓之乱后，中央对地方的统治进一步下降，全国各地的叛乱此起彼伏，世家豪族，英雄豪杰也在暗中隐忍待发。\r\n\r\n现在，随着有人开始公开叛乱，迫不得已的大汉朝廷下令各地组织军队平叛。忠于汉室的将军们纷纷开始行动。\r\n\r\n 乱世已至！", true, true, " 四百年大汉，\n气数终尽矣!", "匡扶汉室", delegate()
						{
							ILogger instance = TKLog.Instance;
							if (instance != null)
							{
								instance.Debug("玩家选择：放弃汉室，接受乱世");
							}
							HistoryKingdomsBehavior.SupportHan = false;
						}, delegate()
						{
							ILogger instance = TKLog.Instance;
							if (instance != null)
							{
								instance.Debug("玩家选择：匡扶汉室，平叛讨贼");
							}
							HistoryKingdomsBehavior.SupportHan = true;
						}, "event:/ui/notification/war", 0f, null, null, null);
						InformationManager.ShowInquiry(inquiryData, true, false);
						this._infoStart = false;
					}
				}
			}
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x000A96B8 File Offset: 0x000A78B8
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this._sunCeYiTongJiangDong = true;
			this._infoStart = true;
			foreach (Settlement settlement in Settlement.All)
			{
				bool flag = settlement == null;
				if (!flag)
				{
					bool flag2 = settlement.IsTown || settlement.IsCastle;
					if (flag2)
					{
						float loyalty = 0f;
						bool flag3 = MBRandom.RandomFloatNormal < 40f;
						if (flag3)
						{
							loyalty = 40f;
						}
						bool flag4 = settlement.Town != null;
						if (flag4)
						{
							settlement.Town.Loyalty = loyalty;
						}
					}
				}
			}
			this._newgame = true;
			foreach (Settlement settlement2 in Settlement.All)
			{
				bool flag5 = settlement2 == null;
				if (!flag5)
				{
					bool flag6;
					if (settlement2.IsTown || settlement2.IsCastle)
					{
						Clan ownerClan = settlement2.OwnerClan;
						flag6 = (ownerClan != null && ownerClan.StringId == "clan_liuxie");
					}
					else
					{
						flag6 = false;
					}
					bool flag7 = flag6;
					if (flag7)
					{
						Random random = new Random();
						int num = random.Next(0, 15);
						bool flag8 = settlement2.Town != null;
						if (flag8)
						{
							settlement2.Town.Loyalty = (float)num;
						}
					}
					bool flag9 = settlement2.Town != null;
					if (flag9)
					{
						bool flag10 = settlement2.StringId == "city_sili_henanyin_luoyang";
						if (flag10)
						{
							settlement2.Town.Loyalty = 30f;
						}
						bool flag11 = settlement2.StringId == "city_sili_jingzhaoyin_changan";
						if (flag11)
						{
							settlement2.Town.Loyalty = 30f;
						}
						bool flag12 = settlement2.StringId == "city_sili_henei_huaixian";
						if (flag12)
						{
							settlement2.Town.Loyalty = 30f;
						}
						bool flag13 = settlement2.StringId == "city_sili_hedong_anyi";
						if (flag13)
						{
							settlement2.Town.Loyalty = 30f;
						}
						bool flag14 = settlement2.StringId == "city_sili_hongnong_hongnong";
						if (flag14)
						{
							settlement2.Town.Loyalty = 30f;
						}
						bool flag15 = settlement2.StringId == "city_sili_zuopingyi_linjin";
						if (flag15)
						{
							settlement2.Town.Loyalty = 30f;
						}
						bool flag16 = settlement2.StringId == "city_qingzhou_jinanguo_dongpingling";
						if (flag16)
						{
							float loyalty2 = MBRandom.RandomFloatRanged(0f, 40f);
							settlement2.Town.Loyalty = loyalty2;
						}
						bool flag17 = settlement2.StringId == "city_jingzhou_changsha_linxiang";
						if (flag17)
						{
							float loyalty3 = MBRandom.RandomFloatRanged(0f, 40f);
							settlement2.Town.Loyalty = loyalty3;
						}
						bool flag18 = settlement2.StringId == "city_jingzhou_lingling_quanling";
						if (flag18)
						{
							float loyalty4 = MBRandom.RandomFloatRanged(0f, 40f);
							settlement2.Town.Loyalty = loyalty4;
						}
						bool flag19 = settlement2.StringId == "city_jingzhou_guiyang_chenxian";
						if (flag19)
						{
							float loyalty5 = MBRandom.RandomFloatRanged(0f, 40f);
							settlement2.Town.Loyalty = loyalty5;
						}
						bool flag20 = settlement2.StringId == "town_jingzhou_guiyang_binxian";
						if (flag20)
						{
							float loyalty6 = MBRandom.RandomFloatRanged(0f, 40f);
							settlement2.Town.Loyalty = loyalty6;
						}
						bool flag21 = settlement2.StringId == "town_jingzhou_changsha_chaling";
						if (flag21)
						{
							float loyalty7 = MBRandom.RandomFloatRanged(0f, 40f);
							settlement2.Town.Loyalty = loyalty7;
						}
						bool flag22 = settlement2.StringId == "town_jingzhou_lingling_zhengyang";
						if (flag22)
						{
							float loyalty8 = MBRandom.RandomFloatRanged(0f, 40f);
							settlement2.Town.Loyalty = loyalty8;
						}
					}
				}
			}
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x000A9AF8 File Offset: 0x000A7CF8
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("IsSaviour", ref HistoryKingdomsBehavior.IsSaviour);
			dataStore.SyncData<bool>("SupportHan", ref HistoryKingdomsBehavior.SupportHan);
		}

		// Token: 0x040007D6 RID: 2006
		private bool _newgame;

		// Token: 0x040007D7 RID: 2007
		private bool _infoStart;

		// Token: 0x040007D8 RID: 2008
		private bool _sunCeYiTongJiangDong;

		// Token: 0x040007D9 RID: 2009
		public static bool IsSaviour;

		// Token: 0x040007DA RID: 2010
		public static bool SupportHan;
	}
}
