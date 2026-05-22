using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F6 RID: 502
	internal class Datatype_hexBinary : Datatype_anySimpleType
	{
		// Token: 0x06001877 RID: 6263 RVA: 0x00088690 File Offset: 0x00086890
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x00088A16 File Offset: 0x00086C16
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.binaryFacetsChecker;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001879 RID: 6265 RVA: 0x00088A1D File Offset: 0x00086C1D
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.HexBinary;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x0600187A RID: 6266 RVA: 0x00088A21 File Offset: 0x00086C21
		public override Type ValueType
		{
			get
			{
				return Datatype_hexBinary.atomicValueType;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x00088A28 File Offset: 0x00086C28
		internal override Type ListValueType
		{
			get
			{
				return Datatype_hexBinary.listValueType;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x0600187C RID: 6268 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x00087D55 File Offset: 0x00085F55
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x00088A2F File Offset: 0x00086C2F
		internal override int Compare(object value1, object value2)
		{
			return base.Compare((byte[])value1, (byte[])value2);
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x00088A44 File Offset: 0x00086C44
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.binaryFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				byte[] array = null;
				try
				{
					array = XmlConvert.FromBinHexString(s, false);
				}
				catch (ArgumentException ex)
				{
					return ex;
				}
				catch (XmlException ex)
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

		// Token: 0x040009CC RID: 2508
		private static readonly Type atomicValueType = typeof(byte[]);

		// Token: 0x040009CD RID: 2509
		private static readonly Type listValueType = typeof(byte[][]);
	}
}
