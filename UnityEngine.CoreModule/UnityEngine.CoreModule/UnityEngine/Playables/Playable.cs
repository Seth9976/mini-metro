using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000281 RID: 641
	[RequiredByNativeCode]
	public struct Playable : IEquatable<Playable>
	{
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x00015CF0 File Offset: 0x00013EF0
		public static Playable Null
		{
			get
			{
				return Playable.m_NullPlayable;
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00015D07 File Offset: 0x00013F07
		[VisibleToOtherModules]
		internal Playable(PlayableHandle handle)
		{
			this.m_Handle = handle;
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00015D14 File Offset: 0x00013F14
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x00015D2C File Offset: 0x00013F2C
		public bool Equals(Playable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x0400075C RID: 1884
		private PlayableHandle m_Handle;

		// Token: 0x0400075D RID: 1885
		private static readonly Playable m_NullPlayable = new Playable(PlayableHandle.Null);
	}
}
