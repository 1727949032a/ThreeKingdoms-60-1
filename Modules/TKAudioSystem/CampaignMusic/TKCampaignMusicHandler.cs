using System;
using psai.net;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TKAudioSystem.CampaignMusic
{
	// Token: 0x02000084 RID: 132
	public class TKCampaignMusicHandler : IMusicHandler
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060002CD RID: 717 RVA: 0x000297CD File Offset: 0x000279CD
		bool IMusicHandler.IsPausable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000297D0 File Offset: 0x000279D0
		public static void Create()
		{
			MBMusicManager.Current.OnCampaignMusicHandlerInit(new TKCampaignMusicHandler());
		}

		// Token: 0x060002CF RID: 719 RVA: 0x000297E3 File Offset: 0x000279E3
		void IMusicHandler.OnUpdated(float dt)
		{
			this.CheckMusicMode();
			this.TickCampaignMusic(dt);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x000297F8 File Offset: 0x000279F8
		private void CheckMusicMode()
		{
			bool flag = MBMusicManager.Current.CurrentMode == 0;
			if (flag)
			{
				MBMusicManager.Current.ActivateCampaignMode();
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00029824 File Offset: 0x00027A24
		private void TickCampaignMusic(float dt)
		{
			bool flag = PsaiCore.Instance.GetPsaiInfo().psaiState == 2;
			bool flag2 = this._restTimer <= 0f;
			if (flag2)
			{
				this._restTimer += dt;
				bool flag3 = this._restTimer > 0f;
				if (flag3)
				{
					TKCampaignMusicManager.StartThemeWithConstantIntensity(TKCampaignMusicManager.GetCampaignMusicTheme(this.GetNearbyCulture(), this.GetMoodOfMainParty() < MusicParameters.CampaignDarkModeThreshold, this.IsPlayerInAnArmy()), false);
					Debug.Print("Campaign music play started.", 0, 9, 64UL);
				}
			}
			else
			{
				bool flag4 = !flag;
				if (flag4)
				{
					MBMusicManager.Current.ForceStopThemeWithFadeOut();
					this._restTimer = -(30f + MBRandom.RandomFloat * 90f);
					Debug.Print("Campaign music rest started.", 0, 9, 64UL);
				}
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000298F8 File Offset: 0x00027AF8
		private string GetNearbyCulture()
		{
			CultureObject cultureObject = null;
			float num = float.MaxValue;
			foreach (Settlement settlement in Campaign.Current.Settlements)
			{
				bool flag = settlement.IsTown || settlement.IsVillage;
				if (flag)
				{
					float num2 = settlement.Position2D.DistanceSquared(PartyBase.MainParty.Position2D);
					bool isVillage = settlement.IsVillage;
					if (isVillage)
					{
						num2 *= 1.05f;
					}
					bool flag2 = num > num2;
					if (flag2)
					{
						cultureObject = settlement.Culture;
						num = num2;
					}
				}
			}
			bool flag3 = cultureObject != null;
			string result;
			if (flag3)
			{
				result = cultureObject.StringId;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000299D4 File Offset: 0x00027BD4
		private bool IsPlayerInAnArmy()
		{
			return MobileParty.MainParty.Army != null;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000299F4 File Offset: 0x00027BF4
		private float GetMoodOfMainParty()
		{
			return MathF.Clamp(MobileParty.MainParty.Morale / 100f, 0f, 1f);
		}

		// Token: 0x0400014B RID: 331
		private float _restTimer;
	}
}
