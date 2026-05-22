using System;
using System.Collections;
using System.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x020002B4 RID: 692
	internal abstract class XmlBaseConverter : XmlValueConverter
	{
		// Token: 0x06001F98 RID: 8088 RVA: 0x000AD478 File Offset: 0x000AB678
		protected XmlBaseConverter(XmlSchemaType schemaType)
		{
			XmlSchemaDatatype datatype = schemaType.Datatype;
			while (schemaType != null && !(schemaType is XmlSchemaSimpleType))
			{
				schemaType = schemaType.BaseXmlSchemaType;
			}
			if (schemaType == null)
			{
				schemaType = XmlSchemaType.GetBuiltInSimpleType(datatype.TypeCode);
			}
			this.schemaType = schemaType;
			this.typeCode = schemaType.TypeCode;
			this.clrTypeDefault = schemaType.Datatype.ValueType;
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x000AD4DC File Offset: 0x000AB6DC
		protected XmlBaseConverter(XmlTypeCode typeCode)
		{
			if (typeCode != XmlTypeCode.Item)
			{
				if (typeCode != XmlTypeCode.Node)
				{
					if (typeCode == XmlTypeCode.AnyAtomicType)
					{
						this.clrTypeDefault = XmlBaseConverter.XmlAtomicValueType;
					}
				}
				else
				{
					this.clrTypeDefault = XmlBaseConverter.XPathNavigatorType;
				}
			}
			else
			{
				this.clrTypeDefault = XmlBaseConverter.XPathItemType;
			}
			this.typeCode = typeCode;
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x000AD52A File Offset: 0x000AB72A
		protected XmlBaseConverter(XmlBaseConverter converterAtomic)
		{
			this.schemaType = converterAtomic.schemaType;
			this.typeCode = converterAtomic.typeCode;
			this.clrTypeDefault = Array.CreateInstance(converterAtomic.DefaultClrType, 0).GetType();
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x000AD561 File Offset: 0x000AB761
		protected XmlBaseConverter(XmlBaseConverter converterAtomic, Type clrTypeDefault)
		{
			this.schemaType = converterAtomic.schemaType;
			this.typeCode = converterAtomic.typeCode;
			this.clrTypeDefault = clrTypeDefault;
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x000AD588 File Offset: 0x000AB788
		public override bool ToBoolean(DateTime value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x000AD5A1 File Offset: 0x000AB7A1
		public override bool ToBoolean(double value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x000AD5BA File Offset: 0x000AB7BA
		public override bool ToBoolean(int value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x000AD5D3 File Offset: 0x000AB7D3
		public override bool ToBoolean(long value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x000AD5EC File Offset: 0x000AB7EC
		public override bool ToBoolean(string value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x000AD5EC File Offset: 0x000AB7EC
		public override bool ToBoolean(object value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x000AD600 File Offset: 0x000AB800
		public override DateTime ToDateTime(bool value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x000AD619 File Offset: 0x000AB819
		public override DateTime ToDateTime(DateTimeOffset value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x000AD632 File Offset: 0x000AB832
		public override DateTime ToDateTime(double value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x000AD64B File Offset: 0x000AB84B
		public override DateTime ToDateTime(int value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x000AD664 File Offset: 0x000AB864
		public override DateTime ToDateTime(long value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x000AD67D File Offset: 0x000AB87D
		public override DateTime ToDateTime(string value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x000AD67D File Offset: 0x000AB87D
		public override DateTime ToDateTime(object value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x000AD691 File Offset: 0x000AB891
		public override DateTimeOffset ToDateTimeOffset(DateTime value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x000AD6AA File Offset: 0x000AB8AA
		public override DateTimeOffset ToDateTimeOffset(string value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x000AD6AA File Offset: 0x000AB8AA
		public override DateTimeOffset ToDateTimeOffset(object value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x000AD6BE File Offset: 0x000AB8BE
		public override decimal ToDecimal(string value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x000AD6BE File Offset: 0x000AB8BE
		public override decimal ToDecimal(object value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x000AD6D2 File Offset: 0x000AB8D2
		public override double ToDouble(bool value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x000AD6EB File Offset: 0x000AB8EB
		public override double ToDouble(DateTime value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x000AD704 File Offset: 0x000AB904
		public override double ToDouble(int value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x000AD71D File Offset: 0x000AB91D
		public override double ToDouble(long value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x000AD736 File Offset: 0x000AB936
		public override double ToDouble(string value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x000AD736 File Offset: 0x000AB936
		public override double ToDouble(object value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x000AD74A File Offset: 0x000AB94A
		public override int ToInt32(bool value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x000AD763 File Offset: 0x000AB963
		public override int ToInt32(DateTime value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x000AD77C File Offset: 0x000AB97C
		public override int ToInt32(double value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x000AD795 File Offset: 0x000AB995
		public override int ToInt32(long value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x000AD7AE File Offset: 0x000AB9AE
		public override int ToInt32(string value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x000AD7AE File Offset: 0x000AB9AE
		public override int ToInt32(object value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x000AD7C2 File Offset: 0x000AB9C2
		public override long ToInt64(bool value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x000AD7DB File Offset: 0x000AB9DB
		public override long ToInt64(DateTime value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x000AD7F4 File Offset: 0x000AB9F4
		public override long ToInt64(double value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x000AD80D File Offset: 0x000ABA0D
		public override long ToInt64(int value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x000AD826 File Offset: 0x000ABA26
		public override long ToInt64(string value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000AD826 File Offset: 0x000ABA26
		public override long ToInt64(object value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x000AD83A File Offset: 0x000ABA3A
		public override float ToSingle(double value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000AD853 File Offset: 0x000ABA53
		public override float ToSingle(string value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000AD853 File Offset: 0x000ABA53
		public override float ToSingle(object value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x000AD867 File Offset: 0x000ABA67
		public override string ToString(bool value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x000AD880 File Offset: 0x000ABA80
		public override string ToString(DateTime value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x000AD899 File Offset: 0x000ABA99
		public override string ToString(DateTimeOffset value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x000AD8B2 File Offset: 0x000ABAB2
		public override string ToString(decimal value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x000AD8CB File Offset: 0x000ABACB
		public override string ToString(double value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x000AD8E4 File Offset: 0x000ABAE4
		public override string ToString(int value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x000AD8FD File Offset: 0x000ABAFD
		public override string ToString(long value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x000AD916 File Offset: 0x000ABB16
		public override string ToString(float value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x000AD92F File Offset: 0x000ABB2F
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, nsResolver);
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000AD943 File Offset: 0x000ABB43
		public override string ToString(object value)
		{
			return this.ToString(value, null);
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x000AD94D File Offset: 0x000ABB4D
		public override object ChangeType(bool value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x000AD95D File Offset: 0x000ABB5D
		public override object ChangeType(DateTime value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x000AD96D File Offset: 0x000ABB6D
		public override object ChangeType(decimal value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x000AD97D File Offset: 0x000ABB7D
		public override object ChangeType(double value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x000AD98D File Offset: 0x000ABB8D
		public override object ChangeType(int value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x000AD99D File Offset: 0x000ABB9D
		public override object ChangeType(long value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x000AD9AD File Offset: 0x000ABBAD
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return this.ChangeType(value, destinationType, nsResolver);
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x000AD9B8 File Offset: 0x000ABBB8
		public override object ChangeType(object value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x000AD9C3 File Offset: 0x000ABBC3
		protected XmlSchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x000AD9CB File Offset: 0x000ABBCB
		protected XmlTypeCode TypeCode
		{
			get
			{
				return this.typeCode;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x000AD9D4 File Offset: 0x000ABBD4
		protected string XmlTypeName
		{
			get
			{
				XmlSchemaType baseXmlSchemaType = this.schemaType;
				if (baseXmlSchemaType != null)
				{
					while (baseXmlSchemaType.QualifiedName.IsEmpty)
					{
						baseXmlSchemaType = baseXmlSchemaType.BaseXmlSchemaType;
					}
					return XmlBaseConverter.QNameToString(baseXmlSchemaType.QualifiedName);
				}
				if (this.typeCode == XmlTypeCode.Node)
				{
					return "node";
				}
				if (this.typeCode == XmlTypeCode.AnyAtomicType)
				{
					return "xdt:anyAtomicType";
				}
				return "item";
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x000ADA31 File Offset: 0x000ABC31
		protected Type DefaultClrType
		{
			get
			{
				return this.clrTypeDefault;
			}
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000ADA39 File Offset: 0x000ABC39
		protected static bool IsDerivedFrom(Type derivedType, Type baseType)
		{
			while (derivedType != null)
			{
				if (derivedType == baseType)
				{
					return true;
				}
				derivedType = derivedType.BaseType;
			}
			return false;
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x000ADA5C File Offset: 0x000ABC5C
		protected Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType)
		{
			if (sourceType == destinationType)
			{
				return new InvalidCastException(Res.GetString("Xml type '{0}' does not support Clr type '{1}'.", new object[] { this.XmlTypeName, sourceType.Name }));
			}
			return new InvalidCastException(Res.GetString("Xml type '{0}' does not support a conversion from Clr type '{1}' to Clr type '{2}'.", new object[] { this.XmlTypeName, sourceType.Name, destinationType.Name }));
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x000ADACC File Offset: 0x000ABCCC
		protected static string QNameToString(XmlQualifiedName name)
		{
			if (name.Namespace.Length == 0)
			{
				return name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2001/XMLSchema")
			{
				return "xs:" + name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2003/11/xpath-datatypes")
			{
				return "xdt:" + name.Name;
			}
			return "{" + name.Namespace + "}" + name.Name;
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000ADB4E File Offset: 0x000ABD4E
		protected virtual object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			throw this.CreateInvalidClrMappingException(value.GetType(), destinationType);
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000ADB5D File Offset: 0x000ABD5D
		protected static byte[] StringToBase64Binary(string value)
		{
			return Convert.FromBase64String(XmlConvert.TrimString(value));
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000ADB6A File Offset: 0x000ABD6A
		protected static DateTime StringToDate(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date);
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000ADB78 File Offset: 0x000ABD78
		protected static DateTime StringToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x000ADB88 File Offset: 0x000ABD88
		protected static TimeSpan StringToDayTimeDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.DayTimeDuration).ToTimeSpan(XsdDuration.DurationType.DayTimeDuration);
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000ADBA8 File Offset: 0x000ABDA8
		protected static TimeSpan StringToDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToTimeSpan(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000ADBC5 File Offset: 0x000ABDC5
		protected static DateTime StringToGDay(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay);
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000ADBD4 File Offset: 0x000ABDD4
		protected static DateTime StringToGMonth(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth);
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x000ADBE6 File Offset: 0x000ABDE6
		protected static DateTime StringToGMonthDay(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay);
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x000ADBF5 File Offset: 0x000ABDF5
		protected static DateTime StringToGYear(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear);
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x000ADC04 File Offset: 0x000ABE04
		protected static DateTime StringToGYearMonth(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth);
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x000ADC12 File Offset: 0x000ABE12
		protected static DateTimeOffset StringToDateOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date);
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x000ADC20 File Offset: 0x000ABE20
		protected static DateTimeOffset StringToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x000ADC2E File Offset: 0x000ABE2E
		protected static DateTimeOffset StringToGDayOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay);
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x000ADC3D File Offset: 0x000ABE3D
		protected static DateTimeOffset StringToGMonthOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth);
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000ADC4F File Offset: 0x000ABE4F
		protected static DateTimeOffset StringToGMonthDayOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay);
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x000ADC5E File Offset: 0x000ABE5E
		protected static DateTimeOffset StringToGYearOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear);
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x000ADC6D File Offset: 0x000ABE6D
		protected static DateTimeOffset StringToGYearMonthOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth);
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x000ADC7C File Offset: 0x000ABE7C
		protected static byte[] StringToHexBinary(string value)
		{
			byte[] array;
			try
			{
				array = XmlConvert.FromBinHexString(XmlConvert.TrimString(value), false);
			}
			catch (XmlException ex)
			{
				throw new FormatException(ex.Message);
			}
			return array;
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x000ADCB4 File Offset: 0x000ABEB4
		protected static XmlQualifiedName StringToQName(string value, IXmlNamespaceResolver nsResolver)
		{
			value = value.Trim();
			string text;
			string text2;
			try
			{
				ValidateNames.ParseQNameThrow(value, out text, out text2);
			}
			catch (XmlException ex)
			{
				throw new FormatException(ex.Message);
			}
			if (nsResolver == null)
			{
				throw new InvalidCastException(Res.GetString("The String '{0}' cannot be represented as an XmlQualifiedName.  A namespace for prefix '{1}' cannot be found.", new object[] { value, text }));
			}
			string text3 = nsResolver.LookupNamespace(text);
			if (text3 == null)
			{
				throw new InvalidCastException(Res.GetString("The String '{0}' cannot be represented as an XmlQualifiedName.  A namespace for prefix '{1}' cannot be found.", new object[] { value, text }));
			}
			return new XmlQualifiedName(text2, text3);
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x000ADD44 File Offset: 0x000ABF44
		protected static DateTime StringToTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time);
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x000ADD52 File Offset: 0x000ABF52
		protected static DateTimeOffset StringToTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time);
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x000ADD60 File Offset: 0x000ABF60
		protected static TimeSpan StringToYearMonthDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.YearMonthDuration).ToTimeSpan(XsdDuration.DurationType.YearMonthDuration);
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x000ADD7D File Offset: 0x000ABF7D
		protected static string AnyUriToString(Uri value)
		{
			return value.OriginalString;
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x000ADD85 File Offset: 0x000ABF85
		protected static string Base64BinaryToString(byte[] value)
		{
			return Convert.ToBase64String(value);
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x000ADD90 File Offset: 0x000ABF90
		protected static string DateToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date).ToString();
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x000ADDB4 File Offset: 0x000ABFB4
		protected static string DateTimeToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x000ADDD8 File Offset: 0x000ABFD8
		protected static string DayTimeDurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.DayTimeDuration).ToString(XsdDuration.DurationType.DayTimeDuration);
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x000ADDF8 File Offset: 0x000ABFF8
		protected static string DurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToString(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x000ADE18 File Offset: 0x000AC018
		protected static string GDayToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay).ToString();
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000ADE3C File Offset: 0x000AC03C
		protected static string GMonthToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth).ToString();
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x000ADE64 File Offset: 0x000AC064
		protected static string GMonthDayToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay).ToString();
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000ADE88 File Offset: 0x000AC088
		protected static string GYearToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear).ToString();
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000ADEAC File Offset: 0x000AC0AC
		protected static string GYearMonthToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth).ToString();
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000ADED0 File Offset: 0x000AC0D0
		protected static string DateOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date).ToString();
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000ADEF4 File Offset: 0x000AC0F4
		protected static string DateTimeOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x000ADF18 File Offset: 0x000AC118
		protected static string GDayOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay).ToString();
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x000ADF3C File Offset: 0x000AC13C
		protected static string GMonthOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth).ToString();
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x000ADF64 File Offset: 0x000AC164
		protected static string GMonthDayOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay).ToString();
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x000ADF88 File Offset: 0x000AC188
		protected static string GYearOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear).ToString();
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x000ADFAC File Offset: 0x000AC1AC
		protected static string GYearMonthOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth).ToString();
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x000ADFD0 File Offset: 0x000AC1D0
		protected static string QNameToString(XmlQualifiedName qname, IXmlNamespaceResolver nsResolver)
		{
			if (nsResolver == null)
			{
				return "{" + qname.Namespace + "}" + qname.Name;
			}
			string text = nsResolver.LookupPrefix(qname.Namespace);
			if (text == null)
			{
				throw new InvalidCastException(Res.GetString("The QName '{0}' cannot be represented as a String.  A prefix for namespace '{1}' cannot be found.", new object[]
				{
					qname.ToString(),
					qname.Namespace
				}));
			}
			if (text.Length == 0)
			{
				return qname.Name;
			}
			return text + ":" + qname.Name;
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x000AE054 File Offset: 0x000AC254
		protected static string TimeToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time).ToString();
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x000AE078 File Offset: 0x000AC278
		protected static string TimeOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time).ToString();
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x000AE09C File Offset: 0x000AC29C
		protected static string YearMonthDurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.YearMonthDuration).ToString(XsdDuration.DurationType.YearMonthDuration);
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x000AE0B9 File Offset: 0x000AC2B9
		internal static DateTime DateTimeOffsetToDateTime(DateTimeOffset value)
		{
			return value.LocalDateTime;
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x000AE0C4 File Offset: 0x000AC2C4
		internal static int DecimalToInt32(decimal value)
		{
			if (value < -2147483648m || value > 2147483647m)
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Int32"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (int)value;
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x000AE124 File Offset: 0x000AC324
		protected static long DecimalToInt64(decimal value)
		{
			if (value < -9223372036854775808m || value > 9223372036854775807m)
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Int64"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (long)value;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x000AE18C File Offset: 0x000AC38C
		protected static ulong DecimalToUInt64(decimal value)
		{
			if (value < 0m || value > 18446744073709551615m)
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"UInt64"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (ulong)value;
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000AE1E4 File Offset: 0x000AC3E4
		protected static byte Int32ToByte(int value)
		{
			if (value < 0 || value > 255)
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Byte"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (byte)value;
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000AE228 File Offset: 0x000AC428
		protected static short Int32ToInt16(int value)
		{
			if (value < -32768 || value > 32767)
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Int16"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (short)value;
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000AE270 File Offset: 0x000AC470
		protected static sbyte Int32ToSByte(int value)
		{
			if (value < -128 || value > 127)
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"SByte"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (sbyte)value;
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000AE2B4 File Offset: 0x000AC4B4
		protected static ushort Int32ToUInt16(int value)
		{
			if (value < 0 || value > 65535)
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"UInt16"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (ushort)value;
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x000AE2F8 File Offset: 0x000AC4F8
		protected static int Int64ToInt32(long value)
		{
			if (value < -2147483648L || value > 2147483647L)
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Int32"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (int)value;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000AE344 File Offset: 0x000AC544
		protected static uint Int64ToUInt32(long value)
		{
			if (value < 0L || value > (long)((ulong)(-1)))
			{
				string text = "Value '{0}' was either too large or too small for {1}.";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"UInt32"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (uint)value;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000AE386 File Offset: 0x000AC586
		protected static DateTime UntypedAtomicToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x000AE398 File Offset: 0x000AC598
		protected static DateTimeOffset UntypedAtomicToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x04000E0A RID: 3594
		private XmlSchemaType schemaType;

		// Token: 0x04000E0B RID: 3595
		private XmlTypeCode typeCode;

		// Token: 0x04000E0C RID: 3596
		private Type clrTypeDefault;

		// Token: 0x04000E0D RID: 3597
		protected static readonly Type ICollectionType = typeof(ICollection);

		// Token: 0x04000E0E RID: 3598
		protected static readonly Type IEnumerableType = typeof(IEnumerable);

		// Token: 0x04000E0F RID: 3599
		protected static readonly Type IListType = typeof(IList);

		// Token: 0x04000E10 RID: 3600
		protected static readonly Type ObjectArrayType = typeof(object[]);

		// Token: 0x04000E11 RID: 3601
		protected static readonly Type StringArrayType = typeof(string[]);

		// Token: 0x04000E12 RID: 3602
		protected static readonly Type XmlAtomicValueArrayType = typeof(XmlAtomicValue[]);

		// Token: 0x04000E13 RID: 3603
		protected static readonly Type DecimalType = typeof(decimal);

		// Token: 0x04000E14 RID: 3604
		protected static readonly Type Int32Type = typeof(int);

		// Token: 0x04000E15 RID: 3605
		protected static readonly Type Int64Type = typeof(long);

		// Token: 0x04000E16 RID: 3606
		protected static readonly Type StringType = typeof(string);

		// Token: 0x04000E17 RID: 3607
		protected static readonly Type XmlAtomicValueType = typeof(XmlAtomicValue);

		// Token: 0x04000E18 RID: 3608
		protected static readonly Type ObjectType = typeof(object);

		// Token: 0x04000E19 RID: 3609
		protected static readonly Type ByteType = typeof(byte);

		// Token: 0x04000E1A RID: 3610
		protected static readonly Type Int16Type = typeof(short);

		// Token: 0x04000E1B RID: 3611
		protected static readonly Type SByteType = typeof(sbyte);

		// Token: 0x04000E1C RID: 3612
		protected static readonly Type UInt16Type = typeof(ushort);

		// Token: 0x04000E1D RID: 3613
		protected static readonly Type UInt32Type = typeof(uint);

		// Token: 0x04000E1E RID: 3614
		protected static readonly Type UInt64Type = typeof(ulong);

		// Token: 0x04000E1F RID: 3615
		protected static readonly Type XPathItemType = typeof(XPathItem);

		// Token: 0x04000E20 RID: 3616
		protected static readonly Type DoubleType = typeof(double);

		// Token: 0x04000E21 RID: 3617
		protected static readonly Type SingleType = typeof(float);

		// Token: 0x04000E22 RID: 3618
		protected static readonly Type DateTimeType = typeof(DateTime);

		// Token: 0x04000E23 RID: 3619
		protected static readonly Type DateTimeOffsetType = typeof(DateTimeOffset);

		// Token: 0x04000E24 RID: 3620
		protected static readonly Type BooleanType = typeof(bool);

		// Token: 0x04000E25 RID: 3621
		protected static readonly Type ByteArrayType = typeof(byte[]);

		// Token: 0x04000E26 RID: 3622
		protected static readonly Type XmlQualifiedNameType = typeof(XmlQualifiedName);

		// Token: 0x04000E27 RID: 3623
		protected static readonly Type UriType = typeof(Uri);

		// Token: 0x04000E28 RID: 3624
		protected static readonly Type TimeSpanType = typeof(TimeSpan);

		// Token: 0x04000E29 RID: 3625
		protected static readonly Type XPathNavigatorType = typeof(XPathNavigator);
	}
}
