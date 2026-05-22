using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000297 RID: 663
	internal struct TransitionData : IStyleDataGroup<TransitionData>, IEquatable<TransitionData>
	{
		// Token: 0x06001314 RID: 4884 RVA: 0x00054F38 File Offset: 0x00053138
		public TransitionData Copy()
		{
			return new TransitionData
			{
				transitionDelay = new List<TimeValue>(this.transitionDelay),
				transitionDuration = new List<TimeValue>(this.transitionDuration),
				transitionProperty = new List<StylePropertyName>(this.transitionProperty),
				transitionTimingFunction = new List<EasingFunction>(this.transitionTimingFunction)
			};
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00054F9C File Offset: 0x0005319C
		public void CopyFrom(ref TransitionData other)
		{
			bool flag = this.transitionDelay != other.transitionDelay;
			if (flag)
			{
				this.transitionDelay.Clear();
				this.transitionDelay.AddRange(other.transitionDelay);
			}
			bool flag2 = this.transitionDuration != other.transitionDuration;
			if (flag2)
			{
				this.transitionDuration.Clear();
				this.transitionDuration.AddRange(other.transitionDuration);
			}
			bool flag3 = this.transitionProperty != other.transitionProperty;
			if (flag3)
			{
				this.transitionProperty.Clear();
				this.transitionProperty.AddRange(other.transitionProperty);
			}
			bool flag4 = this.transitionTimingFunction != other.transitionTimingFunction;
			if (flag4)
			{
				this.transitionTimingFunction.Clear();
				this.transitionTimingFunction.AddRange(other.transitionTimingFunction);
			}
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00055080 File Offset: 0x00053280
		public static bool operator ==(TransitionData lhs, TransitionData rhs)
		{
			return lhs.transitionDelay == rhs.transitionDelay && lhs.transitionDuration == rhs.transitionDuration && lhs.transitionProperty == rhs.transitionProperty && lhs.transitionTimingFunction == rhs.transitionTimingFunction;
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x000550D0 File Offset: 0x000532D0
		public bool Equals(TransitionData other)
		{
			return other == this;
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x000550F0 File Offset: 0x000532F0
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is TransitionData && this.Equals((TransitionData)obj);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00055128 File Offset: 0x00053328
		public override int GetHashCode()
		{
			int num = this.transitionDelay.GetHashCode();
			num = (num * 397) ^ this.transitionDuration.GetHashCode();
			num = (num * 397) ^ this.transitionProperty.GetHashCode();
			return (num * 397) ^ this.transitionTimingFunction.GetHashCode();
		}

		// Token: 0x0400096E RID: 2414
		public List<TimeValue> transitionDelay;

		// Token: 0x0400096F RID: 2415
		public List<TimeValue> transitionDuration;

		// Token: 0x04000970 RID: 2416
		public List<StylePropertyName> transitionProperty;

		// Token: 0x04000971 RID: 2417
		public List<EasingFunction> transitionTimingFunction;
	}
}
