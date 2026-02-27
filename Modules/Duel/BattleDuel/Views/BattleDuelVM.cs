using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Views
{
	// Token: 0x02000246 RID: 582
	public class BattleDuelVM : ViewModel
	{
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x000B2F27 File Offset: 0x000B1127
		// (set) Token: 0x060012BF RID: 4799 RVA: 0x000B2F30 File Offset: 0x000B1130
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				bool flag = this._isEnabled != value;
				if (flag)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x000B2F64 File Offset: 0x000B1164
		// (set) Token: 0x060012C1 RID: 4801 RVA: 0x000B2F6C File Offset: 0x000B116C
		[DataSourceProperty]
		public CharacterViewModel CharacterSelf
		{
			get
			{
				return this._characterSelf;
			}
			set
			{
				bool flag = this._characterSelf != value;
				if (flag)
				{
					this._characterSelf = value;
					base.OnPropertyChangedWithValue<CharacterViewModel>(value, "CharacterSelf");
				}
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x000B2FA0 File Offset: 0x000B11A0
		// (set) Token: 0x060012C3 RID: 4803 RVA: 0x000B2FA8 File Offset: 0x000B11A8
		[DataSourceProperty]
		public CharacterViewModel CharacterEnemy
		{
			get
			{
				return this._characterEnemy;
			}
			set
			{
				bool flag = this._characterEnemy != value;
				if (flag)
				{
					this._characterEnemy = value;
					base.OnPropertyChangedWithValue<CharacterViewModel>(value, "CharacterEnemy");
				}
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060012C4 RID: 4804 RVA: 0x000B2FDC File Offset: 0x000B11DC
		// (set) Token: 0x060012C5 RID: 4805 RVA: 0x000B2FE4 File Offset: 0x000B11E4
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				bool flag = this._cancelInputKey != value;
				if (flag)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x000B3018 File Offset: 0x000B1218
		// (set) Token: 0x060012C7 RID: 4807 RVA: 0x000B3020 File Offset: 0x000B1220
		public InputKeyItemVM ConfirmInputKey
		{
			get
			{
				return this._confirmInputKey;
			}
			set
			{
				bool flag = this._confirmInputKey != value;
				if (flag)
				{
					this._confirmInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x000B3054 File Offset: 0x000B1254
		// (set) Token: 0x060012C9 RID: 4809 RVA: 0x000B305C File Offset: 0x000B125C
		public string NameSelf
		{
			get
			{
				return this._nameSelf;
			}
			set
			{
				bool flag = this._nameSelf != value;
				if (flag)
				{
					this._nameSelf = value;
					base.OnPropertyChangedWithValue<string>(value, "NameSelf");
				}
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x000B3090 File Offset: 0x000B1290
		// (set) Token: 0x060012CB RID: 4811 RVA: 0x000B3098 File Offset: 0x000B1298
		public string NameEnemy
		{
			get
			{
				return this._nameEnemy;
			}
			set
			{
				bool flag = this._nameEnemy != value;
				if (flag)
				{
					this._nameEnemy = value;
					base.OnPropertyChangedWithValue<string>(value, "NameEnemy");
				}
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x000B30CC File Offset: 0x000B12CC
		// (set) Token: 0x060012CD RID: 4813 RVA: 0x000B30D4 File Offset: 0x000B12D4
		public bool ConfirmButtonDisabled
		{
			get
			{
				return this._confirmButtonDisabled;
			}
			set
			{
				bool flag = this._confirmButtonDisabled != value;
				if (flag)
				{
					this._confirmButtonDisabled = value;
					base.OnPropertyChangedWithValue(value, "ConfirmButtonDisabled");
				}
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x000B3108 File Offset: 0x000B1308
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x000B3110 File Offset: 0x000B1310
		public Agent AgentSelf { get; private set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x000B3119 File Offset: 0x000B1319
		// (set) Token: 0x060012D1 RID: 4817 RVA: 0x000B3121 File Offset: 0x000B1321
		public Agent AgentEnemy { get; private set; }

		// Token: 0x060012D2 RID: 4818 RVA: 0x000B312A File Offset: 0x000B132A
		public BattleDuelVM(Action confirmAction, Action closeAction)
		{
			this._confirmAction = confirmAction;
			this._closeAction = closeAction;
			this.CharacterSelf = new CharacterViewModel(1);
			this.CharacterEnemy = new CharacterViewModel(2);
			this.ConfirmButtonDisabled = true;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x000B3164 File Offset: 0x000B1364
		public void SetConfirmInputKey(HotKey hotkey)
		{
			this.ConfirmInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x000B3175 File Offset: 0x000B1375
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x000B3186 File Offset: 0x000B1386
		public void ExecuteConfirm()
		{
			Action confirmAction = this._confirmAction;
			if (confirmAction != null)
			{
				confirmAction();
			}
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x000B319B File Offset: 0x000B139B
		public void ExecuteClose()
		{
			Action closeAction = this._closeAction;
			if (closeAction != null)
			{
				closeAction();
			}
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x000B31B0 File Offset: 0x000B13B0
		public void ExecuteSelectCharacterSelf()
		{
			this.ShowSelectCharacterPopup(false);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x000B31BB File Offset: 0x000B13BB
		public void ExecuteSelectCharacterEnemy()
		{
			this.ShowSelectCharacterPopup(true);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x000B31C8 File Offset: 0x000B13C8
		private void ShowSelectCharacterPopup(bool enemy)
		{
			List<InquiryElement> list = new List<InquiryElement>();
			foreach (Agent agent in ((!enemy) ? OrderOfBattleFormationExtensions.GetHeroAgents(Mission.Current.PlayerTeam) : OrderOfBattleFormationExtensions.GetHeroAgents(Mission.Current.PlayerEnemyTeam)))
			{
				list.Add(new InquiryElement(agent, agent.Name, new ImageIdentifier(CharacterCode.CreateFrom(agent.Character))));
			}
			bool flag = !enemy;
			if (flag)
			{
				Agent agent2 = Mission.Current.PlayerTeam.ActiveAgents.FirstOrDefault((Agent x) => !x.IsHero && !x.HasMount);
				bool flag2 = agent2 != null;
				if (flag2)
				{
					list.Add(new InquiryElement(agent2, agent2.Name, new ImageIdentifier(CharacterCode.CreateFrom(agent2.Character))));
				}
				agent2 = Mission.Current.PlayerTeam.ActiveAgents.FirstOrDefault((Agent x) => !x.IsHero && x.HasMount);
				bool flag3 = agent2 != null;
				if (flag3)
				{
					list.Add(new InquiryElement(agent2, agent2.Name, new ImageIdentifier(CharacterCode.CreateFrom(agent2.Character))));
				}
			}
			MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("选择角色", enemy ? "选择敌方出战角色" : "选择己方出战角色", list, true, 1, 1, "确定", "取消", delegate(List<InquiryElement> selectedElements)
			{
				InquiryElement inquiryElement = selectedElements.FirstOrDefault<InquiryElement>();
				bool flag4 = inquiryElement != null;
				if (flag4)
				{
					this.SetCharacter(enemy, inquiryElement.Identifier as Agent);
				}
			}, null, "", false), false, false);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x000B33A0 File Offset: 0x000B15A0
		public void SetCharacter(bool enemy, Agent agent)
		{
			bool flag = !enemy;
			if (flag)
			{
				this.CharacterSelf.FillFrom(agent.Character, -1);
				this.CharacterSelf.ArmorColor1 = agent.ClothingColor1;
				this.CharacterSelf.ArmorColor2 = agent.ClothingColor2;
				this.NameSelf = agent.Name;
				this.AgentSelf = agent;
			}
			else
			{
				this.CharacterEnemy.FillFrom(agent.Character, -1);
				this.CharacterEnemy.ArmorColor1 = agent.ClothingColor1;
				this.CharacterEnemy.ArmorColor2 = agent.ClothingColor2;
				this.NameEnemy = agent.Name;
				this.AgentEnemy = agent;
			}
			this.ConfirmButtonDisabled = (this.AgentSelf == null || this.AgentEnemy == null);
		}

		// Token: 0x04000895 RID: 2197
		private bool _isEnabled;

		// Token: 0x04000896 RID: 2198
		private CharacterViewModel _characterSelf;

		// Token: 0x04000897 RID: 2199
		private CharacterViewModel _characterEnemy;

		// Token: 0x04000898 RID: 2200
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000899 RID: 2201
		private InputKeyItemVM _confirmInputKey;

		// Token: 0x0400089A RID: 2202
		private string _nameSelf;

		// Token: 0x0400089B RID: 2203
		private string _nameEnemy;

		// Token: 0x0400089C RID: 2204
		private bool _confirmButtonDisabled;

		// Token: 0x0400089D RID: 2205
		private Action _confirmAction;

		// Token: 0x0400089E RID: 2206
		private Action _closeAction;
	}
}
