using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.ButterLib.SaveSystem.Extensions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.HeroJoin.CampaignBehaviors
{
	// Token: 0x02000220 RID: 544
	public class HeroJoinCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060011DB RID: 4571 RVA: 0x000AD558 File Offset: 0x000AB758
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyTick));
			this.dialogConditions = new ConversationSentence.OnConditionDelegate[15];
			foreach (int num in Enumerable.Range(0, 15))
			{
				int i = num;
				this.dialogConditions[num] = (() => this.DialogCondition(i));
			}
			this._randInt = this._rand.Next(0, 15);
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x000AD620 File Offset: 0x000AB820
		public void WeeklyTick()
		{
			Hero[] herolist = Campaign.Current.AliveHeroes.FindAll(delegate(Hero hero)
			{
				bool flag3 = hero != null && !hero.IsPartyLeader && !hero.IsClanLeader && !hero.IsFactionLeader && !hero.IsGangLeader && !hero.IsKingdomLeader && !hero.IsChild && hero.IsActive && hero.IsAlive && (hero.IsLord || hero.IsMinorFactionHero) && hero.CanMoveToSettlement() && hero.MapFaction != Hero.MainHero.MapFaction;
				if (flag3)
				{
					int num = 0;
					IFaction mapFaction = hero.MapFaction;
					bool flag4 = ((mapFaction != null) ? mapFaction.Leader : null) != null;
					if (flag4)
					{
						num = hero.GetRelation(hero.MapFaction.Leader);
					}
					bool flag5 = hero.GetRelationWithPlayer() > (float)num;
					if (flag5)
					{
						return true;
					}
				}
				return false;
			}).ToArray();
			foreach (IFaction faction in Campaign.Current.Factions)
			{
				Kingdom kingdom;
				bool flag;
				if (faction.IsKingdomFaction && faction.Leader == Hero.MainHero)
				{
					kingdom = (faction as Kingdom);
					flag = (kingdom != null);
				}
				else
				{
					flag = false;
				}
				bool flag2 = flag;
				if (flag2)
				{
					this.WeeklyTickKingdom(kingdom, herolist);
					break;
				}
			}
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x000AD6D8 File Offset: 0x000AB8D8
		public void WeeklyTickKingdom(Kingdom playerKingdom, Hero[] herolist)
		{
			Settlement factionMidSettlement = Clan.PlayerClan.FactionMidSettlement;
			bool flag = factionMidSettlement == null;
			if (!flag)
			{
				foreach (Hero hero in herolist)
				{
					bool flag2 = this.saveData.cadidates.Contains(hero) || this.saveData.rejected.Contains(hero);
					if (!flag2)
					{
						TKLog.HeroJoin.Debug(string.Format("{0} is now in {1}", hero.Name, factionMidSettlement.Name));
						MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0}前来投奔，现在正在{1}的领主大厅", hero.Name, factionMidSettlement.Name), null), 0, hero.CharacterObject, "");
						TeleportHeroAction.ApplyImmediateTeleportToSettlement(hero, factionMidSettlement);
						this.saveData.cadidates.Add(hero);
					}
				}
			}
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x000AD7BB File Offset: 0x000AB9BB
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddDialogues(starter);
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x000AD7C8 File Offset: 0x000AB9C8
		private void AddDialogues(CampaignGameStarter starter)
		{
			for (int i = 0; i < 15; i++)
			{
				starter.AddDialogLine("hero_join_dialog" + i.ToString(), "start", "hero_join_dialog" + i.ToString() + "_output", this._dialogues[i].Greeting, this.dialogConditions[i], null, 5000, null);
				starter.AddPlayerLine("hero_join_dialog" + i.ToString() + "a", "hero_join_dialog" + i.ToString() + "_output", "close_window", this._dialogues[i].Accept, null, new ConversationSentence.OnConsequenceDelegate(this.Confirm), 5000, null, null);
				starter.AddPlayerLine("hero_join_dialog" + i.ToString() + "b", "hero_join_dialog" + i.ToString() + "_output", "close_window", this._dialogues[i].Decline, null, new ConversationSentence.OnConsequenceDelegate(this.Decline), 5000, null, null);
			}
			TKLog.HeroJoin.Debug("dialog added");
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x000AD90C File Offset: 0x000ABB0C
		private bool DialogCondition(int targetValue)
		{
			bool flag = this._randInt != targetValue;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = Hero.OneToOneConversationHero == null;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = this.saveData.cadidates == null || !this.saveData.cadidates.Contains(Hero.OneToOneConversationHero);
					if (flag3)
					{
						result = false;
					}
					else
					{
						TKLog.HeroJoin.Debug(string.Format("assessing dialog condition for {0}", Hero.OneToOneConversationHero.Name));
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x000AD994 File Offset: 0x000ABB94
		private void Confirm()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			oneToOneConversationHero.Clan = Clan.PlayerClan;
			TKLog.HeroJoin.Debug(string.Format("{0} Accepted", oneToOneConversationHero.Name));
			this.saveData.cadidates.Remove(oneToOneConversationHero);
			this._randInt = this._rand.Next(0, 15);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x000AD9F8 File Offset: 0x000ABBF8
		private void Decline()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			TKLog.HeroJoin.Debug(string.Format("{0} Declined", oneToOneConversationHero.Name));
			this.saveData.cadidates.Remove(oneToOneConversationHero);
			this.saveData.rejected.Add(oneToOneConversationHero);
			this._randInt = this._rand.Next(0, 15);
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x000ADA5F File Offset: 0x000ABC5F
		public override void SyncData(IDataStore dataStore)
		{
			IDataStoreExtensions.SyncDataAsJson<SaveData>(dataStore, "YiGu_ThreeKingdoms_HeroJoin_HeroJoinCampaignBehavior_saveData", ref this.saveData, null);
		}

		// Token: 0x04000803 RID: 2051
		private readonly Dialogue[] _dialogues = new Dialogue[]
		{
			new Dialogue
			{
				Greeting = "一个好汉三个帮，欲成大事，怎能没我辅助",
				Accept = "甚好甚好，正要亲自去请，你倒是自己来了！",
				Decline = "我这刚刚起步，怕耽误将军前程，还是请回吧。"
			},
			new Dialogue
			{
				Greeting = "某飘零半生只恨未逢明主,公若不弃,愿拜为主公！",
				Accept = "主公好啊，要是义父，我还真要思量思量。",
				Decline = "这套说辞，听后只感莫名不安，将军还是另寻明主吧。"
			},
			new Dialogue
			{
				Greeting = "明主如日月，臣愿为星辰，辅佐左右，共图大业！",
				Accept = "正合吾意！当共襄盛举，成就千秋伟业！",
				Decline = "吾志未成，恐难容贤才大展宏图，待来日再聚不迟。"
			},
			new Dialogue
			{
				Greeting = "昔高祖斩蛇起义，终成帝业。今主公雄才大略，岂能无我相助？",
				Accept = "壮哉！有卿相助，吾如虎添翼，何愁天下不定！",
				Decline = "吾志未酬，恐难容卿之才，待时机成熟，再请君归来。"
			},
			new Dialogue
			{
				Greeting = "吾志未酬，恐难容卿之才，待时机成熟，再请贤者归来。",
				Accept = "卿之高义，吾心甚慰！自当同舟共济，共谋大计！",
				Decline = "吾志未立，恐负卿之厚望，待来日再聚，必不负卿。"
			},
			new Dialogue
			{
				Greeting = "主公如卧龙初醒，臣愿为翼，助主公翱翔九天！",
				Accept = "卿来正是良机，吾当与卿共谋天下，成就大业！",
				Decline = "吾方草创，恐难容卿之才，待时机成熟，再请卿归。"
			},
			new Dialogue
			{
				Greeting = "主公如大鹏展翅，臣愿为风，助主公扶摇直上九万里！",
				Accept = "卿之来归，吾心甚慰！自当共襄盛举，成就千秋伟业！",
				Decline = "吾方草创，恐难容卿之才，待来日再聚，必不负卿。"
			},
			new Dialogue
			{
				Greeting = "主公如周公吐哺，臣愿效管仲，助主公成就千秋功业！",
				Accept = "卿之来归，正是天意！吾当与卿共创盛世！",
				Decline = "吾方草创，恐难容卿之才，待来日再聚，必不负卿。"
			},
			new Dialogue
			{
				Greeting = "主公如苍龙出渊，臣愿为鳞甲，助主公腾云驾雾，定鼎天下！",
				Accept = "壮哉！有卿相助，吾如虎添翼，何愁天下不定！",
				Decline = "吾志未成，恐难容卿之才，待时机成熟，再请卿归。"
			},
			new Dialogue
			{
				Greeting = "从今往后，吾之命即是君之命，吾之躯即为君之躯，但凭驱使，绝无二心。",
				Accept = "得君之助，如鱼得水，幸甚幸甚！",
				Decline = "但凭驱使？那请君快马加鞭，哪来的回哪去吧。"
			},
			new Dialogue
			{
				Greeting = "今主公志存高远，臣愿为刃，助主公披荆斩棘！",
				Accept = "卿之忠心，吾深感佩服！有卿相助，何愁大事不成！",
				Decline = "吾志未成，恐负卿之厚望，待时机成熟，再请贤者归来。"
			},
			new Dialogue
			{
				Greeting = "主公如长江之水，滔滔不绝，臣愿为一滴，助主公汇聚万流，成就伟业！",
				Accept = "卿之来归，正合吾意！自当共襄盛举，成就千秋功业！",
				Decline = "吾方草创，恐难容卿之才，待来日再聚，必不负卿。"
			},
			new Dialogue
			{
				Greeting = "主公如北辰高悬，臣愿为众星，拱卫左右，共图大计！",
				Accept = "卿之高义，吾心甚慰！自当同舟共济，共谋大计！",
				Decline = "吾方草创，恐难容卿之才，待时机成熟，再请卿归。"
			},
			new Dialogue
			{
				Greeting = "某虽凡凡，亦颇知忠义二字。正所谓择木之禽，得栖良木。择主之臣，得遇明主，吾平生之愿足矣",
				Accept = "卿之忠心，吾深感佩服！有卿相助，何愁大事不成！",
				Decline = "吾志未成，恐负卿之厚望，待时机成熟，再请贤者归来。"
			},
			new Dialogue
			{
				Greeting = "主公如燎原之火，臣愿为薪，助主公燃尽天下不平之事！",
				Accept = "卿之来归，正是天意！吾当与卿共创盛世，成就千秋功业！",
				Decline = "吾方草创，恐难容卿之才，待来日再聚，必不负卿。"
			}
		};

		// Token: 0x04000804 RID: 2052
		private readonly Random _rand = new Random();

		// Token: 0x04000805 RID: 2053
		private int _randInt;

		// Token: 0x04000806 RID: 2054
		private ConversationSentence.OnConditionDelegate[] dialogConditions;

		// Token: 0x04000807 RID: 2055
		private SaveData saveData = new SaveData
		{
			cadidates = new HashSet<Hero>(),
			rejected = new HashSet<Hero>()
		};
	}
}
