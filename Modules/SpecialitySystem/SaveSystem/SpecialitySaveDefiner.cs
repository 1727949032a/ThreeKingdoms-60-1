using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.SaveSystem
{
	// Token: 0x020000B8 RID: 184
	public class SpecialitySaveDefiner : SaveableTypeDefiner
	{
		// Token: 0x0600040A RID: 1034 RVA: 0x0003E877 File Offset: 0x0003CA77
		public SpecialitySaveDefiner() : base(2022071693)
		{
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0003E888 File Offset: 0x0003CA88
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(Speciality), 1, null);
			base.AddEnumDefinition(typeof(SpecialityClass), 2, null);
			base.AddEnumDefinition(typeof(OfficialPositionSpecialityEffectType), 3, null);
			base.AddClassDefinition(typeof(HeroSpeciality), 4, null);
			base.AddEnumDefinition(typeof(EffectRange), 5, null);
			base.AddClassDefinition(typeof(PartyComposition), 6, null);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0003E908 File Offset: 0x0003CB08
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(Dictionary<string, Speciality>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, int>));
			base.ConstructContainerDefinition(typeof(List<HeroSpeciality>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, List<HeroSpeciality>>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, PartyComposition>));
			base.ConstructContainerDefinition(typeof(List<FormationClass>));
			base.ConstructContainerDefinition(typeof(Dictionary<Army, int>));
			base.ConstructContainerDefinition(typeof(Dictionary<Hero, Clan>));
		}
	}
}
