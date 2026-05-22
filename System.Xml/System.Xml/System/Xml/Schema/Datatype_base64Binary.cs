using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F7 RID: 503
	internal class Datatype_base64Binary : Datatype_anySimpleType
	{
		// Token: 0x06001882 RID: 6274 RVA: 0x00088690 File Offset: 0x00086890
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x00088A16 File Offset: 0x00086C16
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.binaryFacetsChecker;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x00088ACC File Offset: 0x00086CCC
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Base64Binary;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x00088AD0 File Offset: 0x00086CD0
		public override Type ValueType
		{
			get
			{
				return Datatype_base64Binary.atomicValueType;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001886 RID: 6278 RVA: 0x00088AD7 File Offset: 0x00086CD7
		internal override Type ListValueType
		{
			get
			{
				return Datatype_base64Binary.listValueType;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x00087D55 File Offset: 0x00085F55
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x00088A2F File Offset: 0x00086C2F
		internal override int Compare(object value1, object value2)
		{
			return base.Compare((byte[])value1, (byte[])value2);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x00088AE0 File Offset: 0x00086CE0
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.binaryFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				byte[] array = null;
				try
				{
					array = Convert.FromBase64String(s);
				}
				catch (ArgumentException ex)
				{
					return ex;
				}
				catch (FormatException ex)
				{
					return ex;
				}
				ex = DatatypeImplementation.binaryFacetsChecker.CheckValueFacets(array, this);
				if (ex == null)
				{
					typedValue = array;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x040009CE RID: 2510
		private static readonly Type atomicValueType = typeof(byte[]);

		// Token: 0x040009CF RID: 2511
		private static readonly Type listValueType = typeof(byte[][]);
	}
}
