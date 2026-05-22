using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002BD RID: 701
	internal class XmlAnyListConverter : XmlListConverter
	{
		// Token: 0x06002098 RID: 8344 RVA: 0x000B23D7 File Offset: 0x000B05D7
		protected XmlAnyListConverter(XmlBaseConverter atomicConverter)
			: base(atomicConverter)
		{
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000B23E0 File Offset: 0x000B05E0
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(value is IEnumerable) || value.GetType() == XmlBaseConverter.StringType || value.GetType() == XmlBaseConverter.ByteArrayType)
			{
				value = new object[] { value };
			}
			return this.ChangeListType(value, destinationType, nsResolver);
		}

		// Token: 0x04000E2F RID: 3631
		public static readonly XmlValueConverter ItemList = new XmlAnyListConverter((XmlBaseConverter)XmlAnyConverter.Item);

		// Token: 0x04000E30 RID: 3632
		public static readonly XmlValueConverter AnyAtomicList = new XmlAnyListConverter((XmlBaseConverter)XmlAnyConverter.AnyAtomic);
	}
}
