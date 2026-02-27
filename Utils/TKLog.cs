using System;
using System.Collections.Generic;
using Serilog;
using Serilog.Core;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x02000010 RID: 16
	public static class TKLog
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000AC08 File Offset: 0x00008E08
		public static ILogger Instance
		{
			get
			{
				return TKLog.GetLogger("log");
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000AC14 File Offset: 0x00008E14
		public static ILogger Official
		{
			get
			{
				return TKLog.GetLogger("官職系統");
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000AC20 File Offset: 0x00008E20
		public static ILogger Companion
		{
			get
			{
				return TKLog.GetLogger("親隨系統");
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000AC2C File Offset: 0x00008E2C
		public static ILogger Speciality
		{
			get
			{
				return TKLog.GetLogger("特性系統");
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000067 RID: 103 RVA: 0x0000AC38 File Offset: 0x00008E38
		public static ILogger Quest
		{
			get
			{
				return TKLog.GetLogger("任务系統");
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000AC44 File Offset: 0x00008E44
		public static ILogger HeroJoin
		{
			get
			{
				return TKLog.GetLogger("武将投奔");
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000AC50 File Offset: 0x00008E50
		public static ILogger GetLogger(string name = "log")
		{
			bool flag = !TKLog._loggers.ContainsKey(name);
			if (flag)
			{
				Logger value = new LoggerConfiguration().MinimumLevel.Verbose().Enrich.WithProperty("LogName", name, false).CreateLogger();
				TKLog._loggers.Add(name, value);
			}
			return TKLog._loggers[name];
		}

		// Token: 0x0400008A RID: 138
		private static Dictionary<string, ILogger> _loggers = new Dictionary<string, ILogger>();
	}
}
