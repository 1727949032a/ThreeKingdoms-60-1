using System;
using System.Linq;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Information;
using TaleWorlds.TwoDimension;

namespace YiGu.ThreeKingdoms.Modules.Popup.Widgets
{
	// Token: 0x020000E1 RID: 225
	public class MapPopupWidget : GameNotificationWidget
	{
		// Token: 0x06000530 RID: 1328 RVA: 0x00047502 File Offset: 0x00045702
		public MapPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00047510 File Offset: 0x00045710
		protected override void OnLateUpdate(float dt)
		{
			bool flag = this.BeginClose;
			if (flag)
			{
				this.MapPopupBeginClose(dt);
			}
			else
			{
				bool flag2 = this.BeginTransitionIn;
				if (flag2)
				{
					this.DialogPopupTransitionIn(dt);
					this.EventImagePopupTransitionIn(dt);
				}
				else
				{
					bool flag3 = this.BeginTransitionOut;
					if (flag3)
					{
						this.DialogPopupTransitionOut(dt);
						this.EventImagePopupTransitionOut(dt);
					}
				}
			}
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00047570 File Offset: 0x00045770
		private void DialogPopupTransitionIn(float dt)
		{
			bool flag = this.MapPopupType == MapPopupWidgetType.Dialog;
			if (flag)
			{
				bool flag2 = this.swingingAmount < base.RampUpInSeconds;
				if (flag2)
				{
					this.swingingAmount += dt;
					float num = Mathf.Lerp(0f, 1f, this.swingingAmount / base.RampUpInSeconds);
					GauntletExtensions.SetGlobalAlphaRecursively(this, num);
				}
				else
				{
					GauntletExtensions.SetGlobalAlphaRecursively(this, 1f);
					this.swingingAmount = base.RampUpInSeconds;
					this.BeginTransitionIn = false;
				}
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000475FC File Offset: 0x000457FC
		private void EventImagePopupTransitionIn(float dt)
		{
			bool flag = this.MapPopupType == MapPopupWidgetType.EventImage;
			if (flag)
			{
				bool flag2 = this.swingingAmount < base.RampUpInSeconds;
				if (flag2)
				{
					this.swingingAmount += dt;
					float num = Mathf.Lerp(0f, 1f, this.swingingAmount / base.RampUpInSeconds);
					GauntletExtensions.SetGlobalAlphaRecursively(this, num);
				}
				else
				{
					bool flag3 = this.currentDialogItemExist;
					if (flag3)
					{
						GauntletExtensions.SetGlobalAlphaRecursively(this, 1f);
						this.swingingAmount = base.RampUpInSeconds;
						this.BeginTransitionIn = false;
					}
					else
					{
						this.swingingAmount += dt;
						bool flag4 = this.swingingAmount <= base.RampUpInSeconds + base.TotalTime;
						if (flag4)
						{
							GauntletExtensions.SetGlobalAlphaRecursively(this, 1f);
						}
						else
						{
							this.swingingAmount = base.RampUpInSeconds;
							this.BeginTransitionOut = true;
						}
					}
				}
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000476EC File Offset: 0x000458EC
		private void DialogPopupTransitionOut(float dt)
		{
			bool flag = this.MapPopupType == MapPopupWidgetType.Dialog;
			if (flag)
			{
				bool flag2 = this.swingingAmount < base.RampDownInSeconds;
				if (flag2)
				{
					this.swingingAmount += dt;
					float num = Mathf.Lerp(1f, 0f, this.swingingAmount / base.RampDownInSeconds);
					GauntletExtensions.SetGlobalAlphaRecursively(this, num);
				}
				else
				{
					GauntletExtensions.SetGlobalAlphaRecursively(this, 0f);
					this.swingingAmount = base.RampDownInSeconds;
					this.BeginTransitionOut = false;
				}
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00047778 File Offset: 0x00045978
		private void EventImagePopupTransitionOut(float dt)
		{
			bool flag = this.MapPopupType == MapPopupWidgetType.EventImage;
			if (flag)
			{
				bool flag2 = this.swingingAmount < base.RampDownInSeconds;
				if (flag2)
				{
					this.swingingAmount += dt;
					float num = Mathf.Lerp(1f, 0f, this.swingingAmount / base.RampDownInSeconds);
					GauntletExtensions.SetGlobalAlphaRecursively(this, num);
				}
				else
				{
					GauntletExtensions.SetGlobalAlphaRecursively(this, 0f);
					this.swingingAmount = base.RampDownInSeconds;
					this.BeginTransitionOut = false;
					bool flag3 = !this.currentDialogItemExist;
					if (flag3)
					{
						this.ReadyForNextItem = true;
					}
				}
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0004781C File Offset: 0x00045A1C
		private void MapPopupBeginClose(float dt)
		{
			bool flag = this.swingingAmount < base.RampDownInSeconds;
			if (flag)
			{
				this.swingingAmount += dt;
				float num = Mathf.Lerp(1f, 0f, this.swingingAmount / base.RampDownInSeconds);
				GauntletExtensions.SetGlobalAlphaRecursively(this, num);
			}
			else
			{
				GauntletExtensions.SetGlobalAlphaRecursively(this, 0f);
				this.swingingAmount = base.RampDownInSeconds;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00047890 File Offset: 0x00045A90
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x000478A8 File Offset: 0x00045AA8
		public bool BeginClose
		{
			get
			{
				return this.beginClose;
			}
			set
			{
				this.beginClose = value;
				bool flag = this.beginClose;
				if (flag)
				{
					this.BeginTransitionIn = false;
					this.BeginTransitionOut = false;
					this.ReBalanceSwingingAmount();
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x000478E0 File Offset: 0x00045AE0
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x000478F8 File Offset: 0x00045AF8
		public bool BeginTransitionIn
		{
			get
			{
				return this.beginTransitionIn;
			}
			set
			{
				this.beginTransitionIn = value;
				bool flag = this.beginTransitionIn;
				if (flag)
				{
					this.BeginTransitionOut = false;
					this.ReBalanceSwingingAmount();
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00047928 File Offset: 0x00045B28
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00047940 File Offset: 0x00045B40
		public bool BeginTransitionOut
		{
			get
			{
				return this.beginTransitionOut;
			}
			set
			{
				this.beginTransitionOut = value;
				bool flag = this.beginTransitionOut;
				if (flag)
				{
					this.BeginTransitionIn = false;
					this.ReBalanceSwingingAmount();
				}
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00047970 File Offset: 0x00045B70
		private void ReBalanceSwingingAmount()
		{
			bool flag = this.BeginTransitionIn;
			if (flag)
			{
				this.swingingAmount = base.AlphaFactor / 1f * base.RampUpInSeconds;
			}
			bool flag2 = this.BeginTransitionOut || this.BeginClose;
			if (flag2)
			{
				this.swingingAmount = (1f - base.AlphaFactor / 1f) * base.RampDownInSeconds;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x000479D9 File Offset: 0x00045BD9
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x000479E1 File Offset: 0x00045BE1
		public bool ToFollowDialog { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x000479EA File Offset: 0x00045BEA
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x000479F2 File Offset: 0x00045BF2
		public bool PrevDialogItemExist { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x000479FB File Offset: 0x00045BFB
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x00047A03 File Offset: 0x00045C03
		public bool PrevEventImageExist { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00047A0C File Offset: 0x00045C0C
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x00047A14 File Offset: 0x00045C14
		public bool ReadyForNextItem { get; set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00047A20 File Offset: 0x00045C20
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x00047A38 File Offset: 0x00045C38
		public bool CurrentDialogItemExist
		{
			get
			{
				return this.currentDialogItemExist;
			}
			set
			{
				this.currentDialogItemExist = value;
				bool flag = this.MapPopupType == MapPopupWidgetType.Dialog && this.currentDialogItemExist;
				if (flag)
				{
					this.BeginTransitionIn = true;
				}
				else
				{
					bool flag2 = this.MapPopupType == MapPopupWidgetType.Dialog && !this.currentDialogItemExist;
					if (flag2)
					{
						this.BeginTransitionOut = true;
					}
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00047A90 File Offset: 0x00045C90
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x00047AA8 File Offset: 0x00045CA8
		public bool CurrentEventImageExist
		{
			get
			{
				return this.currentEventImageExist;
			}
			set
			{
				this.currentEventImageExist = value;
				bool flag = this.MapPopupType == MapPopupWidgetType.EventImage && this.currentEventImageExist;
				if (flag)
				{
					this.BeginTransitionIn = true;
				}
				else
				{
					bool flag2 = this.MapPopupType == MapPopupWidgetType.EventImage && !this.currentEventImageExist;
					if (flag2)
					{
						this.BeginTransitionOut = true;
					}
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x00047B04 File Offset: 0x00045D04
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x00047B1C File Offset: 0x00045D1C
		public string EventImageBrush
		{
			get
			{
				return this.eventImageBrush;
			}
			set
			{
				bool flag = this.mapPopupType == MapPopupWidgetType.EventImage;
				if (flag)
				{
					this.ReadyForNextItem = false;
					bool flag2 = !string.IsNullOrEmpty(value);
					if (flag2)
					{
						this.eventImageBrush = value;
						((from w in base.Children
						where w is BrushWidget
						select w).First<Widget>() as BrushWidget).Brush = base.Context.GetBrush(this.eventImageBrush);
					}
					else
					{
						this.eventImageBrush = string.Empty;
						((from w in base.Children
						where w is BrushWidget
						select w).First<Widget>() as BrushWidget).Brush = null;
					}
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00047BF0 File Offset: 0x00045DF0
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x00047C08 File Offset: 0x00045E08
		public MapPopupWidgetType MapPopupType
		{
			get
			{
				return this.mapPopupType;
			}
			set
			{
				bool flag = value != this.mapPopupType;
				if (flag)
				{
					this.mapPopupType = value;
				}
			}
		}

		// Token: 0x04000275 RID: 629
		private bool currentDialogItemExist;

		// Token: 0x04000276 RID: 630
		private bool currentEventImageExist;

		// Token: 0x04000277 RID: 631
		private bool beginTransitionIn;

		// Token: 0x04000278 RID: 632
		private bool beginTransitionOut;

		// Token: 0x04000279 RID: 633
		private float swingingAmount;

		// Token: 0x0400027A RID: 634
		private bool beginClose;

		// Token: 0x0400027B RID: 635
		private MapPopupWidgetType mapPopupType;

		// Token: 0x0400027C RID: 636
		private string eventImageBrush;
	}
}
