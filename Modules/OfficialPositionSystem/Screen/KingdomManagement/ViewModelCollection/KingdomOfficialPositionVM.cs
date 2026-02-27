using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Election;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryPopUp;
using YiGu.ThreeKingdoms.Modules.Popup.Core;
using YiGu.ThreeKingdoms.Modules.Popup.GauntletUI;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection
{
	// Token: 0x0200012C RID: 300
	public class KingdomOfficialPositionVM : ViewModel
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x0004FC24 File Offset: 0x0004DE24
		public KingdomOfficialPositionVM(Kingdom kingdom, Action<KingdomDecision> forceDecide)
		{
			this.NewCustomOPHint = new HintViewModel();
			this.UpdateOPHint = new HintViewModel();
			this._kingdom = kingdom;
			this._forceDecide = forceDecide;
			TKCampaign.Current.OfficialPositionSystem.ResetKingdomTreeCache(this._kingdom);
			OfficialPosition forceLeaderOP_With_Subordinates = TKCampaign.Current.OfficialPositionSystem.ParseOfficialPositionTreeForKingdom(this._kingdom);
			this.Tree = new KingdomManagementOPTreeNodeVM(kingdom, forceLeaderOP_With_Subordinates, true, this, null);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0004FC9C File Offset: 0x0004DE9C
		private bool HasCourtOP(Hero hero, List<OfficialPosition> heroAllTypeOPs)
		{
			foreach (OfficialPosition officialPosition in heroAllTypeOPs)
			{
				bool flag = officialPosition.IsMilitaryOP() && !officialPosition.IsLowLevelMilitaryOP() && officialPosition.ID != "sg_op_baishen" && (officialPosition.ID != "sg_op_biebusima" || hero == Hero.MainHero);
				if (flag)
				{
					return true;
				}
				bool flag2 = officialPosition.IsNobleOP();
				if (flag2)
				{
					return true;
				}
				bool flag3 = officialPosition.IsPoliticalOP() && officialPosition.ID != "sg_op_taishou";
				if (flag3)
				{
					return true;
				}
				bool flag4 = officialPosition.IsWartempOP();
				if (flag4)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0004FD84 File Offset: 0x0004DF84
		private int GetHeroMaxOPLevel(List<OfficialPosition> heroAllTypeOPs)
		{
			return (int)heroAllTypeOPs.Max((OfficialPosition o) => o.Level);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0004FDBB File Offset: 0x0004DFBB
		public override void RefreshValues()
		{
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0004FDC0 File Offset: 0x0004DFC0
		public void ForceReloadTree()
		{
			TKCampaign.Current.OfficialPositionSystem.ResetKingdomTreeCache(this._kingdom);
			OfficialPosition forceLeaderOP_With_Subordinates = TKCampaign.Current.OfficialPositionSystem.ParseOfficialPositionTreeForKingdom(this._kingdom);
			this.Tree = new KingdomManagementOPTreeNodeVM(this._kingdom, forceLeaderOP_With_Subordinates, true, this, null);
			this.Tree.DelayedTreeInitialize();
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0004FE1C File Offset: 0x0004E01C
		public void OnOPNodeSelected(KingdomManagementOPUnitVM unit)
		{
			this.Tree.RefreshSelectedNode(unit);
			base.OnPropertyChangedWithValue(this.PlayerUpdateOPEnabled, "PlayerUpdateOPEnabled");
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0004FE40 File Offset: 0x0004E040
		private void PrintPositionTree(Kingdom kingdom, OfficialPosition position, int indentLevel)
		{
			TKLog.Official.Debug(string.Format("{0}{1} {2} (Level {3})", new object[]
			{
				new string(' ', indentLevel * 2),
				position.ID,
				position.Name,
				position.Level
			}));
			bool flag = position.Subordinates.ContainsKey(kingdom);
			if (flag)
			{
				foreach (OfficialPosition position2 in position.Subordinates[kingdom])
				{
					this.PrintPositionTree(kingdom, position2, indentLevel + 1);
				}
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0004FF00 File Offset: 0x0004E100
		private void ExecuteCreateNewOfficialPosition()
		{
			this._customOfficialPositionPopUpVM = new CreateOfficialPositionPopUpVM(new Action(this.CloseQuery));
			this._customOfficialPositionPopUpVM.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"));
			this._customOfficialPositionPopUpVM.SetDoneInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
			Dictionary<OfficialPosition, Hero> allUnlockedCourtOfficialPosition2HeroAsDict = TKCampaign.Current.Military.GetAllUnlockedCourtOfficialPosition2HeroAsDict(Clan.PlayerClan.Kingdom);
			Dictionary<string, OfficialPosition> courtOfficialPositionStrs = allUnlockedCourtOfficialPosition2HeroAsDict.ToDictionary(delegate(KeyValuePair<OfficialPosition, Hero> kvp)
			{
				string str = kvp.Key.Name.ToString();
				Hero value = kvp.Value;
				return str + ((value != null) ? value.ToString() : null);
			}, (KeyValuePair<OfficialPosition, Hero> kvp) => kvp.Key);
			OfficialPosition kingdomLeaderOp = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(this._kingdom.Leader);
			Dictionary<string, int> dictionary = new Dictionary<string, int>
			{
				{
					OfficialPositionConstants.SG_OP_LEVEL_SIMA.ToString(),
					7
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_XIAOWEI.ToString(),
					8
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_ZHONGLANGJIANG.ToString(),
					9
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_ZAHAO_JIANGJUN.ToString(),
					10
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_SIPING_JIANGJUN.ToString(),
					11
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_SIAN_JIANGJUN.ToString(),
					12
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_SIZHEN_JIANGJUN.ToString(),
					13
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_SIZHENG_JIANGJUN.ToString(),
					14
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_SIFANG_JIANGJUN.ToString(),
					15
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_ZHONGHAO_JIANGJUN.ToString(),
					16
				},
				{
					OfficialPositionConstants.SG_OP_LEVEL_Da_JIANGJUN.ToString(),
					17
				}
			};
			List<string> list = (from kvp in dictionary
			where (long)kvp.Value >= (long)((ulong)kingdomLeaderOp.Level)
			select kvp.Key).ToList<string>();
			foreach (string key in list)
			{
				dictionary.Remove(key);
			}
			CreateOfficialPositionInquiryData createOfficialPositionInquiryData = new CreateOfficialPositionInquiryData(this._kingdom, "增设官职", dictionary, courtOfficialPositionStrs, true, true, "增设", "取消", new Action<Hero, int, string, OfficialPosition, int, int, int, int>(this.OnCreateOfficialPositionAffirmative), null, !this.CanPlayerCreateNewCustomOp, new Func<int, string, Hero, OfficialPosition, int, int, int, int, Tuple<bool, string>>(this.OnNewOfficialPositionCondition), "", "");
			this._customOfficialPositionPopUpVM.SetData(createOfficialPositionInquiryData);
			this.HandleQueryCreated(createOfficialPositionInquiryData.SoundEventPath, true);
			this._customOfficialPositionPopupGUI = MapDialogPopupManager.CreateAndShowGuantletGlobalLayer("CustomOfficialPositionPopup", this._customOfficialPositionPopUpVM);
			MapDialogPopupManager.SetLayerFocus(this._customOfficialPositionPopupGUI, true);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000501D4 File Offset: 0x0004E3D4
		public void ExecuteEditOfficialPosition(OfficialPositionPopUpVM officialPositionPopUpVM)
		{
			this._customOfficialPositionPopUpVM = officialPositionPopUpVM;
			this.HandleQueryCreated(string.Empty, true);
			this._customOfficialPositionPopupGUI = MapDialogPopupManager.CreateAndShowGuantletGlobalLayer("CustomOfficialPositionPopup", this._customOfficialPositionPopUpVM);
			MapDialogPopupManager.SetLayerFocus(this._customOfficialPositionPopupGUI, true);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0005020E File Offset: 0x0004E40E
		public void UpdateEditOfficialPositionOKButtonLable(string affirmativeText)
		{
			this._customOfficialPositionPopUpVM.UpdateAffirmativeText(affirmativeText);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00050220 File Offset: 0x0004E420
		private void OnCreateOfficialPositionAffirmative(Hero customOpToAssignTo, int opLevel, string opName, OfficialPosition governedBy, int soldierBonus, int companionBonus, int armyBonus, int influenceNeeded)
		{
			bool canPlayerCreateNewCustomOp = this.CanPlayerCreateNewCustomOp;
			if (canPlayerCreateNewCustomOp)
			{
				OfficialPosition customOp = TKCampaign.Current.OfficialPositionSystem.CreateNewCustomOfficialPosition(Clan.PlayerClan.Kingdom, opLevel, opName, governedBy, soldierBonus, companionBonus, armyBonus, customOpToAssignTo);
				Clan.PlayerClan.Influence -= (float)influenceNeeded;
				this.Tree.TryAttachCustomOP(customOp);
				this.ForceReloadTree();
			}
			else
			{
				bool canPlayerProposeNewCustomOp = this.CanPlayerProposeNewCustomOp;
				if (canPlayerProposeNewCustomOp)
				{
					OfficialPosition newCustomOP = TKCampaign.Current.OfficialPositionSystem.CreateProposalNewCustomOfficialPosition(Clan.PlayerClan.Kingdom, opLevel, opName, governedBy, soldierBonus, companionBonus, armyBonus);
					KingdomDecision kingdomDecision = new CreateOfficialPositionDecision(Clan.PlayerClan, newCustomOP, customOpToAssignTo, influenceNeeded, new Action<OfficialPosition>(this.OnCreateOfficialPositionDecisionApproved));
					Clan.PlayerClan.Kingdom.AddDecision(kingdomDecision, false);
					this._forceDecide(kingdomDecision);
				}
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x000502F7 File Offset: 0x0004E4F7
		private void OnCreateOfficialPositionDecisionApproved(OfficialPosition customOP)
		{
			this.Tree.TryAttachCustomOP(customOP);
			this.ForceReloadTree();
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00050310 File Offset: 0x0004E510
		public void ExecuteAssignOfficialPosition()
		{
			KingdomManagementOPTreeNodeVM selectedNode = this.Tree.GetTopMostSelectedNode();
			bool flag = selectedNode != null;
			if (flag)
			{
				this._customOfficialPositionPopUpVM = new AssignOfficialPositionPopUpVM(new Action(this.CloseQuery));
				this._customOfficialPositionPopUpVM.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"));
				this._customOfficialPositionPopUpVM.SetDoneInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
				Dictionary<OfficialPosition, Hero> allUnlockedCourtOfficialPosition2HeroAsDict = TKCampaign.Current.Military.GetAllUnlockedCourtOfficialPosition2HeroAsDict(Clan.PlayerClan.Kingdom);
				Dictionary<string, OfficialPosition> courtOfficialPositionStrs = allUnlockedCourtOfficialPosition2HeroAsDict.ToDictionary(delegate(KeyValuePair<OfficialPosition, Hero> kvp)
				{
					string str = kvp.Key.Name.ToString();
					Hero value = kvp.Value;
					return str + ((value != null) ? value.ToString() : null);
				}, (KeyValuePair<OfficialPosition, Hero> kvp) => kvp.Key);
				string affirmativeText = string.Empty;
				bool canPlayerCreateNewCustomOp = this.CanPlayerCreateNewCustomOp;
				if (canPlayerCreateNewCustomOp)
				{
					affirmativeText = "变动官职";
				}
				else
				{
					bool canPlayerProposeNewCustomOp = this.CanPlayerProposeNewCustomOp;
					if (canPlayerProposeNewCustomOp)
					{
						affirmativeText = "提议变动官职";
					}
				}
				UpdateOfficialPositionInquiryData updateOfficialPositionInquiryData = new AssignOfficialPositionInquiryData(this._kingdom, selectedNode.UnderlyingOfficialPosition, selectedNode.UnderlyingHero, this.CanPlayerCreateNewCustomOp, "变动官职", (from kvp in new Dictionary<string, int>
				{
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIMA.ToString(),
						7
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_XIAOWEI.ToString(),
						8
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_ZHONGLANGJIANG.ToString(),
						9
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_ZAHAO_JIANGJUN.ToString(),
						10
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIPING_JIANGJUN.ToString(),
						11
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIAN_JIANGJUN.ToString(),
						12
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIZHEN_JIANGJUN.ToString(),
						13
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIZHENG_JIANGJUN.ToString(),
						14
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIFANG_JIANGJUN.ToString(),
						15
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_ZHONGHAO_JIANGJUN.ToString(),
						16
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_Da_JIANGJUN.ToString(),
						17
					}
				}
				where kvp.Value == (int)selectedNode.UnderlyingOfficialPosition.Level
				select kvp).ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value), courtOfficialPositionStrs, true, true, affirmativeText, "返回", new Action<OfficialPosition, Hero, Hero, int>(this.OnAssignOfficialPositionAffirmative), null, new Func<Hero, Hero, int, Tuple<bool, string>>(this.OnAssignOfficialPositionCondition), "", "");
				this._customOfficialPositionPopUpVM.SetData(updateOfficialPositionInquiryData);
				this.HandleQueryCreated(updateOfficialPositionInquiryData.SoundEventPath, true);
				this._customOfficialPositionPopupGUI = MapDialogPopupManager.CreateAndShowGuantletGlobalLayer("CustomOfficialPositionPopup", this._customOfficialPositionPopUpVM);
				MapDialogPopupManager.SetLayerFocus(this._customOfficialPositionPopupGUI, true);
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000505F4 File Offset: 0x0004E7F4
		private void OnAssignOfficialPositionAffirmative(OfficialPosition officialPosition, Hero prevAssignedTo, Hero newAssignedTo, int influenceCost)
		{
			KingdomManagementOPTreeNodeVM topMostSelectedNode = this.Tree.GetTopMostSelectedNode();
			bool flag = topMostSelectedNode != null && topMostSelectedNode.UnderlyingOfficialPosition == officialPosition;
			if (flag)
			{
				bool canPlayerProposeUpdateOP = this.CanPlayerProposeUpdateOP;
				if (canPlayerProposeUpdateOP)
				{
					KingdomDecision kingdomDecision = new AssignOfficialPositionDecision(Clan.PlayerClan, officialPosition, prevAssignedTo, newAssignedTo, influenceCost, new Action<OfficialPosition, Hero, Hero, int>(this.OnAssignOfficialPositionDecisionApproved));
					Clan.PlayerClan.Kingdom.AddDecision(kingdomDecision, false);
					this._forceDecide(kingdomDecision);
				}
				else
				{
					bool canPlayerUpdateOP = this.CanPlayerUpdateOP;
					if (canPlayerUpdateOP)
					{
						this.GrantOPToHero(officialPosition, prevAssignedTo, newAssignedTo);
						this.ForceReloadTree();
						Clan.PlayerClan.Influence -= (float)influenceCost;
					}
				}
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000506A0 File Offset: 0x0004E8A0
		private Tuple<bool, string> OnAssignOfficialPositionCondition(Hero currentAssignToNpc, Hero newAssignToNpc, int influenceCost)
		{
			bool flag = currentAssignToNpc == null && newAssignToNpc == null;
			Tuple<bool, string> result;
			if (flag)
			{
				result = Tuple.Create<bool, string>(false, "请选择该官职的继位者。");
			}
			else
			{
				bool flag2 = Clan.PlayerClan.Influence < (float)influenceCost;
				if (flag2)
				{
					result = Tuple.Create<bool, string>(false, "变动官职所需【影响力】不足。");
				}
				else
				{
					result = Tuple.Create<bool, string>(true, string.Empty);
				}
			}
			return result;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000506FC File Offset: 0x0004E8FC
		private void GrantOPToHero(OfficialPosition officialPosition, Hero prevAssignedTo, Hero newAssignedTo)
		{
			bool flag = prevAssignedTo != null;
			if (flag)
			{
				OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_biebusima");
				TKCampaign.Current.OfficialPositionSystem.DemoteNpcCharacter(prevAssignedTo, officialPositionByID, OfficialPositionDemoteReason.KINGDOM_DECISION);
				TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(prevAssignedTo, this._kingdom, officialPositionByID);
			}
			bool flag2 = newAssignedTo != null;
			if (flag2)
			{
				TKCampaign.Current.OfficialPositionSystem.PromoteNpcCharacter(newAssignedTo, officialPosition, OfficialPositionPromoteReason.KINGDOM_DECISION, true);
				TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(newAssignedTo, this._kingdom, officialPosition);
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0005078A File Offset: 0x0004E98A
		private void OnAssignOfficialPositionDecisionApproved(OfficialPosition officialPosition, Hero prevAssignedTo, Hero newAssignedTo, int influenceCost)
		{
			this.GrantOPToHero(officialPosition, prevAssignedTo, newAssignedTo);
			this.ForceReloadTree();
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000507A0 File Offset: 0x0004E9A0
		public void ExecuteAbolishOfficialPosition()
		{
			KingdomManagementOPTreeNodeVM selectedNode = this.Tree.GetTopMostSelectedNode();
			bool flag = selectedNode != null;
			if (flag)
			{
				this._customOfficialPositionPopUpVM = new AbolishOfficialPositionPopUpVM(new Action(this.CloseQuery));
				this._customOfficialPositionPopUpVM.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"));
				this._customOfficialPositionPopUpVM.SetDoneInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
				Dictionary<OfficialPosition, Hero> allUnlockedCourtOfficialPosition2HeroAsDict = TKCampaign.Current.Military.GetAllUnlockedCourtOfficialPosition2HeroAsDict(Clan.PlayerClan.Kingdom);
				Dictionary<string, OfficialPosition> courtOfficialPositionStrs = allUnlockedCourtOfficialPosition2HeroAsDict.ToDictionary(delegate(KeyValuePair<OfficialPosition, Hero> kvp)
				{
					string str = kvp.Key.Name.ToString();
					Hero value = kvp.Value;
					return str + ((value != null) ? value.ToString() : null);
				}, (KeyValuePair<OfficialPosition, Hero> kvp) => kvp.Key);
				string affirmativeText = string.Empty;
				bool canPlayerCreateNewCustomOp = this.CanPlayerCreateNewCustomOp;
				if (canPlayerCreateNewCustomOp)
				{
					affirmativeText = "废除官职";
				}
				else
				{
					bool canPlayerProposeNewCustomOp = this.CanPlayerProposeNewCustomOp;
					if (canPlayerProposeNewCustomOp)
					{
						affirmativeText = "提议废除官职";
					}
				}
				UpdateOfficialPositionInquiryData updateOfficialPositionInquiryData = new AbolishOfficialPositionInquiryData(this._kingdom, selectedNode.UnderlyingOfficialPosition, selectedNode.UnderlyingHero, this.CanPlayerCreateNewCustomOp, "废除官职", (from kvp in new Dictionary<string, int>
				{
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIMA.ToString(),
						7
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_XIAOWEI.ToString(),
						8
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_ZHONGLANGJIANG.ToString(),
						9
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_ZAHAO_JIANGJUN.ToString(),
						10
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIPING_JIANGJUN.ToString(),
						11
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIAN_JIANGJUN.ToString(),
						12
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIZHEN_JIANGJUN.ToString(),
						13
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIZHENG_JIANGJUN.ToString(),
						14
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_SIFANG_JIANGJUN.ToString(),
						15
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_ZHONGHAO_JIANGJUN.ToString(),
						16
					},
					{
						OfficialPositionConstants.SG_OP_LEVEL_Da_JIANGJUN.ToString(),
						17
					}
				}
				where kvp.Value == (int)selectedNode.UnderlyingOfficialPosition.Level
				select kvp).ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value), courtOfficialPositionStrs, true, true, affirmativeText, "返回", new Action<OfficialPosition, Hero, OfficialPosition, Hero, int>(this.OnAbolishAffirmative), null, new Func<int, Tuple<bool, string>>(this.OnAbolishOfficialPositionCondition), "", "");
				this._customOfficialPositionPopUpVM.SetData(updateOfficialPositionInquiryData);
				this.HandleQueryCreated(updateOfficialPositionInquiryData.SoundEventPath, true);
				this._customOfficialPositionPopupGUI = MapDialogPopupManager.CreateAndShowGuantletGlobalLayer("CustomOfficialPositionPopup", this._customOfficialPositionPopUpVM);
				MapDialogPopupManager.SetLayerFocus(this._customOfficialPositionPopupGUI, true);
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00050A84 File Offset: 0x0004EC84
		private void OnAbolishAffirmative(OfficialPosition opToAbolish, Hero opCurrentNpc, OfficialPosition governedByOP, Hero governedByNpc, int influenceCost)
		{
			KingdomManagementOPTreeNodeVM topMostSelectedNode = this.Tree.GetTopMostSelectedNode();
			bool flag = topMostSelectedNode != null && topMostSelectedNode.UnderlyingOfficialPosition == opToAbolish;
			if (flag)
			{
				bool canPlayerProposeUpdateOP = this.CanPlayerProposeUpdateOP;
				if (canPlayerProposeUpdateOP)
				{
					KingdomDecision kingdomDecision = new AbolishOfficialPositionDecision(Clan.PlayerClan, opToAbolish, opCurrentNpc, governedByOP, governedByNpc, influenceCost, new Action<OfficialPosition, Hero, OfficialPosition, Hero, int>(this.OnAbolishOfficialPositionDecisionApproved));
					Clan.PlayerClan.Kingdom.AddDecision(kingdomDecision, false);
					this._forceDecide(kingdomDecision);
				}
				else
				{
					bool canPlayerUpdateOP = this.CanPlayerUpdateOP;
					if (canPlayerUpdateOP)
					{
						OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_biebusima");
						TKCampaign.Current.OfficialPositionSystem.DemoteNpcCharacter(opCurrentNpc, officialPositionByID, OfficialPositionDemoteReason.KINGDOM_DECISION);
						TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(opCurrentNpc, this._kingdom, officialPositionByID);
						opToAbolish.RemoveFromForce(this._kingdom);
						this.ForceReloadTree();
						Clan.PlayerClan.Influence -= (float)influenceCost;
					}
				}
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00050B7C File Offset: 0x0004ED7C
		private Tuple<bool, string> OnAbolishOfficialPositionCondition(int influenceCost)
		{
			bool flag = Clan.PlayerClan.Influence < (float)influenceCost;
			Tuple<bool, string> result;
			if (flag)
			{
				result = Tuple.Create<bool, string>(false, "废除官职所需【影响力】不足。");
			}
			else
			{
				result = Tuple.Create<bool, string>(true, string.Empty);
			}
			return result;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00050BBC File Offset: 0x0004EDBC
		private void OnAbolishOfficialPositionDecisionApproved(OfficialPosition opToAbolish, Hero opCurrentNpc, OfficialPosition governedByOP, Hero governedByNpc, int influenceCost)
		{
			KingdomManagementOPTreeNodeVM topMostSelectedNode = this.Tree.GetTopMostSelectedNode();
			bool flag = topMostSelectedNode != null && topMostSelectedNode.UnderlyingOfficialPosition == opToAbolish;
			if (flag)
			{
				bool flag2 = opCurrentNpc != null;
				if (flag2)
				{
					OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_biebusima");
					TKCampaign.Current.OfficialPositionSystem.DemoteNpcCharacter(opCurrentNpc, officialPositionByID, OfficialPositionDemoteReason.KINGDOM_DECISION);
					TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(opCurrentNpc, this._kingdom, officialPositionByID);
				}
				opToAbolish.RemoveFromForce(this._kingdom);
				this.ForceReloadTree();
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00050C4C File Offset: 0x0004EE4C
		private Tuple<bool, string> OnNewOfficialPositionCondition(int opLevel, string opName, Hero opGrantedTo, OfficialPosition governedBy, int soldierBonus, int companionBonus, int armyBonus, int influenceCost)
		{
			bool flag = opLevel <= 0;
			Tuple<bool, string> result;
			if (flag)
			{
				result = Tuple.Create<bool, string>(false, "需要选择正确的【官职等阶】。");
			}
			else
			{
				bool flag2 = string.IsNullOrEmpty(opName);
				if (flag2)
				{
					result = Tuple.Create<bool, string>(false, "需要输入【官职名称】。");
				}
				else
				{
					bool flag3 = Clan.PlayerClan.Influence < (float)influenceCost;
					if (flag3)
					{
						result = Tuple.Create<bool, string>(false, "设立官职所需【影响力】不足。");
					}
					else
					{
						result = Tuple.Create<bool, string>(true, string.Empty);
					}
				}
			}
			return result;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00050CC0 File Offset: 0x0004EEC0
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00050CD8 File Offset: 0x0004EED8
		[DataSourceProperty]
		public bool Show
		{
			get
			{
				return this._show;
			}
			set
			{
				bool flag = value != this._show;
				if (flag)
				{
					this._show = value;
					if (value)
					{
						this.Tree.DelayedTreeInitialize();
					}
					base.OnPropertyChanged("Show");
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00050D20 File Offset: 0x0004EF20
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00050D38 File Offset: 0x0004EF38
		[DataSourceProperty]
		public KingdomManagementOPTreeNodeVM Tree
		{
			get
			{
				return this._tree;
			}
			set
			{
				bool flag = value != this._tree;
				if (flag)
				{
					this._tree = value;
					base.OnPropertyChangedWithValue<KingdomManagementOPTreeNodeVM>(value, "Tree");
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x00050D6C File Offset: 0x0004EF6C
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x00050D84 File Offset: 0x0004EF84
		[DataSourceProperty]
		public HintViewModel UpdateOPHint
		{
			get
			{
				return this._updateOPHint;
			}
			set
			{
				bool flag = value != this._updateOPHint;
				if (flag)
				{
					this._updateOPHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "UpdateOPHint");
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00050DB8 File Offset: 0x0004EFB8
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x00050DD0 File Offset: 0x0004EFD0
		[DataSourceProperty]
		public HintViewModel NewCustomOPHint
		{
			get
			{
				return this._newCustomOPHint;
			}
			set
			{
				bool flag = value != this._newCustomOPHint;
				if (flag)
				{
					this._newCustomOPHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "NewCustomOPHint");
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00050E04 File Offset: 0x0004F004
		[DataSourceProperty]
		public string UpdateOPButtonText
		{
			get
			{
				bool flag = Clan.PlayerClan != Clan.PlayerClan.Kingdom.RulingClan;
				string result;
				if (flag)
				{
					result = "提议官职任免";
				}
				else
				{
					result = "官职任免";
				}
				return result;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00050E40 File Offset: 0x0004F040
		[DataSourceProperty]
		public string AbolishOPButtonText
		{
			get
			{
				bool flag = Clan.PlayerClan != Clan.PlayerClan.Kingdom.RulingClan;
				string result;
				if (flag)
				{
					result = "提议废除官职";
				}
				else
				{
					result = "废除官职";
				}
				return result;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00050E7C File Offset: 0x0004F07C
		[DataSourceProperty]
		public string NewCustomOPButtonText
		{
			get
			{
				bool flag = Clan.PlayerClan != Clan.PlayerClan.Kingdom.RulingClan;
				string result;
				if (flag)
				{
					result = "提议增设官职";
				}
				else
				{
					result = "增设官职";
				}
				return result;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00050EB8 File Offset: 0x0004F0B8
		public bool CanPlayerCreateNewCustomOp
		{
			get
			{
				bool flag = this.PlayerCreateNewCustomOPEnabled && Clan.PlayerClan == Clan.PlayerClan.Kingdom.RulingClan;
				bool result;
				if (flag)
				{
					this.NewCustomOPHint.HintText = TextObject.Empty;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00050F08 File Offset: 0x0004F108
		public bool CanPlayerProposeNewCustomOp
		{
			get
			{
				bool flag = this.PlayerCreateNewCustomOPEnabled && Clan.PlayerClan != Clan.PlayerClan.Kingdom.RulingClan;
				bool result;
				if (flag)
				{
					this.NewCustomOPHint.HintText = TextObject.Empty;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00050F5C File Offset: 0x0004F15C
		[DataSourceProperty]
		public bool PlayerCreateNewCustomOPEnabled
		{
			get
			{
				bool canPlayerInPolitics = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).CanPlayerInPolitics;
				bool result;
				if (canPlayerInPolitics)
				{
					this.NewCustomOPHint.HintText = TextObject.Empty;
					result = true;
				}
				else
				{
					this.NewCustomOPHint.HintText = new TextObject("需要最低【中郎将】的廷臣职位，方可参与朝政。", null);
					result = false;
				}
				return result;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00050FB8 File Offset: 0x0004F1B8
		public bool CanPlayerUpdateOP
		{
			get
			{
				bool flag = this.PlayerUpdateOPEnabled && Clan.PlayerClan == Clan.PlayerClan.Kingdom.RulingClan;
				bool result;
				if (flag)
				{
					this.NewCustomOPHint.HintText = TextObject.Empty;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00051008 File Offset: 0x0004F208
		public bool CanPlayerProposeUpdateOP
		{
			get
			{
				bool flag = this.PlayerUpdateOPEnabled && Clan.PlayerClan != Clan.PlayerClan.Kingdom.RulingClan;
				bool result;
				if (flag)
				{
					this.NewCustomOPHint.HintText = TextObject.Empty;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x0005105C File Offset: 0x0004F25C
		[DataSourceProperty]
		public bool PlayerUpdateOPEnabled
		{
			get
			{
				KingdomManagementOPTreeNodeVM topMostSelectedNode = this.Tree.GetTopMostSelectedNode();
				bool flag = topMostSelectedNode == null;
				bool result;
				if (flag)
				{
					this.UpdateOPHint.HintText = new TextObject("请选中想要进行变动的廷臣职位。", null);
					result = false;
				}
				else
				{
					bool flag2 = topMostSelectedNode.UnderlyingHero != null && topMostSelectedNode.UnderlyingHero.IsKingdomLeader;
					if (flag2)
					{
						this.UpdateOPHint.HintText = new TextObject("无法变动主公之官职。", null);
						result = false;
					}
					else
					{
						bool flag3 = !TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).CanPlayerInPolitics;
						if (flag3)
						{
							this.UpdateOPHint.HintText = new TextObject("需要最低【中郎将】的廷臣职位，方可参与朝政。", null);
							result = false;
						}
						else
						{
							this.UpdateOPHint.HintText = TextObject.Empty;
							result = true;
						}
					}
				}
				return result;
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00051124 File Offset: 0x0004F324
		private void HandleQueryCreated(string soundEventPath, bool pauseGameActiveState)
		{
			InformationManager.HideTooltip();
			if (pauseGameActiveState)
			{
				GameStateManager.Current.RegisterActiveStateDisableRequest(this);
				MBCommon.PauseGameEngine();
			}
			bool flag = !string.IsNullOrEmpty(soundEventPath);
			if (flag)
			{
				SoundEvent.PlaySound2D(soundEventPath);
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00051167 File Offset: 0x0004F367
		public void CloseQuery()
		{
			this._customOfficialPositionPopupGUI.Hide();
			GameStateManager.Current.UnregisterActiveStateDisableRequest(this);
			MBCommon.UnPauseGameEngine();
		}

		// Token: 0x0400032E RID: 814
		private Action<KingdomDecision> _forceDecide;

		// Token: 0x0400032F RID: 815
		private Kingdom _kingdom;

		// Token: 0x04000330 RID: 816
		private bool _show;

		// Token: 0x04000331 RID: 817
		private KingdomManagementOPTreeNodeVM _tree;

		// Token: 0x04000332 RID: 818
		private CustomGuantletGlobalLayer _customOfficialPositionPopupGUI;

		// Token: 0x04000333 RID: 819
		private OfficialPositionPopUpVM _customOfficialPositionPopUpVM;

		// Token: 0x04000334 RID: 820
		private HintViewModel _updateOPHint;

		// Token: 0x04000335 RID: 821
		private HintViewModel _newCustomOPHint;
	}
}
