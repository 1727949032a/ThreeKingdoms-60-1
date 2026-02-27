using System;
using TaleWorlds.ModuleManager;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x0200000D RID: 13
	public class PathHelper
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000A1B0 File Offset: 0x000083B0
		public static string ModulePath
		{
			get
			{
				return PathHelper.GetModuleFullPath();
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000A1B8 File Offset: 0x000083B8
		public static string GetModuleFullPath()
		{
			return ModuleHelper.GetModuleFullPath(PathHelper.ModuleName);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000A1D4 File Offset: 0x000083D4
		public static string GetModuleDataPath()
		{
			return PathHelper.ModulePath + "ModuleData/";
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000A1F8 File Offset: 0x000083F8
		public static string GetModuleDataPath(string name)
		{
			return PathHelper.GetModuleDataPath() + name;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000A218 File Offset: 0x00008418
		public static string GetCodeDataPath()
		{
			return PathHelper.ModulePath + "ModuleData/_CodeData/";
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000A23C File Offset: 0x0000843C
		public static string GetCodeDataPath(string name)
		{
			return PathHelper.GetCodeDataPath() + name;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000A25C File Offset: 0x0000845C
		public static string GetCodeDataXmlPath(string name)
		{
			return PathHelper.GetCodeDataPath() + name + ".xml";
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000A280 File Offset: 0x00008480
		public static string GetCodeDataCsvPath()
		{
			return PathHelper.GetCodeDataPath() + "CSV/";
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000A2A4 File Offset: 0x000084A4
		public static string GetCodeDataCsvPath(string moduleName, string name)
		{
			return string.Concat(new string[]
			{
				PathHelper.GetCodeDataCsvPath(),
				moduleName,
				"/",
				name,
				".csv"
			});
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000A2E4 File Offset: 0x000084E4
		public static string GetMusicPath()
		{
			return PathHelper.ModulePath + "Music/";
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000A308 File Offset: 0x00008508
		public static string GetMusicPath(string name)
		{
			return PathHelper.GetMusicPath() + name;
		}

		// Token: 0x04000089 RID: 137
		public static readonly string ModuleName = "YiGuThreeKingdoms";
	}
}
