using System;

namespace YiGu.ThreeKingdoms.Utils.Extensions
{
	// Token: 0x02000014 RID: 20
	public static class NumberExtensions
	{
		// Token: 0x0600007F RID: 127 RVA: 0x0000C140 File Offset: 0x0000A340
		public static string ToChinese(this int value)
		{
			string text = value.ToString();
			string[] array = new string[]
			{
				"零",
				"一",
				"二",
				"三",
				"四",
				"五",
				"六",
				"七",
				"八",
				"九"
			};
			string[] array2 = new string[]
			{
				"",
				"十",
				"百",
				"千"
			};
			string[] array3 = new string[]
			{
				"",
				"万",
				"亿",
				"万亿"
			};
			string text2 = "";
			int num = 0;
			int num2 = text.Length % 4;
			int num3 = (num2 > 0) ? (text.Length / 4 + 1) : (text.Length / 4);
			for (int i = num3; i > 0; i--)
			{
				int num4 = 4;
				bool flag = i == num3 && num2 != 0;
				if (flag)
				{
					num4 = num2;
				}
				string text3 = text.Substring(num, num4);
				int length = text3.Length;
				for (int j = 0; j < length; j++)
				{
					int num5 = Convert.ToInt32(text3.Substring(j, 1));
					bool flag2 = num5 != 0;
					if (flag2)
					{
						text2 += array[num5];
						text2 += array2[length - j - 1];
					}
					else
					{
						bool flag3 = !text2.EndsWith(array[0]) && j < length - 1;
						if (flag3)
						{
							text2 += array[num5];
						}
					}
				}
				num += num4;
				bool flag4 = i < num3;
				if (flag4)
				{
					bool flag5 = Convert.ToInt32(text3) != 0;
					if (flag5)
					{
						text2 += array3[i - 1];
					}
				}
				else
				{
					text2 += array3[i - 1];
				}
			}
			bool flag6 = text2.EndsWith(array[0]);
			if (flag6)
			{
				text2 = text2.Substring(0, text2.Length - 1);
			}
			return text2;
		}
	}
}
