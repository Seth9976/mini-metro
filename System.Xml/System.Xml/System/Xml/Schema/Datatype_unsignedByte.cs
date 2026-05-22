using System;

namespace System.Xml.Schema
{
	// Token: 0x02000211 RID: 529
	internal class Datatype_unsignedByte : Datatype_unsignedShort
	{
		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x000894DB File Offset: 0x000876DB
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_unsignedByte.numeric10FacetsChecker;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x000894E2 File Offset: 0x000876E2
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UnsignedByte;
			}
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x000894E8 File Offset: 0x000876E8
		internal override int Compare(object value1, object value2)
		{
			return ((byte)value1).CompareTo(value2);
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x00089504 File Offset: 0x00087704
		public override Type ValueType
		{
			get
			{
				return Datatype_unsignedByte.atomicValueType;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x0008950B File Offset: 0x0008770B
		internal override Type ListValueType
		{
			get
			{
				return Datatype_unsignedByte.listValueType;
			}
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x00089514 File Offset: 0x00087714
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_unsignedByte.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				byte b;
				ex = XmlConvert.TryToByte(s, out b);
				if (ex == null)
				{
					ex = Datatype_unsignedByte.numeric10FacetsChecker.CheckValueFacets((short)b, this);
					if (ex == null)
					{
						typedValue = b;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009EE RID: 2542
		private static readonly Type atomicValueType = typeof(byte);

		// Token: 0x040009EF RID: 2543
		private static readonly Type listValueType = typeof(byte[]);

		// Token: 0x040009F0 RID: 2544
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(0m, 255m);
	}
}
