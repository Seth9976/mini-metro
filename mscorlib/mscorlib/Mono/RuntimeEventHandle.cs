using System;

namespace Mono
{
	// Token: 0x02000034 RID: 52
	internal struct RuntimeEventHandle
	{
		// Token: 0x0600006A RID: 106 RVA: 0x0000289E File Offset: 0x00000A9E
		internal RuntimeEventHandle(IntPtr v)
		{
			this.value = v;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000028A7 File Offset: 0x00000AA7
		public IntPtr Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000028B0 File Offset: 0x00000AB0
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && this.value == ((RuntimeEventHandle)obj).Value;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000028F8 File Offset: 0x00000AF8
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x040000F9 RID: 249
		private IntPtr value;
	}
}
