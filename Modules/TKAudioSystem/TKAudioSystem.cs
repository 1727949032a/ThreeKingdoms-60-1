using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using YiGu.ThreeKingdoms.Modules.TKAudioSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKAudioSystem
{
	// Token: 0x0200007F RID: 127
	public static class TKAudioSystem
	{
		// Token: 0x060002B9 RID: 697 RVA: 0x00029043 File Offset: 0x00027243
		static TKAudioSystem()
		{
			TKAudioSystem.LoadMusicData();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00029060 File Offset: 0x00027260
		public static void LoadMusicData()
		{
			TKAudioSystem._musicOverrides.Clear();
			TKAudioSystem._musicCampaign.Clear();
			string musicPath = PathHelper.GetMusicPath("music_data.xml");
			bool flag = !File.Exists(musicPath);
			if (!flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(File.ReadAllText(musicPath));
				foreach (object obj in xmlDocument.SelectSingleNode("MusicData/Overrides").ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag2 = xmlNode.Name != "Override";
					if (!flag2)
					{
						bool flag3 = xmlNode.Attributes["sourceId"] != null && xmlNode.Attributes["targetId"] != null;
						if (flag3)
						{
							int num;
							int num2;
							bool flag4 = int.TryParse(xmlNode.Attributes["sourceId"].Value, out num) && int.TryParse(xmlNode.Attributes["targetId"].Value, out num2);
							if (flag4)
							{
								TKAudioSystem._musicOverrides.Add(new TKMusicOverride
								{
									SourceId = num,
									TargetId = num2
								});
								TKLog.Instance.Debug(string.Format("LoadMusicData Override: {0},{1}", num, num2));
							}
						}
					}
				}
				foreach (object obj2 in xmlDocument.SelectSingleNode("MusicData/Campaigns").ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					bool flag5 = xmlNode2.Name != "Campaign";
					if (!flag5)
					{
						bool flag6 = xmlNode2.Attributes["musicId"] != null;
						if (flag6)
						{
							int num3;
							bool flag7 = int.TryParse(xmlNode2.Attributes["musicId"].Value, out num3);
							if (flag7)
							{
								bool flag8 = false;
								bool flag9 = false;
								string text = null;
								bool flag10 = xmlNode2.Attributes["isDark"] != null;
								if (flag10)
								{
									flag8 = (xmlNode2.Attributes["isDark"].Value == "true");
								}
								bool flag11 = xmlNode2.Attributes["isDramatic"] != null;
								if (flag11)
								{
									flag9 = (xmlNode2.Attributes["isDramatic"].Value == "true");
								}
								bool flag12 = xmlNode2.Attributes["cultureId"] != null;
								if (flag12)
								{
									text = xmlNode2.Attributes["cultureId"].Value;
								}
								TKAudioSystem._musicCampaign.Add(new TKMusicCampaign
								{
									MusicId = num3,
									IsDark = flag8,
									IsDramatic = flag9,
									CultureId = text
								});
								TKLog.Instance.Debug(string.Format("LoadMusicData Campaign: {0},{1},{2},{3}", new object[]
								{
									num3,
									flag8,
									flag9,
									text
								}));
							}
						}
					}
				}
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000293EC File Offset: 0x000275EC
		public static int GetMusicOverride(int id)
		{
			TKMusicOverride tkmusicOverride = TKAudioSystem._musicOverrides.FirstOrDefault((TKMusicOverride x) => x.SourceId == id);
			bool flag = tkmusicOverride != null;
			int result;
			if (flag)
			{
				result = tkmusicOverride.TargetId;
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00029434 File Offset: 0x00027634
		public static int GetMusicCampaignWithCulture(string cultureId, bool dramatic = false)
		{
			TKMusicCampaign tkmusicCampaign = TKAudioSystem._musicCampaign.FirstOrDefault((TKMusicCampaign x) => x.CultureId == cultureId);
			bool flag = tkmusicCampaign != null;
			int result;
			if (flag)
			{
				result = tkmusicCampaign.MusicId;
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0002947C File Offset: 0x0002767C
		public static int GetMusicCampaignDark()
		{
			TKMusicCampaign tkmusicCampaign = TKAudioSystem._musicCampaign.FirstOrDefault((TKMusicCampaign x) => x.IsDark);
			bool flag = tkmusicCampaign != null;
			int result;
			if (flag)
			{
				result = tkmusicCampaign.MusicId;
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x04000143 RID: 323
		private static List<TKMusicOverride> _musicOverrides = new List<TKMusicOverride>();

		// Token: 0x04000144 RID: 324
		private static List<TKMusicCampaign> _musicCampaign = new List<TKMusicCampaign>();
	}
}
