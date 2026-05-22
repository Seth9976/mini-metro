using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000EC RID: 236
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	[UsedByNativeCode]
	public class InspectorNameAttribute : PropertyAttribute
	{
		// Token: 0x04000485 RID: 1157
		public readonly string displayName;
	}
}
