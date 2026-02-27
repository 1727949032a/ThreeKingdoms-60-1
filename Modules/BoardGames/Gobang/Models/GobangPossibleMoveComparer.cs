using System;
using System.Collections.Generic;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Gobang.Models
{
	// Token: 0x02000288 RID: 648
	public class GobangPossibleMoveComparer : IComparer<GobangPossibleMove>
	{
		// Token: 0x060014F0 RID: 5360 RVA: 0x000C3AB8 File Offset: 0x000C1CB8
		public int Compare(GobangPossibleMove x, GobangPossibleMove y)
		{
			bool flag = x.Score == y.Score;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				bool flag2 = x.Score > y.Score;
				if (flag2)
				{
					result = -1;
				}
				else
				{
					result = 1;
				}
			}
			return result;
		}
	}
}
