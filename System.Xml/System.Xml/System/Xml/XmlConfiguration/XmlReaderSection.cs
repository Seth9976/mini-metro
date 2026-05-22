using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Xml.XmlConfiguration
{
	/// <summary>Represents an XML reader section.</summary>
	// Token: 0x020001A9 RID: 425
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlReaderSection : ConfigurationSection
	{
		/// <summary>Gets or sets the string that represents the prohibit default resolver.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the prohibit default resolver.</returns>
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600167E RID: 5758 RVA: 0x00081C12 File Offset: 0x0007FE12
		[ConfigurationProperty("prohibitDefaultResolver", DefaultValue = "false")]
		public string ProhibitDefaultResolverString
		{
			get
			{
				return (string)base["prohibitDefaultResolver"];
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600167F RID: 5759 RVA: 0x00081C24 File Offset: 0x0007FE24
		private bool _ProhibitDefaultResolver
		{
			get
			{
				bool flag;
				XmlConvert.TryToBoolean(this.ProhibitDefaultResolverString, out flag);
				return flag;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001680 RID: 5760 RVA: 0x00081C40 File Offset: 0x0007FE40
		internal static bool ProhibitDefaultUrlResolver
		{
			get
			{
				XmlReaderSection xmlReaderSection = ConfigurationManager.GetSection(XmlConfigurationString.XmlReaderSectionPath) as XmlReaderSection;
				return xmlReaderSection != null && xmlReaderSection._ProhibitDefaultResolver;
			}
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x00081C68 File Offset: 0x0007FE68
		internal static XmlResolver CreateDefaultResolver()
		{
			if (XmlReaderSection.ProhibitDefaultUrlResolver)
			{
				return null;
			}
			return new XmlUrlResolver();
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001682 RID: 5762 RVA: 0x00081C78 File Offset: 0x0007FE78
		[ConfigurationProperty("CollapseWhiteSpaceIntoEmptyString", DefaultValue = "false")]
		public string CollapseWhiteSpaceIntoEmptyStringString
		{
			get
			{
				return (string)base["CollapseWhiteSpaceIntoEmptyString"];
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001683 RID: 5763 RVA: 0x00081C8C File Offset: 0x0007FE8C
		private bool _CollapseWhiteSpaceIntoEmptyString
		{
			get
			{
				bool flag;
				XmlConvert.TryToBoolean(this.CollapseWhiteSpaceIntoEmptyStringString, out flag);
				return flag;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x00081CA8 File Offset: 0x0007FEA8
		internal static bool CollapseWhiteSpaceIntoEmptyString
		{
			get
			{
				XmlReaderSection xmlReaderSection = ConfigurationManager.GetSection(XmlConfigurationString.XmlReaderSectionPath) as XmlReaderSection;
				return xmlReaderSection != null && xmlReaderSection._CollapseWhiteSpaceIntoEmptyString;
			}
		}
	}
}
