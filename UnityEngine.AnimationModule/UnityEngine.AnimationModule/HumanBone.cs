using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000F RID: 15
	[RequiredByNativeCode]
	[NativeHeader("Modules/Animation/HumanDescription.h")]
	[NativeType(CodegenOptions.Custom, "MonoHumanBone")]
	public struct HumanBone
	{
		// Token: 0x0400002E RID: 46
		private string m_BoneName;

		// Token: 0x0400002F RID: 47
		private string m_HumanName;

		// Token: 0x04000030 RID: 48
		[NativeName("m_Limit")]
		public HumanLimit limit;
	}
}
