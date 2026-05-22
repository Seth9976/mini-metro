using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Properties.Internal;

namespace Unity.Properties
{
	// Token: 0x0200000C RID: 12
	internal readonly struct PropertyMember : IMemberInfo
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000224D File Offset: 0x0000044D
		public string Name { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002255 File Offset: 0x00000455
		public bool IsReadOnly
		{
			get
			{
				return !this.m_PropertyInfo.CanWrite;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002265 File Offset: 0x00000465
		public Type ValueType
		{
			get
			{
				return this.m_PropertyInfo.PropertyType;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002272 File Offset: 0x00000472
		public PropertyMember(PropertyInfo propertyInfo)
		{
			this.m_PropertyInfo = propertyInfo;
			this.Name = ReflectionUtilities.SanitizeMemberName(this.m_PropertyInfo);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000228D File Offset: 0x0000048D
		public IEnumerable<Attribute> GetCustomAttributes()
		{
			return this.m_PropertyInfo.GetCustomAttributes();
		}

		// Token: 0x04000007 RID: 7
		internal readonly PropertyInfo m_PropertyInfo;
	}
}
