using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000F4 RID: 244
	[UsedByNativeCode]
	public struct PropertyName : IEquatable<PropertyName>
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x0000DF96 File Offset: 0x0000C196
		public PropertyName(string name)
		{
			this = new PropertyName(PropertyNameUtils.PropertyNameFromString(name));
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0000DFA6 File Offset: 0x0000C1A6
		public PropertyName(PropertyName other)
		{
			this.id = other.id;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0000DFB8 File Offset: 0x0000C1B8
		public static bool IsNullOrEmpty(PropertyName prop)
		{
			return prop.id == 0;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0000DFD4 File Offset: 0x0000C1D4
		public static bool operator ==(PropertyName lhs, PropertyName rhs)
		{
			return lhs.id == rhs.id;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
		public override int GetHashCode()
		{
			return this.id;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0000E00C File Offset: 0x0000C20C
		public override bool Equals(object other)
		{
			return other is PropertyName && this.Equals((PropertyName)other);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0000E038 File Offset: 0x0000C238
		public bool Equals(PropertyName other)
		{
			return this == other;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0000E058 File Offset: 0x0000C258
		public static implicit operator PropertyName(string name)
		{
			return new PropertyName(name);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0000E070 File Offset: 0x0000C270
		public override string ToString()
		{
			return string.Format("Unknown:{0}", this.id);
		}

		// Token: 0x0400048E RID: 1166
		internal int id;
	}
}
