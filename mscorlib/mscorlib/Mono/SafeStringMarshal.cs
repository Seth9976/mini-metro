using System;
using System.Runtime.CompilerServices;

namespace Mono
{
	// Token: 0x02000046 RID: 70
	internal struct SafeStringMarshal : IDisposable
	{
		// Token: 0x06000082 RID: 130
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr StringToUtf8_icall(ref string str);

		// Token: 0x06000083 RID: 131 RVA: 0x00002B3F File Offset: 0x00000D3F
		public static IntPtr StringToUtf8(string str)
		{
			return SafeStringMarshal.StringToUtf8_icall(ref str);
		}

		// Token: 0x06000084 RID: 132
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void GFree(IntPtr ptr);

		// Token: 0x06000085 RID: 133 RVA: 0x00002B48 File Offset: 0x00000D48
		public SafeStringMarshal(string str)
		{
			this.str = str;
			this.marshaled_string = IntPtr.Zero;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002B5C File Offset: 0x00000D5C
		public IntPtr Value
		{
			get
			{
				if (this.marshaled_string == IntPtr.Zero && this.str != null)
				{
					this.marshaled_string = SafeStringMarshal.StringToUtf8(this.str);
				}
				return this.marshaled_string;
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002B8F File Offset: 0x00000D8F
		public void Dispose()
		{
			if (this.marshaled_string != IntPtr.Zero)
			{
				SafeStringMarshal.GFree(this.marshaled_string);
				this.marshaled_string = IntPtr.Zero;
			}
		}

		// Token: 0x04000126 RID: 294
		private readonly string str;

		// Token: 0x04000127 RID: 295
		private IntPtr marshaled_string;
	}
}
