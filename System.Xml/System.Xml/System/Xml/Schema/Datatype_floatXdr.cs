using System;

namespace System.Xml.Schema
{
	// Token: 0x02000214 RID: 532
	internal class Datatype_floatXdr : Datatype_float
	{
		// Token: 0x06001927 RID: 6439 RVA: 0x00089634 File Offset: 0x00087834
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			float num;
			try
			{
				num = XmlConvert.ToSingle(s);
			}
			catch (Exception ex)
			{
				throw new XmlSchemaException(Res.GetString("The value '{0}' is invalid according to its data type.", new object[] { s }), ex);
			}
			if (float.IsInfinity(num) || float.IsNaN(num))
			{
				throw new XmlSchemaException("The value '{0}' is invalid according to its data type.", s);
			}
			return num;
		}
	}
}
