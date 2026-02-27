using System;
using System.Reflection;
using SandBox.View.Map;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Popup.CampaignBehaviors
{
	// Token: 0x020000F2 RID: 242
	internal class MapCameraViewGetMapCameraInput
	{
		// Token: 0x0600060E RID: 1550 RVA: 0x0004A784 File Offset: 0x00048984
		private static void Prefix(MapCameraView __instance, MapCameraView.InputInformation inputInformation)
		{
			Type typeFromHandle = typeof(MapCameraView);
			PropertyInfo property = typeFromHandle.GetProperty("CameraBearing", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
			PropertyInfo property2 = typeFromHandle.GetProperty("CameraBearingVelocity", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
			TKLog.Instance.Debug(string.Format("MapCameraView|ComputeMapCamera|Pre this.CameraBearing={0}, this.CameraBearingVelocity={1}", property.GetValue(__instance), property2.GetValue(__instance)));
			float num = 0f;
			bool rotateLeftKeyDown = inputInformation.RotateLeftKeyDown;
			if (rotateLeftKeyDown)
			{
				num = inputInformation.Dt * 2f;
			}
			else
			{
				bool rotateRightKeyDown = inputInformation.RotateRightKeyDown;
				if (rotateRightKeyDown)
				{
					num = inputInformation.Dt * -2f;
				}
			}
			num += inputInformation.HorizontalCameraInput * 1.75f * inputInformation.Dt;
			bool rightMouseButtonDown = inputInformation.RightMouseButtonDown;
			if (rightMouseButtonDown)
			{
				num += 0.01f * inputInformation.MouseSensitivity * inputInformation.MouseMoveX;
			}
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"MapCameraView|ComputeMapCamera|Pre",
				string.Format("\nIs [inputInformation.RotateLeftKeyDown]: {0}", inputInformation.RotateLeftKeyDown),
				string.Format("【inputInformation.Dt={0}】", inputInformation.Dt),
				string.Format("【inputInformation.HorizontalCameraInput={0}】", inputInformation.HorizontalCameraInput),
				string.Format("\nIs [inputInformation.RotateRightKeyDown]: {0}", inputInformation.RotateRightKeyDown),
				string.Format("\nIs [inputInformation.RightMouseButtonDown]: {0}", inputInformation.RightMouseButtonDown),
				string.Format("【inputInformation.MouseSensitivity={0}】", inputInformation.MouseSensitivity),
				string.Format("【inputInformation.MouseMoveX={0}】", inputInformation.MouseMoveX),
				string.Format("Final Result for [cameraBearingVelocity={0}]", num)
			}));
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0004A934 File Offset: 0x00048B34
		private static void Postfix(MapCameraView __instance, MapCameraView.InputInformation inputInformation)
		{
			Type typeFromHandle = typeof(MapCameraView);
			PropertyInfo property = typeFromHandle.GetProperty("CameraBearing", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
			PropertyInfo property2 = typeFromHandle.GetProperty("CameraBearingVelocity", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
			TKLog.Instance.Debug(string.Format("MapCameraView|ComputeMapCamera|Post this.CameraBearing={0}, this.CameraBearingVelocity={1}", property.GetValue(__instance), property2.GetValue(__instance)));
		}
	}
}
