using System;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001AC RID: 428
	public class AuthorityBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C99 RID: 3225 RVA: 0x00070917 File Offset: 0x0006EB17
		public override void RegisterEvents()
		{
			CampaignEvents.OnClanInfluenceChangedEvent.AddNonSerializedListener(this, new Action<Clan, float>(this.OnClanInfluenceChanged));
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00070932 File Offset: 0x0006EB32
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00070938 File Offset: 0x0006EB38
		private void OnClanInfluenceChanged(Clan clan, float change)
		{
			bool flag = clan == Clan.PlayerClan && !this.CanPlayerGainInfluence();
			if (flag)
			{
				clan.Influence = 0f;
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0007096C File Offset: 0x0006EB6C
		public bool CanPlayerGainInfluence()
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			OfficialPosition heroActiveNobleOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveNobleOP(Hero.MainHero);
			OfficialPosition heroActivePoliticalOp = TKCampaign.Current.OfficialPositionSystem.GetHeroActivePoliticalOp(Hero.MainHero);
			return (heroActiveMilitaryOP != null && heroActiveMilitaryOP.CanPlayerInPolitics) || (heroActiveNobleOP != null && heroActiveMilitaryOP.CanPlayerInPolitics) || (heroActivePoliticalOp != null && heroActivePoliticalOp.CanPlayerInPolitics);
		}
	}
}
