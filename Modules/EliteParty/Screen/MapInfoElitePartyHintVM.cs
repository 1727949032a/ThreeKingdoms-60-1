using System;
using System.Collections.Generic;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.EliteParty.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.Screen
{
	// Token: 0x0200022B RID: 555
	[ViewModelMixin]
	public class MapInfoElitePartyHintVM : BaseViewModelMixin<MapInfoVM>
	{
		// Token: 0x06001224 RID: 4644 RVA: 0x000AF3DC File Offset: 0x000AD5DC
		static MapInfoElitePartyHintVM()
		{
			Harmony harmony = new Harmony("MapBar.MapInfoVM.MapInfoElitePartyHintVM.mixin");
			harmony.Patch(AccessTools.Method(typeof(MapInfoVM), "Refresh", null, null), null, new HarmonyMethod(AccessTools.Method(typeof(MapInfoElitePartyHintVM), "Refresh", null, null), 300, null, null, null), null, null);
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x000AF440 File Offset: 0x000AD640
		public MapInfoElitePartyHintVM(MapInfoVM vm) : base(vm)
		{
			this._eliteTroopsHint = new BasicTooltipViewModel(delegate()
			{
				List<TooltipProperty> list = new List<TooltipProperty>();
				Dictionary<string, List<string>> dictionary = Campaign.Current.ElitePartySystem().TryGetPlayerPartyEliteDescription();
				bool flag = dictionary != null && dictionary.Count > 0;
				if (flag)
				{
					foreach (KeyValuePair<string, List<string>> keyValuePair in dictionary)
					{
						list.Add(new TooltipProperty(keyValuePair.Key.Substring(0, keyValuePair.Key.Length - 2), string.Empty, 0, false, 4096));
						foreach (string text in keyValuePair.Value)
						{
							list.Add(new TooltipProperty(string.Empty, text, 0, false, 0));
						}
					}
					list.Add(new TooltipProperty("兵员状态", string.Empty, 0, false, 4096));
				}
				list.AddRange(CampaignUIHelper.GetMainPartyHealthTooltip());
				return list;
			});
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x000AF478 File Offset: 0x000AD678
		private static void Refresh(MapInfoVM __instance)
		{
			WeakReference<MapInfoElitePartyHintVM> weakReference = __instance.GetPropertyValue("MapInfoEliteTroop") as WeakReference<MapInfoElitePartyHintVM>;
			MapInfoElitePartyHintVM mapInfoElitePartyHintVM;
			bool flag = weakReference != null && weakReference.TryGetTarget(out mapInfoElitePartyHintVM);
			if (flag)
			{
				bool flag2 = Campaign.Current.ElitePartySystem().IsPlayerTroopElite();
				bool flag3 = flag2;
				if (flag3)
				{
					mapInfoElitePartyHintVM.TroopIcon = "EliteParty\\icon_elite_party";
				}
				else
				{
					mapInfoElitePartyHintVM.TroopIcon = "General\\Icons\\Party@2x";
				}
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x000AF4E0 File Offset: 0x000AD6E0
		[DataSourceProperty]
		public WeakReference<MapInfoElitePartyHintVM> MapInfoEliteTroop
		{
			get
			{
				return new WeakReference<MapInfoElitePartyHintVM>(this);
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x000AF4E8 File Offset: 0x000AD6E8
		// (set) Token: 0x06001229 RID: 4649 RVA: 0x000AF500 File Offset: 0x000AD700
		[DataSourceProperty]
		public BasicTooltipViewModel EliteTroopsHint
		{
			get
			{
				return this._eliteTroopsHint;
			}
			set
			{
				bool flag = value != this._eliteTroopsHint;
				if (flag)
				{
					this._eliteTroopsHint = value;
					MapInfoVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "EliteTroopsHint");
					}
				}
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x000AF540 File Offset: 0x000AD740
		// (set) Token: 0x0600122B RID: 4651 RVA: 0x000AF558 File Offset: 0x000AD758
		[DataSourceProperty]
		public string TroopIcon
		{
			get
			{
				return this._troopIcon;
			}
			set
			{
				bool flag = value != this._troopIcon;
				if (flag)
				{
					this._troopIcon = value;
					MapInfoVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<string>(value, "TroopIcon");
					}
				}
			}
		}

		// Token: 0x04000824 RID: 2084
		private BasicTooltipViewModel _eliteTroopsHint;

		// Token: 0x04000825 RID: 2085
		private string _troopIcon;
	}
}
