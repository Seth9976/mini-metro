using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000289 RID: 649
	[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[UsedByNativeCode]
	[NativeHeader("Runtime/Export/Director/PlayableOutputHandle.bindings.h")]
	public struct PlayableOutputHandle : IEquatable<PlayableOutputHandle>
	{
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00015FAC File Offset: 0x000141AC
		public static PlayableOutputHandle Null
		{
			get
			{
				return PlayableOutputHandle.m_Null;
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00015FC4 File Offset: 0x000141C4
		public override int GetHashCode()
		{
			return this.m_Handle.GetHashCode() ^ this.m_Version.GetHashCode();
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00015FF0 File Offset: 0x000141F0
		public static bool operator ==(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
		{
			return PlayableOutputHandle.CompareVersion(lhs, rhs);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0001600C File Offset: 0x0001420C
		public override bool Equals(object p)
		{
			return p is PlayableOutputHandle && this.Equals((PlayableOutputHandle)p);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00016038 File Offset: 0x00014238
		public bool Equals(PlayableOutputHandle other)
		{
			return PlayableOutputHandle.CompareVersion(this, other);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00016058 File Offset: 0x00014258
		internal static bool CompareVersion(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
		{
			return lhs.m_Handle == rhs.m_Handle && lhs.m_Version == rhs.m_Version;
		}

		// Token: 0x0400076B RID: 1899
		internal IntPtr m_Handle;

		// Token: 0x0400076C RID: 1900
		internal uint m_Version;

		// Token: 0x0400076D RID: 1901
		private static readonly PlayableOutputHandle m_Null = default(PlayableOutputHandle);
	}
}
