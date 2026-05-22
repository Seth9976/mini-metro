using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F8 RID: 504
	internal class Datatype_anyURI : Datatype_anySimpleType
	{
		// Token: 0x0600188D RID: 6285 RVA: 0x00088690 File Offset: 0x00086890
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x000883AC File Offset: 0x000865AC
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.stringFacetsChecker;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x00088B68 File Offset: 0x00086D68
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyUri;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001890 RID: 6288 RVA: 0x00088B6C File Offset: 0x00086D6C
		public override Type ValueType
		{
			get
			{
				return Datatype_anyURI.atomicValueType;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x00088B73 File Offset: 0x00086D73
		internal override Type ListValueType
		{
			get
			{
				return Datatype_anyURI.listValueType;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x00087D55 File Offset: 0x00085F55
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x00088B7A File Offset: 0x00086D7A
		internal override int Compare(object value1, object value2)
		{
			if (!((Uri)value1).Equals((Uri)value2))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00088B94 File Offset: 0x00086D94
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.stringFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				Uri uri;
				ex = XmlConvert.TryToUri(s, out uri);
				if (ex == null)
				{
					string originalString = uri.OriginalString;
					ex = ((StringFacetsChecker)DatatypeImplementation.stringFacetsChecker).CheckValueFacets(originalString, this, false);
					if (ex == null)
					{
						typedValue = uri;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009D0 RID: 2512
		private static readonly Type atomicValueType = typeof(Uri);

		// Token: 0x040009D1 RID: 2513
		private static readonly Type listValueType = typeof(Uri[]);
	}
}
