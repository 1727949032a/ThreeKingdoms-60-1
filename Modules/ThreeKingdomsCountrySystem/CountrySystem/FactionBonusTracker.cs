using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem
{
	// Token: 0x02000091 RID: 145
	public class FactionBonusTracker
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00035B36 File Offset: 0x00033D36
		public static FactionBonusTracker Instance
		{
			get
			{
				FactionBonusTracker result;
				if ((result = FactionBonusTracker._instance) == null)
				{
					result = (FactionBonusTracker._instance = new FactionBonusTracker());
				}
				return result;
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00035B4C File Offset: 0x00033D4C
		private FactionBonusTracker()
		{
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00035B6C File Offset: 0x00033D6C
		public bool HasFactionCountyBonus(IFaction faction, string countyTag)
		{
			string factionId = this.GetFactionId(faction);
			HashSet<string> hashSet;
			return this._factionCountyBonuses.TryGetValue(factionId, out hashSet) && hashSet.Contains(countyTag);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00035BA0 File Offset: 0x00033DA0
		public void MarkFactionCountyBonus(IFaction faction, string countyTag)
		{
			string factionId = this.GetFactionId(faction);
			bool flag = !this._factionCountyBonuses.ContainsKey(factionId);
			if (flag)
			{
				this._factionCountyBonuses[factionId] = new HashSet<string>();
			}
			this._factionCountyBonuses[factionId].Add(countyTag);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00035BF0 File Offset: 0x00033DF0
		public bool HasFactionHistoricalCombination(IFaction faction, string combinationId)
		{
			string factionId = this.GetFactionId(faction);
			HashSet<string> hashSet;
			return this._factionHistoricalCombinations.TryGetValue(factionId, out hashSet) && hashSet.Contains(combinationId);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00035C24 File Offset: 0x00033E24
		public void MarkFactionHistoricalCombination(IFaction faction, string combinationId)
		{
			string factionId = this.GetFactionId(faction);
			bool flag = !this._factionHistoricalCombinations.ContainsKey(factionId);
			if (flag)
			{
				this._factionHistoricalCombinations[factionId] = new HashSet<string>();
			}
			this._factionHistoricalCombinations[factionId].Add(combinationId);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00035C74 File Offset: 0x00033E74
		public void RemoveFactionCountyBonus(IFaction faction, string countyTag)
		{
			string factionId = this.GetFactionId(faction);
			HashSet<string> hashSet;
			bool flag = this._factionCountyBonuses.TryGetValue(factionId, out hashSet);
			if (flag)
			{
				hashSet.Remove(countyTag);
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00035CA8 File Offset: 0x00033EA8
		public void RemoveFactionHistoricalCombination(IFaction faction, string combinationId)
		{
			string factionId = this.GetFactionId(faction);
			HashSet<string> hashSet;
			bool flag = this._factionHistoricalCombinations.TryGetValue(factionId, out hashSet);
			if (flag)
			{
				hashSet.Remove(combinationId);
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00035CDC File Offset: 0x00033EDC
		private string GetFactionId(IFaction faction)
		{
			Kingdom kingdom = faction as Kingdom;
			bool flag = kingdom != null;
			string result;
			if (flag)
			{
				result = "kingdom_" + kingdom.StringId;
			}
			else
			{
				Clan clan = faction as Clan;
				bool flag2 = clan != null;
				if (flag2)
				{
					result = "clan_" + clan.StringId;
				}
				else
				{
					result = faction.ToString();
				}
			}
			return result;
		}

		// Token: 0x04000173 RID: 371
		private static FactionBonusTracker _instance;

		// Token: 0x04000174 RID: 372
		private readonly Dictionary<string, HashSet<string>> _factionCountyBonuses = new Dictionary<string, HashSet<string>>();

		// Token: 0x04000175 RID: 373
		private readonly Dictionary<string, HashSet<string>> _factionHistoricalCombinations = new Dictionary<string, HashSet<string>>();
	}
}
