using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Kingdom;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.Widgets
{
	// Token: 0x02000126 RID: 294
	public class YiguKingdomTabControlListPanel : KingdomTabControlListPanel
	{
		// Token: 0x060006AA RID: 1706 RVA: 0x0004E89D File Offset: 0x0004CA9D
		public YiguKingdomTabControlListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0004E8A8 File Offset: 0x0004CAA8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.OfficialPositionButton.IsSelected = this.OfficialPositionPanel.IsVisible;
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0004E8CC File Offset: 0x0004CACC
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0004E8E4 File Offset: 0x0004CAE4
		[Editor(false)]
		public Widget OfficialPositionPanel
		{
			get
			{
				return this._officialPositionPanel;
			}
			set
			{
				bool flag = this._officialPositionPanel != value;
				if (flag)
				{
					this._officialPositionPanel = value;
					base.OnPropertyChanged<Widget>(value, "OfficialPositionPanel");
				}
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0004E918 File Offset: 0x0004CB18
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0004E930 File Offset: 0x0004CB30
		[Editor(false)]
		public ButtonWidget OfficialPositionButton
		{
			get
			{
				return this._officialPositionButton;
			}
			set
			{
				bool flag = this._officialPositionButton != value;
				if (flag)
				{
					this._officialPositionButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "OfficialPositionButton");
				}
			}
		}

		// Token: 0x0400030A RID: 778
		private Widget _officialPositionPanel;

		// Token: 0x0400030B RID: 779
		private ButtonWidget _officialPositionButton;
	}
}
