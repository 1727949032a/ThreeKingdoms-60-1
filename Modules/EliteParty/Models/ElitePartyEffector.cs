using System;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.Models
{
	// Token: 0x0200022C RID: 556
	public class ElitePartyEffector
	{
		// Token: 0x0600122C RID: 4652 RVA: 0x000AF597 File Offset: 0x000AD797
		public ElitePartyEffector(ElitePartySpeciality elitePartySpeciality, int effectLevel)
		{
			this.ElitePartySpeciality = elitePartySpeciality;
			this.EffectLevel = effectLevel;
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x000AF5B1 File Offset: 0x000AD7B1
		// (set) Token: 0x0600122E RID: 4654 RVA: 0x000AF5B9 File Offset: 0x000AD7B9
		public ElitePartySpeciality ElitePartySpeciality { get; private set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x000AF5C2 File Offset: 0x000AD7C2
		// (set) Token: 0x06001230 RID: 4656 RVA: 0x000AF5CA File Offset: 0x000AD7CA
		public int EffectLevel { get; private set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x000AF5D4 File Offset: 0x000AD7D4
		public string Description
		{
			get
			{
				string text = string.Empty;
				bool flag = this.ElitePartySpeciality.EffectType == OfficialPositionSpecialityEffectType.Percentage;
				if (flag)
				{
					text = Math.Abs(this.ElitePartySpeciality.EffectBaseValue + (float)(this.EffectLevel - 1) * this.ElitePartySpeciality.EffectGrowthValue).ToString() + "%";
				}
				else
				{
					bool flag2 = this.ElitePartySpeciality.EffectType == OfficialPositionSpecialityEffectType.Add;
					if (flag2)
					{
						text = Math.Abs(this.ElitePartySpeciality.EffectBaseValue + (float)(this.EffectLevel - 1) * this.ElitePartySpeciality.EffectGrowthValue).ToString();
					}
				}
				bool flag3 = !string.IsNullOrEmpty(text);
				string result;
				if (flag3)
				{
					result = this.ElitePartySpeciality.EffectDescription.ToString().Replace("<>", text);
				}
				else
				{
					result = this.ElitePartySpeciality.EffectDescription.ToString();
				}
				return result;
			}
		}
	}
}
