using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x02000007 RID: 7
	public static class AutoJoinKingdomUtils
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00003170 File Offset: 0x00001370
		public static bool JoinNewKingdom(Clan clan)
		{
			bool flag = !AutoJoinKingdomUtils.CanJoin(clan);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				Kingdom kingdom = AutoJoinKingdomUtils.SelectKingdom(clan);
				bool flag2 = kingdom == null;
				if (flag2)
				{
					result = false;
				}
				else
				{
					ChangeKingdomAction.ApplyByJoinToKingdom(clan, kingdom, true);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000031B0 File Offset: 0x000013B0
		public static bool CanJoin(Clan clan)
		{
			return clan != null && !clan.IsEliminated && !clan.IsClanTypeMercenary && !clan.IsRebelClan && !clan.IsMinorFaction && clan.IsNoble && clan.Kingdom == null && clan != Clan.PlayerClan;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003200 File Offset: 0x00001400
		private static Kingdom SelectKingdom(Clan clan)
		{
			AutoJoinKingdomUtils.KingdomCandidate[] array = new AutoJoinKingdomUtils.KingdomCandidate[128];
			int num = 0;
			foreach (Kingdom kingdom in Kingdom.All)
			{
				bool flag = kingdom.IsEliminated || kingdom.IsAtWarWith(clan) || kingdom.Settlements.Count <= 1;
				if (!flag)
				{
					bool flag2 = kingdom.Leader == null || clan.Leader == null;
					if (!flag2)
					{
						array[num++] = new AutoJoinKingdomUtils.KingdomCandidate(kingdom, clan);
					}
				}
			}
			bool flag3 = num == 0;
			Kingdom result;
			if (flag3)
			{
				result = null;
			}
			else
			{
				ArraySegment<AutoJoinKingdomUtils.KingdomCandidate> arraySegment = AutoJoinKingdomUtils.FilterTop(array, num, (AutoJoinKingdomUtils.KingdomCandidate c) => c.IsSameCulture && c.Relation > 12f);
				bool flag4 = arraySegment.Count > 0;
				if (flag4)
				{
					result = AutoJoinKingdomUtils.PickWeakestAmong(arraySegment);
				}
				else
				{
					ArraySegment<AutoJoinKingdomUtils.KingdomCandidate> arraySegment2 = AutoJoinKingdomUtils.FilterTop(array, num, (AutoJoinKingdomUtils.KingdomCandidate c) => c.Relation > 22f);
					bool flag5 = arraySegment2.Count > 0;
					if (flag5)
					{
						result = AutoJoinKingdomUtils.PickBestScore(arraySegment2);
					}
					else
					{
						ArraySegment<AutoJoinKingdomUtils.KingdomCandidate> arraySegment3 = AutoJoinKingdomUtils.FilterTop(array, num, (AutoJoinKingdomUtils.KingdomCandidate c) => c.IsSameCulture);
						bool flag6 = arraySegment3.Count > 0;
						if (flag6)
						{
							result = AutoJoinKingdomUtils.PickWeightedRandom(arraySegment3);
						}
						else
						{
							ArraySegment<AutoJoinKingdomUtils.KingdomCandidate> arraySegment4 = new ArraySegment<AutoJoinKingdomUtils.KingdomCandidate>(array, 0, num);
							result = AutoJoinKingdomUtils.PickWeightedRandom(arraySegment4);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000033C4 File Offset: 0x000015C4
		private static Kingdom PickWeakestAmong(IReadOnlyList<AutoJoinKingdomUtils.KingdomCandidate> src)
		{
			Kingdom kingdom = null;
			float num = float.MinValue;
			float num2 = float.MaxValue;
			foreach (AutoJoinKingdomUtils.KingdomCandidate kingdomCandidate in src)
			{
				float relation = kingdomCandidate.Relation;
				float strength = kingdomCandidate.Strength;
				bool flag = relation > num || (MathF.Abs(relation - num) < 0.0001f && strength < num2);
				if (flag)
				{
					num = relation;
					num2 = strength;
					kingdom = kingdomCandidate.Kingdom;
				}
			}
			return kingdom ?? src[0].Kingdom;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003478 File Offset: 0x00001678
		private static Kingdom PickBestScore(IReadOnlyList<AutoJoinKingdomUtils.KingdomCandidate> src)
		{
			Kingdom kingdom = null;
			float num = float.MinValue;
			foreach (AutoJoinKingdomUtils.KingdomCandidate kingdomCandidate in src)
			{
				bool flag = kingdomCandidate.Score > num;
				if (flag)
				{
					num = kingdomCandidate.Score;
					kingdom = kingdomCandidate.Kingdom;
				}
			}
			return kingdom ?? src[0].Kingdom;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000034FC File Offset: 0x000016FC
		private static Kingdom PickWeightedRandom(IReadOnlyList<AutoJoinKingdomUtils.KingdomCandidate> src)
		{
			float num = 0f;
			foreach (AutoJoinKingdomUtils.KingdomCandidate kingdomCandidate in src)
			{
				num += kingdomCandidate.Weight;
			}
			bool flag = num <= 0f;
			Kingdom kingdom;
			if (flag)
			{
				kingdom = src[0].Kingdom;
			}
			else
			{
				float num2 = MBRandom.RandomFloat * num;
				float num3 = 0f;
				for (int i = 0; i < src.Count; i++)
				{
					num3 += src[i].Weight;
					bool flag2 = num2 <= num3;
					if (flag2)
					{
						return src[i].Kingdom;
					}
				}
				kingdom = src[src.Count - 1].Kingdom;
			}
			return kingdom;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000035E4 File Offset: 0x000017E4
		private static ArraySegment<AutoJoinKingdomUtils.KingdomCandidate> FilterTop(AutoJoinKingdomUtils.KingdomCandidate[] src, int length, Predicate<AutoJoinKingdomUtils.KingdomCandidate> pred)
		{
			int count = 0;
			for (int i = 0; i < length; i++)
			{
				bool flag = pred(src[i]);
				if (flag)
				{
					src[count++] = src[i];
				}
			}
			return new ArraySegment<AutoJoinKingdomUtils.KingdomCandidate>(src, 0, count);
		}

		// Token: 0x02000298 RID: 664
		private readonly struct KingdomCandidate
		{
			// Token: 0x0600157B RID: 5499 RVA: 0x000C6060 File Offset: 0x000C4260
			public KingdomCandidate(Kingdom k, Clan c)
			{
				bool flag = k.Leader == null || c.Leader == null;
				if (flag)
				{
					this.Kingdom = null;
					this.IsSameCulture = false;
					this.Relation = 0f;
					this.Strength = 0f;
					this.Score = 0f;
					this.Weight = 0f;
				}
				else
				{
					this.Kingdom = k;
					this.IsSameCulture = (k.Culture.StringId == c.Culture.StringId);
					this.Relation = (float)c.Leader.GetRelation(k.Leader);
					this.Strength = k.TotalStrength;
					float num = MathF.Clamp((this.Relation + 30f) / 60f, 0f, 1f);
					float num2 = 1f / MathF.Max(1f, this.Strength * 0.01f);
					this.Score = num * 0.7f + num2 * 0.3f;
					this.Weight = this.Score + 0.01f;
				}
			}

			// Token: 0x040009E9 RID: 2537
			public readonly Kingdom Kingdom;

			// Token: 0x040009EA RID: 2538
			public readonly bool IsSameCulture;

			// Token: 0x040009EB RID: 2539
			public readonly float Relation;

			// Token: 0x040009EC RID: 2540
			public readonly float Strength;

			// Token: 0x040009ED RID: 2541
			public readonly float Score;

			// Token: 0x040009EE RID: 2542
			public readonly float Weight;
		}
	}
}
