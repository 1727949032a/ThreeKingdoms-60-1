using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.BoardGames.Pawns;
using SandBox.BoardGames.Tiles;
using YiGu.ThreeKingdoms.Modules.BoardGames.Gobang.Models;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Gobang
{
	// Token: 0x02000286 RID: 646
	public class BoardGameGobangEvaluate
	{
		// Token: 0x060014E9 RID: 5353 RVA: 0x000C3034 File Offset: 0x000C1234
		public BoardGameGobangEvaluate(BoardGameGobang board)
		{
			Dictionary<byte[], int> dictionary = new Dictionary<byte[], int>();
			dictionary.Add(new byte[]
			{
				1,
				1,
				1,
				1,
				1
			}, 500000);
			dictionary.Add(new byte[]
			{
				0,
				1,
				1,
				1,
				1,
				0
			}, 43200);
			dictionary.Add(new byte[]
			{
				0,
				1,
				1,
				1,
				0,
				0
			}, 720);
			dictionary.Add(new byte[]
			{
				0,
				0,
				1,
				1,
				1,
				0
			}, 720);
			dictionary.Add(new byte[]
			{
				0,
				1,
				1,
				0,
				1,
				0
			}, 720);
			dictionary.Add(new byte[]
			{
				0,
				1,
				0,
				1,
				1,
				0
			}, 720);
			dictionary.Add(new byte[]
			{
				1,
				1,
				1,
				1,
				0
			}, 720);
			dictionary.Add(new byte[]
			{
				0,
				1,
				1,
				1,
				1
			}, 720);
			dictionary.Add(new byte[]
			{
				1,
				1,
				0,
				1,
				1
			}, 720);
			dictionary.Add(new byte[]
			{
				1,
				0,
				1,
				1,
				1
			}, 720);
			dictionary.Add(new byte[]
			{
				1,
				1,
				1,
				0,
				1
			}, 720);
			Dictionary<byte[], int> dictionary2 = dictionary;
			byte[] array = new byte[6];
			array[2] = 1;
			array[3] = 1;
			dictionary2.Add(array, 120);
			Dictionary<byte[], int> dictionary3 = dictionary;
			byte[] array2 = new byte[6];
			array2[2] = 1;
			array2[4] = 1;
			dictionary3.Add(array2, 120);
			Dictionary<byte[], int> dictionary4 = dictionary;
			byte[] array3 = new byte[6];
			array3[1] = 1;
			array3[3] = 1;
			dictionary4.Add(array3, 120);
			Dictionary<byte[], int> dictionary5 = dictionary;
			byte[] array4 = new byte[6];
			array4[3] = 1;
			dictionary5.Add(array4, 20);
			Dictionary<byte[], int> dictionary6 = dictionary;
			byte[] array5 = new byte[6];
			array5[2] = 1;
			dictionary6.Add(array5, 20);
			this._patternScores = dictionary;
			base..ctor();
			this._board = board;
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x000C3208 File Offset: 0x000C1408
		public List<GobangPossibleMove> GetPossibleMoves(bool playerOne)
		{
			List<GobangPossibleMove> list = new List<GobangPossibleMove>();
			for (int i = 0; i < this._board.BoardSize; i++)
			{
				for (int j = 0; j < this._board.BoardSize; j++)
				{
					TileBase tile = this._board.GetTile(j, i);
					bool flag = tile.PawnOnTile != null;
					if (!flag)
					{
						bool flag2 = false;
						for (int k = j - 1; k <= j + 1; k++)
						{
							for (int l = i - 1; l <= i + 1; l++)
							{
								bool flag3 = this._board.IsVaildPosition(k, l) && this._board.GetTile(k, l).PawnOnTile != null;
								if (flag3)
								{
									flag2 = true;
									break;
								}
							}
						}
						bool flag4 = flag2;
						if (flag4)
						{
							byte[][] array = new byte[][]
							{
								this.GetPawnPattern(j, i, GobangDirection.Horizontal, 5, null),
								this.GetPawnPattern(j, i, GobangDirection.Vertical, 5, null),
								this.GetPawnPattern(j, i, GobangDirection.AscendingDiagonal, 5, null),
								this.GetPawnPattern(j, i, GobangDirection.DescendingDiagonal, 5, null)
							};
							int num = 0;
							foreach (byte[] src in array)
							{
								foreach (KeyValuePair<byte[], int> keyValuePair in this._patternScores)
								{
									bool flag5 = this.SearchBytes(src, keyValuePair.Key, false) != -1;
									if (flag5)
									{
										num += keyValuePair.Value;
										break;
									}
									bool flag6 = this.SearchBytes(src, keyValuePair.Key, true) != -1;
									if (flag6)
									{
										num += keyValuePair.Value;
										break;
									}
								}
							}
							list.Add(new GobangPossibleMove(j, i, num));
						}
					}
				}
			}
			list.Sort(new GobangPossibleMoveComparer());
			bool flag7 = list.Count > 10;
			List<GobangPossibleMove> result;
			if (flag7)
			{
				result = list.Take(10).ToList<GobangPossibleMove>();
			}
			else
			{
				result = list;
			}
			return result;
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x000C3480 File Offset: 0x000C1680
		public int Evaluation()
		{
			int num = 0;
			int num2 = 0;
			List<byte[]> list = new List<byte[]>();
			for (int i = 0; i < this._board.BoardSize; i++)
			{
				list.Add(this.GetPawnPattern(0, i, GobangDirection.Horizontal, 100, null));
				list.Add(this.GetPawnPattern(i, 0, GobangDirection.Vertical, 100, null));
				list.Add(this.GetPawnPattern(0, i, GobangDirection.AscendingDiagonal, 100, null));
				list.Add(this.GetPawnPattern(this._board.BoardSize - 1, i, GobangDirection.DescendingDiagonal, 100, null));
				bool flag = i > 0;
				if (flag)
				{
					list.Add(this.GetPawnPattern(i, 0, GobangDirection.AscendingDiagonal, 100, null));
					list.Add(this.GetPawnPattern(this._board.BoardSize - 1 - i, 0, GobangDirection.DescendingDiagonal, 100, null));
				}
			}
			foreach (byte[] src in list)
			{
				foreach (KeyValuePair<byte[], int> keyValuePair in this._patternScores)
				{
					bool flag2 = this.SearchBytes(src, keyValuePair.Key, false) != -1;
					if (flag2)
					{
						num += keyValuePair.Value;
						break;
					}
					bool flag3 = this.SearchBytes(src, keyValuePair.Key, true) != -1;
					if (flag3)
					{
						num2 += keyValuePair.Value;
						break;
					}
				}
			}
			return num2 - num;
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x000C366C File Offset: 0x000C186C
		public bool IsKillGame(int x, int y)
		{
			bool flag = this._board.IsVaildPosition(x, y);
			if (flag)
			{
				foreach (GobangDirection direction in (GobangDirection[])Enum.GetValues(typeof(GobangDirection)))
				{
					byte[] pawnPattern = this.GetPawnPattern(x, y, direction, 100, null);
					bool flag2 = this.SearchBytes(pawnPattern, this._patternScores.First<KeyValuePair<byte[], int>>().Key, false) != -1 || this.SearchBytes(pawnPattern, this._patternScores.First<KeyValuePair<byte[], int>>().Key, true) != -1;
					if (flag2)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x000C372C File Offset: 0x000C192C
		private int SearchBytes(byte[] src, byte[] pattern, bool swapPlayer = false)
		{
			int num = pattern.Length;
			int num2 = src.Length - num;
			for (int i = 0; i <= num2; i++)
			{
				int j;
				for (j = 0; j < num; j++)
				{
					byte b = src[i + j];
					bool flag = b > 0 && swapPlayer;
					if (flag)
					{
						b = ((b == 1) ? 2 : 1);
					}
					bool flag2 = pattern[j] != b;
					if (flag2)
					{
						break;
					}
				}
				bool flag3 = j == num;
				if (flag3)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x000C37BC File Offset: 0x000C19BC
		private byte[] GetPawnPattern(int x, int y, GobangDirection direction, int distance = 100, bool? originPlayer = null)
		{
			List<byte> list = new List<byte>();
			bool flag = this._board.IsVaildPosition(x, y);
			if (flag)
			{
				bool flag2 = direction == GobangDirection.Horizontal || direction == GobangDirection.Vertical;
				if (flag2)
				{
					int num = (direction == GobangDirection.Horizontal) ? x : y;
					for (int i = Math.Max(0, num - distance); i < Math.Min(this._board.BoardSize, num + distance + 1); i++)
					{
						int num2 = (direction == GobangDirection.Horizontal) ? i : x;
						int num3 = (direction == GobangDirection.Horizontal) ? y : i;
						bool flag3 = num2 == x && num3 == y && originPlayer != null;
						if (flag3)
						{
							list.Add(originPlayer.Value ? 1 : 2);
						}
						else
						{
							PawnBase pawnOnTile = this._board.GetTile(num2, num3).PawnOnTile;
							list.Add((pawnOnTile == null) ? 0 : (pawnOnTile.PlayerOne ? 1 : 2));
						}
					}
				}
				else
				{
					bool flag4 = direction == GobangDirection.AscendingDiagonal;
					if (flag4)
					{
						int num4 = x - Math.Min(Math.Min(x, y), distance);
						int num5 = y - Math.Min(Math.Min(x, y), distance);
						while (num4 < Math.Min(this._board.BoardSize, x + distance + 1) && num5 < Math.Min(this._board.BoardSize, y + distance + 1))
						{
							bool flag5 = num4 == x && num5 == y && originPlayer != null;
							if (flag5)
							{
								list.Add(originPlayer.Value ? 1 : 2);
							}
							else
							{
								PawnBase pawnOnTile2 = this._board.GetTile(num4, num5).PawnOnTile;
								list.Add((pawnOnTile2 == null) ? 0 : (pawnOnTile2.PlayerOne ? 1 : 2));
							}
							num4++;
							num5++;
						}
					}
					else
					{
						int num6 = x + Math.Min(Math.Min(y, this._board.BoardSize - 1 - x), distance);
						int num7 = y - Math.Min(Math.Min(y, this._board.BoardSize - 1 - x), distance);
						while (num6 >= Math.Max(0, x - distance) && num7 < Math.Min(this._board.BoardSize, y + distance + 1))
						{
							bool flag6 = num6 == x && num7 == y && originPlayer != null;
							if (flag6)
							{
								list.Add(originPlayer.Value ? 1 : 2);
							}
							else
							{
								PawnBase pawnOnTile3 = this._board.GetTile(num6, num7).PawnOnTile;
								list.Add((pawnOnTile3 == null) ? 0 : (pawnOnTile3.PlayerOne ? 1 : 2));
							}
							num6--;
							num7++;
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x040009B6 RID: 2486
		private readonly Dictionary<byte[], int> _patternScores;

		// Token: 0x040009B7 RID: 2487
		private BoardGameGobang _board;
	}
}
