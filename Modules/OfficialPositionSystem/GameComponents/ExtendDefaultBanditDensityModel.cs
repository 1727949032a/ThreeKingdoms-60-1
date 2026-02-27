using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.GameComponents
{
	// Token: 0x02000181 RID: 385
	public class ExtendDefaultBanditDensityModel : DefaultBanditDensityModel
	{
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		public override int NumberOfMaximumLooterParties
		{
			get
			{
				return 150;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x0006C1FB File Offset: 0x0006A3FB
		public override int NumberOfMinimumBanditPartiesInAHideoutToInfestIt
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0006C1FE File Offset: 0x0006A3FE
		public override int NumberOfMaximumBanditPartiesInEachHideout
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x0006C201 File Offset: 0x0006A401
		public override int NumberOfMaximumBanditPartiesAroundEachHideout
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0006C204 File Offset: 0x0006A404
		public override int NumberOfMaximumHideoutsAtEachBanditFaction
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0006C208 File Offset: 0x0006A408
		public override int NumberOfInitialHideoutsAtEachBanditFaction
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x0006C20B File Offset: 0x0006A40B
		public override int NumberOfMinimumBanditTroopsInHideoutMission
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0006C20F File Offset: 0x0006A40F
		public override int NumberOfMaximumTroopCountForFirstFightInHideout
		{
			get
			{
				return MathF.Floor((float)(6.0 * (2.0 + (double)Campaign.Current.PlayerProgress)));
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x0006C236 File Offset: 0x0006A436
		public override int NumberOfMaximumTroopCountForBossFightInHideout
		{
			get
			{
				return MathF.Floor((float)(1.0 + 5.0 * (1.0 + (double)Campaign.Current.PlayerProgress)));
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x0006C267 File Offset: 0x0006A467
		public override float SpawnPercentageForFirstFightInHideoutMission
		{
			get
			{
				return 0.75f;
			}
		}
	}
}
