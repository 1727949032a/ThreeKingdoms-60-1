using System;
using System.Linq;

namespace YiGu.ThreeKingdoms.Modules.CharacterCreationPatches.Models
{
	// Token: 0x02000261 RID: 609
	public class CharacterCreationConfigBackStoryCondition
	{
		// Token: 0x060013BC RID: 5052 RVA: 0x000BAB50 File Offset: 0x000B8D50
		public bool Check(string cultureId, CharacterCreationConfigBackStoryOccupation occupation, bool female = false)
		{
			bool result = true;
			bool flag = this.Culture.Length != 0 && !this.Culture.Contains(cultureId);
			if (flag)
			{
				result = false;
			}
			bool flag2 = !string.IsNullOrEmpty(this.FamilyType);
			if (flag2)
			{
				bool? flag3 = (occupation != null) ? new bool?(occupation.Urban) : null;
				bool flag4 = this.FamilyType == "Urban";
				bool flag5 = !(flag3.GetValueOrDefault() == flag4 & flag3 != null);
				if (flag5)
				{
					result = false;
				}
			}
			bool flag6 = !string.IsNullOrEmpty(this.EconomyType);
			if (flag6)
			{
				bool? flag3 = (occupation != null) ? new bool?(occupation.Rich) : null;
				bool flag4 = this.EconomyType == "Rich";
				bool flag7 = !(flag3.GetValueOrDefault() == flag4 & flag3 != null);
				if (flag7)
				{
					result = false;
				}
			}
			bool flag8 = this.Occupation.Length != 0 && !this.Occupation.Contains((occupation != null) ? occupation.Id : null);
			if (flag8)
			{
				result = false;
			}
			bool flag9 = !string.IsNullOrEmpty(this.Gender);
			if (flag9)
			{
				bool flag10 = female != (this.Gender == "Female");
				if (flag10)
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x04000949 RID: 2377
		public string[] Culture;

		// Token: 0x0400094A RID: 2378
		public string FamilyType;

		// Token: 0x0400094B RID: 2379
		public string EconomyType;

		// Token: 0x0400094C RID: 2380
		public string[] Occupation;

		// Token: 0x0400094D RID: 2381
		public string Gender;
	}
}
