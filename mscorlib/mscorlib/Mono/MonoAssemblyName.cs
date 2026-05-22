using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Mono
{
	// Token: 0x0200003D RID: 61
	internal struct MonoAssemblyName
	{
		// Token: 0x04000108 RID: 264
		internal IntPtr name;

		// Token: 0x04000109 RID: 265
		internal IntPtr culture;

		// Token: 0x0400010A RID: 266
		internal IntPtr hash_value;

		// Token: 0x0400010B RID: 267
		internal IntPtr public_key;

		// Token: 0x0400010C RID: 268
		[FixedBuffer(typeof(byte), 17)]
		internal MonoAssemblyName.<public_key_token>e__FixedBuffer public_key_token;

		// Token: 0x0400010D RID: 269
		internal uint hash_alg;

		// Token: 0x0400010E RID: 270
		internal uint hash_len;

		// Token: 0x0400010F RID: 271
		internal uint flags;

		// Token: 0x04000110 RID: 272
		internal ushort major;

		// Token: 0x04000111 RID: 273
		internal ushort minor;

		// Token: 0x04000112 RID: 274
		internal ushort build;

		// Token: 0x04000113 RID: 275
		internal ushort revision;

		// Token: 0x04000114 RID: 276
		internal ushort arch;

		// Token: 0x0200003E RID: 62
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(0, Size = 17)]
		public struct <public_key_token>e__FixedBuffer
		{
			// Token: 0x04000115 RID: 277
			public byte FixedElementField;
		}
	}
}
