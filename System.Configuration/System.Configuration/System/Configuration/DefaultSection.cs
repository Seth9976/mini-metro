using System;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Represents a basic configuration-section handler that exposes the configuration section's XML for both read and write access.</summary>
	// Token: 0x0200002D RID: 45
	public sealed class DefaultSection : ConfigurationSection
	{
		// Token: 0x0600014E RID: 334 RVA: 0x0000637C File Offset: 0x0000457C
		protected internal override void DeserializeSection(XmlReader xmlReader)
		{
			if (base.RawXml == null)
			{
				base.RawXml = xmlReader.ReadOuterXml();
				return;
			}
			xmlReader.Skip();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00006399 File Offset: 0x00004599
		[MonoTODO]
		protected internal override bool IsModified()
		{
			return base.IsModified();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000063A1 File Offset: 0x000045A1
		[MonoTODO]
		protected internal override void Reset(ConfigurationElement parentSection)
		{
			base.Reset(parentSection);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000063AA File Offset: 0x000045AA
		[MonoTODO]
		protected internal override void ResetModified()
		{
			base.ResetModified();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000063B2 File Offset: 0x000045B2
		[MonoTODO]
		protected internal override string SerializeSection(ConfigurationElement parentSection, string name, ConfigurationSaveMode saveMode)
		{
			return base.SerializeSection(parentSection, name, saveMode);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000063BD File Offset: 0x000045BD
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return DefaultSection.properties;
			}
		}

		// Token: 0x040000A4 RID: 164
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
