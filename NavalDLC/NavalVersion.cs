using System;
using System.Xml;
using TaleWorlds.Library;

namespace NavalDLC
{
	// Token: 0x02000021 RID: 33
	public class NavalVersion
	{
		// Token: 0x0600015F RID: 351 RVA: 0x00008528 File Offset: 0x00006728
		public static string GetApplicationVersionBuildNumber()
		{
			string text = "__MODULE_NAME__NavalDLC__MODULE_NAME__/Parameters/Version.xml";
			XmlDocument xmlDocument = new XmlDocument();
			string fileContent = VirtualFolders.GetFileContent(text, typeof(VirtualFolders));
			if (fileContent == "")
			{
				return "";
			}
			xmlDocument.LoadXml(fileContent);
			return xmlDocument.ChildNodes[0].ChildNodes[0].Attributes["Value"].InnerText;
		}
	}
}
