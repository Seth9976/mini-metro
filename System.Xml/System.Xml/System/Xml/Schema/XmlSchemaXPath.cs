using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) selector element.</summary>
	// Token: 0x02000287 RID: 647
	public class XmlSchemaXPath : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the attribute for the XPath expression.</summary>
		/// <returns>The string attribute value for the XPath expression.</returns>
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x000A69DA File Offset: 0x000A4BDA
		// (set) Token: 0x06001DE2 RID: 7650 RVA: 0x000A69E2 File Offset: 0x000A4BE2
		[XmlAttribute("xpath")]
		[DefaultValue("")]
		public string XPath
		{
			get
			{
				return this.xpath;
			}
			set
			{
				this.xpath = value;
			}
		}

		// Token: 0x04000D16 RID: 3350
		private string xpath;
	}
}
