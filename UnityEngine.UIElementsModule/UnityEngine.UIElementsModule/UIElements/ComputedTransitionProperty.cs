using System;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000279 RID: 633
	internal struct ComputedTransitionProperty
	{
		// Token: 0x0400087A RID: 2170
		public StylePropertyId id;

		// Token: 0x0400087B RID: 2171
		public int durationMs;

		// Token: 0x0400087C RID: 2172
		public int delayMs;

		// Token: 0x0400087D RID: 2173
		public Func<float, float> easingCurve;
	}
}
