using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200027F RID: 639
	public struct EasingFunction : IEquatable<EasingFunction>
	{
		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0004AEF1 File Offset: 0x000490F1
		public EasingMode mode
		{
			get
			{
				return this.m_Mode;
			}
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0004AEF9 File Offset: 0x000490F9
		public EasingFunction(EasingMode mode)
		{
			this.m_Mode = mode;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0004AF04 File Offset: 0x00049104
		public static implicit operator EasingFunction(EasingMode easingMode)
		{
			return new EasingFunction(easingMode);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0004AF1C File Offset: 0x0004911C
		public static bool operator ==(EasingFunction lhs, EasingFunction rhs)
		{
			return lhs.m_Mode == rhs.m_Mode;
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0004AF3C File Offset: 0x0004913C
		public bool Equals(EasingFunction other)
		{
			return other == this;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0004AF5C File Offset: 0x0004915C
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is EasingFunction)
			{
				EasingFunction easingFunction = (EasingFunction)obj;
				flag = this.Equals(easingFunction);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0004AF88 File Offset: 0x00049188
		public override string ToString()
		{
			return this.m_Mode.ToString();
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0004AFAC File Offset: 0x000491AC
		public override int GetHashCode()
		{
			return (int)this.m_Mode;
		}

		// Token: 0x040008B0 RID: 2224
		private EasingMode m_Mode;
	}
}
