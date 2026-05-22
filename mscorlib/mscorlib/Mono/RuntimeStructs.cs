using System;

namespace Mono
{
	// Token: 0x02000038 RID: 56
	internal static class RuntimeStructs
	{
		// Token: 0x02000039 RID: 57
		internal struct RemoteClass
		{
			// Token: 0x040000FC RID: 252
			internal IntPtr default_vtable;

			// Token: 0x040000FD RID: 253
			internal IntPtr xdomain_vtable;

			// Token: 0x040000FE RID: 254
			internal unsafe RuntimeStructs.MonoClass* proxy_class;

			// Token: 0x040000FF RID: 255
			internal IntPtr proxy_class_name;

			// Token: 0x04000100 RID: 256
			internal uint interface_count;
		}

		// Token: 0x0200003A RID: 58
		internal struct MonoClass
		{
		}

		// Token: 0x0200003B RID: 59
		internal struct GenericParamInfo
		{
			// Token: 0x04000101 RID: 257
			internal unsafe RuntimeStructs.MonoClass* pklass;

			// Token: 0x04000102 RID: 258
			internal IntPtr name;

			// Token: 0x04000103 RID: 259
			internal ushort flags;

			// Token: 0x04000104 RID: 260
			internal uint token;

			// Token: 0x04000105 RID: 261
			internal unsafe RuntimeStructs.MonoClass** constraints;
		}

		// Token: 0x0200003C RID: 60
		internal struct GPtrArray
		{
			// Token: 0x04000106 RID: 262
			internal unsafe IntPtr* data;

			// Token: 0x04000107 RID: 263
			internal int len;
		}
	}
}
