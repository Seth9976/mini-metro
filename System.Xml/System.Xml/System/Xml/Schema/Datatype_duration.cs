using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E6 RID: 486
	internal class Datatype_duration : Datatype_anySimpleType
	{
		// Token: 0x06001848 RID: 6216 RVA: 0x00088690 File Offset: 0x00086890
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001849 RID: 6217 RVA: 0x00088698 File Offset: 0x00086898
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.durationFacetsChecker;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x000266CB File Offset: 0x000248CB
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Duration;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x0008869F File Offset: 0x0008689F
		public override Type ValueType
		{
			get
			{
				return Datatype_duration.atomicValueType;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x000886A6 File Offset: 0x000868A6
		internal override Type ListValueType
		{
			get
			{
				return Datatype_duration.listValueType;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600184D RID: 6221 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x0008849F File Offset: 0x0008669F
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x000886B0 File Offset: 0x000868B0
		internal override int Compare(object value1, object value2)
		{
			return ((TimeSpan)value1).CompareTo(value2);
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x000886CC File Offset: 0x000868CC
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			if (s == null || s.Length == 0)
			{
				return new XmlSchemaException("The attribute value cannot be empty.", string.Empty);
			}
			Exception ex = DatatypeImplementation.durationFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				TimeSpan timeSpan;
				ex = XmlConvert.TryToTimeSpan(s, out timeSpan);
				if (ex == null)
				{
					ex = DatatypeImplementation.durationFacetsChecker.CheckValueFacets(timeSpan, this);
					if (ex == null)
					{
						typedValue = timeSpan;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009C7 RID: 2503
		private static readonly Type atomicValueType = typeof(TimeSpan);

		// Token: 0x040009C8 RID: 2504
		private static readonly Type listValueType = typeof(TimeSpan[]);
	}
}
