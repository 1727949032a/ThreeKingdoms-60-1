using System;
using System.Collections.Generic;
using SandBox.BoardGames;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Gobang
{
	// Token: 0x02000284 RID: 644
	internal class BoardGameGobangBoardMove
	{
		// Token: 0x060014E8 RID: 5352 RVA: 0x000C3018 File Offset: 0x000C1218
		public BoardGameGobangBoardMove(BoardGameGobang board)
		{
			this._board = board;
		}

		// Token: 0x040009AF RID: 2479
		private Stack<Move> _moveHistories = new Stack<Move>();

		// Token: 0x040009B0 RID: 2480
		private BoardGameGobang _board;
	}
}
