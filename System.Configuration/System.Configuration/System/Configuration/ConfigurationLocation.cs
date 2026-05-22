using System;
using System.IO;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Represents a location element within a configuration file.</summary>
	// Token: 0x02000016 RID: 22
	public class ConfigurationLocation
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00004DB8 File Offset: 0x00002FB8
		internal ConfigurationLocation(string path, string xmlContent, Configuration parent, bool allowOverride)
		{
			if (!string.IsNullOrEmpty(path))
			{
				char c = path[0];
				if (c <= '.')
				{
					if (c != ' ' && c != '.')
					{
						goto IL_003C;
					}
				}
				else if (c != '/' && c != '\\')
				{
					goto IL_003C;
				}
				throw new ConfigurationErrorsException("<location> path attribute must be a relative virtual path.  It cannot start with any of ' ' '.' '/' or '\\'.");
				IL_003C:
				path = path.TrimEnd(ConfigurationLocation.pathTrimChars);
			}
			this.path = path;
			this.xmlContent = xmlContent;
			this.parent = parent;
			this.allowOverride = allowOverride;
		}

		/// <summary>Gets the relative path to the resource whose configuration settings are represented by this <see cref="T:System.Configuration.ConfigurationLocation" /> object.</summary>
		/// <returns>The relative path to the resource whose configuration settings are represented by this <see cref="T:System.Configuration.ConfigurationLocation" />.</returns>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004E2B File Offset: 0x0000302B
		public string Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004E33 File Offset: 0x00003033
		internal bool AllowOverride
		{
			get
			{
				return this.allowOverride;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004E3B File Offset: 0x0000303B
		internal string XmlContent
		{
			get
			{
				return this.xmlContent;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00004E43 File Offset: 0x00003043
		internal Configuration OpenedConfiguration
		{
			get
			{
				return this.configuration;
			}
		}

		/// <summary>Creates an instance of a Configuration object.</summary>
		/// <returns>A Configuration object.</returns>
		// Token: 0x060000C8 RID: 200 RVA: 0x00004E4C File Offset: 0x0000304C
		public Configuration OpenConfiguration()
		{
			if (this.configuration == null)
			{
				if (!this.parentResolved)
				{
					Configuration parentWithFile = this.parent.GetParentWithFile();
					if (parentWithFile != null)
					{
						string configPathFromLocationSubPath = this.parent.ConfigHost.GetConfigPathFromLocationSubPath(this.parent.LocationConfigPath, this.path);
						this.parent = parentWithFile.FindLocationConfiguration(configPathFromLocationSubPath, this.parent);
					}
				}
				this.configuration = new Configuration(this.parent, this.path);
				using (XmlTextReader xmlTextReader = new ConfigXmlTextReader(new StringReader(this.xmlContent), this.path))
				{
					this.configuration.ReadData(xmlTextReader, this.allowOverride);
				}
				this.xmlContent = null;
			}
			return this.configuration;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004F1C File Offset: 0x0000311C
		internal void SetParentConfiguration(Configuration parent)
		{
			if (this.parentResolved)
			{
				return;
			}
			this.parentResolved = true;
			this.parent = parent;
			if (this.configuration != null)
			{
				this.configuration.Parent = parent;
			}
		}

		// Token: 0x04000052 RID: 82
		private static readonly char[] pathTrimChars = new char[] { '/' };

		// Token: 0x04000053 RID: 83
		private string path;

		// Token: 0x04000054 RID: 84
		private Configuration configuration;

		// Token: 0x04000055 RID: 85
		private Configuration parent;

		// Token: 0x04000056 RID: 86
		private string xmlContent;

		// Token: 0x04000057 RID: 87
		private bool parentResolved;

		// Token: 0x04000058 RID: 88
		private bool allowOverride;
	}
}
