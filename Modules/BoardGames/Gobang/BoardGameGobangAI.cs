using System;
using System.Collections.Generic;
using Helpers;
using SandBox.BoardGames;
using SandBox.BoardGames.AI;
using SandBox.BoardGames.MissionLogics;
using YiGu.ThreeKingdoms.Modules.BoardGames.Gobang.Models;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Gobang
{
	// Token: 0x02000283 RID: 643
	public class BoardGameGobangAI : BoardGameAIBase
	{
		// Token: 0x060014E3 RID: 5347 RVA: 0x000C2C66 File Offset: 0x000C0E66
		public BoardGameGobangAI(BoardGameHelper.AIDifficulty difficulty, MissionBoardGameLogic boardGameHandler) : base(difficulty, boardGameHandler)
		{
			this._board = (base.BoardGameHandler.Board as BoardGameGobang);
			this._cache = new Dictionary<ulong, GobangZobristCache>();
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x000C2C93 File Offset: 0x000C0E93
		public void Reset()
		{
			this._cache.Clear();
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x000C2CA4 File Offset: 0x000C0EA4
		protected override void InitializeDifficulty()
		{
			switch (base.Difficulty)
			{
			case 0:
				this.MaxDepth = 2;
				break;
			case 1:
				this.MaxDepth = 3;
				break;
			case 2:
				this.MaxDepth = 4;
				break;
			}
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x000C2CEC File Offset: 0x000C0EEC
		public override Move CalculateMovementStageMove()
		{
			Move result = Move.Invalid;
			bool isReady = this._board.IsReady;
			if (isReady)
			{
				bool flag = this._board.Step == 0;
				if (flag)
				{
					result.Unit = this._board.GetUnplacedPawn(false);
					result.GoalTile = this._board.GetTile(8, 8);
				}
				else
				{
					int num = int.MinValue;
					foreach (GobangPossibleMove gobangPossibleMove in this._board.Evaluate.GetPossibleMoves(false))
					{
						Move move;
						move..ctor(this._board.GetUnplacedPawn(false), this._board.GetTile(gobangPossibleMove.X, gobangPossibleMove.Y));
						this._board.FakeMove(move);
						int num2 = -this.NegaMax(this.MaxDepth, -1, -2147483647, int.MaxValue);
						this._board.UndoFakeMove();
						bool flag2 = num2 > num;
						if (flag2)
						{
							num = num2;
							result = move;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x000C2E2C File Offset: 0x000C102C
		private int NegaMax(int depth, int color, int alpha, int beta)
		{
			ulong hash = this._board.GetHash();
			bool flag = this._cache.ContainsKey(hash) && this._cache[hash].Depth >= depth;
			int result;
			if (flag)
			{
				result = this._cache[hash].Score;
			}
			else
			{
				bool flag2 = depth == 0;
				if (flag2)
				{
					result = color * this._board.Evaluate.Evaluation();
				}
				else
				{
					List<GobangPossibleMove> possibleMoves = this._board.Evaluate.GetPossibleMoves(color == 1);
					bool flag3 = possibleMoves.Count == 0;
					if (flag3)
					{
						result = color * this._board.Evaluate.Evaluation();
					}
					else
					{
						foreach (GobangPossibleMove gobangPossibleMove in possibleMoves)
						{
							Move move;
							move..ctor(this._board.GetUnplacedPawn(color != 1), this._board.GetTile(gobangPossibleMove.X, gobangPossibleMove.Y));
							this._board.FakeMove(move);
							int num = -this.NegaMax(depth - 1, -color, -beta, -alpha);
							this._board.UndoFakeMove();
							bool flag4 = num >= beta;
							if (flag4)
							{
								return beta;
							}
							bool flag5 = num > alpha;
							if (flag5)
							{
								alpha = num;
							}
						}
						bool flag6 = this._cache.ContainsKey(hash);
						if (flag6)
						{
							this._cache[hash].Depth = depth;
							this._cache[hash].Score = alpha;
						}
						else
						{
							this._cache.Add(hash, new GobangZobristCache
							{
								Depth = depth,
								Score = alpha
							});
						}
						result = alpha;
					}
				}
			}
			return result;
		}

		// Token: 0x040009AD RID: 2477
		private BoardGameGobang _board;

		// Token: 0x040009AE RID: 2478
		private Dictionary<ulong, GobangZobristCache> _cache;
	}
}
