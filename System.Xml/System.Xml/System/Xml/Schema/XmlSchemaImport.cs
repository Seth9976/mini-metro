using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the import element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is used to import schema components from other schemas.</summary>
	// Token: 0x0200028B RID: 651
	public class XmlSchemaImport : XmlSchemaExternal
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaImport" /> class.</summary>
		// Token: 0x06001DE9 RID: 7657 RVA: 0x000A6A27 File Offset: 0x000A4C27
		public XmlSchemaImport()
		{
			base.Compositor = Compositor.Import;
		}

		/// <summary>Gets or sets the target namespace for the imported schema as a Uniform Resource Identifier (URI) reference.</summary>
		/// <returns>The target namespace for the imported schema as a URI reference.Optional.</returns>
		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001DEA RID: 7658 RVA: 0x000A6A36 File Offset: 0x000A4C36
		// (set) Token: 0x06001DEB RID: 7659 RVA: 0x000A6A3E File Offset: 0x000A4C3E
		[XmlAttribute("namespace", DataType = "anyURI")]
		public string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
			}
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x000A6A47 File Offset: 0x000A4C47
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.annotation = annotation;
		}

		// Token: 0x04000D18 RID: 3352
		private string ns;

		// Token: 0x04000D19 RID: 3353
		private XmlSchemaAnnotation annotation;
	}
}
