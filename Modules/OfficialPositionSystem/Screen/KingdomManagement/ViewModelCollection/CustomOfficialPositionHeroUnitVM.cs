using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection
{
	// Token: 0x02000127 RID: 295
	public class CustomOfficialPositionHeroUnitVM : ViewModel
	{
		// Token: 0x060006B0 RID: 1712 RVA: 0x0004E964 File Offset: 0x0004CB64
		public CustomOfficialPositionHeroUnitVM(CharacterObject character, bool isVisible, Action executeAssignOPToNpc)
		{
			bool flag = character != null;
			if (flag)
			{
				CharacterCode characterCode = CharacterCode.CreateFrom(character);
				this.ImageIdentifier = new ImageIdentifierVM(characterCode);
				this._character = character;
				this.TierIconData = CampaignUIHelper.GetCharacterTierData(character, true);
				this.TypeIconData = CampaignUIHelper.GetCharacterTypeData(character, true);
			}
			else
			{
				this.ImageIdentifier = new ImageIdentifierVM(0);
			}
			this.IsVisible = isVisible;
			this._executeAssignOPToNpc = executeAssignOPToNpc;
			this.RefreshValues();
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0004E9E4 File Offset: 0x0004CBE4
		public override void RefreshValues()
		{
			base.RefreshValues();
			bool flag = this._character != null;
			if (flag)
			{
				this.NameText = this._character.Name.ToString();
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0004EA1F File Offset: 0x0004CC1F
		public void ExecuteAssignOPToNpc()
		{
			this._executeAssignOPToNpc();
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0004EA2E File Offset: 0x0004CC2E
		public virtual void ExecuteBeginHint()
		{
			InformationManager.ShowTooltip(typeof(CharacterObject), new object[]
			{
				this._character
			});
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0004EA50 File Offset: 0x0004CC50
		public virtual void ExecuteEndHint()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0004EA5C File Offset: 0x0004CC5C
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x0004EA74 File Offset: 0x0004CC74
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				this._isVisible = value;
				base.OnPropertyChangedWithValue(value, "IsVisible");
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0004EA8C File Offset: 0x0004CC8C
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x0004EAA4 File Offset: 0x0004CCA4
		[DataSourceProperty]
		public ImageIdentifierVM ImageIdentifier
		{
			get
			{
				return this._imageIdentifier;
			}
			set
			{
				bool flag = value != this._imageIdentifier;
				if (flag)
				{
					this._imageIdentifier = value;
					base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "ImageIdentifier");
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x0004EAD8 File Offset: 0x0004CCD8
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x0004EAF0 File Offset: 0x0004CCF0
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				bool flag = value != this._nameText;
				if (flag)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x0004EB24 File Offset: 0x0004CD24
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x0004EB3C File Offset: 0x0004CD3C
		[DataSourceProperty]
		public StringItemWithHintVM TierIconData
		{
			get
			{
				return this._tierIconData;
			}
			set
			{
				bool flag = value != this._tierIconData;
				if (flag)
				{
					this._tierIconData = value;
					base.OnPropertyChangedWithValue<StringItemWithHintVM>(value, "TierIconData");
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0004EB70 File Offset: 0x0004CD70
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x0004EB88 File Offset: 0x0004CD88
		[DataSourceProperty]
		public StringItemWithHintVM TypeIconData
		{
			get
			{
				return this._typeIconData;
			}
			set
			{
				bool flag = value != this._typeIconData;
				if (flag)
				{
					this._typeIconData = value;
					base.OnPropertyChangedWithValue<StringItemWithHintVM>(value, "TypeIconData");
				}
			}
		}

		// Token: 0x0400030C RID: 780
		private CharacterObject _character;

		// Token: 0x0400030D RID: 781
		private ImageIdentifierVM _imageIdentifier;

		// Token: 0x0400030E RID: 782
		private string _nameText;

		// Token: 0x0400030F RID: 783
		private bool _isVisible;

		// Token: 0x04000310 RID: 784
		private StringItemWithHintVM _tierIconData;

		// Token: 0x04000311 RID: 785
		private StringItemWithHintVM _typeIconData;

		// Token: 0x04000312 RID: 786
		private Action _executeAssignOPToNpc;
	}
}
