using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.Bank
{
	// Token: 0x0200028C RID: 652
	public class BankCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060014FA RID: 5370 RVA: 0x000C3C41 File Offset: 0x000C1E41
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.AddTownMenuOptions));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyTick));
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x000C3C74 File Offset: 0x000C1E74
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>(base.GetType().Name + "__enabled", ref this._enabled);
			dataStore.SyncData<long>(base.GetType().Name + "__balance", ref this._balance);
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x000C3CC6 File Offset: 0x000C1EC6
		private void WeeklyTick()
		{
			this._balance = (long)((double)this._balance * 1.0199999995529652);
			InformationManager.DisplayMessage(new InformationMessage("银行利息已到账"));
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x000C3CF4 File Offset: 0x000C1EF4
		private void AddTownMenuOptions(CampaignGameStarter starter)
		{
			starter.AddGameMenu("bank_submenu", string.Format("现有{0}", this._balance), delegate(MenuCallbackArgs args)
			{
			}, 0, 0, null);
			starter.AddGameMenuOption("bank_submenu", "enable_bank", GameTexts.FindText("str_enable_bank", null).ToString(), (MenuCallbackArgs args) => !this._enabled, delegate(MenuCallbackArgs args)
			{
				this.EnableBank();
			}, false, -1, false, null);
			starter.AddGameMenuOption("bank_submenu", "withdraw_money", GameTexts.FindText("str_withdraw_money", null).ToString(), (MenuCallbackArgs args) => this._enabled, delegate(MenuCallbackArgs args)
			{
				this.WithdrawMoneyInquiry();
			}, false, -1, false, null);
			starter.AddGameMenuOption("bank_submenu", "deposit_money", GameTexts.FindText("str_deposit_money", null).ToString(), (MenuCallbackArgs args) => this._enabled, delegate(MenuCallbackArgs args)
			{
				this.DepositMoneyInquiry();
			}, false, -1, false, null);
			starter.AddGameMenuOption("bank_submenu", "bank_submenu_exit", GameTexts.FindText("str_bank_submenu_exit", null).ToString(), (MenuCallbackArgs args) => true, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town");
			}, true, -1, false, null);
			starter.AddGameMenuOption("town", "bank_submenu_open", GameTexts.FindText("str_bank_menu", null).ToString(), (MenuCallbackArgs args) => true, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("bank_submenu");
			}, false, -1, false, null);
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x000C3EC4 File Offset: 0x000C20C4
		private void WithdrawMoneyInquiry()
		{
			InformationManager.ShowTextInquiry(new TextInquiryData(GameTexts.FindText("str_withdraw_money_text_inquiry_title", null).ToString(), GameTexts.FindText("str_withdraw_money_text_inquiry_text", null).ToString(), true, true, GameTexts.FindText("str_done", null).ToString(), GameTexts.FindText("str_done", null).ToString(), new Action<string>(this.OnWithdraw), null, false, null, "", ""), false, false);
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x000C3F3C File Offset: 0x000C213C
		private void DepositMoneyInquiry()
		{
			InformationManager.ShowTextInquiry(new TextInquiryData(GameTexts.FindText("str_deposit_money_text_inquiry_title", null).ToString(), GameTexts.FindText("str_deposit_money_text_inquiry_text", null).ToString(), true, true, GameTexts.FindText("str_done", null).ToString(), GameTexts.FindText("str_done", null).ToString(), new Action<string>(this.OnDeposit), null, false, null, "", ""), false, false);
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x000C3FB2 File Offset: 0x000C21B2
		private void OnWithdraw(string input)
		{
			this.OnChangeBalance(input, true);
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x000C3FBE File Offset: 0x000C21BE
		private void OnDeposit(string input)
		{
			this.OnChangeBalance(input, false);
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x000C3FCC File Offset: 0x000C21CC
		private void OnChangeBalance(string input, bool withdraw)
		{
			int num;
			bool flag = int.TryParse(input, out num);
			if (flag)
			{
				if (withdraw)
				{
					bool flag2 = (long)num > this._balance;
					if (flag2)
					{
						InformationManager.DisplayMessage(new InformationMessage("余额不足"));
						return;
					}
					num = -num;
				}
				else
				{
					bool flag3 = num > Hero.MainHero.Gold;
					if (flag3)
					{
						InformationManager.DisplayMessage(new InformationMessage("金钱不足"));
						return;
					}
				}
				this._balance += (long)num;
				Hero.MainHero.ChangeHeroGold(-num);
				this.RefreshMenu();
			}
			else
			{
				InformationManager.DisplayMessage(new InformationMessage("请输入正确的数字"));
			}
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x000C4074 File Offset: 0x000C2274
		private void EnableBank()
		{
			bool flag = Hero.MainHero.Gold > 20000;
			if (flag)
			{
				Hero.MainHero.ChangeHeroGold(-20000);
				this._balance = 0L;
				this._enabled = true;
				this.RefreshMenu();
				InformationManager.DisplayMessage(new InformationMessage("银行开通成功"));
			}
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x000C40D0 File Offset: 0x000C22D0
		private void RefreshMenu()
		{
			Campaign.Current.GameMenuManager.GetGameMenu("bank_submenu").SetDefaultText(new TextObject(string.Format("现有{0}", this._balance), null));
			GameMenu.SwitchToMenu("bank_submenu");
		}

		// Token: 0x040009C1 RID: 2497
		private const double RATE = 0.019999999552965164;

		// Token: 0x040009C2 RID: 2498
		private const int THRESHOLD = 20000;

		// Token: 0x040009C3 RID: 2499
		private long _balance;

		// Token: 0x040009C4 RID: 2500
		private bool _enabled;
	}
}
