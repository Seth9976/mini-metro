using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Properties.Internal;

namespace Unity.Properties
{
	// Token: 0x0200000B RID: 11
	internal readonly struct FieldMember : IMemberInfo
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002203 File Offset: 0x00000403
		public FieldMember(FieldInfo fieldInfo)
		{
			this.m_FieldInfo = fieldInfo;
			this.Name = ReflectionUtilities.SanitizeMemberName(this.m_FieldInfo);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000221E File Offset: 0x0000041E
		public string Name { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002226 File Offset: 0x00000426
		public bool IsReadOnly
		{
			get
			{
				return this.m_FieldInfo.IsInitOnly;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002233 File Offset: 0x00000433
		public Type ValueType
		{
			get
			{
				return this.m_FieldInfo.FieldType;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002240 File Offset: 0x00000440
		public IEnumerable<Attribute> GetCustomAttributes()
		{
			return this.m_FieldInfo.GetCustomAttributes();
		}

		// Token: 0x04000005 RID: 5
		internal readonly FieldInfo m_FieldInfo;
	}
}
