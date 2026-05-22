using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000033 RID: 51
	[RequiredByNativeCode]
	[NativeAsStruct]
	[NativeConditional("ENABLE_PROFILER")]
	[StructLayout(0)]
	public class AsyncReadManagerMetricsFilters
	{
		// Token: 0x040000A4 RID: 164
		[NativeName("typeIDs")]
		internal ulong[] TypeIDs;

		// Token: 0x040000A5 RID: 165
		[NativeName("states")]
		internal ProcessingState[] States;

		// Token: 0x040000A6 RID: 166
		[NativeName("readTypes")]
		internal FileReadType[] ReadTypes;

		// Token: 0x040000A7 RID: 167
		[NativeName("priorityLevels")]
		internal Priority[] PriorityLevels;

		// Token: 0x040000A8 RID: 168
		[NativeName("subsystems")]
		internal AssetLoadingSubsystem[] Subsystems;
	}
}
