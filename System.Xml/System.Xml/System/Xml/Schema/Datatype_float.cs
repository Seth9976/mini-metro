using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E3 RID: 483
	internal class Datatype_float : Datatype_anySimpleType
	{
		// Token: 0x06001827 RID: 6183 RVA: 0x0008847E File Offset: 0x0008667E
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlNumeric2Converter.Create(schemaType);
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001828 RID: 6184 RVA: 0x00088486 File Offset: 0x00086686
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.numeric2FacetsChecker;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x0008848D File Offset: 0x0008668D
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Float;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x00088491 File Offset: 0x00086691
		public override Type ValueType
		{
			get
			{
				return Datatype_float.atomicValueType;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x00088498 File Offset: 0x00086698
		internal override Type ListValueType
		{
			get
			{
				return Datatype_float.listValueType;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x0008849F File Offset: 0x0008669F
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x000884A8 File Offset: 0x000866A8
		internal override int Compare(object value1, object value2)
		{
			return ((float)value1).CompareTo(value2);
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x000884C4 File Offset: 0x000866C4
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.numeric2FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				float num;
				ex = XmlConvert.TryToSingle(s, out num);
				if (ex == null)
				{
					ex = DatatypeImplementation.numeric2FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009C0 RID: 2496
		private static readonly Type atomicValueType = typeof(float);

		// Token: 0x040009C1 RID: 2497
		private static readonly Type listValueType = typeof(float[]);
	}
}
