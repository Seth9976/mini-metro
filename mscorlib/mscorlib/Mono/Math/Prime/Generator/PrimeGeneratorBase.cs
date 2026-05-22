using System;

namespace Mono.Math.Prime.Generator
{
	// Token: 0x02000079 RID: 121
	internal abstract class PrimeGeneratorBase
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000FB97 File Offset: 0x0000DD97
		public virtual ConfidenceFactor Confidence
		{
			get
			{
				return ConfidenceFactor.Medium;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000FB9A File Offset: 0x0000DD9A
		public virtual PrimalityTest PrimalityTest
		{
			get
			{
				return new PrimalityTest(PrimalityTests.RabinMillerTest);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000FBA8 File Offset: 0x0000DDA8
		public virtual int TrialDivisionBounds
		{
			get
			{
				return 4000;
			}
		}

		// Token: 0x06000260 RID: 608
		public abstract BigInteger GenerateNewPrime(int bits);
	}
}
