using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000148 RID: 328
	internal abstract class DragAndDropData
	{
		// Token: 0x06000922 RID: 2338
		public abstract object GetGenericData(string key);

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000923 RID: 2339
		public abstract object source { get; }
	}
}
