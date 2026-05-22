using System;

namespace System.Buffers
{
	// Token: 0x0200076B RID: 1899
	public abstract class ArrayPool<T>
	{
		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06003D54 RID: 15700 RVA: 0x000E9AE4 File Offset: 0x000E7CE4
		public static ArrayPool<T> Shared { get; } = new TlsOverPerCoreLockedStacksArrayPool<T>();

		// Token: 0x06003D55 RID: 15701
		public abstract T[] Rent(int minimumLength);

		// Token: 0x06003D56 RID: 15702
		public abstract void Return(T[] array, bool clearArray = false);
	}
}
