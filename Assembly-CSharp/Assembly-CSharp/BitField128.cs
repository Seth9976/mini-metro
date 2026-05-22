using System;

// Token: 0x02000138 RID: 312
public struct BitField128
{
	// Token: 0x06000D50 RID: 3408 RVA: 0x0004F2AC File Offset: 0x0004D4AC
	public void Clear()
	{
		this.low = 0UL;
		this.high = 0UL;
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x0004F2BE File Offset: 0x0004D4BE
	public bool IsBitSet(int index)
	{
		if (index >= 128)
		{
			return false;
		}
		if (index < 64)
		{
			return (this.low & (1UL << index)) > 0UL;
		}
		return (this.high & (1UL << index - 64)) > 0UL;
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x0004F2F8 File Offset: 0x0004D4F8
	public void SetBit(int index, bool set)
	{
		if (index >= 128)
		{
			return;
		}
		if (index < 64)
		{
			ulong num = 1UL << index;
			this.low = (set ? (this.low | num) : (this.low & ~num));
			return;
		}
		ulong num2 = 1UL << index - 64;
		this.high = (set ? (this.high | num2) : (this.high & ~num2));
	}

	// Token: 0x04000708 RID: 1800
	private ulong low;

	// Token: 0x04000709 RID: 1801
	private ulong high;
}
