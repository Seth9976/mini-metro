using System;

namespace System.Xml.Schema
{
	// Token: 0x02000206 RID: 518
	internal class Datatype_integer : Datatype_decimal
	{
		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x00088403 File Offset: 0x00086603
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Integer;
			}
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x00088E98 File Offset: 0x00087098
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = this.FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				decimal num;
				ex = XmlConvert.TryToInteger(s, out num);
				if (ex == null)
				{
					ex = this.FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}
	}
}
