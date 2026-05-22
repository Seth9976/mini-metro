using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E8 RID: 744
	internal struct Hashes
	{
		// Token: 0x04000A56 RID: 2646
		public const int kSize = 4;

		// Token: 0x04000A57 RID: 2647
		[FixedBuffer(typeof(int), 4)]
		public Hashes.<hashes>e__FixedBuffer hashes;

		// Token: 0x020002E9 RID: 745
		[UnsafeValueType]
		[CompilerGenerated]
		[StructLayout(0, Size = 16)]
		public struct <hashes>e__FixedBuffer
		{
			// Token: 0x04000A58 RID: 2648
			public int FixedElementField;
		}
	}
}
