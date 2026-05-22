using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeClass("ContactFilter", "struct ContactFilter;")]
	[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
	[Serializable]
	public struct ContactFilter2D
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000024B3 File Offset: 0x000006B3
		private void CheckConsistency()
		{
			ContactFilter2D.CheckConsistency_Injected(ref this);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000024BB File Offset: 0x000006BB
		public void SetLayerMask(LayerMask layerMask)
		{
			this.layerMask = layerMask;
			this.useLayerMask = true;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000024CC File Offset: 0x000006CC
		public void SetDepth(float minDepth, float maxDepth)
		{
			this.minDepth = minDepth;
			this.maxDepth = maxDepth;
			this.useDepth = true;
			this.CheckConsistency();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000024EC File Offset: 0x000006EC
		internal static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth)
		{
			ContactFilter2D contactFilter2D = default(ContactFilter2D);
			contactFilter2D.useTriggers = Physics2D.queriesHitTriggers;
			contactFilter2D.SetLayerMask(layerMask);
			contactFilter2D.SetDepth(minDepth, maxDepth);
			return contactFilter2D;
		}

		// Token: 0x06000029 RID: 41
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void CheckConsistency_Injected(ref ContactFilter2D _unity_self);

		// Token: 0x04000003 RID: 3
		[NativeName("m_UseTriggers")]
		public bool useTriggers;

		// Token: 0x04000004 RID: 4
		[NativeName("m_UseLayerMask")]
		public bool useLayerMask;

		// Token: 0x04000005 RID: 5
		[NativeName("m_UseDepth")]
		public bool useDepth;

		// Token: 0x04000006 RID: 6
		[NativeName("m_UseOutsideDepth")]
		public bool useOutsideDepth;

		// Token: 0x04000007 RID: 7
		[NativeName("m_UseNormalAngle")]
		public bool useNormalAngle;

		// Token: 0x04000008 RID: 8
		[NativeName("m_UseOutsideNormalAngle")]
		public bool useOutsideNormalAngle;

		// Token: 0x04000009 RID: 9
		[NativeName("m_LayerMask")]
		public LayerMask layerMask;

		// Token: 0x0400000A RID: 10
		[NativeName("m_MinDepth")]
		public float minDepth;

		// Token: 0x0400000B RID: 11
		[NativeName("m_MaxDepth")]
		public float maxDepth;

		// Token: 0x0400000C RID: 12
		[NativeName("m_MinNormalAngle")]
		public float minNormalAngle;

		// Token: 0x0400000D RID: 13
		[NativeName("m_MaxNormalAngle")]
		public float maxNormalAngle;
	}
}
