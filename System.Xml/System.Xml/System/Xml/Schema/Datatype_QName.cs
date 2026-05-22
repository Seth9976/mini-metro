using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F9 RID: 505
	internal class Datatype_QName : Datatype_anySimpleType
	{
		// Token: 0x06001899 RID: 6297 RVA: 0x00088690 File Offset: 0x00086890
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x00088C06 File Offset: 0x00086E06
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.qnameFacetsChecker;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x00088C0D File Offset: 0x00086E0D
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.QName;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x00027C45 File Offset: 0x00025E45
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.QName;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x00087D55 File Offset: 0x00085F55
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600189E RID: 6302 RVA: 0x00088C11 File Offset: 0x00086E11
		public override Type ValueType
		{
			get
			{
				return Datatype_QName.atomicValueType;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x00088C18 File Offset: 0x00086E18
		internal override Type ListValueType
		{
			get
			{
				return Datatype_QName.listValueType;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x00088C20 File Offset: 0x00086E20
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			if (s == null || s.Length == 0)
			{
				return new XmlSchemaException("The attribute value cannot be empty.", string.Empty);
			}
			Exception ex = DatatypeImplementation.qnameFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				XmlQualifiedName xmlQualifiedName = null;
				try
				{
					string text;
					xmlQualifiedName = XmlQualifiedName.Parse(s, nsmgr, out text);
				}
				catch (ArgumentException ex)
				{
					return ex;
				}
				catch (XmlException ex)
				{
					return ex;
				}
				ex = DatatypeImplementation.qnameFacetsChecker.CheckValueFacets(xmlQualifiedName, this);
				if (ex == null)
				{
					typedValue = xmlQualifiedName;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x040009D2 RID: 2514
		private static readonly Type atomicValueType = typeof(XmlQualifiedName);

		// Token: 0x040009D3 RID: 2515
		private static readonly Type listValueType = typeof(XmlQualifiedName[]);
	}
}
