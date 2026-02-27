using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.EliteParty.Models;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.JunXuGuan;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.SaveSystem
{
	// Token: 0x02000138 RID: 312
	public class OfficialPositionSaveDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000783 RID: 1923 RVA: 0x000530D6 File Offset: 0x000512D6
		public OfficialPositionSaveDefiner() : base(2022022793)
		{
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x000530E8 File Offset: 0x000512E8
		protected override void DefineEnumTypes()
		{
			base.AddEnumDefinition(typeof(BattleRemitType), 4, null);
			base.AddEnumDefinition(typeof(OfficialPositionIndex), 8, null);
			base.AddEnumDefinition(typeof(OfficialPositionAwardCategory), 11, null);
			base.AddEnumDefinition(typeof(JunSiMaSentryBattleType), 13, null);
			base.AddEnumDefinition(typeof(ItemObject.ItemTypeEnum), 14, null);
			base.AddEnumDefinition(typeof(UnlockCondition), 15, null);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0005316C File Offset: 0x0005136C
		protected override void DefineStructTypes()
		{
			base.AddStructDefinition(typeof(OfficialPositionAward), 12, null);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00053184 File Offset: 0x00051384
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(HeroOfficialPosition), 1, null);
			base.AddClassDefinition(typeof(OfficialPosition), 2, null);
			base.AddClassDefinition(typeof(OfficialPositionEnrollPartyBehavior), 3, null);
			base.AddClassDefinition(typeof(JunXuGuanItemRosterManager), 5, null);
			base.AddClassDefinition(typeof(Tuple<CampaignTime, bool>), 6, null);
			base.AddClassDefinition(typeof(TroopRosterElementForPlayerBattleRecord), 7, null);
			base.AddClassDefinition(typeof(BattleRecord), 9, null);
			base.AddClassDefinition(typeof(ElitePartySpeciality), 10, null);
			base.AddClassDefinition(typeof(Tuple<Kingdom, int>), 16, null);
			base.AddClassDefinition(typeof(PlayerBattleRecord), 17, null);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00053254 File Offset: 0x00051454
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(HeroOfficialPosition[]));
			base.ConstructContainerDefinition(typeof(Dictionary<string, HeroOfficialPosition[]>));
			base.ConstructContainerDefinition(typeof(OfficialPosition[]));
			base.ConstructContainerDefinition(typeof(List<OfficialPosition>));
			base.ConstructContainerDefinition(typeof(Kingdom[]));
			base.ConstructContainerDefinition(typeof(Dictionary<Kingdom, OfficialPosition>));
			base.ConstructContainerDefinition(typeof(Dictionary<Kingdom, List<OfficialPosition>>));
			base.ConstructContainerDefinition(typeof(Dictionary<uint, List<OfficialPosition>>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, OfficialPosition>));
			base.ConstructContainerDefinition(typeof(OfficialPositionAward[]));
			base.ConstructContainerDefinition(typeof(Dictionary<BattleRemitType, int>));
			base.ConstructContainerDefinition(typeof(PartyBase[]));
			base.ConstructContainerDefinition(typeof(Dictionary<SkillObject, int>));
			base.ConstructContainerDefinition(typeof(Dictionary<MobileParty, Tuple<CampaignTime, bool>>));
			base.ConstructContainerDefinition(typeof(List<TroopRosterElementForPlayerBattleRecord>));
			base.ConstructContainerDefinition(typeof(List<PlayerBattleRecord>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, Settlement>));
			base.ConstructContainerDefinition(typeof(List<MapEvent>));
			base.ConstructContainerDefinition(typeof(Dictionary<MapEvent, List<Hero>>));
			base.ConstructContainerDefinition(typeof(List<Tuple<Kingdom, int>>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, List<Tuple<Kingdom, int>>>));
			base.ConstructContainerDefinition(typeof(List<ElitePartySpeciality>));
			base.ConstructContainerDefinition(typeof(Dictionary<string, List<ElitePartySpeciality>>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, OfficialPosition>));
			base.ConstructContainerDefinition(typeof(Dictionary<Kingdom, Dictionary<Hero, OfficialPosition>>));
			base.ConstructContainerDefinition(typeof(Dictionary<Kingdom, int>));
			base.ConstructContainerDefinition(typeof(Dictionary<int, List<OfficialPosition>>));
			base.ConstructContainerDefinition(typeof(Dictionary<Kingdom, Dictionary<int, List<OfficialPosition>>>));
			base.ConstructContainerDefinition(typeof(Dictionary<uint, int>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, TextObject>));
		}
	}
}
