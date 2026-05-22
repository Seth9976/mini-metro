using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the documentation element from XML Schema as specified by the World Wide Web Consortium (W3C). This class specifies information to be read or used by humans within an annotation.</summary>
	// Token: 0x0200026F RID: 623
	public class XmlSchemaDocumentation : XmlSchemaObject
	{
		/// <summary>Gets or sets the Uniform Resource Identifier (URI) source of the information.</summary>
		/// <returns>A URI reference. The default is String.Empty.Optional.</returns>
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000A5FD8 File Offset: 0x000A41D8
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x000A5FE0 File Offset: 0x000A41E0
		[XmlAttribute("source", DataType = "anyURI")]
		public string Source
		{
			get
			{
				return this.source;
			}
			set
			{
				this.source = value;
			}
		}

		/// <summary>Gets or sets the xml:lang attribute. This serves as an indicator of the language used in the contents.</summary>
		/// <returns>The xml:lang attribute.Optional.</returns>
		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x000A5FE9 File Offset: 0x000A41E9
		// (set) Token: 0x06001D4B RID: 7499 RVA: 0x000A5FF1 File Offset: 0x000A41F1
		[XmlAttribute("xml:lang")]
		public string Language
		{
			get
			{
				return this.language;
			}
			set
			{
				this.language = (string)XmlSchemaDocumentation.languageType.Datatype.ParseValue(value, null, null);
			}
		}

		/// <summary>Gets or sets an array of XmlNodes that represents the documentation child nodes.</summary>
		/// <returns>The array that represents the documentation child nodes.</returns>
		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x000A6010 File Offset: 0x000A4210
		// (set) Token: 0x06001D4D RID: 7501 RVA: 0x000A6018 File Offset: 0x000A4218
		[XmlAnyElement]
		[XmlText]
		public XmlNode[] Markup
		{
			get
			{
				return this.markup;
			}
			set
			{
				this.markup = value;
			}
		}

		// Token: 0x04000CCD RID: 3277
		private string source;

		// Token: 0x04000CCE RID: 3278
		private string language;

		// Token: 0x04000CCF RID: 3279
		private XmlNode[] markup;

		// Token: 0x04000CD0 RID: 3280
		private static XmlSchemaSimpleType languageType = DatatypeImplementation.GetSimpleTypeFromXsdType(new XmlQualifiedName("language", "http://www.w3.org/2001/XMLSchema"));
	}
}
