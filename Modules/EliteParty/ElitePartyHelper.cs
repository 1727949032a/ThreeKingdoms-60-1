using System;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.EliteParty.Models;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.EliteParty
{
	// Token: 0x02000228 RID: 552
	public class ElitePartyHelper
	{
		// Token: 0x06001218 RID: 4632 RVA: 0x000AF228 File Offset: 0x000AD428
		public static ElitePartySpeciality ConvertWrapper(ElitePartySpecialityCSVWrapper wrapper)
		{
			ElitePartySpeciality elitePartySpeciality = new ElitePartySpeciality();
			elitePartySpeciality.ID = wrapper.ID;
			elitePartySpeciality.Name = new TextObject("{=" + elitePartySpeciality.ID + "}" + wrapper.Name, null);
			elitePartySpeciality.SpecialityID = wrapper.SpecialityID;
			elitePartySpeciality.EffectType = wrapper.EffectType;
			elitePartySpeciality.EffectBaseValue = wrapper.EffectBaseValue;
			elitePartySpeciality.EffectGrowthValue = wrapper.EffectGrowthValue;
			elitePartySpeciality.EffectDescription = new TextObject("{=" + elitePartySpeciality.ID + "_effect_desc}" + wrapper.EffectDescription, null);
			return elitePartySpeciality;
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x000AF2CC File Offset: 0x000AD4CC
		public static void ApplyEffectorFor(ElitePartyEffector effector, ref float baseValue)
		{
			switch (effector.ElitePartySpeciality.EffectType)
			{
			case OfficialPositionSpecialityEffectType.Percentage:
				baseValue *= 1f + (effector.ElitePartySpeciality.EffectBaseValue + (float)(effector.EffectLevel - 1) * effector.ElitePartySpeciality.EffectGrowthValue) / 100f;
				break;
			case OfficialPositionSpecialityEffectType.Add:
				baseValue += effector.ElitePartySpeciality.EffectBaseValue + (float)(effector.EffectLevel - 1) * effector.ElitePartySpeciality.EffectGrowthValue;
				break;
			}
		}
	}
}
