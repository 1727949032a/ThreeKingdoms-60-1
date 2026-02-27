using System;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Views
{
	// Token: 0x02000242 RID: 578
	[DefaultView]
	public class BattleDuelCameraFadeView : MissionView
	{
		// Token: 0x0600129E RID: 4766 RVA: 0x000B2850 File Offset: 0x000B0A50
		public override void AfterStart()
		{
			base.AfterStart();
			this._missionCameraFadeView = base.Mission.GetMissionBehavior<MissionCameraFadeView>();
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x000B286C File Offset: 0x000B0A6C
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			bool fadeEnable = this._fadeEnable;
			if (fadeEnable)
			{
				switch (this._fadeStep)
				{
				case 0:
					this._missionCameraFadeView.BeginFadeOutAndIn(0.3f, 0.2f, 0.3f);
					this._fadeStep++;
					break;
				case 1:
				{
					bool flag = this._missionCameraFadeView.FadeState == 2;
					if (flag)
					{
						bool flag2 = this._switchAction != null;
						if (flag2)
						{
							this._switchAction();
						}
						this._fadeStep++;
					}
					break;
				}
				case 2:
				{
					bool flag3 = this._missionCameraFadeView.FadeState == 0;
					if (flag3)
					{
						this._fadeEnable = false;
						this._fadeStep = 0;
					}
					break;
				}
				}
			}
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x000B2941 File Offset: 0x000B0B41
		public void FadeSwitchCamera(Action switchAction)
		{
			this._fadeEnable = true;
			this._switchAction = switchAction;
		}

		// Token: 0x04000886 RID: 2182
		private MissionCameraFadeView _missionCameraFadeView;

		// Token: 0x04000887 RID: 2183
		private bool _fadeEnable = false;

		// Token: 0x04000888 RID: 2184
		private int _fadeStep = 0;

		// Token: 0x04000889 RID: 2185
		private Action _switchAction;
	}
}
