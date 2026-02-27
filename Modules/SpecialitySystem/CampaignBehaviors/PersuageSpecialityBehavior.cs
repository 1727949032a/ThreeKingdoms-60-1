using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000C3 RID: 195
	public class PersuageSpecialityBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000470 RID: 1136 RVA: 0x0003FE5B File Offset: 0x0003E05B
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnDailyTickParty));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0003FE90 File Offset: 0x0003E090
		private void OnDailyTickParty(MobileParty mobileParty)
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0003FEA0 File Offset: 0x0003E0A0
		private bool TryPersuadePrisonHero(Hero prisonHero, int persuadeDifficulty, int persuadeCapability)
		{
			int num = persuadeDifficulty - (int)(CampaignTime.Now - prisonHero.CaptivityStartTime).ToDays * persuadeCapability;
			bool flag = num < 0;
			bool result;
			if (flag)
			{
				int num2 = Math.Abs(num);
				bool flag2 = MBRandom.RandomInt(1, 101) <= num2;
				result = flag2;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0003FF04 File Offset: 0x0003E104
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			foreach (Hero hero in Campaign.Current.AliveHeroes)
			{
				int characterTotalSkillValue = CharacterSkillHelper.GetCharacterTotalSkillValue(hero.CharacterObject);
				bool flag = characterTotalSkillValue > this.maxTotalSkillsValue;
				if (flag)
				{
					this.maxTotalSkillsValue = characterTotalSkillValue;
				}
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0003FF7C File Offset: 0x0003E17C
		private int GetPrisonHeroPersuadeDifficulty(Hero prisonHero)
		{
			int num = this.NpcPersuadeDifficultyBaseValue;
			num += (int)((float)CharacterSkillHelper.GetCharacterTotalSkillValue(prisonHero.CharacterObject) / (float)this.maxTotalSkillsValue * (float)this.MaxDifficultyFromTotalSkillsValue);
			int traitLevel = prisonHero.GetTraitLevel(DefaultTraits.Honor);
			num += 10 * traitLevel;
			bool isClanLeader = prisonHero.IsClanLeader;
			if (isClanLeader)
			{
				num += 25;
			}
			return num;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0003FFDC File Offset: 0x0003E1DC
		private int GetPersuadeCapability(HeroSpeciality persuadeSpeciality)
		{
			int level = persuadeSpeciality.Level;
			bool flag = level <= 0;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				float num = 10f;
				num *= 1f + 0.3f * (float)level;
				result = (int)num;
			}
			return result;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00040020 File Offset: 0x0003E220
		private void PrisonHeroJoinPlayerAsCompanion(Hero prisonHero)
		{
			Clan clan = prisonHero.Clan;
			this.persuadedHeroesDict[prisonHero] = clan;
			bool isClanLeader = prisonHero.IsClanLeader;
			if (isClanLeader)
			{
				this.PickHeirForClan(prisonHero.Clan, prisonHero);
			}
			bool flag = clan != null && clan.Companions.Contains(prisonHero);
			if (flag)
			{
				clan.Companions.Remove(prisonHero);
			}
			if (clan != null)
			{
				clan.Heroes.Remove(prisonHero);
			}
			EndCaptivityAction.ApplyByReleasedByChoice(prisonHero, null);
			prisonHero.Clan = null;
			prisonHero.ChangeState(1);
			AddCompanionAction.Apply(Clan.PlayerClan, prisonHero);
			AddHeroToPartyAction.Apply(prisonHero, MobileParty.MainParty, true);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000400C8 File Offset: 0x0003E2C8
		public bool TryGetCompanionOriginalClan(Hero companion, out Clan originalClan)
		{
			return this.persuadedHeroesDict.TryGetValue(companion, out originalClan);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000400F0 File Offset: 0x0003E2F0
		private void PickHeirForClan(Clan clan, Hero prisonHero)
		{
			Hero hero3 = (from hero in clan.Heroes
			where hero.IsActive && hero != prisonHero
			orderby CharacterSkillHelper.GetCharacterTotalSkillValue(hero.CharacterObject) descending
			select hero).FirstOrDefault<Hero>();
			bool flag = hero3 != null;
			if (flag)
			{
				ChangeClanLeaderAction.ApplyWithSelectedNewLeader(clan, hero3);
			}
			else
			{
				Hero hero2 = (from hero in clan.Kingdom.Heroes
				where hero.IsActive && hero != prisonHero && hero.IsPartyLeader && !hero.IsClanLeader
				orderby CharacterSkillHelper.GetCharacterTotalSkillValue(hero.CharacterObject) descending
				select hero).FirstOrDefault<Hero>();
				bool flag2 = hero2 != null;
				if (flag2)
				{
					ChangeClanLeaderAction.ApplyWithSelectedNewLeader(clan, hero2);
				}
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000401BC File Offset: 0x0003E3BC
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<int>(base.GetType().Name + "_persuadedPrisonHeroCount", ref this.persuadedPrisonHeroCount);
			dataStore.SyncData<Dictionary<Hero, Clan>>(base.GetType().Name + "_persuadedHeroesDict", ref this.persuadedHeroesDict);
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00040210 File Offset: 0x0003E410
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00040228 File Offset: 0x0003E428
		public int MaxPersuadeHeroCount
		{
			get
			{
				return this._maxPersuadeHeroCount;
			}
			internal set
			{
				this._maxPersuadeHeroCount = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00040234 File Offset: 0x0003E434
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0004024C File Offset: 0x0003E44C
		public int MaxDifficultyFromTotalSkillsValue
		{
			get
			{
				return this._maxDifficultyFromTotalSkillsValue;
			}
			internal set
			{
				this._maxDifficultyFromTotalSkillsValue = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00040258 File Offset: 0x0003E458
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x00040270 File Offset: 0x0003E470
		public int NpcPersuadeDifficultyBaseValue
		{
			get
			{
				return this._npcPersuadeDifficultyBaseValue;
			}
			internal set
			{
				this._npcPersuadeDifficultyBaseValue = value;
			}
		}

		// Token: 0x04000213 RID: 531
		private int persuadedPrisonHeroCount = 0;

		// Token: 0x04000214 RID: 532
		private int _maxPersuadeHeroCount = 30;

		// Token: 0x04000215 RID: 533
		private int maxTotalSkillsValue = 0;

		// Token: 0x04000216 RID: 534
		private int _maxDifficultyFromTotalSkillsValue = 80;

		// Token: 0x04000217 RID: 535
		private int _npcPersuadeDifficultyBaseValue = 60;

		// Token: 0x04000218 RID: 536
		private Dictionary<Hero, Clan> persuadedHeroesDict = new Dictionary<Hero, Clan>();
	}
}
