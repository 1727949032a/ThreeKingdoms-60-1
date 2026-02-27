using System;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Gobang.Models
{
	// Token: 0x02000287 RID: 647
	public struct GobangPossibleMove
	{
		// Token: 0x060014EF RID: 5359 RVA: 0x000C3A9F File Offset: 0x000C1C9F
		public GobangPossibleMove(int x, int y, int score)
		{
			this.X = x;
			this.Y = y;
			this.Score = score;
		}

		// Token: 0x040009B8 RID: 2488
		public int X;

		// Token: 0x040009B9 RID: 2489
		public int Y;

		// Token: 0x040009BA RID: 2490
		public int Score;
	}
}
