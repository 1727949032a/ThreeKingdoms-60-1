using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x02000012 RID: 18
	public static class TKNameHelper
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000AEAC File Offset: 0x000090AC
		public static string GetSurname(string name)
		{
			bool flag = string.IsNullOrEmpty(name);
			if (flag)
			{
				throw new ArgumentException("Name cannot be null or empty.");
			}
			foreach (string text in TKNameHelper.ThreeKingdomsSurnames)
			{
				bool flag2 = name.StartsWith(text);
				if (flag2)
				{
					return text;
				}
			}
			return name.Substring(0, 1);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000AF34 File Offset: 0x00009134
		public static string GetSurname(Hero npc)
		{
			bool flag = npc == null;
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				result = TKNameHelper.GetSurname(npc.Name.ToString());
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000AF68 File Offset: 0x00009168
		[return: TupleElementNames(new string[]
		{
			"FullName",
			"FirstName"
		})]
		public static ValueTuple<string, string> GenerateName(bool isFemale)
		{
			Random random = new Random();
			string str = TKNameHelper.Surnames[random.Next(TKNameHelper.Surnames.Count)];
			string text = isFemale ? TKNameHelper.FemaleNames[random.Next(TKNameHelper.FemaleNames.Count)] : TKNameHelper.MaleNames[random.Next(TKNameHelper.MaleNames.Count)];
			return new ValueTuple<string, string>(str + text, text);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000AFE4 File Offset: 0x000091E4
		public static string GenerateName(Hero father, Hero hero)
		{
			bool flag = father != null;
			string result;
			if (flag)
			{
				string surname = TKNameHelper.GetSurname(father);
				string str = hero.IsFemale ? TKNameHelper.FemaleNames[MBRandom.RandomInt(TKNameHelper.FemaleNames.Count)] : TKNameHelper.MaleNames[MBRandom.RandomInt(TKNameHelper.MaleNames.Count)];
				result = surname + str;
			}
			else
			{
				result = hero.Name.ToString();
			}
			return result;
		}

		// Token: 0x0400008C RID: 140
		private static readonly List<string> ThreeKingdomsSurnames = new List<string>
		{
			"胡母",
			"仲长",
			"第五",
			"公仇",
			"太史",
			"司马",
			"公绪",
			"公孙",
			"毌丘",
			"夏侯",
			"令狐",
			"濮阳",
			"东里",
			"北宫",
			"上官",
			"诸葛",
			"淳于",
			"鲜于",
			"钟离",
			"成公",
			"秃发",
			"皇甫",
			"士孙",
			"呼延",
			"綦毋",
			"申屠",
			"高堂",
			"邯郸",
			"周生",
			"拓跋",
			"侯史",
			"堂溪",
			"陶丘",
			"宇文",
			"慕容",
			"公沙"
		};

		// Token: 0x0400008D RID: 141
		private static readonly List<string> MaleNames = new List<string>
		{
			"虎",
			"龙",
			"超",
			"威",
			"杰",
			"哲",
			"勇",
			"策",
			"睿",
			"方",
			"玄",
			"平",
			"忠",
			"豪",
			"武",
			"刚",
			"凌",
			"峰",
			"轩",
			"昭",
			"泰",
			"炎",
			"昊",
			"岳",
			"志",
			"成",
			"康",
			"义",
			"桓",
			"朗",
			"昌",
			"铭",
			"庆",
			"德",
			"辉",
			"毅",
			"然",
			"诚",
			"锐",
			"罡",
			"海",
			"涛",
			"阳",
			"宇",
			"江",
			"景",
			"岳",
			"翔",
			"鼎",
			"恒",
			"震",
			"磊",
			"森",
			"瑜",
			"卓",
			"晋",
			"琪",
			"曦",
			"韬",
			"霄"
		};

		// Token: 0x0400008E RID: 142
		private static readonly List<string> FemaleNames = new List<string>
		{
			"瑾",
			"兰",
			"雯",
			"茜",
			"霖",
			"若",
			"青",
			"绮",
			"香",
			"莲",
			"玉",
			"盈",
			"莹",
			"霞",
			"露",
			"凤",
			"妍",
			"婉",
			"柔",
			"芳",
			"梅",
			"雪",
			"芸",
			"蕊",
			"卿",
			"筠",
			"凝",
			"颖",
			"琳",
			"静",
			"嫣",
			"舒",
			"楚",
			"岚",
			"芷",
			"沁",
			"苓",
			"丹",
			"曼",
			"晴",
			"桃",
			"慧",
			"欣",
			"娟",
			"琴",
			"璇",
			"璐",
			"瑶",
			"筱",
			"馨",
			"霜",
			"薇",
			"娴",
			"露",
			"荷",
			"晴",
			"瑞",
			"湘",
			"虹",
			"娜"
		};

		// Token: 0x0400008F RID: 143
		private static readonly List<string> Surnames = new List<string>
		{
			"刘",
			"曹",
			"孙",
			"张",
			"赵",
			"诸葛",
			"司马",
			"夏侯",
			"关",
			"马",
			"黄",
			"周",
			"吕",
			"袁",
			"魏",
			"徐",
			"蒋",
			"潘",
			"华",
			"贾",
			"丁",
			"邓",
			"韩",
			"钟",
			"孟",
			"程",
			"阎",
			"文",
			"霍",
			"孔",
			"秦",
			"朱",
			"常",
			"傅",
			"乐",
			"冷",
			"裴",
			"薛",
			"庞",
			"尹"
		};
	}
}
