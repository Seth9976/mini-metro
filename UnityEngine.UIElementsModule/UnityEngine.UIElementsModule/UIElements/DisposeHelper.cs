using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000140 RID: 320
	internal class DisposeHelper
	{
		// Token: 0x060008F1 RID: 2289 RVA: 0x00029497 File Offset: 0x00027697
		public static void NotifyDisposedUsed(IDisposable disposable)
		{
			Debug.LogError("An instance of type '" + disposable.GetType().FullName + "' is being used although it has been disposed.");
		}
	}
}
