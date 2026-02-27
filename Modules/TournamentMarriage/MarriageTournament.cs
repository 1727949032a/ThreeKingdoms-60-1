using System;
using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions.MissionLogics;
using SandBox.Missions.MissionLogics.Arena;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x0200004D RID: 77
	public class MarriageTournament : TournamentGame
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00013A74 File Offset: 0x00011C74
		private MarriageModel MarriageModel
		{
			get
			{
				return Campaign.Current.Models.MarriageModel;
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00013A88 File Offset: 0x00011C88
		public MarriageTournament(Town town, Hero bride) : base(town, MarriageTournament.GetTournamentPrize(town.Culture))
		{
			bool flag = !bride.IsFemale || !bride.CanMarry() || !this.MarriageModel.IsClanSuitableForMarriage(bride.Clan);
			if (flag)
			{
				throw new MarriageTournament.UnsuitableForMarriageException(bride.Name.ToString());
			}
			this._bride = bride;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00013AEC File Offset: 0x00011CEC
		public override int RemoveTournamentAfterDays
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00013B00 File Offset: 0x00011D00
		public override int MaximumParticipantCount
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00013B14 File Offset: 0x00011D14
		public override TextObject GetMenuText()
		{
			string str = "这是为";
			Hero bride = this._bride;
			string str2;
			if (bride == null)
			{
				str2 = null;
			}
			else
			{
				TextObject name = bride.Name;
				str2 = ((name != null) ? name.ToString() : null);
			}
			return new TextObject(str + str2 + "举办的比武招亲", null);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00013B4C File Offset: 0x00011D4C
		public override MBList<CharacterObject> GetParticipantCharacters(Settlement settlement, bool includePlayer = true)
		{
			MBList<CharacterObject> mblist = Extensions.ToMBList<CharacterObject>((from hero in (from hero in Hero.AllAliveHeroes
			where this.CanNpcJoinTournament(hero, true)
			orderby hero.GetPosition().Distance(settlement.GetPosition())
			select hero).Take(this.MaximumParticipantCount * 3)
			orderby this.MarriageModel.NpcCoupleMarriageChance(this._bride, hero) descending
			select hero.CharacterObject).Take(this.MaximumParticipantCount - (includePlayer ? 1 : 0)));
			MBList<CharacterObject> result;
			if (includePlayer)
			{
				mblist.Add(Hero.MainHero.CharacterObject);
				result = mblist;
			}
			else
			{
				int num = 0;
				while (num < settlement.Parties.Count && mblist.Count < this.MaximumParticipantCount)
				{
					foreach (TroopRosterElement troopRosterElement in settlement.Parties[num].MemberRoster.GetTroopRoster())
					{
						bool flag = mblist.Count >= this.MaximumParticipantCount;
						if (flag)
						{
							break;
						}
						CharacterObject character = troopRosterElement.Character;
						bool flag2 = character.IsSoldier && this.CanBeAParticipant(character, false) && !mblist.Contains(character);
						if (flag2)
						{
							mblist.Add(character);
						}
					}
					num++;
				}
				int num2 = 20;
				bool flag3 = mblist.Count < this.MaximumParticipantCount;
				if (flag3)
				{
					List<CharacterObject> list = new List<CharacterObject>();
					CharacterObject basicTroop = ((settlement != null) ? settlement.Culture : Game.Current.ObjectManager.GetObject<CultureObject>("yongliang")).BasicTroop;
					this.GetUpgradeTargets(basicTroop, ref list);
					bool flag4 = list != null && list.Count<CharacterObject>() > 0;
					if (flag4)
					{
						while (mblist.Count < this.MaximumParticipantCount && num2-- > 0)
						{
							mblist.Add(Extensions.GetRandomElement<CharacterObject>(list));
						}
					}
				}
				bool flag5 = mblist.Count < this.MaximumParticipantCount;
				if (flag5)
				{
					CultureObject cultureObject = (settlement != null) ? settlement.Culture : Game.Current.ObjectManager.GetObject<CultureObject>("yongliang");
					CharacterObject item = (MBRandom.RandomFloat > 0.5f) ? cultureObject.BasicTroop : cultureObject.EliteBasicTroop;
					mblist.Add(item);
				}
				result = mblist;
			}
			return result;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00013E14 File Offset: 0x00012014
		private void GetUpgradeTargets(CharacterObject troop, ref List<CharacterObject> list)
		{
			bool flag = !list.Contains(troop) && this.CanBeAParticipant(troop, false);
			if (flag)
			{
				list.Add(troop);
			}
			foreach (CharacterObject troop2 in troop.UpgradeTargets)
			{
				this.GetUpgradeTargets(troop2, ref list);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00013E6C File Offset: 0x0001206C
		private bool CanNpcJoinTournament(Hero hero, bool considerSkills)
		{
			bool flag = this._bride == null;
			return !flag && (hero.CanMarry() && this.MarriageModel.IsClanSuitableForMarriage(hero.Clan) && this.MarriageModel.ShouldNpcMarriageBetweenClansBeAllowed(hero.Clan, this._bride.Clan) && hero != null && !hero.IsFemale && !hero.IsWounded && !hero.IsNoncombatant && hero.IsActive && hero != Hero.MainHero && hero.Age >= (float)Campaign.Current.Models.AgeModel.HeroComesOfAge && (hero.IsLord || hero.IsWanderer)) && this.CanBeAParticipant(hero.CharacterObject, considerSkills);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00013F3C File Offset: 0x0001213C
		public override bool CanBeAParticipant(CharacterObject character, bool considerSkills)
		{
			bool flag = !character.IsHero;
			bool result;
			if (flag)
			{
				result = (character.Tier >= 3);
			}
			else
			{
				result = (!considerSkills || character.HeroObject.GetSkillValue(DefaultSkills.OneHanded) >= 100 || character.HeroObject.GetSkillValue(DefaultSkills.TwoHanded) >= 100);
			}
			return result;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00013F9C File Offset: 0x0001219C
		public override void OpenMission(Settlement settlement, bool isPlayerParticipating)
		{
			MissionState.OpenNew("TournamentMarriage", SandBoxMissions.CreateSandBoxMissionInitializerRecord(LocationComplex.Current.GetScene("arena", settlement.IsTown ? settlement.Town.GetWallLevel() : 1), "", false, 3), (Mission mission) => new MissionBehavior[]
			{
				new CampaignMissionComponent(),
				new EquipmentControllerLeaveLogic(),
				new TournamentMarriageMissionController(this, isPlayerParticipating, this.GetTournamentPrize(isPlayerParticipating, 0)),
				new AgentVictoryLogic(),
				new MissionAgentPanicHandler(),
				new AgentHumanAILogic(),
				new ArenaAgentStateDeciderLogic(),
				new MissionHardBorderPlacer(),
				new MissionBoundaryPlacer(),
				new MissionOptionsComponent(),
				new MissionConversationLogic(),
				ViewCreator.CreateMissionAgentStatusUIHandler(mission),
				ViewCreator.CreateMissionSingleplayerEscapeMenu(CampaignOptions.IsIronmanMode)
			}, true, true);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00014008 File Offset: 0x00012208
		public static ItemObject GetTournamentPrize(CultureObject culture)
		{
			return Extensions.GetRandomElementInefficiently<ItemObject>(Items.All.Where(delegate(ItemObject itemObject)
			{
				if (itemObject != null)
				{
					int value = itemObject.Value;
					if (value > 160 && value < 50000 && !itemObject.NotMerchandise && !itemObject.IsCraftedByPlayer && (itemObject.IsCraftedWeapon || itemObject.IsMountable || itemObject.ArmorComponent != null))
					{
						return culture == null || itemObject.Culture == culture;
					}
				}
				return false;
			}));
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00014042 File Offset: 0x00012242
		protected override ItemObject GetTournamentPrize(bool includePlayer, int lastRecordedLordCountForTournamentPrize)
		{
			return MarriageTournament.GetTournamentPrize(base.Town.Culture);
		}

		// Token: 0x040000D5 RID: 213
		[SaveableField(1)]
		internal readonly Hero _bride;

		// Token: 0x020002BF RID: 703
		public class UnsuitableForMarriageException : Exception
		{
			// Token: 0x060015FB RID: 5627 RVA: 0x000C73CE File Offset: 0x000C55CE
			public UnsuitableForMarriageException(string message) : base(message)
			{
			}
		}
	}
}
