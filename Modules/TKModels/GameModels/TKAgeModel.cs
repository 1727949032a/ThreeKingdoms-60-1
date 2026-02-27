using System;
using TaleWorlds.CampaignSystem.GameComponents;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000055 RID: 85
	public class TKAgeModel : DefaultAgeModel
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000160B0 File Offset: 0x000142B0
		public override int HeroComesOfAge
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001AB RID: 427 RVA: 0x000160C4 File Offset: 0x000142C4
		public override int BecomeOldAge
		{
			get
			{
				return 60;
			}
		}
	}
}
