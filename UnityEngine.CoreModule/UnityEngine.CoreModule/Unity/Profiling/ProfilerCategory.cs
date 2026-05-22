using System;
using System.Runtime.InteropServices;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine.Scripting;

namespace Unity.Profiling
{
	// Token: 0x0200001A RID: 26
	[UsedByNativeCode]
	[StructLayout(2, Size = 2)]
	public readonly struct ProfilerCategory
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002392 File Offset: 0x00000592
		internal ProfilerCategory(ushort category)
		{
			this.m_CategoryId = category;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000239C File Offset: 0x0000059C
		public string Name
		{
			get
			{
				ProfilerCategoryDescription categoryDescription = ProfilerUnsafeUtility.GetCategoryDescription(this.m_CategoryId);
				return ProfilerUnsafeUtility.Utf8ToString(categoryDescription.NameUtf8, categoryDescription.NameUtf8Len);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000023CC File Offset: 0x000005CC
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000023E4 File Offset: 0x000005E4
		public static ProfilerCategory Scripts
		{
			get
			{
				return new ProfilerCategory(1);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000023EC File Offset: 0x000005EC
		public static implicit operator ushort(ProfilerCategory category)
		{
			return category.m_CategoryId;
		}

		// Token: 0x0400001D RID: 29
		[FieldOffset(0)]
		private readonly ushort m_CategoryId;
	}
}
