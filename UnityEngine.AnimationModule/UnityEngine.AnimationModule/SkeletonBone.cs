using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000D RID: 13
	[NativeType(CodegenOptions.Custom, "MonoSkeletonBone")]
	[RequiredByNativeCode]
	[NativeHeader("Modules/Animation/HumanDescription.h")]
	public struct SkeletonBone
	{
		// Token: 0x04000024 RID: 36
		[NativeName("m_Name")]
		public string name;

		// Token: 0x04000025 RID: 37
		[NativeName("m_ParentName")]
		internal string parentName;

		// Token: 0x04000026 RID: 38
		[NativeName("m_Position")]
		public Vector3 position;

		// Token: 0x04000027 RID: 39
		[NativeName("m_Rotation")]
		public Quaternion rotation;

		// Token: 0x04000028 RID: 40
		[NativeName("m_Scale")]
		public Vector3 scale;
	}
}
