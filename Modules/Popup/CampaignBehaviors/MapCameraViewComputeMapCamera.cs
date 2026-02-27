using System;
using System.Reflection;
using SandBox.View.Map;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Popup.CampaignBehaviors
{
	// Token: 0x020000F3 RID: 243
	internal class MapCameraViewComputeMapCamera
	{
		// Token: 0x06000611 RID: 1553 RVA: 0x0004A99C File Offset: 0x00048B9C
		private static void Prefix(MapCameraView __instance, ref Vec3 cameraTarget, float cameraBearing, float cameraElevation, float cameraDistance, ref Vec2 lastUsedIdealCameraTarget)
		{
			Type typeFromHandle = typeof(MapCameraView);
			PropertyInfo property = typeFromHandle.GetProperty("CameraBearing", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
			PropertyInfo property2 = typeFromHandle.GetProperty("CameraBearingVelocity", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
			TKLog.Instance.Debug(string.Format("MapCameraView|ComputeMapCamera this.CameraBearing={0}, this.CameraBearingVelocity={1}", property.GetValue(__instance), property2.GetValue(__instance)));
			TKLog.Instance.Debug(string.Format("MapCameraView|ComputeMapCamera cameraBearing={0}, cameraElevation={1}, cameraDistance={2}", cameraBearing, cameraElevation, cameraDistance));
		}
	}
}
