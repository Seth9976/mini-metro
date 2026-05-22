using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000143 RID: 323
	[RequiredByNativeCode]
	public interface ISerializationCallbackReceiver
	{
		// Token: 0x060006AB RID: 1707
		[RequiredByNativeCode]
		void OnBeforeSerialize();

		// Token: 0x060006AC RID: 1708
		[RequiredByNativeCode]
		void OnAfterDeserialize();
	}
}
