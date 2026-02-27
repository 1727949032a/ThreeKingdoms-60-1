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

namespace YiGu.ThreeKingdoms.Modules.BoardGames.LinearJump
{
	// Token: 0x0200027F RID: 639
	public class BoardGameLinearJump : BoardGameBase
	{
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x000C1179 File Offset: 0x000BF379
		public override int TileCount
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x000C117D File Offset: 0x000BF37D
		protected override bool RotateBoard
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x000C1180 File Offset: 0x000BF380
		protected override bool PreMovementStagePresent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x000C1183 File Offset: 0x000BF383
		protected override bool DiceRollRequired
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x000C1186 File Offset: 0x000BF386
		public BoardGameLinearJump(MissionBoardGameLogic mission, PlayerTurn startingPlayer) : base(mission, new TextObject("{=*}直线跳棋", null), startingPlayer)
		{
			this.SelectedUnit = null;
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x000C11A8 File Offset: 0x000BF3A8
		public override List<Move> CalculateValidMoves(PawnBase pawn)
		{
			List<Move> list = new List<Move>();
			PawnLinearJump pawnLinearJump = pawn as PawnLinearJump;
			int num = pawnLinearJump.PlayerOne ? (pawnLinearJump.X - 1) : (pawnLinearJump.X + 1);
			while ((pawnLinearJump.PlayerOne && num >= 0) || (!pawnLinearJump.PlayerOne && num < this.TileCount))
			{
				TileBase tileBase = base.Tiles[num];
				bool flag = tileBase.PawnOnTile == null;
				if (flag)
				{
					list.Add(new Move(pawn, tileBase));
					break;
				}
				bool flag2 = pawnLinearJump.PlayerOne == tileBase.PawnOnTile.PlayerOne;
				if (flag2)
				{
					break;
				}
				num = (pawnLinearJump.PlayerOne ? (num - 1) : (num + 1));
			}
			return list;
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x000C126C File Offset: 0x000BF46C
		public override void InitializeSound()
		{
			PawnBase.PawnMoveSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/minigame/move_stone");
			PawnBase.PawnSelectSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/minigame/pick_stone");
			PawnBase.PawnTapSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/minigame/drop_stone");
			PawnBase.PawnRemoveSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/minigame/out_stone");
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x000C12BC File Offset: 0x000BF4BC
		public override void InitializeTiles()
		{
			bool flag = base.Tiles == null;
			if (flag)
			{
				base.Tiles = new TileBase[this.TileCount];
			}
			List<GameEntity> list = this.BoardEntity.GetChildren().ToList<GameEntity>();
			List<GameEntity> source = list.FindAll((GameEntity entity) => entity.Tags.Any((string tag) => tag.Contains("tile_")));
			List<GameEntity> source2 = list.FindAll((GameEntity entity) => entity.Tags.Any((string tag) => tag.Contains("decal_")));
			int i;
			int j;
			for (i = 0; i < this.TileCount; i = j + 1)
			{
				GameEntity gameEntity = source.FirstOrDefault((GameEntity entity) => entity.HasTag(string.Format("tile_{0}", i)));
				BoardGameDecal firstScriptOfType = source2.FirstOrDefault((GameEntity entity) => entity.HasTag(string.Format("decal_{0}", i))).GetFirstScriptOfType<BoardGameDecal>();
				base.Tiles[i] = new Tile1D(gameEntity, firstScriptOfType, i);
				j = i;
			}
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x000C13D4 File Offset: 0x000BF5D4
		public override void InitializeUnits()
		{
			base.PlayerOneUnits.Clear();
			base.PlayerTwoUnits.Clear();
			for (int i = 0; i < 5; i++)
			{
				GameEntity entity = Mission.Current.Scene.FindEntityWithTag("player_one_unit_" + i.ToString());
				GameEntity entity2 = Mission.Current.Scene.FindEntityWithTag("player_two_unit_" + i.ToString());
				base.PlayerOneUnits.Add(base.InitializeUnit(new PawnLinearJump(entity, true)));
				base.PlayerTwoUnits.Add(base.InitializeUnit(new PawnLinearJump(entity2, false)));
			}
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x000C1484 File Offset: 0x000BF684
		protected override bool CheckGameEnded()
		{
			bool readyToPlay = this.ReadyToPlay;
			if (readyToPlay)
			{
				string text = "";
				string text2 = "";
				for (int i = 0; i < 5; i++)
				{
					text += this.GetTileMapString(base.Tiles[i]);
					text2 += this.GetTileMapString(base.Tiles[this.TileCount - 5 + i]);
				}
				bool flag = text == "11111";
				if (flag)
				{
					base.OnVictory("str_boardgame_victory_message");
					this.ReadyToPlay = false;
					return true;
				}
				bool flag2 = text2 == "22222";
				if (flag2)
				{
					base.OnDefeat("str_boardgame_defeat_message");
					this.ReadyToPlay = false;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x000C154F File Offset: 0x000BF74F
		protected override void OnAfterBoardSetUp()
		{
			this.ReadyToPlay = true;
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x000C155C File Offset: 0x000BF75C
		protected override PawnBase SelectPawn(PawnBase pawn)
		{
			bool flag = pawn.PlayerOne && base.PlayerTurn == 0;
			if (flag)
			{
				this.SelectedUnit = pawn;
			}
			return pawn;
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x000C1594 File Offset: 0x000BF794
		protected override void MovePawnToTileDelayed(PawnBase pawn, TileBase tile, bool instantMove, bool displayMessage, float delay)
		{
			base.MovePawnToTileDelayed(pawn, tile, instantMove, displayMessage, delay);
			PawnLinearJump pawnLinearJump = pawn as PawnLinearJump;
			Tile1D tile1D = tile as Tile1D;
			bool flag = pawnLinearJump != null && tile.PawnOnTile == null;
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
				bool isPlaced = pawnLinearJump.IsPlaced;
				if (isPlaced)
				{
					base.Tiles[pawnLinearJump.X].PawnOnTile = null;
				}
				pawnLinearJump.MovingToDifferentTile = (pawnLinearJump.X != tile1D.X);
				pawnLinearJump.AddGoalPosition(tile1D.Entity.GlobalPosition);
				pawnLinearJump.MovePawnToGoalPositionsDelayed(instantMove, 1.2f, this.JustStoppedDraggingUnit, delay);
				pawnLinearJump.X = tile1D.X;
				tile1D.PawnOnTile = pawnLinearJump;
			}
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x000C1698 File Offset: 0x000BF898
		protected override void SwitchPlayerTurn()
		{
			this.SelectedUnit = null;
			bool flag = base.PlayerTurn == 1;
			if (flag)
			{
				base.PlayerTurn = 2;
			}
			else
			{
				bool flag2 = base.PlayerTurn == 3;
				if (flag2)
				{
					base.PlayerTurn = 0;
				}
			}
			this.CheckGameEnded();
			base.SwitchPlayerTurn();
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x000C16E8 File Offset: 0x000BF8E8
		public override void Reset()
		{
			base.Reset();
			for (int i = 0; i < 5; i++)
			{
				PawnLinearJump pawnLinearJump = base.PlayerOneUnits[i] as PawnLinearJump;
				PawnLinearJump pawnLinearJump2 = base.PlayerTwoUnits[i] as PawnLinearJump;
				int num = this.TileCount - 5 + i;
				int num2 = i;
				bool flag = pawnLinearJump.X != num;
				if (flag)
				{
					bool flag2 = pawnLinearJump.X != -1;
					if (flag2)
					{
						base.Tiles[pawnLinearJump.X].PawnOnTile = null;
					}
					this.MovePawnToTile(pawnLinearJump, base.Tiles[num], false, false);
				}
				bool flag3 = pawnLinearJump2.X != num2;
				if (flag3)
				{
					bool flag4 = pawnLinearJump2.X != -1;
					if (flag4)
					{
						base.Tiles[pawnLinearJump2.X].PawnOnTile = null;
					}
					this.MovePawnToTile(pawnLinearJump2, base.Tiles[num2], false, false);
				}
			}
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x000C17E4 File Offset: 0x000BF9E4
		private string GetTileMapString(TileBase tile)
		{
			bool flag = tile.PawnOnTile != null;
			string result;
			if (flag)
			{
				result = (tile.PawnOnTile.PlayerOne ? "1" : "2");
			}
			else
			{
				result = "0";
			}
			return result;
		}
	}
}
