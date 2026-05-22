using System;
using Metro;
using UnityEngine;

// Token: 0x02000314 RID: 788
public class Randomator
{
	// Token: 0x0600215B RID: 8539 RVA: 0x000D7BFA File Offset: 0x000D5DFA
	public Randomator()
	{
		this.seed = (uint)global::UnityEngine.Random.Range(0f, 4.2949673E+09f);
	}

	// Token: 0x0600215C RID: 8540 RVA: 0x000D7C1F File Offset: 0x000D5E1F
	public Randomator(uint seed)
	{
		this.seed = seed;
	}

	// Token: 0x0600215D RID: 8541 RVA: 0x000D7C35 File Offset: 0x000D5E35
	public void Seed(uint newSeed)
	{
		this.seed = newSeed & 2147483647U;
	}

	// Token: 0x0600215E RID: 8542 RVA: 0x000D7C44 File Offset: 0x000D5E44
	public uint GetSeed()
	{
		return this.seed;
	}

	// Token: 0x0600215F RID: 8543 RVA: 0x000D7C4C File Offset: 0x000D5E4C
	public int Generate()
	{
		this.seed = (this.seed * 1103515245U + 12345U) & 2147483647U;
		return (int)this.seed;
	}

	// Token: 0x06002160 RID: 8544 RVA: 0x000D7C72 File Offset: 0x000D5E72
	public int Range(int maximum)
	{
		return this.Range(0, maximum);
	}

	// Token: 0x06002161 RID: 8545 RVA: 0x000D7C7C File Offset: 0x000D5E7C
	public int Range(int minimum, int maximum)
	{
		global::Metro.Debug.Assert(maximum > minimum);
		return minimum + this.Generate() % (maximum - minimum);
	}

	// Token: 0x06002162 RID: 8546 RVA: 0x000D7C93 File Offset: 0x000D5E93
	public float Range(float maximum)
	{
		return this.Range(0f, maximum);
	}

	// Token: 0x06002163 RID: 8547 RVA: 0x000D7CA1 File Offset: 0x000D5EA1
	public float Range(float minimum, float maximum)
	{
		global::Metro.Debug.Assert(maximum > minimum);
		return Math.Min(maximum, minimum + (maximum - minimum) * ((float)this.Range(0, int.MaxValue) / 2.1474836E+09f));
	}

	// Token: 0x04001659 RID: 5721
	private uint seed = 1U;

	// Token: 0x0400165A RID: 5722
	private const uint a = 1103515245U;

	// Token: 0x0400165B RID: 5723
	private const uint c = 12345U;

	// Token: 0x0400165C RID: 5724
	private const uint m = 2147483648U;
}
