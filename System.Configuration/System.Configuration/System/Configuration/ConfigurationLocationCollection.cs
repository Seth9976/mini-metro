using System;
using System.Collections;
using System.Reflection;

namespace System.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Configuration.ConfigurationLocationCollection" /> objects.</summary>
	// Token: 0x02000017 RID: 23
	[DefaultMember("Item")]
	public class ConfigurationLocationCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00004F5B File Offset: 0x0000315B
		internal ConfigurationLocationCollection()
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004F63 File Offset: 0x00003163
		internal void Add(ConfigurationLocation loc)
		{
			base.InnerList.Add(loc);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004F74 File Offset: 0x00003174
		internal ConfigurationLocation Find(string location)
		{
			foreach (object obj in base.InnerList)
			{
				ConfigurationLocation configurationLocation = (ConfigurationLocation)obj;
				if (string.Compare(configurationLocation.Path, location, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return configurationLocation;
				}
			}
			return null;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004FDC File Offset: 0x000031DC
		internal ConfigurationLocation FindBest(string location)
		{
			if (string.IsNullOrEmpty(location))
			{
				return null;
			}
			ConfigurationLocation configurationLocation = null;
			int length = location.Length;
			int num = 0;
			foreach (object obj in base.InnerList)
			{
				ConfigurationLocation configurationLocation2 = (ConfigurationLocation)obj;
				string path = configurationLocation2.Path;
				if (!string.IsNullOrEmpty(path))
				{
					int length2 = path.Length;
					if (location.StartsWith(path, StringComparison.OrdinalIgnoreCase))
					{
						if (length == length2)
						{
							return configurationLocation2;
						}
						if (length <= length2 || location[length2] == '/')
						{
							if (configurationLocation == null)
							{
								configurationLocation = configurationLocation2;
							}
							else if (num < length2)
							{
								configurationLocation = configurationLocation2;
								num = length2;
							}
						}
					}
				}
			}
			return configurationLocation;
		}
	}
}
