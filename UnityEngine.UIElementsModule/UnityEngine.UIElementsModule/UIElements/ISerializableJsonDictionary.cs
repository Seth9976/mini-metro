using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200022F RID: 559
	internal interface ISerializableJsonDictionary
	{
		// Token: 0x06000DFF RID: 3583
		void Set<T>(string key, T value) where T : class;

		// Token: 0x06000E00 RID: 3584
		T Get<T>(string key) where T : class;

		// Token: 0x06000E01 RID: 3585
		void Overwrite(object obj, string key);

		// Token: 0x06000E02 RID: 3586
		bool ContainsKey(string key);
	}
}
