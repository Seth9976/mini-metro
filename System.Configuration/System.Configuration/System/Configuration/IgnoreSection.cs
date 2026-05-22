using System;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Provides a wrapper type definition for configuration sections that are not handled by the <see cref="N:System.Configuration" /> types.</summary>
	// Token: 0x02000031 RID: 49
	public sealed class IgnoreSection : ConfigurationSection
	{
		// Token: 0x06000167 RID: 359 RVA: 0x00003728 File Offset: 0x00001928
		protected internal override bool IsModified()
		{
			return false;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000065A3 File Offset: 0x000047A3
		protected internal override void DeserializeSection(XmlReader xmlReader)
		{
			this.xml = xmlReader.ReadOuterXml();
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000063A1 File Offset: 0x000045A1
		[MonoTODO]
		protected internal override void Reset(ConfigurationElement parentSection)
		{
			base.Reset(parentSection);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000063AA File Offset: 0x000045AA
		[MonoTODO]
		protected internal override void ResetModified()
		{
			base.ResetModified();
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000065B1 File Offset: 0x000047B1
		protected internal override string SerializeSection(ConfigurationElement parentSection, string name, ConfigurationSaveMode saveMode)
		{
			return this.xml;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000065B9 File Offset: 0x000047B9
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IgnoreSection.properties;
			}
		}

		// Token: 0x040000AB RID: 171
		private string xml;

		// Token: 0x040000AC RID: 172
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
