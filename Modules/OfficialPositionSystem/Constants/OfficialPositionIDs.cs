using System;
using System.Collections.Generic;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants
{
	// Token: 0x020001A9 RID: 425
	public static class OfficialPositionIDs
	{
		// Token: 0x06000C47 RID: 3143 RVA: 0x0006F90C File Offset: 0x0006DB0C
		public static string GetRandomOfficialPositionId()
		{
			Random random = new Random();
			int num = random.Next(OfficialPositionIDs.Titles.Length);
			return OfficialPositionIDs.Titles[num];
		}

		// Token: 0x040005DA RID: 1498
		public const string BaiShen = "sg_op_baishen";

		// Token: 0x040005DB RID: 1499
		public const string BieBuSiMa = "sg_op_biebusima";

		// Token: 0x040005DC RID: 1500
		public const string WuGuanZhongLangJiang = "sg_op_wuguanzhonglangjiang";

		// Token: 0x040005DD RID: 1501
		public const string AnDongJiangJun = "sg_op_andongjiangjun";

		// Token: 0x040005DE RID: 1502
		public const string AnNanJiangJun = "sg_op_annanjiangjun";

		// Token: 0x040005DF RID: 1503
		public const string AnXiJiangJun = "sg_op_anxijiangjun";

		// Token: 0x040005E0 RID: 1504
		public const string AnBeiJiangJun = "sg_op_anbeijiangjun";

		// Token: 0x040005E1 RID: 1505
		public const string ZhenDongJiangJun = "sg_op_zhendongjiangjun";

		// Token: 0x040005E2 RID: 1506
		public const string ZhenNanJiangJun = "sg_op_zhennanjiangjun";

		// Token: 0x040005E3 RID: 1507
		public const string ZhenXiJiangJun = "sg_op_zhenxijiangjun";

		// Token: 0x040005E4 RID: 1508
		public const string ZhenBeiJiangJun = "sg_op_zhenbeijiangjun";

		// Token: 0x040005E5 RID: 1509
		public const string ZhengDongJiangJun = "sg_op_zhengdongjiangjun";

		// Token: 0x040005E6 RID: 1510
		public const string ZhengNanJiangJun = "sg_op_zhengnanjiangjun";

		// Token: 0x040005E7 RID: 1511
		public const string ZhengXiJiangJun = "sg_op_zhengxijiangjun";

		// Token: 0x040005E8 RID: 1512
		public const string ZhengBeiJiangJun = "sg_op_zhengbeijiangjun";

		// Token: 0x040005E9 RID: 1513
		public const string QianJiangJu = "sg_op_qianjiangjun";

		// Token: 0x040005EA RID: 1514
		public const string HouJiangJun = "sg_op_houjiangjun";

		// Token: 0x040005EB RID: 1515
		public const string ZuoJiangJun = "sg_op_zuojiangjun";

		// Token: 0x040005EC RID: 1516
		public const string YouJiangJun = "sg_op_youjiangjun";

		// Token: 0x040005ED RID: 1517
		public const string WeiJiangJun = "sg_op_weijiangjun";

		// Token: 0x040005EE RID: 1518
		public const string CheJiJiangJun = "sg_op_chejijiangjun";

		// Token: 0x040005EF RID: 1519
		public const string BiaoJiJiangJun = "sg_op_biaojijiangjun";

		// Token: 0x040005F0 RID: 1520
		public const string DaJiangJun = "sg_op_dajiangjun";

		// Token: 0x040005F1 RID: 1521
		public const string TaiShou = "sg_op_taishou";

		// Token: 0x040005F2 RID: 1522
		public const string ZhouMu = "sg_op_zhoumu";

		// Token: 0x040005F3 RID: 1523
		public const string DuDu = "sg_op_dudu";

		// Token: 0x040005F4 RID: 1524
		public const string TingHou = "sg_op_tinghou";

		// Token: 0x040005F5 RID: 1525
		public const string Hou = "sg_op_hou";

		// Token: 0x040005F6 RID: 1526
		public const string Gong = "sg_op_gong";

		// Token: 0x040005F7 RID: 1527
		public const string Wang = "sg_op_wang";

		// Token: 0x040005F8 RID: 1528
		public const string HuangDi = "sg_op_huangdi";

		// Token: 0x040005F9 RID: 1529
		public const int HuangDiLevel = 18;

		// Token: 0x040005FA RID: 1530
		private static readonly string[] Titles = new string[]
		{
			"sg_op_zhendongjiangjun",
			"sg_op_zhennanjiangjun",
			"sg_op_zhenxijiangjun",
			"sg_op_zhenbeijiangjun",
			"sg_op_zhengdongjiangjun",
			"sg_op_zhengnanjiangjun",
			"sg_op_zhengxijiangjun",
			"sg_op_zhengbeijiangjun",
			"sg_op_qianjiangjun",
			"sg_op_houjiangjun",
			"sg_op_zuojiangjun",
			"sg_op_youjiangjun",
			"sg_op_weijiangjun",
			"sg_op_chejijiangjun",
			"sg_op_biaojijiangjun",
			"sg_op_dajiangjun"
		};

		// Token: 0x040005FB RID: 1531
		public static readonly Dictionary<string, Tuple<string, string>> LordDict = new Dictionary<string, Tuple<string, string>>
		{
			{
				"lord_liuchong",
				Tuple.Create<string, string>("陈", "sg_op_wang")
			},
			{
				"lord_lvbu",
				Tuple.Create<string, string>("温", "sg_op_hou")
			},
			{
				"lord_gongsunzan",
				Tuple.Create<string, string>("易", "sg_op_hou")
			},
			{
				"lord_yuansu",
				Tuple.Create<string, string>("阳翟", "sg_op_hou")
			},
			{
				"lord_lijue",
				Tuple.Create<string, string>("池阳", "sg_op_hou")
			},
			{
				"lord_yuanshao",
				Tuple.Create<string, string>("邺阳", "sg_op_hou")
			},
			{
				"lord_zhangji",
				Tuple.Create<string, string>("平阳", "sg_op_hou")
			},
			{
				"lord_liubiao",
				Tuple.Create<string, string>("成武", "sg_op_hou")
			},
			{
				"lord_liuzhang",
				Tuple.Create<string, string>("阳城", "sg_op_hou")
			}
		};

		// Token: 0x040005FC RID: 1532
		public static readonly Dictionary<string, Tuple<string, string>> GeneralDict = new Dictionary<string, Tuple<string, string>>
		{
			{
				"lord_fanchou",
				Tuple.Create<string, string>("万年", "sg_op_hou")
			},
			{
				"lord_guosi",
				Tuple.Create<string, string>("美阳", "sg_op_hou")
			},
			{
				"lord_guanyu",
				Tuple.Create<string, string>("汉寿", "sg_op_tinghou")
			}
		};
	}
}
