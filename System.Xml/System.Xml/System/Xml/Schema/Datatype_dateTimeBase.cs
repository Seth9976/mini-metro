using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E9 RID: 489
	internal class Datatype_dateTimeBase : Datatype_anySimpleType
	{
		// Token: 0x06001859 RID: 6233 RVA: 0x0008884C File Offset: 0x00086A4C
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlDateTimeConverter.Create(schemaType);
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600185A RID: 6234 RVA: 0x00088854 File Offset: 0x00086A54
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.dateTimeFacetsChecker;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x0008885B File Offset: 0x00086A5B
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.DateTime;
			}
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0008885F File Offset: 0x00086A5F
		internal Datatype_dateTimeBase(XsdDateTimeFlags dateTimeFlags)
		{
			this.dateTimeFlags = dateTimeFlags;
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600185D RID: 6237 RVA: 0x0008886E File Offset: 0x00086A6E
		public override Type ValueType
		{
			get
			{
				return Datatype_dateTimeBase.atomicValueType;
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x00088875 File Offset: 0x00086A75
		internal override Type ListValueType
		{
			get
			{
				return Datatype_dateTimeBase.listValueType;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x0008849F File Offset: 0x0008669F
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0008887C File Offset: 0x00086A7C
		internal override int Compare(object value1, object value2)
		{
			DateTime dateTime = (DateTime)value1;
			DateTime dateTime2 = (DateTime)value2;
			if (dateTime.Kind == DateTimeKind.Unspecified || dateTime2.Kind == DateTimeKind.Unspecified)
			{
				return dateTime.CompareTo(dateTime2);
			}
			return dateTime.ToUniversalTime().CompareTo(dateTime2.ToUniversalTime());
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x000888C8 File Offset: 0x00086AC8
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.dateTimeFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				XsdDateTime xsdDateTime;
				if (!XsdDateTime.TryParse(s, this.dateTimeFlags, out xsdDateTime))
				{
					ex = new FormatException(Res.GetString("The string '{0}' is not a valid {1} value.", new object[]
					{
						s,
						this.dateTimeFlags.ToString()
					}));
				}
				else
				{
					DateTime dateTime = DateTime.MinValue;
					try
					{
						dateTime = xsdDateTime;
					}
					catch (ArgumentException ex)
					{
						return ex;
					}
					ex = DatatypeImplementation.dateTimeFacetsChecker.CheckValueFacets(dateTime, this);
					if (ex == null)
					{
						typedValue = dateTime;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009C9 RID: 2505
		private static readonly Type atomicValueType = typeof(DateTime);

		// Token: 0x040009CA RID: 2506
		private static readonly Type listValueType = typeof(DateTime[]);

		// Token: 0x040009CB RID: 2507
		private XsdDateTimeFlags dateTimeFlags;
	}
}
