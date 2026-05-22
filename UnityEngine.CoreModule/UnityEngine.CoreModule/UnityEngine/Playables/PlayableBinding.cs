using System;
using UnityEngine.Bindings;

namespace UnityEngine.Playables
{
	// Token: 0x02000284 RID: 644
	public struct PlayableBinding
	{
		// Token: 0x0400075E RID: 1886
		private string m_StreamName;

		// Token: 0x0400075F RID: 1887
		private Object m_SourceObject;

		// Token: 0x04000760 RID: 1888
		private Type m_SourceBindingType;

		// Token: 0x04000761 RID: 1889
		private PlayableBinding.CreateOutputMethod m_CreateOutputMethod;

		// Token: 0x04000762 RID: 1890
		public static readonly PlayableBinding[] None = new PlayableBinding[0];

		// Token: 0x04000763 RID: 1891
		public static readonly double DefaultDuration = double.PositiveInfinity;

		// Token: 0x02000285 RID: 645
		// (Invoke) Token: 0x06000980 RID: 2432
		[VisibleToOtherModules]
		internal delegate PlayableOutput CreateOutputMethod(PlayableGraph graph, string name);
	}
}
