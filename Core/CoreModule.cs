using System;
using YiGu.ThreeKingdoms.Core.Extensions;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Core
{
	// Token: 0x02000291 RID: 657
	internal class CoreModule : ModuleBase
	{
		// Token: 0x0600151A RID: 5402 RVA: 0x000C5160 File Offset: 0x000C3360
		public override void OnApplicationTick(float dt)
		{
			base.OnApplicationTick(dt);
			EventExpansions.Instance.Tick(dt);
		}
	}
}
