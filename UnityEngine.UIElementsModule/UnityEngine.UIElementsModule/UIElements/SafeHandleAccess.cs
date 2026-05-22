using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000258 RID: 600
	internal struct SafeHandleAccess
	{
		// Token: 0x06000F16 RID: 3862 RVA: 0x0003B62A File Offset: 0x0003982A
		public SafeHandleAccess(IntPtr ptr)
		{
			this.m_Handle = ptr;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0003B634 File Offset: 0x00039834
		public bool IsNull()
		{
			return this.m_Handle == IntPtr.Zero;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0003B658 File Offset: 0x00039858
		public static implicit operator IntPtr(SafeHandleAccess a)
		{
			bool flag = a.m_Handle == IntPtr.Zero;
			if (flag)
			{
				throw new ArgumentNullException();
			}
			return a.m_Handle;
		}

		// Token: 0x040007BA RID: 1978
		private IntPtr m_Handle;
	}
}
