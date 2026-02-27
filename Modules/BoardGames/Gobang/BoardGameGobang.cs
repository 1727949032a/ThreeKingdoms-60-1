using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.BoardGames;
using SandBox.BoardGames.MissionLogics;
using SandBox.BoardGames.Objects;
using SandBox.BoardGames.Pawns;
using SandBox.BoardGames.Tiles;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.BoardGames.Gobang.Models;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Gobang
{
	// Token: 0x02000282 RID: 642
	public class BoardGameGobang : BoardGameBase
	{
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x000C1D55 File Offset: 0x000BFF55
		public override int TileCount
		{
			get
			{
				return this.BoardSize * this.BoardSize;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x000C1D64 File Offset: 0x000BFF64
		protected override bool RotateBoard
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x000C1D67 File Offset: 0x000BFF67
		protected override bool PreMovementStagePresent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x000C1D6A File Offset: 0x000BFF6A
		protected override bool DiceRollRequired
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x000C1D6D File Offset: 0x000BFF6D
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x000C1D78 File Offset: 0x000BFF78
		protected override PawnBase SelectedUnit
		{
			get
			{
				return base.SelectedUnit;
			}
			set
			{
				bool flag = value == null && base.PlayerTurn == 0;
				if (!flag)
				{
					base.SelectedUnit = value;
					base.HideAllValidTiles();
				}
			}
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x000C1DAC File Offset: 0x000BFFAC
		public BoardGameGobang(MissionBoardGameLogic mission, PlayerTurn startingPlayer) : base(mission, new TextObject("{=*}五子棋", null), startingPlayer)
		{
			this.Evaluate = new BoardGameGobangEvaluate(this);
			this._zobrist = new GobangZobrist(this.BoardSize);
			this._moveHistories = new Stack<Move>();
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x000C1E00 File Offset: 0x000C0000
		public override List<Move> CalculateValidMoves(PawnBase pawn)
		{
			List<Move> list = new List<Move>();
			for (int i = 0; i < this.BoardSize; i++)
			{
				for (int j = 0; j < this.BoardSize; j++)
				{
					TileBase tile = this.GetTile(j, i);
					bool flag = tile.PawnOnTile == null;
					if (flag)
					{
						list.Add(new Move(pawn, tile));
					}
				}
			}
			return list;
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x000C1E78 File Offset: 0x000C0078
		public override void InitializeSound()
		{
			PawnBase.PawnMoveSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/minigame/move_stone");
			PawnBase.PawnSelectSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/minigame/pick_stone");
			PawnBase.PawnTapSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/minigame/drop_stone");
			PawnBase.PawnRemoveSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/minigame/out_stone");
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x000C1EC8 File Offset: 0x000C00C8
		public override void InitializeTiles()
		{
			bool flag = base.Tiles == null;
			if (flag)
			{
				base.Tiles = new TileBase[this.TileCount];
			}
			List<GameEntity> source = new List<GameEntity>();
			Mission.Current.Scene.FindEntityWithTag("boardgame_tiles").GetChildrenRecursive(ref source);
			int y;
			int num;
			for (y = 0; y < this.BoardSize; y = num + 1)
			{
				int x;
				for (x = 0; x < this.BoardSize; x = num + 1)
				{
					GameEntity gameEntity = source.FirstOrDefault((GameEntity entity) => entity.HasTag(string.Format("tile_{0}_{1}", x, y)));
					BoardGameDecal firstScriptOfType = source.FirstOrDefault((GameEntity entity) => entity.HasTag(string.Format("decal_{0}_{1}", x, y))).GetFirstScriptOfType<BoardGameDecal>();
					this.SetTile(new Tile2D(gameEntity, firstScriptOfType, x, y), x, y);
					num = x;
				}
				num = y;
			}
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x000C1FF8 File Offset: 0x000C01F8
		public override void InitializeUnits()
		{
			bool flag = this._whiteUnits == null || this._blackUnits == null;
			if (flag)
			{
				this._whiteUnits = new List<PawnBase>();
				this._blackUnits = new List<PawnBase>();
				int num = 0;
				GameEntity gameEntity;
				GameEntity gameEntity2;
				do
				{
					gameEntity = Mission.Current.Scene.FindEntityWithTag("player_one_unit_" + num.ToString());
					gameEntity2 = Mission.Current.Scene.FindEntityWithTag("player_two_unit_" + num.ToString());
					bool flag2 = gameEntity != null;
					if (flag2)
					{
						this._blackUnits.Add(base.InitializeUnit(new PawnGobang(gameEntity, true)));
					}
					bool flag3 = gameEntity2 != null;
					if (flag3)
					{
						this._whiteUnits.Add(base.InitializeUnit(new PawnGobang(gameEntity2, false)));
					}
					num++;
				}
				while (gameEntity != null || gameEntity2 != null);
			}
			base.PlayerOneUnits = this._blackUnits;
			base.PlayerTwoUnits = this._whiteUnits;
			foreach (PawnBase pawnBase in base.PlayerOneUnits)
			{
				pawnBase.Reset();
				pawnBase.SetPlayerOne(true);
			}
			foreach (PawnBase pawnBase2 in base.PlayerTwoUnits)
			{
				pawnBase2.Reset();
				pawnBase2.SetPlayerOne(false);
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x000C21B4 File Offset: 0x000C03B4
		protected override bool CheckGameEnded()
		{
			bool readyToPlay = this.ReadyToPlay;
			if (readyToPlay)
			{
				PawnGobang pawnGobang = this._lastMovePawn as PawnGobang;
				bool flag = pawnGobang != null && pawnGobang.IsPlaced && this.Evaluate.IsKillGame(pawnGobang.X, pawnGobang.Y);
				if (flag)
				{
					bool playerOne = pawnGobang.PlayerOne;
					if (playerOne)
					{
						base.OnVictory("str_boardgame_victory_message");
					}
					else
					{
						base.OnDefeat("str_boardgame_defeat_message");
					}
					this.ReadyToPlay = false;
					return true;
				}
				bool flag2 = this.Step == this.BoardSize * this.BoardSize;
				if (flag2)
				{
					base.OnDraw("str_boardgame_draw_message");
					this.ReadyToPlay = false;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x000C2272 File Offset: 0x000C0472
		protected override void OnAfterBoardSetUp()
		{
			this.ReadyToPlay = true;
			this.UpdateSelectPawn();
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x000C2284 File Offset: 0x000C0484
		protected override PawnBase SelectPawn(PawnBase pawn)
		{
			return pawn;
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x000C2298 File Offset: 0x000C0498
		protected override void SwitchPlayerTurn()
		{
			bool flag = base.PlayerTurn == 1;
			if (flag)
			{
				base.PlayerTurn = 2;
				this.SelectedUnit = this.GetUnplacedPawn(true);
			}
			else
			{
				bool flag2 = base.PlayerTurn == 3;
				if (flag2)
				{
					base.PlayerTurn = 0;
				}
			}
			this.UpdateSelectPawn();
			this.CheckGameEnded();
			base.SwitchPlayerTurn();
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x000C22FC File Offset: 0x000C04FC
		protected override void MovePawnToTileDelayed(PawnBase pawn, TileBase tile, bool instantMove, bool displayMessage, float delay)
		{
			base.MovePawnToTileDelayed(pawn, tile, instantMove, displayMessage, delay);
			bool flag = pawn != null && tile.PawnOnTile == null;
			if (flag)
			{
				if (displayMessage)
				{
					bool flag2 = base.PlayerTurn == 0;
					if (flag2)
					{
						InformationManager.DisplayMessage(new InformationMessage(GameTexts.FindText("str_boardgame_move_piece_player", null).ToString()));
					}
					else
					{
						InformationManager.DisplayMessage(new InformationMessage(GameTexts.FindText("str_boardgame_move_piece_opponent", null).ToString()));
					}
				}
				PawnGobang pawnGobang = pawn as PawnGobang;
				Tile2D tile2D = tile as Tile2D;
				bool isPlaced = pawnGobang.IsPlaced;
				if (isPlaced)
				{
					this.GetTile(pawnGobang.X, pawnGobang.Y).PawnOnTile = null;
				}
				Vec3 globalPosition = pawnGobang.Entity.GlobalPosition;
				Vec3 globalPosition2 = tile2D.Entity.GlobalPosition;
				float num = this.BoardEntity.GlobalPosition.z + 0.15f;
				pawnGobang.MovingToDifferentTile = (pawnGobang.X != tile2D.X || pawnGobang.Y != tile2D.Y);
				pawnGobang.AddGoalPosition(new Vec3(globalPosition.x, globalPosition.y, num, -1f));
				pawnGobang.AddGoalPosition(globalPosition2);
				pawnGobang.MovePawnToGoalPositionsDelayed(instantMove, 1.2f, this.JustStoppedDraggingUnit, delay);
				pawnGobang.X = tile2D.X;
				pawnGobang.Y = tile2D.Y;
				tile2D.PawnOnTile = pawnGobang;
				this._lastMovePawn = pawn;
				bool playerOne = pawnGobang.PlayerOne;
				if (playerOne)
				{
					this._zobrist.TogglePawn(pawnGobang.X, pawnGobang.Y, pawn.PlayerOne);
					this.HideLastMovePawnHightlight();
				}
				else
				{
					this.ShowLastMovePawnHightlight(this._lastMovePawn);
				}
				bool isPlaced2 = pawnGobang.IsPlaced;
				if (isPlaced2)
				{
					this.Step++;
				}
			}
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x000C24D4 File Offset: 0x000C06D4
		public override void Reset()
		{
			base.Reset();
			this.MissionHandler.GameEnded += this.OnGameEnded;
			(base.AIOpponent as BoardGameGobangAI).Reset();
			this.Step = 0;
			this.SelectedUnit = null;
			this._moveHistories.Clear();
			this._lastMovePawn = null;
			this._lastHightlightPawn = null;
			bool flag = this._startState.PawnInformation == null;
			if (flag)
			{
				this._startState = this.TakeBoardSnapshot();
			}
			else
			{
				this.RestoreStartingBoard();
			}
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x000C2566 File Offset: 0x000C0766
		private void OnGameEnded()
		{
			this.MissionHandler.GameEnded -= this.OnGameEnded;
			this.HideLastMovePawnHightlight();
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x000C2588 File Offset: 0x000C0788
		private void UpdateSelectPawn()
		{
			this.SelectedUnit = null;
			bool flag = base.PlayerTurn == 0;
			if (flag)
			{
				this.SelectedUnit = this.GetUnplacedPawn(true);
			}
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x000C25BC File Offset: 0x000C07BC
		public PawnBase GetUnplacedPawn(bool playerOne)
		{
			List<PawnBase> source = playerOne ? base.PlayerOneUnits : base.PlayerTwoUnits;
			return source.FirstOrDefault((PawnBase x) => !x.IsPlaced);
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x000C2605 File Offset: 0x000C0805
		public void SetTile(TileBase tile, int x, int y)
		{
			base.Tiles[y * this.BoardSize + x] = tile;
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x000C261C File Offset: 0x000C081C
		public TileBase GetTile(int x, int y)
		{
			return this.IsVaildPosition(x, y) ? base.Tiles[y * this.BoardSize + x] : null;
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x000C264C File Offset: 0x000C084C
		public bool IsVaildPosition(int x, int y)
		{
			return x >= 0 && x < this.BoardSize && y >= 0 && y < this.BoardSize;
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x000C267C File Offset: 0x000C087C
		private BoardGameGobang.BoardInformation TakeBoardSnapshot()
		{
			BoardGameGobang.PawnInformation[] array = new BoardGameGobang.PawnInformation[this._blackUnits.Count + this._whiteUnits.Count];
			TileBaseInformation[,] array2 = new TileBaseInformation[this.BoardSize, this.BoardSize];
			int num = 0;
			foreach (PawnBase pawnBase in this._blackUnits.Concat(this._whiteUnits))
			{
				PawnGobang pawnGobang = pawnBase as PawnGobang;
				array[num++] = new BoardGameGobang.PawnInformation(pawnGobang.X, pawnGobang.Y, pawnBase.Entity.GlobalPosition);
			}
			for (int i = 0; i < this.BoardSize; i++)
			{
				for (int j = 0; j < this.BoardSize; j++)
				{
					array2[j, i] = new TileBaseInformation(ref this.GetTile(j, i).PawnOnTile);
				}
			}
			return new BoardGameGobang.BoardInformation(ref array, ref array2);
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x000C27A0 File Offset: 0x000C09A0
		private void RestoreStartingBoard()
		{
			int num = 0;
			foreach (PawnBase pawnBase in this._blackUnits.Concat(this._whiteUnits))
			{
				PawnGobang pawnGobang = pawnBase as PawnGobang;
				bool flag = this._startState.PawnInformation[num].X != -1;
				if (flag)
				{
					bool flag2 = this._startState.PawnInformation[num].X != pawnGobang.X && this._startState.PawnInformation[num].Y != pawnGobang.Y;
					if (flag2)
					{
						pawnGobang.Reset();
						this.MovePawnToTile(pawnGobang, this.GetTile(this._startState.PawnInformation[num].X, this._startState.PawnInformation[num].Y), false, true);
					}
				}
				else
				{
					bool flag3 = !pawnGobang.Entity.GlobalPosition.NearlyEquals(this._startState.PawnInformation[num].Position, 1E-05f);
					if (flag3)
					{
						bool flag4 = pawnGobang.X != -1 && this.GetTile(pawnGobang.X, pawnGobang.Y).PawnOnTile == pawnGobang;
						if (flag4)
						{
							this.GetTile(pawnGobang.X, pawnGobang.Y).PawnOnTile = null;
						}
						pawnGobang.Reset();
						float num2 = this.BoardEntity.GlobalPosition.z + 0.15f;
						Vec3 globalPosition = pawnGobang.Entity.GlobalPosition;
						Vec3 position = this._startState.PawnInformation[num].Position;
						pawnGobang.AddGoalPosition(new Vec3(globalPosition.X, globalPosition.Y, num2, -1f));
						pawnGobang.AddGoalPosition(new Vec3(position.X, position.Y, num2, -1f));
						pawnGobang.AddGoalPosition(position);
						pawnGobang.MovePawnToGoalPositions(false, 1f, false);
					}
				}
				num++;
			}
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000C29F0 File Offset: 0x000C0BF0
		public void FakeMove(Move move)
		{
			Tile2D tile2D = move.GoalTile as Tile2D;
			PawnGobang pawnGobang = move.Unit as PawnGobang;
			this._moveHistories.Push(new Move(pawnGobang, this.GetTile(pawnGobang.X, pawnGobang.Y)));
			bool isPlaced = pawnGobang.IsPlaced;
			if (isPlaced)
			{
				this.GetTile(pawnGobang.X, pawnGobang.Y).PawnOnTile = null;
			}
			tile2D.PawnOnTile = pawnGobang;
			pawnGobang.X = tile2D.X;
			pawnGobang.Y = tile2D.Y;
			this._zobrist.TogglePawn(tile2D.X, tile2D.Y, pawnGobang.PlayerOne);
			this.Step++;
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x000C2AAC File Offset: 0x000C0CAC
		public void UndoFakeMove()
		{
			bool flag = this._moveHistories.Count == 0;
			if (!flag)
			{
				Move move = this._moveHistories.Pop();
				PawnGobang pawnGobang = move.Unit as PawnGobang;
				int x = pawnGobang.X;
				int y = pawnGobang.Y;
				bool isPlaced = pawnGobang.IsPlaced;
				if (isPlaced)
				{
					this.GetTile(pawnGobang.X, pawnGobang.Y).PawnOnTile = null;
				}
				bool flag2 = move.GoalTile != null;
				if (flag2)
				{
					Tile2D tile2D = move.GoalTile as Tile2D;
					tile2D.PawnOnTile = pawnGobang;
					pawnGobang.X = tile2D.X;
					pawnGobang.Y = tile2D.Y;
				}
				else
				{
					pawnGobang.X = -1;
					pawnGobang.Y = -1;
				}
				this._zobrist.TogglePawn(x, y, pawnGobang.PlayerOne);
				this.Step--;
			}
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x000C2B94 File Offset: 0x000C0D94
		public ulong GetHash()
		{
			return this._zobrist.GetHash();
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x000C2BB4 File Offset: 0x000C0DB4
		public void HideLastMovePawnHightlight()
		{
			bool flag = this._lastHightlightPawn != null || (this._lastHightlightPawn != null && base.GameOverInfo != 3);
			if (flag)
			{
				this._lastHightlightPawn.Entity.SetContourColor(null, true);
				this._lastHightlightPawn = null;
			}
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x000C2C0C File Offset: 0x000C0E0C
		public void ShowLastMovePawnHightlight(PawnBase pawn)
		{
			bool flag = this._lastHightlightPawn != null && this._lastHightlightPawn != pawn;
			if (flag)
			{
				this.HideLastMovePawnHightlight();
			}
			bool flag2 = pawn != null;
			if (flag2)
			{
				this._lastHightlightPawn = pawn;
				pawn.Entity.SetContourColor(new uint?(4278255360U), true);
			}
		}

		// Token: 0x040009A3 RID: 2467
		public readonly int BoardSize = 17;

		// Token: 0x040009A4 RID: 2468
		private BoardGameGobang.BoardInformation _startState;

		// Token: 0x040009A5 RID: 2469
		private PawnBase _lastMovePawn;

		// Token: 0x040009A6 RID: 2470
		private PawnBase _lastHightlightPawn;

		// Token: 0x040009A7 RID: 2471
		public BoardGameGobangEvaluate Evaluate;

		// Token: 0x040009A8 RID: 2472
		private GobangZobrist _zobrist;

		// Token: 0x040009A9 RID: 2473
		private Stack<Move> _moveHistories;

		// Token: 0x040009AA RID: 2474
		public int Step;

		// Token: 0x040009AB RID: 2475
		private List<PawnBase> _whiteUnits;

		// Token: 0x040009AC RID: 2476
		private List<PawnBase> _blackUnits;

		// Token: 0x020003EB RID: 1003
		private struct BoardInformation
		{
			// Token: 0x06001AB3 RID: 6835 RVA: 0x000D434B File Offset: 0x000D254B
			public BoardInformation(ref BoardGameGobang.PawnInformation[] pawns, ref TileBaseInformation[,] tiles)
			{
				this.PawnInformation = pawns;
				this.TileInformation = tiles;
			}

			// Token: 0x04000E26 RID: 3622
			public readonly BoardGameGobang.PawnInformation[] PawnInformation;

			// Token: 0x04000E27 RID: 3623
			public readonly TileBaseInformation[,] TileInformation;
		}

		// Token: 0x020003EC RID: 1004
		private struct PawnInformation
		{
			// Token: 0x06001AB4 RID: 6836 RVA: 0x000D435E File Offset: 0x000D255E
			public PawnInformation(int x, int y, Vec3 position)
			{
				this.X = x;
				this.Y = y;
				this.Position = position;
			}

			// Token: 0x04000E28 RID: 3624
			public readonly int X;

			// Token: 0x04000E29 RID: 3625
			public readonly int Y;

			// Token: 0x04000E2A RID: 3626
			public readonly Vec3 Position;
		}

		// Token: 0x020003ED RID: 1005
		public enum GobangDirection
		{
			// Token: 0x04000E2C RID: 3628
			Horizontal,
			// Token: 0x04000E2D RID: 3629
			Vertical,
			// Token: 0x04000E2E RID: 3630
			AscendingDiagonal,
			// Token: 0x04000E2F RID: 3631
			DescendingDiagonal
		}
	}
}
