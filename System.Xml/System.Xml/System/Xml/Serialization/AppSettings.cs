using System;
using System.Collections.Specialized;
using System.Configuration;

namespace System.Xml.Serialization
{
	// Token: 0x020000EA RID: 234
	internal static class AppSettings
	{
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00037E96 File Offset: 0x00036096
		internal static bool? UseLegacySerializerGeneration
		{
			get
			{
				AppSettings.EnsureSettingsLoaded();
				return AppSettings.useLegacySerializerGeneration;
			}
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00037EA4 File Offset: 0x000360A4
		private static void EnsureSettingsLoaded()
		{
			if (!AppSettings.settingsInitalized)
			{
				object obj = AppSettings.appSettingsLock;
				lock (obj)
				{
					if (!AppSettings.settingsInitalized)
					{
						NameValueCollection nameValueCollection = null;
						try
						{
							nameValueCollection = ConfigurationManager.AppSettings;
						}
						catch (ConfigurationErrorsException)
						{
						}
						finally
						{
							bool flag2;
							if (nameValueCollection == null || !bool.TryParse(nameValueCollection["System:Xml:Serialization:UseLegacySerializerGeneration"], out flag2))
							{
								AppSettings.useLegacySerializerGeneration = null;
							}
							else
							{
								AppSettings.useLegacySerializerGeneration = new bool?(flag2);
							}
							AppSettings.settingsInitalized = true;
						}
					}
				}
			}
		}

		// Token: 0x04000550 RID: 1360
		private const string UseLegacySerializerGenerationAppSettingsString = "System:Xml:Serialization:UseLegacySerializerGeneration";

		// Token: 0x04000551 RID: 1361
		private static bool? useLegacySerializerGeneration;

		// Token: 0x04000552 RID: 1362
		private static volatile bool settingsInitalized = false;

		// Token: 0x04000553 RID: 1363
		private static object appSettingsLock = new object();
	}
}
