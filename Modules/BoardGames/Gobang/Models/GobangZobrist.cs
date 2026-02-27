using System;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Gobang.Models
{
	// Token: 0x02000289 RID: 649
	public class GobangZobrist
	{
		// Token: 0x060014F2 RID: 5362 RVA: 0x000C3B00 File Offset: 0x000C1D00
		public GobangZobrist(int size)
		{
			Random random = new Random(29426028);
			this._zobristTable = new ulong[2, size, size];
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					this._zobristTable[0, i, j] = this.RandomUnsigned64BitNumber(random);
					this._zobristTable[1, i, j] = this.RandomUnsigned64BitNumber(random);
				}
			}
			this._hash = 0UL;
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x000C3B88 File Offset: 0x000C1D88
		private ulong RandomUnsigned64BitNumber(Random random)
		{
			byte[] array = new byte[8];
			random.NextBytes(array);
			return BitConverter.ToUInt64(array, 0);
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x000C3BB0 File Offset: 0x000C1DB0
		public void TogglePawn(int x, int y, bool playerOne)
		{
			this._hash ^= this._zobristTable[playerOne ? 0 : 1, x, y];
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x000C3BD4 File Offset: 0x000C1DD4
		public ulong GetHash()
		{
			return this._hash;
		}

		// Token: 0x040009BB RID: 2491
		private ulong[,,] _zobristTable;

		// Token: 0x040009BC RID: 2492
		private ulong _hash;
	}
}
