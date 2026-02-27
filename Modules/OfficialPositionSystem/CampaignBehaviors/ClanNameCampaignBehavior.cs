using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001AD RID: 429
	public class ClanNameCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C9E RID: 3230 RVA: 0x000709EB File Offset: 0x0006EBEB
		public override void RegisterEvents()
		{
			CampaignEvents.OnGivenBirthEvent.AddNonSerializedListener(this, new Action<Hero, List<Hero>, int>(this.OnBirth));
			CampaignEvents.HeroCreated.AddNonSerializedListener(this, new Action<Hero, bool>(this.OnHeroCreated));
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00070A20 File Offset: 0x0006EC20
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<int>(base.GetType().Name + "_customNamesIndex", ref this._customNamesIndex);
			dataStore.SyncData<int>(base.GetType().Name + "_customFemaleNamesIndex", ref this._customFemaleNamesIndex);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00070A74 File Offset: 0x0006EC74
		private void OnHeroCreated(Hero hero, bool isBornNaturally)
		{
			bool flag = Hero.MainHero == null || hero == null;
			if (!flag)
			{
				bool flag2 = hero.Father == Hero.MainHero || hero.Mother == Hero.MainHero;
				if (flag2)
				{
					this.CustomChildName(hero, true);
				}
				else
				{
					this.CustomChildName(hero, false);
				}
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00070AD0 File Offset: 0x0006ECD0
		private void CustomChildName(Hero hero, bool playClan = false)
		{
			string text = null;
			if (playClan)
			{
				bool isFemale = hero.IsFemale;
				if (isFemale)
				{
					string[] array = ClanNameCampaignBehavior.CustomFemaleNames;
					bool flag = array != null && array.Length > 0;
					if (flag)
					{
						text = TKNameHelper.GetSurname(Hero.MainHero.Name.ToString()) + ClanNameCampaignBehavior.CustomFemaleNames[this._customFemaleNamesIndex];
						this._customFemaleNamesIndex++;
						bool flag2 = this._customFemaleNamesIndex >= ClanNameCampaignBehavior.CustomFemaleNames.Length;
						if (flag2)
						{
							this._customFemaleNamesIndex = 0;
						}
					}
				}
				else
				{
					string[] array = ClanNameCampaignBehavior.CustomNames;
					bool flag3 = array != null && array.Length > 0;
					if (flag3)
					{
						text = TKNameHelper.GetSurname(Hero.MainHero.Name.ToString()) + ClanNameCampaignBehavior.CustomNames[this._customNamesIndex];
						this._customNamesIndex++;
						bool flag4 = this._customNamesIndex >= ClanNameCampaignBehavior.CustomNames.Length;
						if (flag4)
						{
							this._customNamesIndex = 0;
						}
					}
				}
			}
			else
			{
				text = TKNameHelper.GenerateName(hero.Father, hero);
			}
			bool flag5 = text != null;
			if (flag5)
			{
				TextObject textObject = new TextObject(text, null);
				hero.SetName(textObject, textObject);
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00070C10 File Offset: 0x0006EE10
		private void OnBirth(Hero mother, List<Hero> newborns, int stillbornCount)
		{
			foreach (Hero hero in newborns)
			{
				Hero father = hero.Father;
				Clan clan = mother.Clan;
				Clan clan2 = father.Clan;
				bool flag = clan == Hero.MainHero.Clan;
				if (flag)
				{
					this.AssignClanAndCulture(hero, clan);
				}
				else
				{
					bool flag2 = clan2 == Hero.MainHero.Clan;
					if (flag2)
					{
						this.AssignClanAndCulture(hero, clan2);
					}
				}
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00070CB4 File Offset: 0x0006EEB4
		private void AssignClanAndCulture(Hero baby, Clan clan)
		{
			baby.Clan = clan;
			baby.Culture = clan.Culture;
			this.CustomChildName(baby, false);
			bool flag = clan == Hero.MainHero.Clan;
			if (flag)
			{
				bool flag2 = ClanNameCampaignBehavior.AddChildTraits(baby);
				if (flag2)
				{
				}
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00070D00 File Offset: 0x0006EF00
		private static bool AddChildTraits(Hero baby)
		{
			TraitObject[] array = new TraitObject[]
			{
				DefaultTraits.Mercy,
				DefaultTraits.Generosity,
				DefaultTraits.Honor,
				DefaultTraits.Valor,
				DefaultTraits.Calculating
			};
			List<TraitObject> list = new List<TraitObject>();
			foreach (TraitObject traitObject in array)
			{
				bool flag = baby.GetTraitLevel(traitObject) == 0;
				if (flag)
				{
					list.Add(traitObject);
				}
			}
			bool flag2 = list.Count == 0;
			bool result;
			if (flag2)
			{
				result = true;
			}
			else
			{
				int num = MBRandom.RandomInt(-1, 3);
				int num2 = MBRandom.RandomInt(array.Length);
				TraitObject traitObject2 = array[num2];
				baby.SetTraitLevel(traitObject2, num);
				result = false;
			}
			return result;
		}

		// Token: 0x04000603 RID: 1539
		private int _customNamesIndex;

		// Token: 0x04000604 RID: 1540
		private int _customFemaleNamesIndex;

		// Token: 0x04000605 RID: 1541
		private static readonly string[] CustomNames = new string[]
		{
			"承业",
			"景行",
			"文谦",
			"昭文",
			"修远",
			"崇安",
			"景曜",
			"弘业",
			"靖川",
			"思齐",
			"彦章",
			"承泽",
			"启元",
			"秉钧",
			"维翰",
			"敬之",
			"茂才",
			"德润",
			"继宗",
			"延平"
		};

		// Token: 0x04000606 RID: 1542
		private static readonly string[] CustomFemaleNames = new string[]
		{
			"婉如",
			"静姝",
			"柔嘉",
			"惠兰",
			"清菡",
			"昭雪",
			"慕晴",
			"思韵",
			"婉清",
			"若曦",
			"雅柔",
			"芷兰",
			"凝霜",
			"含烟",
			"依云",
			"惜文",
			"盼夏",
			"念秋",
			"语蝶",
			"听兰"
		};
	}
}
