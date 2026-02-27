using System;
using System.IO;
using System.Xml;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x02000099 RID: 153
	public static class HelpTools
	{
		// Token: 0x06000375 RID: 885 RVA: 0x00039D8C File Offset: 0x00037F8C
		public static XmlDocument LoadXml(string xmlPath)
		{
			XmlDocument xmlDocument = new XmlDocument();
			StreamReader streamReader = new StreamReader(xmlPath);
			string xml = streamReader.ReadToEnd();
			xmlDocument.LoadXml(xml);
			streamReader.Close();
			return xmlDocument;
		}
	}
}
