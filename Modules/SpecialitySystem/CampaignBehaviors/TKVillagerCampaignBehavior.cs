using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000CF RID: 207
	public class TKVillagerCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060004EC RID: 1260 RVA: 0x00044AD8 File Offset: 0x00042CD8
		public override void RegisterEvents()
		{
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00044B0C File Offset: 0x00042D0C
		private void OnSettlementLeft(MobileParty mobileParty, Settlement settlement)
		{
			bool flag;
			if (mobileParty != null && mobileParty.IsVillager && settlement != null && settlement.IsVillage)
			{
				MilitiaPartyComponent militiaPartyComponent = settlement.MilitiaPartyComponent;
				if (((militiaPartyComponent != null) ? militiaPartyComponent.Party : null) != null)
				{
					flag = (settlement.MilitiaPartyComponent.Party.MemberRoster == null);
					goto IL_44;
				}
			}
			flag = true;
			IL_44:
			bool flag2 = flag;
			if (!flag2)
			{
				Village village = settlement.Village;
				Settlement settlement2 = (village != null) ? village.TradeBound : null;
				bool flag3;
				if (settlement2 != null && settlement2.IsTown)
				{
					Town town = settlement.Village.TradeBound.Town;
					flag3 = (((town != null) ? town.Governor : null) == null);
				}
				else
				{
					flag3 = true;
				}
				bool flag4 = flag3;
				if (!flag4)
				{
					float num = 0f;
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.SecurityGuarder, settlement.Village.TradeBound.Town.Governor, ref num, 1);
					bool flag5 = num > 0f;
					if (flag5)
					{
						int militiaToAdd = Math.Max(0, MathF.Round(num));
						this.AddRandomMilitiasToVillagerParty(mobileParty, settlement.MilitiaPartyComponent.Party.MemberRoster, militiaToAdd);
					}
				}
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00044C10 File Offset: 0x00042E10
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			try
			{
				bool flag;
				if (mobileParty != null && mobileParty.IsVillager && settlement != null && settlement.IsVillage && mobileParty.HomeSettlement == settlement)
				{
					Village village = settlement.Village;
					Settlement settlement2 = (village != null) ? village.TradeBound : null;
					if (settlement2 != null && settlement2.IsTown)
					{
						Town town = settlement.Village.TradeBound.Town;
						flag = (((town != null) ? town.Governor : null) == null);
						goto IL_61;
					}
				}
				flag = true;
				IL_61:
				bool flag2 = flag;
				if (!flag2)
				{
					bool flag3 = SpecialityHelper.HasSpeciality(SpecialityCollection.SecurityGuarder, settlement.Village.TradeBound.Town.Governor);
					bool flag4 = !flag3;
					if (!flag4)
					{
						bool flag5 = settlement.MilitiaPartyComponent == null;
						if (flag5)
						{
							int num = mobileParty.MemberRoster.GetTroopRoster().Where(delegate(TroopRosterElement troop)
							{
								CharacterObject character = troop.Character;
								return character != null && character.Occupation == 7;
							}).Sum((TroopRosterElement troop) => Math.Max(0, troop.Number));
							settlement.Militia = (float)num;
							this.RemoveMilitiasFromVillagerParty(mobileParty);
						}
						else
						{
							PartyBase party = settlement.MilitiaPartyComponent.Party;
							bool flag6 = ((party != null) ? party.MemberRoster : null) != null;
							if (flag6)
							{
								this.TransferMilitiasFromVillagerParty(mobileParty, settlement.MilitiaPartyComponent.Party.MemberRoster);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance = TKLog.Instance;
				string str = "TKVillagerCampaignBehavior OnSettlementEntered had err:";
				Exception ex2 = ex;
				instance.Debug(str + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00044DB8 File Offset: 0x00042FB8
		private void AddRandomMilitiasToVillagerParty(MobileParty villagerParty, TroopRoster militiaRoster, int militiaToAdd)
		{
			bool flag = villagerParty == null || militiaRoster == null || militiaToAdd <= 0;
			if (flag)
			{
				TKLog.Instance.Debug(string.Format("[AddRandomMilitiasToVillagerParty] 参数无效，跳过添加 | 民兵数量：{0}", militiaToAdd));
			}
			else
			{
				int num = 0;
				List<int> list = (from x in militiaRoster.GetTroopRoster().Select((TroopRosterElement e, int i) => new
				{
					Element = e,
					Index = i
				}).Where(delegate(x)
				{
					TroopRosterElement element = x.Element;
					return element.Character != null && element.Number > 0;
				})
				select x.Index).ToList<int>();
				bool flag2 = list.Count == 0;
				if (flag2)
				{
					TKLog.Instance.Warning("[AddRandomMilitiasToVillagerParty] 无有效民兵可添加");
				}
				else
				{
					while (num < militiaToAdd && list.Count > 0)
					{
						int index = MBRandom.RandomInt(list.Count);
						int num2 = list[index];
						TroopRosterElement elementCopyAtIndex = militiaRoster.GetElementCopyAtIndex(num2);
						bool flag3 = elementCopyAtIndex.Character == null || elementCopyAtIndex.Number <= 0;
						if (flag3)
						{
							list.RemoveAt(index);
						}
						else
						{
							int elementNumber = militiaRoster.GetElementNumber(num2);
							bool flag4 = elementNumber >= 1;
							if (flag4)
							{
								militiaRoster.AddToCounts(elementCopyAtIndex.Character, -1, false, 0, 0, true, -1);
								villagerParty.MemberRoster.AddToCounts(elementCopyAtIndex.Character, 1, false, 0, 0, true, -1);
								num++;
								bool flag5 = elementNumber - 1 <= 0;
								if (flag5)
								{
									list.RemoveAt(index);
								}
							}
							else
							{
								list.RemoveAt(index);
							}
						}
					}
					TKLog.Instance.Debug(string.Format("[AddRandomMilitiasToVillagerParty] 民兵添加完成 | 目标数量：{0} | 实际添加：{1}", militiaToAdd, num));
				}
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00044FA0 File Offset: 0x000431A0
		private void RemoveMilitiasFromVillagerParty(MobileParty villagerParty)
		{
			bool flag = ((villagerParty != null) ? villagerParty.MemberRoster : null) == null;
			if (!flag)
			{
				try
				{
					List<ValueTuple<CharacterObject, int>> list = new List<ValueTuple<CharacterObject, int>>();
					List<TroopRosterElement> list2 = villagerParty.MemberRoster.GetTroopRoster().Where(delegate(TroopRosterElement e)
					{
						CharacterObject character = e.Character;
						return character != null && character.Occupation == 7;
					}).ToList<TroopRosterElement>();
					foreach (TroopRosterElement troopRosterElement in list2)
					{
						bool flag2 = troopRosterElement.Character == null;
						if (!flag2)
						{
							int elementNumber = villagerParty.MemberRoster.GetElementNumber(troopRosterElement.Character);
							int num = Math.Min(elementNumber, troopRosterElement.Number);
							bool flag3 = num > 0;
							if (flag3)
							{
								list.Add(new ValueTuple<CharacterObject, int>(troopRosterElement.Character, -num));
							}
						}
					}
					foreach (ValueTuple<CharacterObject, int> valueTuple in list)
					{
						CharacterObject item = valueTuple.Item1;
						int item2 = valueTuple.Item2;
						villagerParty.MemberRoster.AddToCounts(item, item2, false, 0, 0, true, -1);
					}
					villagerParty.MemberRoster.RemoveZeroCounts();
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error("RemoveMilitiasFromVillagerParty 异常: " + ex.Message);
				}
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00045160 File Offset: 0x00043360
		private void TransferMilitiasFromVillagerParty(MobileParty villagerParty, TroopRoster militiaRoster)
		{
			bool flag = ((villagerParty != null) ? villagerParty.MemberRoster : null) == null || militiaRoster == null;
			if (!flag)
			{
				try
				{
					List<ValueTuple<CharacterObject, int>> list = new List<ValueTuple<CharacterObject, int>>();
					List<TroopRosterElement> list2 = villagerParty.MemberRoster.GetTroopRoster().Where(delegate(TroopRosterElement e)
					{
						CharacterObject character = e.Character;
						return character != null && character.Occupation == 7;
					}).ToList<TroopRosterElement>();
					foreach (TroopRosterElement troopRosterElement in list2)
					{
						bool flag2 = troopRosterElement.Character == null;
						if (!flag2)
						{
							int elementNumber = villagerParty.MemberRoster.GetElementNumber(troopRosterElement.Character);
							int num = Math.Max(0, Math.Min(elementNumber, troopRosterElement.Number));
							bool flag3 = num > 0;
							if (flag3)
							{
								list.Add(new ValueTuple<CharacterObject, int>(troopRosterElement.Character, num));
							}
						}
					}
					foreach (ValueTuple<CharacterObject, int> valueTuple in list)
					{
						CharacterObject item = valueTuple.Item1;
						int item2 = valueTuple.Item2;
						militiaRoster.AddToCounts(item, item2, false, 0, 0, true, -1);
						villagerParty.MemberRoster.AddToCounts(item, -item2, false, 0, 0, true, -1);
					}
					militiaRoster.RemoveZeroCounts();
					villagerParty.MemberRoster.RemoveZeroCounts();
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error("TransferMilitiasFromVillagerParty 异常: " + ex.Message);
				}
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00045348 File Offset: 0x00043548
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
