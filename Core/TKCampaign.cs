using System;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.Bodyguard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.HistoryQuest;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.MapPass;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Core
{
	// Token: 0x02000292 RID: 658
	public class TKCampaign
	{
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x0600151C RID: 5404 RVA: 0x000C5180 File Offset: 0x000C3380
		public static TKCampaign Current
		{
			get
			{
				bool flag = TKCampaign._current == null;
				if (flag)
				{
					TKCampaign._current = new TKCampaign();
				}
				return TKCampaign._current;
			}
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x000C51B0 File Offset: 0x000C33B0
		public static void Initialize()
		{
			TKCampaign._current = null;
			TKCampaign.Current.OfficialPositionSystem = Campaign.Current.GetCampaignBehavior<OfficialPositionCoreBehavior>();
			TKCampaign.Current.PlayerInCamp = Campaign.Current.GetCampaignBehavior<PlayerInCampBehavior>();
			TKCampaign.Current.PlayerCampSystem = Campaign.Current.GetCampaignBehavior<OfficialPositionEnrollPartyBehavior>();
			TKCampaign.Current.JunSiMa = Campaign.Current.GetCampaignBehavior<OfficialPositionJunSiMaBehavior>();
			TKCampaign.Current.JunXuGuan = Campaign.Current.GetCampaignBehavior<OfficialPositionJunXuGuanBehavior>();
			TKCampaign.Current.OfficialPositionMenuDialogues = Campaign.Current.GetCampaignBehavior<OfficialPositionMenuDialoguesBehavior>();
			TKCampaign.Current.SpecialitySystem = Campaign.Current.GetCampaignBehavior<SpecialityCoreBehavior>();
			TKCampaign.Current.SpecialityEffect = Campaign.Current.GetCampaignBehavior<SpecialityEffectBehavior>();
			TKCampaign.Current.PlayerBodyguard = Campaign.Current.GetCampaignBehavior<PlayerBodyguardBehavior>();
			TKCampaign.Current.HistoryQuest = Campaign.Current.GetCampaignBehavior<HistoryQuestBehavior>();
			TKCampaign.Current.MapPassCb = Campaign.Current.GetCampaignBehavior<MapPassCampaignBehavior>();
			TKCampaign.Current.Military = Campaign.Current.GetCampaignBehavior<OfficialPositionMilitaryBehavior>();
			TKCampaign.Current.HeroTrain = Campaign.Current.GetCampaignBehavior<LordRecruitmentBehavior>();
			TKCampaign.Current.KingdomsScore = Campaign.Current.GetCampaignBehavior<KingdomsScoreBehavior>();
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600151E RID: 5406 RVA: 0x000C52EA File Offset: 0x000C34EA
		// (set) Token: 0x0600151F RID: 5407 RVA: 0x000C52F2 File Offset: 0x000C34F2
		public OfficialPositionCoreBehavior OfficialPositionSystem { get; private set; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x000C52FB File Offset: 0x000C34FB
		// (set) Token: 0x06001521 RID: 5409 RVA: 0x000C5303 File Offset: 0x000C3503
		public PlayerInCampBehavior PlayerInCamp { get; private set; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001522 RID: 5410 RVA: 0x000C530C File Offset: 0x000C350C
		// (set) Token: 0x06001523 RID: 5411 RVA: 0x000C5314 File Offset: 0x000C3514
		public OfficialPositionEnrollPartyBehavior PlayerCampSystem { get; private set; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001524 RID: 5412 RVA: 0x000C531D File Offset: 0x000C351D
		// (set) Token: 0x06001525 RID: 5413 RVA: 0x000C5325 File Offset: 0x000C3525
		public OfficialPositionJunSiMaBehavior JunSiMa { get; private set; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001526 RID: 5414 RVA: 0x000C532E File Offset: 0x000C352E
		// (set) Token: 0x06001527 RID: 5415 RVA: 0x000C5336 File Offset: 0x000C3536
		public OfficialPositionJunXuGuanBehavior JunXuGuan { get; private set; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001528 RID: 5416 RVA: 0x000C533F File Offset: 0x000C353F
		// (set) Token: 0x06001529 RID: 5417 RVA: 0x000C5347 File Offset: 0x000C3547
		public OfficialPositionMenuDialoguesBehavior OfficialPositionMenuDialogues { get; private set; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x000C5350 File Offset: 0x000C3550
		// (set) Token: 0x0600152B RID: 5419 RVA: 0x000C5358 File Offset: 0x000C3558
		public SpecialityCoreBehavior SpecialitySystem { get; private set; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x000C5361 File Offset: 0x000C3561
		// (set) Token: 0x0600152D RID: 5421 RVA: 0x000C5369 File Offset: 0x000C3569
		public SpecialityEffectBehavior SpecialityEffect { get; private set; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x000C5372 File Offset: 0x000C3572
		// (set) Token: 0x0600152F RID: 5423 RVA: 0x000C537A File Offset: 0x000C357A
		public PlayerBodyguardBehavior PlayerBodyguard { get; private set; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x000C5383 File Offset: 0x000C3583
		// (set) Token: 0x06001531 RID: 5425 RVA: 0x000C538B File Offset: 0x000C358B
		public HistoryQuestBehavior HistoryQuest { get; private set; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x000C5394 File Offset: 0x000C3594
		// (set) Token: 0x06001533 RID: 5427 RVA: 0x000C539C File Offset: 0x000C359C
		public MapPassCampaignBehavior MapPassCb { get; private set; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x000C53A5 File Offset: 0x000C35A5
		// (set) Token: 0x06001535 RID: 5429 RVA: 0x000C53AD File Offset: 0x000C35AD
		public OfficialPositionMilitaryBehavior Military { get; private set; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001536 RID: 5430 RVA: 0x000C53B6 File Offset: 0x000C35B6
		// (set) Token: 0x06001537 RID: 5431 RVA: 0x000C53BE File Offset: 0x000C35BE
		public LordRecruitmentBehavior HeroTrain { get; private set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001538 RID: 5432 RVA: 0x000C53C7 File Offset: 0x000C35C7
		// (set) Token: 0x06001539 RID: 5433 RVA: 0x000C53CF File Offset: 0x000C35CF
		public KingdomsScoreBehavior KingdomsScore { get; private set; }

		// Token: 0x040009C6 RID: 2502
		private static TKCampaign _current;
	}
}
