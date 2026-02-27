using System;

namespace YiGu.ThreeKingdoms.Modules.Algorithm
{
	// Token: 0x020000B4 RID: 180
	public static class HungarianAlgorithm
	{
		// Token: 0x060003E1 RID: 993 RVA: 0x0003CCDC File Offset: 0x0003AEDC
		public static int[] FindMinCostAssignments(this int[,] costs)
		{
			bool flag = costs == null;
			if (flag)
			{
				throw new ArgumentNullException("costs");
			}
			int num = costs.GetLength(0);
			int num2 = costs.GetLength(1);
			bool flag2 = num > num2;
			bool flag3 = flag2;
			if (flag3)
			{
				int num3 = num2;
				int num4 = num;
				int[,] array = new int[num3, num4];
				for (int i = 0; i < num3; i++)
				{
					for (int j = 0; j < num4; j++)
					{
						array[i, j] = costs[j, i];
					}
				}
				costs = array;
				num = num3;
				num2 = num4;
			}
			for (int k = 0; k < num; k++)
			{
				int num5 = int.MaxValue;
				for (int l = 0; l < num2; l++)
				{
					num5 = Math.Min(num5, costs[k, l]);
				}
				for (int m = 0; m < num2; m++)
				{
					costs[k, m] -= num5;
				}
			}
			byte[,] array2 = new byte[num, num2];
			bool[] array3 = new bool[num];
			bool[] array4 = new bool[num2];
			for (int n = 0; n < num; n++)
			{
				for (int num6 = 0; num6 < num2; num6++)
				{
					bool flag4 = costs[n, num6] == 0 && !array3[n] && !array4[num6];
					if (flag4)
					{
						array2[n, num6] = 1;
						array3[n] = true;
						array4[num6] = true;
					}
				}
			}
			HungarianAlgorithm.ClearCovers(array3, array4, num2, num);
			HungarianAlgorithm.Location[] path = new HungarianAlgorithm.Location[num2 * num];
			HungarianAlgorithm.Location pathStart = default(HungarianAlgorithm.Location);
			int num8;
			for (int num7 = 1; num7 != -1; num7 = num8)
			{
				if (!true)
				{
				}
				switch (num7)
				{
				case 1:
					num8 = HungarianAlgorithm.RunStep1(array2, array4, num2, num);
					break;
				case 2:
					num8 = HungarianAlgorithm.RunStep2(costs, array2, array3, array4, num2, num, ref pathStart);
					break;
				case 3:
					num8 = HungarianAlgorithm.RunStep3(array2, array3, array4, num2, num, path, pathStart);
					break;
				case 4:
					num8 = HungarianAlgorithm.RunStep4(costs, array3, array4, num2, num);
					break;
				default:
					num8 = num7;
					break;
				}
				if (!true)
				{
				}
			}
			int[] array5 = new int[num];
			for (int num9 = 0; num9 < num; num9++)
			{
				for (int num10 = 0; num10 < num2; num10++)
				{
					bool flag5 = array2[num9, num10] == 1;
					if (flag5)
					{
						array5[num9] = num10;
						break;
					}
					array5[num9] = -1;
				}
			}
			bool flag6 = flag2;
			if (flag6)
			{
				int[] array6 = new int[num2];
				for (int num11 = 0; num11 < num2; num11++)
				{
					array6[num11] = -1;
				}
				for (int num12 = 0; num12 < num; num12++)
				{
					array6[array5[num12]] = num12;
				}
				array5 = array6;
			}
			return array5;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0003CFCC File Offset: 0x0003B1CC
		private static int RunStep1(byte[,] masks, bool[] colsCovered, int w, int h)
		{
			bool flag = masks == null;
			if (flag)
			{
				throw new ArgumentNullException("masks");
			}
			bool flag2 = colsCovered == null;
			if (flag2)
			{
				throw new ArgumentNullException("colsCovered");
			}
			for (int i = 0; i < h; i++)
			{
				for (int j = 0; j < w; j++)
				{
					bool flag3 = masks[i, j] == 1;
					if (flag3)
					{
						colsCovered[j] = true;
					}
				}
			}
			int num = 0;
			for (int k = 0; k < w; k++)
			{
				bool flag4 = colsCovered[k];
				if (flag4)
				{
					num++;
				}
			}
			bool flag5 = num == Math.Min(w, h);
			int result;
			if (flag5)
			{
				result = -1;
			}
			else
			{
				result = 2;
			}
			return result;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0003D088 File Offset: 0x0003B288
		private static int RunStep2(int[,] costs, byte[,] masks, bool[] rowsCovered, bool[] colsCovered, int w, int h, ref HungarianAlgorithm.Location pathStart)
		{
			bool flag = costs == null;
			if (flag)
			{
				throw new ArgumentNullException("costs");
			}
			bool flag2 = masks == null;
			if (flag2)
			{
				throw new ArgumentNullException("masks");
			}
			bool flag3 = rowsCovered == null;
			if (flag3)
			{
				throw new ArgumentNullException("rowsCovered");
			}
			bool flag4 = colsCovered == null;
			if (flag4)
			{
				throw new ArgumentNullException("colsCovered");
			}
			HungarianAlgorithm.Location location;
			for (;;)
			{
				location = HungarianAlgorithm.FindZero(costs, rowsCovered, colsCovered, w, h);
				bool flag5 = location.Row == -1;
				if (flag5)
				{
					break;
				}
				masks[location.Row, location.Column] = 2;
				int num = HungarianAlgorithm.FindStarInRow(masks, w, location.Row);
				bool flag6 = num != -1;
				if (!flag6)
				{
					goto IL_BA;
				}
				rowsCovered[location.Row] = true;
				colsCovered[num] = false;
			}
			return 4;
			IL_BA:
			pathStart = location;
			return 3;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0003D168 File Offset: 0x0003B368
		private static int RunStep3(byte[,] masks, bool[] rowsCovered, bool[] colsCovered, int w, int h, HungarianAlgorithm.Location[] path, HungarianAlgorithm.Location pathStart)
		{
			bool flag = masks == null;
			if (flag)
			{
				throw new ArgumentNullException("masks");
			}
			bool flag2 = rowsCovered == null;
			if (flag2)
			{
				throw new ArgumentNullException("rowsCovered");
			}
			bool flag3 = colsCovered == null;
			if (flag3)
			{
				throw new ArgumentNullException("colsCovered");
			}
			int num = 0;
			path[0] = pathStart;
			for (;;)
			{
				int num2 = HungarianAlgorithm.FindStarInColumn(masks, h, path[num].Column);
				bool flag4 = num2 == -1;
				if (flag4)
				{
					break;
				}
				num++;
				path[num] = new HungarianAlgorithm.Location(num2, path[num - 1].Column);
				int col = HungarianAlgorithm.FindPrimeInRow(masks, w, path[num].Row);
				num++;
				path[num] = new HungarianAlgorithm.Location(path[num - 1].Row, col);
			}
			HungarianAlgorithm.ConvertPath(masks, path, num + 1);
			HungarianAlgorithm.ClearCovers(rowsCovered, colsCovered, w, h);
			HungarianAlgorithm.ClearPrimes(masks, w, h);
			return 1;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0003D270 File Offset: 0x0003B470
		private static int RunStep4(int[,] costs, bool[] rowsCovered, bool[] colsCovered, int w, int h)
		{
			bool flag = costs == null;
			if (flag)
			{
				throw new ArgumentNullException("costs");
			}
			bool flag2 = rowsCovered == null;
			if (flag2)
			{
				throw new ArgumentNullException("rowsCovered");
			}
			bool flag3 = colsCovered == null;
			if (flag3)
			{
				throw new ArgumentNullException("colsCovered");
			}
			int num = HungarianAlgorithm.FindMinimum(costs, rowsCovered, colsCovered, w, h);
			for (int i = 0; i < h; i++)
			{
				for (int j = 0; j < w; j++)
				{
					bool flag4 = rowsCovered[i];
					if (flag4)
					{
						costs[i, j] += num;
					}
					bool flag5 = !colsCovered[j];
					if (flag5)
					{
						costs[i, j] -= num;
					}
				}
			}
			return 2;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0003D330 File Offset: 0x0003B530
		private static int FindMinimum(int[,] costs, bool[] rowsCovered, bool[] colsCovered, int w, int h)
		{
			bool flag = costs == null;
			if (flag)
			{
				throw new ArgumentNullException("costs");
			}
			bool flag2 = rowsCovered == null;
			if (flag2)
			{
				throw new ArgumentNullException("rowsCovered");
			}
			bool flag3 = colsCovered == null;
			if (flag3)
			{
				throw new ArgumentNullException("colsCovered");
			}
			int num = int.MaxValue;
			for (int i = 0; i < h; i++)
			{
				for (int j = 0; j < w; j++)
				{
					bool flag4 = !rowsCovered[i] && !colsCovered[j];
					if (flag4)
					{
						num = Math.Min(num, costs[i, j]);
					}
				}
			}
			return num;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0003D3DC File Offset: 0x0003B5DC
		private static int FindStarInRow(byte[,] masks, int w, int row)
		{
			bool flag = masks == null;
			if (flag)
			{
				throw new ArgumentNullException("masks");
			}
			for (int i = 0; i < w; i++)
			{
				bool flag2 = masks[row, i] == 1;
				if (flag2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0003D42C File Offset: 0x0003B62C
		private static int FindStarInColumn(byte[,] masks, int h, int col)
		{
			bool flag = masks == null;
			if (flag)
			{
				throw new ArgumentNullException("masks");
			}
			for (int i = 0; i < h; i++)
			{
				bool flag2 = masks[i, col] == 1;
				if (flag2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0003D47C File Offset: 0x0003B67C
		private static int FindPrimeInRow(byte[,] masks, int w, int row)
		{
			bool flag = masks == null;
			if (flag)
			{
				throw new ArgumentNullException("masks");
			}
			for (int i = 0; i < w; i++)
			{
				bool flag2 = masks[row, i] == 2;
				if (flag2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0003D4CC File Offset: 0x0003B6CC
		private static HungarianAlgorithm.Location FindZero(int[,] costs, bool[] rowsCovered, bool[] colsCovered, int w, int h)
		{
			bool flag = costs == null;
			if (flag)
			{
				throw new ArgumentNullException("costs");
			}
			bool flag2 = rowsCovered == null;
			if (flag2)
			{
				throw new ArgumentNullException("rowsCovered");
			}
			bool flag3 = colsCovered == null;
			if (flag3)
			{
				throw new ArgumentNullException("colsCovered");
			}
			for (int i = 0; i < h; i++)
			{
				for (int j = 0; j < w; j++)
				{
					bool flag4 = costs[i, j] == 0 && !rowsCovered[i] && !colsCovered[j];
					if (flag4)
					{
						return new HungarianAlgorithm.Location(i, j);
					}
				}
			}
			return new HungarianAlgorithm.Location(-1, -1);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0003D57C File Offset: 0x0003B77C
		private static void ConvertPath(byte[,] masks, HungarianAlgorithm.Location[] path, int pathLength)
		{
			bool flag = masks == null;
			if (flag)
			{
				throw new ArgumentNullException("masks");
			}
			bool flag2 = path == null;
			if (flag2)
			{
				throw new ArgumentNullException("path");
			}
			for (int i = 0; i < pathLength; i++)
			{
				int row = path[i].Row;
				int column = path[i].Column;
				byte b = masks[path[i].Row, path[i].Column];
				if (!true)
				{
				}
				byte b2;
				if (b != 1)
				{
					if (b != 2)
					{
						b2 = masks[path[i].Row, path[i].Column];
					}
					else
					{
						b2 = 1;
					}
				}
				else
				{
					b2 = 0;
				}
				if (!true)
				{
				}
				masks[row, column] = b2;
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0003D658 File Offset: 0x0003B858
		private static void ClearPrimes(byte[,] masks, int w, int h)
		{
			bool flag = masks == null;
			if (flag)
			{
				throw new ArgumentNullException("masks");
			}
			for (int i = 0; i < h; i++)
			{
				for (int j = 0; j < w; j++)
				{
					bool flag2 = masks[i, j] == 2;
					if (flag2)
					{
						masks[i, j] = 0;
					}
				}
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0003D6BC File Offset: 0x0003B8BC
		private static void ClearCovers(bool[] rowsCovered, bool[] colsCovered, int w, int h)
		{
			bool flag = rowsCovered == null;
			if (flag)
			{
				throw new ArgumentNullException("rowsCovered");
			}
			bool flag2 = colsCovered == null;
			if (flag2)
			{
				throw new ArgumentNullException("colsCovered");
			}
			for (int i = 0; i < h; i++)
			{
				rowsCovered[i] = false;
			}
			for (int j = 0; j < w; j++)
			{
				colsCovered[j] = false;
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0003D720 File Offset: 0x0003B920
		public static int[] FindMaxCostAssignments(this int[,] costs)
		{
			bool flag = costs == null;
			if (flag)
			{
				throw new ArgumentNullException("costs");
			}
			int length = costs.GetLength(0);
			int length2 = costs.GetLength(1);
			int[,] array = new int[length, length2];
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < length2; j++)
				{
					array[i, j] = -costs[i, j];
				}
			}
			return array.FindMinCostAssignments();
		}

		// Token: 0x020002E2 RID: 738
		private struct Location
		{
			// Token: 0x0600165C RID: 5724 RVA: 0x000C7CA2 File Offset: 0x000C5EA2
			internal Location(int row, int col)
			{
				this.Row = row;
				this.Column = col;
			}

			// Token: 0x04000A9F RID: 2719
			internal readonly int Row;

			// Token: 0x04000AA0 RID: 2720
			internal readonly int Column;
		}
	}
}
