using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Class for the identity constraints: key, keyref, and unique elements.</summary>
	// Token: 0x02000286 RID: 646
	public class XmlSchemaIdentityConstraint : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the identity constraint.</summary>
		/// <returns>The name of the identity constraint.</returns>
		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x000A695F File Offset: 0x000A4B5F
		// (set) Token: 0x06001DD6 RID: 7638 RVA: 0x000A6967 File Offset: 0x000A4B67
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets the XPath expression selector element.</summary>
		/// <returns>The XPath expression selector element.</returns>
		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x000A6970 File Offset: 0x000A4B70
		// (set) Token: 0x06001DD8 RID: 7640 RVA: 0x000A6978 File Offset: 0x000A4B78
		[XmlElement("selector", typeof(XmlSchemaXPath))]
		public XmlSchemaXPath Selector
		{
			get
			{
				return this.selector;
			}
			set
			{
				this.selector = value;
			}
		}

		/// <summary>Gets the collection of fields that apply as children for the XML Path Language (XPath) expression selector.</summary>
		/// <returns>The collection of fields.</returns>
		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x000A6981 File Offset: 0x000A4B81
		[XmlElement("field", typeof(XmlSchemaXPath))]
		public XmlSchemaObjectCollection Fields
		{
			get
			{
				return this.fields;
			}
		}

		/// <summary>Gets the qualified name of the identity constraint, which holds the post-compilation value of the QualifiedName property.</summary>
		/// <returns>The post-compilation value of the QualifiedName property.</returns>
		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x000A6989 File Offset: 0x000A4B89
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qualifiedName;
			}
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x000A6991 File Offset: 0x000A4B91
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qualifiedName = value;
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001DDC RID: 7644 RVA: 0x000A699A File Offset: 0x000A4B9A
		// (set) Token: 0x06001DDD RID: 7645 RVA: 0x000A69A2 File Offset: 0x000A4BA2
		[XmlIgnore]
		internal CompiledIdentityConstraint CompiledConstraint
		{
			get
			{
				return this.compiledConstraint;
			}
			set
			{
				this.compiledConstraint = value;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001DDE RID: 7646 RVA: 0x000A69AB File Offset: 0x000A4BAB
		// (set) Token: 0x06001DDF RID: 7647 RVA: 0x000A69B3 File Offset: 0x000A4BB3
		[XmlIgnore]
		internal override string NameAttribute
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x04000D11 RID: 3345
		private string name;

		// Token: 0x04000D12 RID: 3346
		private XmlSchemaXPath selector;

		// Token: 0x04000D13 RID: 3347
		private XmlSchemaObjectCollection fields = new XmlSchemaObjectCollection();

		// Token: 0x04000D14 RID: 3348
		private XmlQualifiedName qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x04000D15 RID: 3349
		private CompiledIdentityConstraint compiledConstraint;
	}
}
