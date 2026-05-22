using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000121 RID: 289
	[NativeHeader("Runtime/BaseClasses/TagManager.h")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeHeader("Runtime/BaseClasses/BitField.h")]
	[NativeClass("BitField", "struct BitField;")]
	public struct LayerMask
	{
		// Token: 0x06000623 RID: 1571 RVA: 0x0000F680 File Offset: 0x0000D880
		public static implicit operator int(LayerMask mask)
		{
			return mask.m_Mask;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0000F698 File Offset: 0x0000D898
		public static implicit operator LayerMask(int intVal)
		{
			LayerMask layerMask;
			layerMask.m_Mask = intVal;
			return layerMask;
		}

		// Token: 0x040004CE RID: 1230
		[NativeName("m_Bits")]
		private int m_Mask;
	}
}
