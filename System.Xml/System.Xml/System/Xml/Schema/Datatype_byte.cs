using System;

namespace System.Xml.Schema
{
	// Token: 0x0200020C RID: 524
	internal class Datatype_byte : Datatype_short
	{
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x000891AC File Offset: 0x000873AC
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_byte.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x000891B3 File Offset: 0x000873B3
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Byte;
			}
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x000891B8 File Offset: 0x000873B8
		internal override int Compare(object value1, object value2)
		{
			return ((sbyte)value1).CompareTo(value2);
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x000891D4 File Offset: 0x000873D4
		public override Type ValueType
		{
			get
			{
				return Datatype_byte.atomicValueType;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000891DB File Offset: 0x000873DB
		internal override Type ListValueType
		{
			get
			{
				return Datatype_byte.listValueType;
			}
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x000891E4 File Offset: 0x000873E4
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_byte.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				sbyte b;
				ex = XmlConvert.TryToSByte(s, out b);
				if (ex == null)
				{
					ex = Datatype_byte.numeric10FacetsChecker.CheckValueFacets((short)b, this);
					if (ex == null)
					{
						typedValue = b;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009E1 RID: 2529
		private static readonly Type atomicValueType = typeof(sbyte);

		// Token: 0x040009E2 RID: 2530
		private static readonly Type listValueType = typeof(sbyte[]);

		// Token: 0x040009E3 RID: 2531
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(-128m, 127m);
	}
}
