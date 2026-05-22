using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E4 RID: 484
	internal class Datatype_double : Datatype_anySimpleType
	{
		// Token: 0x06001832 RID: 6194 RVA: 0x0008847E File Offset: 0x0008667E
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlNumeric2Converter.Create(schemaType);
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x00088486 File Offset: 0x00086686
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.numeric2FacetsChecker;
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x0008852E File Offset: 0x0008672E
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Double;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x00088532 File Offset: 0x00086732
		public override Type ValueType
		{
			get
			{
				return Datatype_double.atomicValueType;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x00088539 File Offset: 0x00086739
		internal override Type ListValueType
		{
			get
			{
				return Datatype_double.listValueType;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x0008849F File Offset: 0x0008669F
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x00088540 File Offset: 0x00086740
		internal override int Compare(object value1, object value2)
		{
			return ((double)value1).CompareTo(value2);
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x0008855C File Offset: 0x0008675C
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.numeric2FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				double num;
				ex = XmlConvert.TryToDouble(s, out num);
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

		// Token: 0x040009C2 RID: 2498
		private static readonly Type atomicValueType = typeof(double);

		// Token: 0x040009C3 RID: 2499
		private static readonly Type listValueType = typeof(double[]);
	}
}
