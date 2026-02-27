using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x02000139 RID: 313
	public class BattleRecord
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00053460 File Offset: 0x00051660
		public float Value
		{
			get
			{
				return this.nobleScore;
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00053478 File Offset: 0x00051678
		public BattleRecord(int nobleScore = 0)
		{
			this.nobleScore = (float)nobleScore;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0005348C File Offset: 0x0005168C
		public void OnNewBattleRecord(MapEvent.BattleTypes battleType, bool isWinner)
		{
			int num = BattleRecord.BattleType2NobleScore[battleType];
			if (isWinner)
			{
				this.nobleScore += (float)num;
			}
			else
			{
				this.nobleScore -= (float)num * 0.8f;
			}
		}

		// Token: 0x04000366 RID: 870
		private static readonly Dictionary<MapEvent.BattleTypes, int> BattleType2NobleScore = new Dictionary<MapEvent.BattleTypes, int>
		{
			{
				0,
				0
			},
			{
				1,
				10
			},
			{
				2,
				3
			},
			{
				3,
				3
			},
			{
				4,
				3
			},
			{
				5,
				25
			},
			{
				6,
				8
			},
			{
				7,
				20
			},
			{
				8,
				15
			}
		};

		// Token: 0x04000367 RID: 871
		[SaveableField(1)]
		private float nobleScore;
	}
}
