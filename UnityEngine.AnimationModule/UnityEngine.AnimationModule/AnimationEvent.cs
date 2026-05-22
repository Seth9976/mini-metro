using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	[RequiredByNativeCode]
	[Serializable]
	[StructLayout(0)]
	public sealed class AnimationEvent
	{
		// Token: 0x06000010 RID: 16 RVA: 0x0000205C File Offset: 0x0000025C
		public AnimationEvent()
		{
			this.m_Time = 0f;
			this.m_FunctionName = "";
			this.m_StringParameter = "";
			this.m_ObjectReferenceParameter = null;
			this.m_FloatParameter = 0f;
			this.m_IntParameter = 0;
			this.m_MessageOptions = 0;
			this.m_Source = AnimationEventSource.NoSource;
			this.m_StateSender = null;
		}

		// Token: 0x04000005 RID: 5
		internal float m_Time;

		// Token: 0x04000006 RID: 6
		internal string m_FunctionName;

		// Token: 0x04000007 RID: 7
		internal string m_StringParameter;

		// Token: 0x04000008 RID: 8
		internal Object m_ObjectReferenceParameter;

		// Token: 0x04000009 RID: 9
		internal float m_FloatParameter;

		// Token: 0x0400000A RID: 10
		internal int m_IntParameter;

		// Token: 0x0400000B RID: 11
		internal int m_MessageOptions;

		// Token: 0x0400000C RID: 12
		internal AnimationEventSource m_Source;

		// Token: 0x0400000D RID: 13
		internal AnimationState m_StateSender;

		// Token: 0x0400000E RID: 14
		internal AnimatorStateInfo m_AnimatorStateInfo;

		// Token: 0x0400000F RID: 15
		internal AnimatorClipInfo m_AnimatorClipInfo;
	}
}
