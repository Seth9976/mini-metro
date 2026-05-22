using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the list element from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to define a simpleType element as a list of values of a specified data type.</summary>
	// Token: 0x020002A3 RID: 675
	public class XmlSchemaSimpleTypeList : XmlSchemaSimpleTypeContent
	{
		/// <summary>Gets or sets the name of a built-in data type or simpleType element defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The type name of the simple type list.</returns>
		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001EBC RID: 7868 RVA: 0x000A94C0 File Offset: 0x000A76C0
		// (set) Token: 0x06001EBD RID: 7869 RVA: 0x000A94C8 File Offset: 0x000A76C8
		[XmlAttribute("itemType")]
		public XmlQualifiedName ItemTypeName
		{
			get
			{
				return this.itemTypeName;
			}
			set
			{
				this.itemTypeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets or sets the simpleType element that is derived from the type specified by the base value.</summary>
		/// <returns>The item type for the simple type element.</returns>
		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001EBE RID: 7870 RVA: 0x000A94E1 File Offset: 0x000A76E1
		// (set) Token: 0x06001EBF RID: 7871 RVA: 0x000A94E9 File Offset: 0x000A76E9
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaSimpleType ItemType
		{
			get
			{
				return this.itemType;
			}
			set
			{
				this.itemType = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> representing the type of the simpleType element based on the <see cref="P:System.Xml.Schema.XmlSchemaSimpleTypeList.ItemType" /> and <see cref="P:System.Xml.Schema.XmlSchemaSimpleTypeList.ItemTypeName" /> values of the simple type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> representing the type of the simpleType element.</returns>
		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x000A94F2 File Offset: 0x000A76F2
		// (set) Token: 0x06001EC1 RID: 7873 RVA: 0x000A94FA File Offset: 0x000A76FA
		[XmlIgnore]
		public XmlSchemaSimpleType BaseItemType
		{
			get
			{
				return this.baseItemType;
			}
			set
			{
				this.baseItemType = value;
			}
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x000A9503 File Offset: 0x000A7703
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaSimpleTypeList xmlSchemaSimpleTypeList = (XmlSchemaSimpleTypeList)base.MemberwiseClone();
			xmlSchemaSimpleTypeList.ItemTypeName = this.itemTypeName.Clone();
			return xmlSchemaSimpleTypeList;
		}

		// Token: 0x04000D6A RID: 3434
		private XmlQualifiedName itemTypeName = XmlQualifiedName.Empty;

		// Token: 0x04000D6B RID: 3435
		private XmlSchemaSimpleType itemType;

		// Token: 0x04000D6C RID: 3436
		private XmlSchemaSimpleType baseItemType;
	}
}
