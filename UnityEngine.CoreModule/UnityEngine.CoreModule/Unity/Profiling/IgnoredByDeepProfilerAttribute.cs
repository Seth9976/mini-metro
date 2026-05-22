using System;
using UnityEngine.Scripting;

namespace Unity.Profiling
{
	// Token: 0x02000019 RID: 25
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method, AllowMultiple = false)]
	[RequiredByNativeCode]
	public sealed class IgnoredByDeepProfilerAttribute : Attribute
	{
	}
}
