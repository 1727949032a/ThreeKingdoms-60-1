using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors
{
	// Token: 0x02000277 RID: 631
	public class BodyguardCoreBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600148A RID: 5258 RVA: 0x000C0658 File Offset: 0x000BE858
		internal bool IsBodyguard(Hero hero)
		{
			return this._chosenBodyguards.Contains(hero);
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x000C0676 File Offset: 0x000BE876
		internal void AddBodyguard(Hero hero)
		{
			this._chosenBodyguards.Add(hero);
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x000C0686 File Offset: 0x000BE886
		internal void RemoveBodyguard(Hero hero)
		{
			this._chosenBodyguards.Remove(hero);
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x000C0698 File Offset: 0x000BE898
		public Hero GetCaptainOfBodyguard(MobileParty party)
		{
			bool flag = party == null;
			Hero result;
			if (flag)
			{
				result = null;
			}
			else
			{
				Hero hero;
				bool flag2 = this._parties2CaptainOfBodyguardDict.TryGetValue(party, out hero);
				if (flag2)
				{
					result = hero;
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x000C06D0 File Offset: 0x000BE8D0
		public bool IsCaptainOfBodyguard(Hero hero, MobileParty party)
		{
			bool flag = hero == null || party == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				Hero hero2;
				bool flag2 = this._parties2CaptainOfBodyguardDict.TryGetValue(party, out hero2) && hero2 == hero;
				result = flag2;
			}
			return result;
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x000C0718 File Offset: 0x000BE918
		public void UpdateCaptainOfBodyguard(MobileParty party, Hero hero)
		{
			bool flag = party == null;
			if (!flag)
			{
				bool flag2 = hero == null;
				if (flag2)
				{
					this._parties2CaptainOfBodyguardDict.Remove(party);
				}
				else
				{
					this._parties2CaptainOfBodyguardDict[party] = hero;
				}
			}
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x000C075C File Offset: 0x000BE95C
		public void RemoveCaptainOfBodyguard(MobileParty party)
		{
			bool flag = party == null;
			if (!flag)
			{
				this._parties2CaptainOfBodyguardDict.Remove(party);
			}
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x000C0784 File Offset: 0x000BE984
		internal bool IsHeroAssignableForCaptainOfBodyguardInParty(Hero hero, MobileParty party)
		{
			bool flag = hero == null || party == null;
			return !flag;
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x000C07AA File Offset: 0x000BE9AA
		public override void RegisterEvents()
		{
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x000C07B0 File Offset: 0x000BE9B0
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<Hero>>(base.GetType().Name + "__chosenBodyguards", ref this._chosenBodyguards);
			dataStore.SyncData<Dictionary<MobileParty, Hero>>(base.GetType().Name + "__parties2CaptainOfBodyguardDict", ref this._parties2CaptainOfBodyguardDict);
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x000C0802 File Offset: 0x000BEA02
		// (set) Token: 0x06001495 RID: 5269 RVA: 0x000C080A File Offset: 0x000BEA0A
		internal ClanPartyItemVMMixin ActiveExtendedClanParty { get; set; }

		// Token: 0x04000994 RID: 2452
		private List<Hero> _chosenBodyguards = new List<Hero>();

		// Token: 0x04000995 RID: 2453
		private Dictionary<MobileParty, Hero> _parties2CaptainOfBodyguardDict = new Dictionary<MobileParty, Hero>();
	}
}
