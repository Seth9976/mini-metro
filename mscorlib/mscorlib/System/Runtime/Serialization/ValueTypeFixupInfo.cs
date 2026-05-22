using System;
using System.Reflection;

namespace System.Runtime.Serialization
{
	// Token: 0x020004BE RID: 1214
	internal sealed class ValueTypeFixupInfo
	{
		// Token: 0x060026E4 RID: 9956 RVA: 0x0009A5B0 File Offset: 0x000987B0
		public ValueTypeFixupInfo(long containerID, FieldInfo member, int[] parentIndex)
		{
			if (member == null && parentIndex == null)
			{
				throw new ArgumentException("When supplying the ID of a containing object, the FieldInfo that identifies the current field within that object must also be supplied.");
			}
			if (containerID == 0L && member == null)
			{
				this._containerID = containerID;
				this._parentField = member;
				this._parentIndex = parentIndex;
			}
			if (member != null)
			{
				if (parentIndex != null)
				{
					throw new ArgumentException("Cannot supply both a MemberInfo and an Array to indicate the parent of a value type.");
				}
				if (member.FieldType.IsValueType && containerID == 0L)
				{
					throw new ArgumentException("When supplying a FieldInfo for fixing up a nested type, a valid ID for that containing object must also be supplied.");
				}
			}
			this._containerID = containerID;
			this._parentField = member;
			this._parentIndex = parentIndex;
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060026E5 RID: 9957 RVA: 0x0009A642 File Offset: 0x00098842
		public long ContainerID
		{
			get
			{
				return this._containerID;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x0009A64A File Offset: 0x0009884A
		public FieldInfo ParentField
		{
			get
			{
				return this._parentField;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x0009A652 File Offset: 0x00098852
		public int[] ParentIndex
		{
			get
			{
				return this._parentIndex;
			}
		}

		// Token: 0x04001350 RID: 4944
		private readonly long _containerID;

		// Token: 0x04001351 RID: 4945
		private readonly FieldInfo _parentField;

		// Token: 0x04001352 RID: 4946
		private readonly int[] _parentIndex;
	}
}
