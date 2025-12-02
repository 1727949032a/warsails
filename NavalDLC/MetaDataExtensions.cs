using System;
using TaleWorlds.SaveSystem;

namespace NavalDLC
{
	// Token: 0x02000016 RID: 22
	public static class MetaDataExtensions
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x000067D4 File Offset: 0x000049D4
		public static bool HasNavalDLC(this MetaData metaData)
		{
			bool result = false;
			string text;
			if (metaData != null && metaData.TryGetValue("Modules", ref text))
			{
				string[] array = text.Split(new char[]
				{
					';'
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (string.Equals(array[i], "NavalDLC", StringComparison.OrdinalIgnoreCase))
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}
	}
}
