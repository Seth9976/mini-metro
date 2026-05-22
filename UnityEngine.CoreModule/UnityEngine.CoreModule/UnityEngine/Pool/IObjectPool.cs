using System;

namespace UnityEngine.Pool
{
	// Token: 0x0200023B RID: 571
	public interface IObjectPool<T> where T : class
	{
		// Token: 0x06000892 RID: 2194
		void Release(T element);
	}
}
