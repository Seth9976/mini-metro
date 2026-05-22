using System;

namespace System.Xml.Schema
{
	// Token: 0x020001D6 RID: 470
	internal class XsdSimpleValue
	{
		// Token: 0x060017B0 RID: 6064 RVA: 0x00086664 File Offset: 0x00084864
		public XsdSimpleValue(XmlSchemaSimpleType st, object value)
		{
			this.xmlType = st;
			this.typedValue = value;
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x0008667A File Offset: 0x0008487A
		public XmlSchemaSimpleType XmlType
		{
			get
			{
				return this.xmlType;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x00086682 File Offset: 0x00084882
		public object TypedValue
		{
			get
			{
				return this.typedValue;
			}
		}

		// Token: 0x04000938 RID: 2360
		private XmlSchemaSimpleType xmlType;

		// Token: 0x04000939 RID: 2361
		private object typedValue;
	}
}
