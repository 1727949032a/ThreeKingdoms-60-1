using System;
using System.Collections.Generic;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.Models
{
	// Token: 0x0200022D RID: 557
	public class ElitePartySpeciality : IEqualityComparer<ElitePartySpeciality>
	{
		// Token: 0x06001232 RID: 4658 RVA: 0x000AF6C0 File Offset: 0x000AD8C0
		public bool Equals(ElitePartySpeciality x, ElitePartySpeciality y)
		{
			bool flag = x == null && y == null;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = x == null || y == null;
				result = (!flag2 && x.ID == y.ID && x.SpecialityID == y.SpecialityID);
			}
			return result;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000AF720 File Offset: 0x000AD920
		public int GetHashCode(ElitePartySpeciality obj)
		{
			return (obj.ID + obj.SpecialityID).GetHashCode();
		}

		// Token: 0x04000828 RID: 2088
		[SaveableField(1)]
		public string ID;

		// Token: 0x04000829 RID: 2089
		[SaveableField(2)]
		public TextObject Name;

		// Token: 0x0400082A RID: 2090
		[SaveableField(3)]
		public string SpecialityID;

		// Token: 0x0400082B RID: 2091
		[SaveableField(4)]
		public OfficialPositionSpecialityEffectType EffectType;

		// Token: 0x0400082C RID: 2092
		[SaveableField(5)]
		public float EffectBaseValue;

		// Token: 0x0400082D RID: 2093
		[SaveableField(6)]
		public float EffectGrowthValue;

		// Token: 0x0400082E RID: 2094
		[SaveableField(7)]
		public TextObject EffectDescription;
	}
}
