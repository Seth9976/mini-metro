using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.Serialization
{
	// Token: 0x020004D4 RID: 1236
	internal sealed class SerializationFieldInfo : FieldInfo
	{
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600277D RID: 10109 RVA: 0x0009CDB8 File Offset: 0x0009AFB8
		public override Module Module
		{
			get
			{
				return this.m_field.Module;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x0600277E RID: 10110 RVA: 0x0009CDC5 File Offset: 0x0009AFC5
		public override int MetadataToken
		{
			get
			{
				return this.m_field.MetadataToken;
			}
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x0009CDD2 File Offset: 0x0009AFD2
		internal SerializationFieldInfo(RuntimeFieldInfo field, string namePrefix)
		{
			this.m_field = field;
			this.m_serializationName = namePrefix + "+" + this.m_field.Name;
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06002780 RID: 10112 RVA: 0x0009CDFD File Offset: 0x0009AFFD
		public override string Name
		{
			get
			{
				return this.m_serializationName;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06002781 RID: 10113 RVA: 0x0009CE05 File Offset: 0x0009B005
		public override Type DeclaringType
		{
			get
			{
				return this.m_field.DeclaringType;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06002782 RID: 10114 RVA: 0x0009CE12 File Offset: 0x0009B012
		public override Type ReflectedType
		{
			get
			{
				return this.m_field.ReflectedType;
			}
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x0009CE1F File Offset: 0x0009B01F
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_field.GetCustomAttributes(inherit);
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0009CE2D File Offset: 0x0009B02D
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_field.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x0009CE3C File Offset: 0x0009B03C
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_field.IsDefined(attributeType, inherit);
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06002786 RID: 10118 RVA: 0x0009CE4B File Offset: 0x0009B04B
		public override Type FieldType
		{
			get
			{
				return this.m_field.FieldType;
			}
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x0009CE58 File Offset: 0x0009B058
		public override object GetValue(object obj)
		{
			return this.m_field.GetValue(obj);
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x0009CE68 File Offset: 0x0009B068
		internal object InternalGetValue(object obj)
		{
			RtFieldInfo field = this.m_field;
			if (field != null)
			{
				field.CheckConsistency(obj);
				return field.UnsafeGetValue(obj);
			}
			return this.m_field.GetValue(obj);
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x0009CEA0 File Offset: 0x0009B0A0
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			this.m_field.SetValue(obj, value, invokeAttr, binder, culture);
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x0009CEB4 File Offset: 0x0009B0B4
		internal void InternalSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			RtFieldInfo field = this.m_field;
			if (field != null)
			{
				field.CheckConsistency(obj);
				field.UnsafeSetValue(obj, value, invokeAttr, binder, culture);
				return;
			}
			this.m_field.SetValue(obj, value, invokeAttr, binder, culture);
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600278B RID: 10123 RVA: 0x0009CEF8 File Offset: 0x0009B0F8
		internal RuntimeFieldInfo FieldInfo
		{
			get
			{
				return this.m_field;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x0009CF00 File Offset: 0x0009B100
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				return this.m_field.FieldHandle;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600278D RID: 10125 RVA: 0x0009CF0D File Offset: 0x0009B10D
		public override FieldAttributes Attributes
		{
			get
			{
				return this.m_field.Attributes;
			}
		}

		// Token: 0x0400138E RID: 5006
		private RuntimeFieldInfo m_field;

		// Token: 0x0400138F RID: 5007
		private string m_serializationName;
	}
}
