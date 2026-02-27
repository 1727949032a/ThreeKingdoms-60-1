using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.MapPass.Models
{
	// Token: 0x020001D2 RID: 466
	public class MapPassData
	{
		// Token: 0x06000EE3 RID: 3811 RVA: 0x0008ABCC File Offset: 0x00088DCC
		public void SetSettlement(Settlement settlement)
		{
			this.Settlement = settlement;
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0008ABD8 File Offset: 0x00088DD8
		public Vec2 GetClosestGatePosition(Vec2 position)
		{
			MapPassGateType mapPassGateType = MapPassGateType.Front;
			return this.GetClosestGatePosition(position, out mapPassGateType);
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0008ABF8 File Offset: 0x00088DF8
		public Vec2 GetClosestGatePosition(Vec2 position, out MapPassGateType gateType)
		{
			bool flag = position.DistanceSquared(this.GatePositionFront) < position.DistanceSquared(this.GatePositionBack);
			Vec2 result;
			if (flag)
			{
				gateType = MapPassGateType.Front;
				result = this.GatePositionFront;
			}
			else
			{
				gateType = MapPassGateType.Back;
				result = this.GatePositionBack;
			}
			return result;
		}

		// Token: 0x040006C6 RID: 1734
		public Settlement Settlement;

		// Token: 0x040006C7 RID: 1735
		public int NavmeshID;

		// Token: 0x040006C8 RID: 1736
		public Vec2 GatePositionFront;

		// Token: 0x040006C9 RID: 1737
		public Vec2 GatePositionBack;

		// Token: 0x040006CA RID: 1738
		public MatrixFrame CircleBackFrame;
	}
}
