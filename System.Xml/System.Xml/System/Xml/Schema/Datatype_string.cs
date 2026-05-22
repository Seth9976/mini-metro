using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E1 RID: 481
	internal class Datatype_string : Datatype_anySimpleType
	{
		// Token: 0x06001814 RID: 6164 RVA: 0x000883A4 File Offset: 0x000865A4
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlStringConverter.Create(schemaType);
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x000883AC File Offset: 0x000865AC
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.stringFacetsChecker;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x00002E04 File Offset: 0x00001004
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.String;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x00004CFD File Offset: 0x00002EFD
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x00087D55 File Offset: 0x00085F55
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x000883B4 File Offset: 0x000865B4
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.stringFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ex = DatatypeImplementation.stringFacetsChecker.CheckValueFacets(s, this);
				if (ex == null)
				{
					typedValue = s;
					return null;
				}
			}
			return ex;
		}
	}
}
