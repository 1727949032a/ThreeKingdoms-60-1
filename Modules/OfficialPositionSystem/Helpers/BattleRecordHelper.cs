using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers
{
	// Token: 0x0200015B RID: 347
	public static class BattleRecordHelper
	{
		// Token: 0x06000B53 RID: 2899 RVA: 0x00067830 File Offset: 0x00065A30
		public static string GetPlayerBattleMerit(List<PlayerBattleRecord> playerBattleRecods)
		{
			bool flag = playerBattleRecods == null || playerBattleRecods.Count == 0;
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				bool flag2 = !playerBattleRecods.Any((PlayerBattleRecord r) => r.PlayerKillRecord.Count > 0);
				if (flag2)
				{
					result = string.Empty;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					int num = 0;
					int num2 = 1;
					foreach (PlayerBattleRecord playerBattleRecord in playerBattleRecods)
					{
						List<TroopRosterElementForPlayerBattleRecord> playerKillRecord = playerBattleRecord.PlayerKillRecord;
						bool flag3 = playerKillRecord.Count > 0;
						if (flag3)
						{
							TextObject textObject = new TextObject("{=tkyyyy62}阵斩敌方{" + DialogConstants.GeneralNameWithTitle + "}", null);
							TextObject textObject2 = new TextObject("{=tkyyyy63}杀退敌方{" + DialogConstants.GeneralNameWithTitle + "}", null);
							TextObject textObject3 = new TextObject("{=tkyyyy64}斩首{ENEMY_SOLDIER}{KILL_NUMBER}人，杀伤击退{WOUND_NUMBER}人。", null);
							TextObject textObject4 = new TextObject("{=tkyyyy65}斩首{ENEMY_SOLDIER}{KILL_NUMBER}人。", null);
							TextObject textObject5 = new TextObject("{=tkyyyy66}杀伤击退{ENEMY_SOLDIER}{WOUND_NUMBER}人。", null);
							StringBuilder stringBuilder2 = new StringBuilder();
							TextObject textObject6 = new TextObject("{=tkyyyy61}你在{BATTLE_INDEX}{BATTLE_TYPE}中的战功如下：", null);
							string text = string.Empty;
							bool flag4 = playerBattleRecods.Count == 1;
							if (flag4)
							{
								text = "本次";
							}
							else
							{
								switch (num2)
								{
								case 1:
									text = "最初的";
									break;
								case 2:
									text = "随后的";
									break;
								case 3:
									text = "最后的";
									break;
								default:
									text = "该场";
									break;
								}
							}
							textObject6.SetTextVariable("BATTLE_INDEX", text);
							num2++;
							textObject6.SetTextVariable("BATTLE_TYPE", playerBattleRecord.BattleType);
							stringBuilder2.AppendLine(textObject6.ToString());
							stringBuilder2.AppendLine(string.Empty);
							bool isFirstKill = playerBattleRecord.IsFirstKill;
							if (isFirstKill)
							{
								stringBuilder2.AppendLine(new TextObject("{=tkyyyy68}阵前首功！！！", null).ToString());
							}
							foreach (TroopRosterElementForPlayerBattleRecord troopRosterElementForPlayerBattleRecord in playerKillRecord)
							{
								bool isHero = troopRosterElementForPlayerBattleRecord.Character.IsHero;
								if (isHero)
								{
									bool flag5 = troopRosterElementForPlayerBattleRecord.KilledNumber > 0;
									if (flag5)
									{
										textObject.SetTextVariable(DialogConstants.GeneralNameWithTitle, OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(troopRosterElementForPlayerBattleRecord.Character.HeroObject));
										stringBuilder2.AppendLine(textObject.ToString());
									}
									else
									{
										textObject2.SetTextVariable(DialogConstants.GeneralNameWithTitle, OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(troopRosterElementForPlayerBattleRecord.Character.HeroObject));
										stringBuilder2.AppendLine(textObject2.ToString());
									}
								}
							}
							foreach (TroopRosterElementForPlayerBattleRecord troopRosterElementForPlayerBattleRecord2 in playerKillRecord)
							{
								bool flag6 = !troopRosterElementForPlayerBattleRecord2.Character.IsHero;
								if (flag6)
								{
									bool flag7 = troopRosterElementForPlayerBattleRecord2.WoundedNumber > 0 && troopRosterElementForPlayerBattleRecord2.KilledNumber > 0;
									if (flag7)
									{
										textObject3.SetTextVariable("ENEMY_SOLDIER", troopRosterElementForPlayerBattleRecord2.Character.EncyclopediaLinkWithName);
										textObject3.SetTextVariable("KILL_NUMBER", OfficialPositionUtilities.NumToChinese(troopRosterElementForPlayerBattleRecord2.KilledNumber));
										textObject3.SetTextVariable("WOUND_NUMBER", OfficialPositionUtilities.NumToChinese(troopRosterElementForPlayerBattleRecord2.WoundedNumber));
										stringBuilder2.AppendLine(textObject3.ToString());
									}
									else
									{
										bool flag8 = troopRosterElementForPlayerBattleRecord2.KilledNumber > 0;
										if (flag8)
										{
											textObject4.SetTextVariable("ENEMY_SOLDIER", troopRosterElementForPlayerBattleRecord2.Character.EncyclopediaLinkWithName);
											textObject4.SetTextVariable("KILL_NUMBER", OfficialPositionUtilities.NumToChinese(troopRosterElementForPlayerBattleRecord2.KilledNumber));
											stringBuilder2.AppendLine(textObject4.ToString());
										}
										else
										{
											textObject5.SetTextVariable("ENEMY_SOLDIER", troopRosterElementForPlayerBattleRecord2.Character.EncyclopediaLinkWithName);
											textObject5.SetTextVariable("WOUND_NUMBER", OfficialPositionUtilities.NumToChinese(troopRosterElementForPlayerBattleRecord2.WoundedNumber));
											stringBuilder2.AppendLine(textObject5.ToString());
										}
									}
								}
							}
							num += BattleRecordHelper.CalculateTotalRemitFromBattleRecord(playerBattleRecord.IsFirstKill, playerBattleRecord.PlayerKillRecord);
							stringBuilder.Append(stringBuilder2);
							stringBuilder.AppendLine();
						}
					}
					TextObject textObject7 = new TextObject("{=tkyyyy67}共计战功{BATTLE_MERIT}点。", null);
					textObject7.SetTextVariable("BATTLE_MERIT", "<img src=\"OfficialPosition\\icon_merit\" extend=\"6\">" + OfficialPositionUtilities.NumToChinese(num));
					stringBuilder.AppendLine(textObject7.ToString());
					stringBuilder.Append("\n\n\n\n");
					result = stringBuilder.ToString();
				}
			}
			return result;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00067D1C File Offset: 0x00065F1C
		public static int CalculateTotalRemitFromBattleRecord(bool playerFirstKill, List<TroopRosterElementForPlayerBattleRecord> battleRecords)
		{
			int num = 0;
			if (playerFirstKill)
			{
				num = 80;
			}
			bool flag = battleRecords == null || battleRecords.Count <= 0;
			int result;
			if (flag)
			{
				result = num;
			}
			else
			{
				foreach (TroopRosterElementForPlayerBattleRecord troopRosterElementForPlayerBattleRecord in battleRecords)
				{
					bool flag2 = TKCampaign.Current.OfficialPositionSystem.BattleRecordToRemitDict.ContainsKey((BattleRemitType)troopRosterElementForPlayerBattleRecord.Character.Tier);
					if (flag2)
					{
						num += TKCampaign.Current.OfficialPositionSystem.BattleRecordToRemitDict[(BattleRemitType)troopRosterElementForPlayerBattleRecord.Character.Tier] * troopRosterElementForPlayerBattleRecord.KilledNumber + TKCampaign.Current.OfficialPositionSystem.BattleRecordToRemitDict[(BattleRemitType)troopRosterElementForPlayerBattleRecord.Character.Tier] * troopRosterElementForPlayerBattleRecord.WoundedNumber;
					}
					else
					{
						bool isHero = troopRosterElementForPlayerBattleRecord.Character.IsHero;
						if (isHero)
						{
							num += TKCampaign.Current.OfficialPositionSystem.BattleRecordToRemitDict[BattleRemitType.General];
						}
						else
						{
							TKLog.Instance.Debug(string.Format("戰後功勛核計，無法獲取功勛值：【{0}】", troopRosterElementForPlayerBattleRecord.Character.Name));
						}
					}
				}
				result = num;
			}
			return result;
		}
	}
}
