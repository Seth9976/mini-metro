using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000287 RID: 647
	[NativeHeader("Runtime/Export/Director/PlayableHandle.bindings.h")]
	[UsedByNativeCode]
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[NativeHeader("Runtime/Director/Core/HPlayableGraph.h")]
	public struct PlayableHandle : IEquatable<PlayableHandle>
	{
		// Token: 0x06000981 RID: 2433 RVA: 0x00015E28 File Offset: 0x00014028
		[VisibleToOtherModules]
		internal bool IsPlayableOfType<T>()
		{
			return this.GetPlayableType() == typeof(T);
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x00015E50 File Offset: 0x00014050
		public static PlayableHandle Null
		{
			get
			{
				return PlayableHandle.m_Null;
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00015E68 File Offset: 0x00014068
		public static bool operator ==(PlayableHandle x, PlayableHandle y)
		{
			return PlayableHandle.CompareVersion(x, y);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00015E84 File Offset: 0x00014084
		public override bool Equals(object p)
		{
			return p is PlayableHandle && this.Equals((PlayableHandle)p);
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00015EB0 File Offset: 0x000140B0
		public bool Equals(PlayableHandle other)
		{
			return PlayableHandle.CompareVersion(this, other);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00015ED0 File Offset: 0x000140D0
		public override int GetHashCode()
		{
			return this.m_Handle.GetHashCode() ^ this.m_Version.GetHashCode();
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00015EFC File Offset: 0x000140FC
		internal static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs)
		{
			return lhs.m_Handle == rhs.m_Handle && lhs.m_Version == rhs.m_Version;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00015F32 File Offset: 0x00014132
		[VisibleToOtherModules]
		internal bool IsValid()
		{
			return PlayableHandle.IsValid_Injected(ref this);
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00015F3A File Offset: 0x0001413A
		[FreeFunction("PlayableHandleBindings::GetPlayableType", HasExplicitThis = true, ThrowsException = true)]
		[VisibleToOtherModules]
		internal Type GetPlayableType()
		{
			return PlayableHandle.GetPlayableType_Injected(ref this);
		}

		// Token: 0x0600098B RID: 2443
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsValid_Injected(ref PlayableHandle _unity_self);

		// Token: 0x0600098C RID: 2444
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Type GetPlayableType_Injected(ref PlayableHandle _unity_self);

		// Token: 0x04000766 RID: 1894
		internal IntPtr m_Handle;

		// Token: 0x04000767 RID: 1895
		internal uint m_Version;

		// Token: 0x04000768 RID: 1896
		private static readonly PlayableHandle m_Null = default(PlayableHandle);
	}
}
