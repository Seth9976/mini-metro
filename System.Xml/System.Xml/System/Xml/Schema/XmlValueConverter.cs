using System;

namespace System.Xml.Schema
{
	// Token: 0x020002B3 RID: 691
	internal abstract class XmlValueConverter
	{
		// Token: 0x06001F5D RID: 8029
		public abstract bool ToBoolean(long value);

		// Token: 0x06001F5E RID: 8030
		public abstract bool ToBoolean(int value);

		// Token: 0x06001F5F RID: 8031
		public abstract bool ToBoolean(double value);

		// Token: 0x06001F60 RID: 8032
		public abstract bool ToBoolean(DateTime value);

		// Token: 0x06001F61 RID: 8033
		public abstract bool ToBoolean(string value);

		// Token: 0x06001F62 RID: 8034
		public abstract bool ToBoolean(object value);

		// Token: 0x06001F63 RID: 8035
		public abstract int ToInt32(bool value);

		// Token: 0x06001F64 RID: 8036
		public abstract int ToInt32(long value);

		// Token: 0x06001F65 RID: 8037
		public abstract int ToInt32(double value);

		// Token: 0x06001F66 RID: 8038
		public abstract int ToInt32(DateTime value);

		// Token: 0x06001F67 RID: 8039
		public abstract int ToInt32(string value);

		// Token: 0x06001F68 RID: 8040
		public abstract int ToInt32(object value);

		// Token: 0x06001F69 RID: 8041
		public abstract long ToInt64(bool value);

		// Token: 0x06001F6A RID: 8042
		public abstract long ToInt64(int value);

		// Token: 0x06001F6B RID: 8043
		public abstract long ToInt64(double value);

		// Token: 0x06001F6C RID: 8044
		public abstract long ToInt64(DateTime value);

		// Token: 0x06001F6D RID: 8045
		public abstract long ToInt64(string value);

		// Token: 0x06001F6E RID: 8046
		public abstract long ToInt64(object value);

		// Token: 0x06001F6F RID: 8047
		public abstract decimal ToDecimal(string value);

		// Token: 0x06001F70 RID: 8048
		public abstract decimal ToDecimal(object value);

		// Token: 0x06001F71 RID: 8049
		public abstract double ToDouble(bool value);

		// Token: 0x06001F72 RID: 8050
		public abstract double ToDouble(int value);

		// Token: 0x06001F73 RID: 8051
		public abstract double ToDouble(long value);

		// Token: 0x06001F74 RID: 8052
		public abstract double ToDouble(DateTime value);

		// Token: 0x06001F75 RID: 8053
		public abstract double ToDouble(string value);

		// Token: 0x06001F76 RID: 8054
		public abstract double ToDouble(object value);

		// Token: 0x06001F77 RID: 8055
		public abstract float ToSingle(double value);

		// Token: 0x06001F78 RID: 8056
		public abstract float ToSingle(string value);

		// Token: 0x06001F79 RID: 8057
		public abstract float ToSingle(object value);

		// Token: 0x06001F7A RID: 8058
		public abstract DateTime ToDateTime(bool value);

		// Token: 0x06001F7B RID: 8059
		public abstract DateTime ToDateTime(int value);

		// Token: 0x06001F7C RID: 8060
		public abstract DateTime ToDateTime(long value);

		// Token: 0x06001F7D RID: 8061
		public abstract DateTime ToDateTime(double value);

		// Token: 0x06001F7E RID: 8062
		public abstract DateTime ToDateTime(DateTimeOffset value);

		// Token: 0x06001F7F RID: 8063
		public abstract DateTime ToDateTime(string value);

		// Token: 0x06001F80 RID: 8064
		public abstract DateTime ToDateTime(object value);

		// Token: 0x06001F81 RID: 8065
		public abstract DateTimeOffset ToDateTimeOffset(DateTime value);

		// Token: 0x06001F82 RID: 8066
		public abstract DateTimeOffset ToDateTimeOffset(string value);

		// Token: 0x06001F83 RID: 8067
		public abstract DateTimeOffset ToDateTimeOffset(object value);

		// Token: 0x06001F84 RID: 8068
		public abstract string ToString(bool value);

		// Token: 0x06001F85 RID: 8069
		public abstract string ToString(int value);

		// Token: 0x06001F86 RID: 8070
		public abstract string ToString(long value);

		// Token: 0x06001F87 RID: 8071
		public abstract string ToString(decimal value);

		// Token: 0x06001F88 RID: 8072
		public abstract string ToString(float value);

		// Token: 0x06001F89 RID: 8073
		public abstract string ToString(double value);

		// Token: 0x06001F8A RID: 8074
		public abstract string ToString(DateTime value);

		// Token: 0x06001F8B RID: 8075
		public abstract string ToString(DateTimeOffset value);

		// Token: 0x06001F8C RID: 8076
		public abstract string ToString(object value);

		// Token: 0x06001F8D RID: 8077
		public abstract string ToString(object value, IXmlNamespaceResolver nsResolver);

		// Token: 0x06001F8E RID: 8078
		public abstract object ChangeType(bool value, Type destinationType);

		// Token: 0x06001F8F RID: 8079
		public abstract object ChangeType(int value, Type destinationType);

		// Token: 0x06001F90 RID: 8080
		public abstract object ChangeType(long value, Type destinationType);

		// Token: 0x06001F91 RID: 8081
		public abstract object ChangeType(decimal value, Type destinationType);

		// Token: 0x06001F92 RID: 8082
		public abstract object ChangeType(double value, Type destinationType);

		// Token: 0x06001F93 RID: 8083
		public abstract object ChangeType(DateTime value, Type destinationType);

		// Token: 0x06001F94 RID: 8084
		public abstract object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver);

		// Token: 0x06001F95 RID: 8085
		public abstract object ChangeType(object value, Type destinationType);

		// Token: 0x06001F96 RID: 8086
		public abstract object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver);
	}
}
