using System;
using System.Collections.Generic;
using Helpers;
using SandBox.BoardGames;
using SandBox.BoardGames.AI;
using SandBox.BoardGames.MissionLogics;
using SandBox.BoardGames.Tiles;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.LinearJump
{
	// Token: 0x02000280 RID: 640
	public class BoardGameLinearJumpAI : BoardGameAIBase
	{
		// Token: 0x060014BB RID: 5307 RVA: 0x000C1825 File Offset: 0x000BFA25
		public BoardGameLinearJumpAI(BoardGameHelper.AIDifficulty difficulty, MissionBoardGameLogic boardGameHandler) : base(difficulty, boardGameHandler)
		{
			this._board = (base.BoardGameHandler.Board as BoardGameLinearJump);
			this._moveHistories = new Stack<Move>();
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x000C1854 File Offset: 0x000BFA54
		protected override void InitializeDifficulty()
		{
			switch (base.Difficulty)
			{
			case 0:
				this.MaxDepth = 3;
				break;
			case 1:
				this.MaxDepth = 5;
				break;
			case 2:
				this.MaxDepth = 7;
				break;
			}
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x000C189C File Offset: 0x000BFA9C
		public override Move CalculateMovementStageMove()
		{
			Move result = Move.Invalid;
			bool isReady = this._board.IsReady;
			if (isReady)
			{
				List<List<Move>> list = this._board.CalculateAllValidMoves(1);
				bool flag = this._board.HasMovesAvailable(ref list);
				if (flag)
				{
					int num = int.MinValue;
					foreach (List<Move> list2 in list)
					{
						bool abortRequested = base.AbortRequested;
						if (abortRequested)
						{
							break;
						}
						foreach (Move move in list2)
						{
							bool abortRequested2 = base.AbortRequested;
							if (abortRequested2)
							{
								break;
							}
							this.FakeMove(move);
							int num2 = -this.NegaMax(this.MaxDepth, -1, -2147483647, int.MaxValue);
							this.UndoMove();
							bool flag2 = num2 > num;
							if (flag2)
							{
								num = num2;
								result = move;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x000C19D8 File Offset: 0x000BFBD8
		private int NegaMax(int depth, int color, int alpha, int beta)
		{
			bool flag = depth == 0;
			int result;
			if (flag)
			{
				result = color * this.Evaluation();
			}
			else
			{
				List<List<Move>> list = this._board.CalculateAllValidMoves((color == 1) ? 1 : 0);
				bool flag2 = !this._board.HasMovesAvailable(ref list);
				if (flag2)
				{
					result = color * this.Evaluation();
				}
				else
				{
					foreach (List<Move> list2 in list)
					{
						foreach (Move move in list2)
						{
							this.FakeMove(move);
							int num = -this.NegaMax(depth - 1, -color, -beta, -alpha);
							this.UndoMove();
							bool flag3 = num >= beta;
							if (flag3)
							{
								return num;
							}
							alpha = MathF.Max(num, alpha);
						}
					}
					result = alpha;
				}
			}
			return result;
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x000C1AFC File Offset: 0x000BFCFC
		public int Evaluation()
		{
			List<List<Move>> list = this._board.CalculateAllValidMoves(0);
			bool flag = !this._board.HasMovesAvailable(ref list);
			int result;
			if (flag)
			{
				result = -10000;
			}
			else
			{
				int num = 0;
				int num2 = 0;
				foreach (TileBase tileBase in this._board.Tiles)
				{
					Tile1D tile1D = tileBase as Tile1D;
					bool flag2 = tile1D.PawnOnTile != null;
					if (flag2)
					{
						PawnLinearJump pawnLinearJump = tileBase.PawnOnTile as PawnLinearJump;
						bool playerOne = pawnLinearJump.PlayerOne;
						if (playerOne)
						{
							num += this._board.TileCount - 1 - pawnLinearJump.X;
						}
						else
						{
							num2 += pawnLinearJump.X;
						}
					}
				}
				float num3 = MBRandom.RandomFloat;
				switch (base.Difficulty)
				{
				case 0:
					num3 = num3 * 0.7f + 0.5f;
					break;
				case 1:
					num3 = num3 * 0.5f + 0.65f;
					break;
				case 2:
					num3 = num3 * 0.35f + 0.75f;
					break;
				}
				result = (int)((float)(20 * (num2 - num)) * num3);
			}
			return result;
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x000C1C30 File Offset: 0x000BFE30
		private void FakeMove(Move move)
		{
			Tile1D tile1D = move.GoalTile as Tile1D;
			PawnLinearJump pawnLinearJump = move.Unit as PawnLinearJump;
			this._moveHistories.Push(new Move(pawnLinearJump, this._board.Tiles[pawnLinearJump.X]));
			this._board.Tiles[pawnLinearJump.X].PawnOnTile = null;
			tile1D.PawnOnTile = pawnLinearJump;
			pawnLinearJump.X = tile1D.X;
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x000C1CA8 File Offset: 0x000BFEA8
		private void UndoMove()
		{
			bool flag = this._moveHistories.Count == 0;
			if (!flag)
			{
				Move move = this._moveHistories.Pop();
				Tile1D tile1D = move.GoalTile as Tile1D;
				PawnLinearJump pawnLinearJump = move.Unit as PawnLinearJump;
				this._board.Tiles[pawnLinearJump.X].PawnOnTile = null;
				tile1D.PawnOnTile = pawnLinearJump;
				pawnLinearJump.X = tile1D.X;
			}
		}

		// Token: 0x040009A0 RID: 2464
		private BoardGameLinearJump _board;

		// Token: 0x040009A1 RID: 2465
		private Stack<Move> _moveHistories;
	}
}
