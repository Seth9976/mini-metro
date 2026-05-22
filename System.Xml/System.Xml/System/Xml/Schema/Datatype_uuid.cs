using System;

namespace System.Xml.Schema
{
	// Token: 0x02000219 RID: 537
	internal class Datatype_uuid : Datatype_anySimpleType
	{
		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x000898E3 File Offset: 0x00087AE3
		public override Type ValueType
		{
			get
			{
				return Datatype_uuid.atomicValueType;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x000898EA File Offset: 0x00087AEA
		internal override Type ListValueType
		{
			get
			{
				return Datatype_uuid.listValueType;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x000898F4 File Offset: 0x00087AF4
		internal override int Compare(object value1, object value2)
		{
			if (!((Guid)value1).Equals(value2))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x0008991C File Offset: 0x00087B1C
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			object obj;
			try
			{
				obj = XmlConvert.ToGuid(s);
			}
			catch (XmlSchemaException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new XmlSchemaException(Res.GetString("The value '{0}' is invalid according to its data type.", new object[] { s }), ex2);
			}
			return obj;
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x00089974 File Offset: 0x00087B74
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Guid guid;
			Exception ex = XmlConvert.TryToGuid(s, out guid);
			if (ex == null)
			{
				typedValue = guid;
				return null;
			}
			return ex;
		}

		// Token: 0x040009F6 RID: 2550
		private static readonly Type atomicValueType = typeof(Guid);

		// Token: 0x040009F7 RID: 2551
		private static readonly Type listValueType = typeof(Guid[]);
	}
}
