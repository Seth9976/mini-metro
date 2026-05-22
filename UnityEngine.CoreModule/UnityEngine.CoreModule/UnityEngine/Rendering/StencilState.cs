using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000276 RID: 630
	public struct StencilState : IEquatable<StencilState>
	{
		// Token: 0x170001B0 RID: 432
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x00015665 File Offset: 0x00013865
		public bool enabled
		{
			set
			{
				this.m_Enabled = Convert.ToByte(value);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x00015674 File Offset: 0x00013874
		public byte readMask
		{
			set
			{
				this.m_ReadMask = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x0001567E File Offset: 0x0001387E
		public byte writeMask
		{
			set
			{
				this.m_WriteMask = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x00015688 File Offset: 0x00013888
		public CompareFunction compareFunctionFront
		{
			set
			{
				this.m_CompareFunctionFront = (byte)value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x00015693 File Offset: 0x00013893
		public StencilOp passOperationFront
		{
			set
			{
				this.m_PassOperationFront = (byte)value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x0001569E File Offset: 0x0001389E
		public StencilOp failOperationFront
		{
			set
			{
				this.m_FailOperationFront = (byte)value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x000156A9 File Offset: 0x000138A9
		public StencilOp zFailOperationFront
		{
			set
			{
				this.m_ZFailOperationFront = (byte)value;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x000156B4 File Offset: 0x000138B4
		public CompareFunction compareFunctionBack
		{
			set
			{
				this.m_CompareFunctionBack = (byte)value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x000156BF File Offset: 0x000138BF
		public StencilOp passOperationBack
		{
			set
			{
				this.m_PassOperationBack = (byte)value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x000156CA File Offset: 0x000138CA
		public StencilOp failOperationBack
		{
			set
			{
				this.m_FailOperationBack = (byte)value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x000156D5 File Offset: 0x000138D5
		public StencilOp zFailOperationBack
		{
			set
			{
				this.m_ZFailOperationBack = (byte)value;
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000156E0 File Offset: 0x000138E0
		public bool Equals(StencilState other)
		{
			return this.m_Enabled == other.m_Enabled && this.m_ReadMask == other.m_ReadMask && this.m_WriteMask == other.m_WriteMask && this.m_CompareFunctionFront == other.m_CompareFunctionFront && this.m_PassOperationFront == other.m_PassOperationFront && this.m_FailOperationFront == other.m_FailOperationFront && this.m_ZFailOperationFront == other.m_ZFailOperationFront && this.m_CompareFunctionBack == other.m_CompareFunctionBack && this.m_PassOperationBack == other.m_PassOperationBack && this.m_FailOperationBack == other.m_FailOperationBack && this.m_ZFailOperationBack == other.m_ZFailOperationBack;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00015798 File Offset: 0x00013998
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is StencilState && this.Equals((StencilState)obj);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000157D0 File Offset: 0x000139D0
		public override int GetHashCode()
		{
			int num = this.m_Enabled.GetHashCode();
			num = (num * 397) ^ this.m_ReadMask.GetHashCode();
			num = (num * 397) ^ this.m_WriteMask.GetHashCode();
			num = (num * 397) ^ this.m_CompareFunctionFront.GetHashCode();
			num = (num * 397) ^ this.m_PassOperationFront.GetHashCode();
			num = (num * 397) ^ this.m_FailOperationFront.GetHashCode();
			num = (num * 397) ^ this.m_ZFailOperationFront.GetHashCode();
			num = (num * 397) ^ this.m_CompareFunctionBack.GetHashCode();
			num = (num * 397) ^ this.m_PassOperationBack.GetHashCode();
			num = (num * 397) ^ this.m_FailOperationBack.GetHashCode();
			return (num * 397) ^ this.m_ZFailOperationBack.GetHashCode();
		}

		// Token: 0x0400070E RID: 1806
		private byte m_Enabled;

		// Token: 0x0400070F RID: 1807
		private byte m_ReadMask;

		// Token: 0x04000710 RID: 1808
		private byte m_WriteMask;

		// Token: 0x04000711 RID: 1809
		private byte m_Padding;

		// Token: 0x04000712 RID: 1810
		private byte m_CompareFunctionFront;

		// Token: 0x04000713 RID: 1811
		private byte m_PassOperationFront;

		// Token: 0x04000714 RID: 1812
		private byte m_FailOperationFront;

		// Token: 0x04000715 RID: 1813
		private byte m_ZFailOperationFront;

		// Token: 0x04000716 RID: 1814
		private byte m_CompareFunctionBack;

		// Token: 0x04000717 RID: 1815
		private byte m_PassOperationBack;

		// Token: 0x04000718 RID: 1816
		private byte m_FailOperationBack;

		// Token: 0x04000719 RID: 1817
		private byte m_ZFailOperationBack;
	}
}
