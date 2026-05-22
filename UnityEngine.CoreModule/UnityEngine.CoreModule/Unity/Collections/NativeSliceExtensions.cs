using System;

namespace Unity.Collections
{
	// Token: 0x02000048 RID: 72
	public static class NativeSliceExtensions
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00002F84 File Offset: 0x00001184
		public static NativeSlice<T> Slice<T>(this NativeArray<T> thisArray, int start, int length) where T : struct
		{
			return new NativeSlice<T>(thisArray, start, length);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002FA0 File Offset: 0x000011A0
		public static NativeSlice<T> Slice<T>(this NativeSlice<T> thisSlice, int start, int length) where T : struct
		{
			return new NativeSlice<T>(thisSlice, start, length);
		}
	}
}
