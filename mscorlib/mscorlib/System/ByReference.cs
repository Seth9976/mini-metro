using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000176 RID: 374
	internal ref struct ByReference<T>
	{
		// Token: 0x06000DD8 RID: 3544 RVA: 0x00032BF0 File Offset: 0x00030DF0
		[Intrinsic]
		public ByReference(ref T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public ref T Value
		{
			[Intrinsic]
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x040005C9 RID: 1481
		private IntPtr _value;
	}
}
