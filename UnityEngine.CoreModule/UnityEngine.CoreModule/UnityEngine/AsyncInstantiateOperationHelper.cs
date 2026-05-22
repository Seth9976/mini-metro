using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000FB RID: 251
	[RequiredByNativeCode]
	internal class AsyncInstantiateOperationHelper
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x0000E23A File Offset: 0x0000C43A
		[RequiredByNativeCode]
		public static void SetAsyncInstantiateOperationResult(AsyncInstantiateOperation op, Object[] result)
		{
			op.m_Result = result;
		}
	}
}
