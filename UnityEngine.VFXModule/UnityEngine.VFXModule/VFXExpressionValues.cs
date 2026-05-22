using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.VFX
{
	// Token: 0x02000003 RID: 3
	[RequiredByNativeCode]
	[NativeType(Header = "Modules/VFX/Public/VFXExpressionValues.h")]
	[StructLayout(0)]
	public class VFXExpressionValues
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002175 File Offset: 0x00000375
		private VFXExpressionValues()
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002180 File Offset: 0x00000380
		[RequiredByNativeCode]
		internal static VFXExpressionValues CreateExpressionValuesWrapper(IntPtr ptr)
		{
			return new VFXExpressionValues
			{
				m_Ptr = ptr
			};
		}

		// Token: 0x04000004 RID: 4
		internal IntPtr m_Ptr;
	}
}
