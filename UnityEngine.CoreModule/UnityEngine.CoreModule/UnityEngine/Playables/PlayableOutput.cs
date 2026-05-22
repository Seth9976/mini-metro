using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000288 RID: 648
	[RequiredByNativeCode]
	public struct PlayableOutput : IEquatable<PlayableOutput>
	{
		// Token: 0x0600098D RID: 2445 RVA: 0x00015F4F File Offset: 0x0001414F
		[VisibleToOtherModules]
		internal PlayableOutput(PlayableOutputHandle handle)
		{
			this.m_Handle = handle;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00015F5C File Offset: 0x0001415C
		public PlayableOutputHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00015F74 File Offset: 0x00014174
		public bool Equals(PlayableOutput other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x04000769 RID: 1897
		private PlayableOutputHandle m_Handle;

		// Token: 0x0400076A RID: 1898
		private static readonly PlayableOutput m_NullPlayableOutput = new PlayableOutput(PlayableOutputHandle.Null);
	}
}
