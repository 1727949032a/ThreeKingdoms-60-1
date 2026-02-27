using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Serilog.Core;
using Serilog.Events;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x02000011 RID: 17
	public class CallerInfoEnricher : ILogEventEnricher
	{
		// Token: 0x0600006B RID: 107 RVA: 0x0000ACC0 File Offset: 0x00008EC0
		public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
		{
			StackFrame stackFrame = null;
			for (int i = 3; i < new StackTrace().FrameCount; i++)
			{
				StackFrame stackFrame2 = new StackFrame(i, true);
				MethodBase method = stackFrame2.GetMethod();
				bool flag = method != null;
				if (flag)
				{
					Type declaringType = method.DeclaringType;
					string text = ((declaringType != null) ? declaringType.FullName : null) ?? string.Empty;
					string name = method.Name;
					bool flag2 = false;
					foreach (string value in this.skipWords)
					{
						bool flag3 = !text.ToLower().Contains(value) && !name.ToLower().Contains(value);
						if (flag3)
						{
							stackFrame = stackFrame2;
							flag2 = true;
							break;
						}
					}
					bool flag4 = flag2;
					if (flag4)
					{
						break;
					}
				}
			}
			bool flag5 = stackFrame == null;
			if (!flag5)
			{
				MethodBase method2 = stackFrame.GetMethod();
				LogEventProperty[] array2 = new LogEventProperty[4];
				int num = 0;
				string text2 = "Class";
				Type declaringType2 = method2.DeclaringType;
				array2[num] = propertyFactory.CreateProperty(text2, ((declaringType2 != null) ? declaringType2.FullName : null) ?? "", false);
				array2[1] = propertyFactory.CreateProperty("Method", method2.Name, false);
				array2[2] = propertyFactory.CreateProperty("File", Path.GetFileName(stackFrame.GetFileName()), false);
				array2[3] = propertyFactory.CreateProperty("Line", stackFrame.GetFileLineNumber(), false);
				LogEventProperty[] array3 = array2;
				foreach (LogEventProperty logEventProperty in array3)
				{
					logEvent.AddPropertyIfAbsent(logEventProperty);
				}
			}
		}

		// Token: 0x0400008B RID: 139
		private readonly string[] skipWords = new string[]
		{
			"log",
			"debug",
			"postfix",
			"prefix",
			"harmony",
			"error"
		};
	}
}
