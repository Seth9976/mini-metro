using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	/// <summary>Represents an attribute that specifies the derived types that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> can place in a serialized array.</summary>
	// Token: 0x0200014C RID: 332
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	public class XmlArrayItemAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> class.</summary>
		// Token: 0x06001073 RID: 4211 RVA: 0x00043937 File Offset: 0x00041B37
		public XmlArrayItemAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> class and specifies the name of the XML element generated in the XML document.</summary>
		/// <param name="elementName">The name of the XML element. </param>
		// Token: 0x06001074 RID: 4212 RVA: 0x0004AD31 File Offset: 0x00048F31
		public XmlArrayItemAttribute(string elementName)
		{
			this.elementName = elementName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> class and specifies the <see cref="T:System.Type" /> that can be inserted into the serialized array.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the object to serialize. </param>
		// Token: 0x06001075 RID: 4213 RVA: 0x0004AD40 File Offset: 0x00048F40
		public XmlArrayItemAttribute(Type type)
		{
			this.type = type;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> class and specifies the name of the XML element generated in the XML document and the <see cref="T:System.Type" /> that can be inserted into the generated XML document.</summary>
		/// <param name="elementName">The name of the XML element. </param>
		/// <param name="type">The <see cref="T:System.Type" /> of the object to serialize. </param>
		// Token: 0x06001076 RID: 4214 RVA: 0x0004AD4F File Offset: 0x00048F4F
		public XmlArrayItemAttribute(string elementName, Type type)
		{
			this.elementName = elementName;
			this.type = type;
		}

		/// <summary>Gets or sets the type allowed in an array.</summary>
		/// <returns>A <see cref="T:System.Type" /> that is allowed in the array.</returns>
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0004AD65 File Offset: 0x00048F65
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x0004AD6D File Offset: 0x00048F6D
		public Type Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		/// <summary>Gets or sets the name of the generated XML element.</summary>
		/// <returns>The name of the generated XML element. The default is the member identifier.</returns>
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x0004AD76 File Offset: 0x00048F76
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x0004AD8C File Offset: 0x00048F8C
		public string ElementName
		{
			get
			{
				if (this.elementName != null)
				{
					return this.elementName;
				}
				return string.Empty;
			}
			set
			{
				this.elementName = value;
			}
		}

		/// <summary>Gets or sets the namespace of the generated XML element.</summary>
		/// <returns>The namespace of the generated XML element.</returns>
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x0004AD95 File Offset: 0x00048F95
		// (set) Token: 0x0600107C RID: 4220 RVA: 0x0004AD9D File Offset: 0x00048F9D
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

		/// <summary>Gets or sets the level in a hierarchy of XML elements that the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> affects.</summary>
		/// <returns>The zero-based index of a set of indexes in an array of arrays.</returns>
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x0004ADA6 File Offset: 0x00048FA6
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x0004ADAE File Offset: 0x00048FAE
		public int NestingLevel
		{
			get
			{
				return this.nestingLevel;
			}
			set
			{
				this.nestingLevel = value;
			}
		}

		/// <summary>Gets or sets the XML data type of the generated XML element.</summary>
		/// <returns>An XML schema definition (XSD) data type, as defined by the World Wide Web Consortium (www.w3.org) document "XML Schema Part 2: DataTypes".</returns>
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x0004ADB7 File Offset: 0x00048FB7
		// (set) Token: 0x06001080 RID: 4224 RVA: 0x0004ADCD File Offset: 0x00048FCD
		public string DataType
		{
			get
			{
				if (this.dataType != null)
				{
					return this.dataType;
				}
				return string.Empty;
			}
			set
			{
				this.dataType = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must serialize a member as an empty XML tag with the xsi:nil attribute set to true.</summary>
		/// <returns>true if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates the xsi:nil attribute; otherwise, false, and no instance is generated. The default is true.</returns>
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x0004ADD6 File Offset: 0x00048FD6
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x0004ADDE File Offset: 0x00048FDE
		public bool IsNullable
		{
			get
			{
				return this.nullable;
			}
			set
			{
				this.nullable = value;
				this.nullableSpecified = true;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x0004ADEE File Offset: 0x00048FEE
		internal bool IsNullableSpecified
		{
			get
			{
				return this.nullableSpecified;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the name of the generated XML element is qualified.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaForm" /> values. The default is XmlSchemaForm.None.</returns>
		/// <exception cref="T:System.Exception">The <see cref="P:System.Xml.Serialization.XmlArrayItemAttribute.Form" /> property is set to XmlSchemaForm.Unqualified and a <see cref="P:System.Xml.Serialization.XmlArrayItemAttribute.Namespace" /> value is specified. </exception>
		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x0004ADF6 File Offset: 0x00048FF6
		// (set) Token: 0x06001085 RID: 4229 RVA: 0x0004ADFE File Offset: 0x00048FFE
		public XmlSchemaForm Form
		{
			get
			{
				return this.form;
			}
			set
			{
				this.form = value;
			}
		}

		// Token: 0x040006D9 RID: 1753
		private string elementName;

		// Token: 0x040006DA RID: 1754
		private Type type;

		// Token: 0x040006DB RID: 1755
		private string ns;

		// Token: 0x040006DC RID: 1756
		private string dataType;

		// Token: 0x040006DD RID: 1757
		private bool nullable;

		// Token: 0x040006DE RID: 1758
		private bool nullableSpecified;

		// Token: 0x040006DF RID: 1759
		private XmlSchemaForm form;

		// Token: 0x040006E0 RID: 1760
		private int nestingLevel;
	}
}
