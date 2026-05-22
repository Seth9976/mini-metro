using System;

namespace Mono
{
	// Token: 0x02000035 RID: 53
	internal struct RuntimePropertyHandle
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00002905 File Offset: 0x00000B05
		internal RuntimePropertyHandle(IntPtr v)
		{
			this.value = v;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600006F RID: 111 RVA: 0x0000290E File Offset: 0x00000B0E
		public IntPtr Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002918 File Offset: 0x00000B18
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && this.value == ((RuntimePropertyHandle)obj).Value;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002960 File Offset: 0x00000B60
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x040000FA RID: 250
		private IntPtr value;
	}
}
