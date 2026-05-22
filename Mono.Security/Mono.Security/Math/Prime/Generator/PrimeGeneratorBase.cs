using System;

namespace Mono.Math.Prime.Generator
{
	// Token: 0x02000072 RID: 114
	public abstract class PrimeGeneratorBase
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00013617 File Offset: 0x00011817
		public virtual ConfidenceFactor Confidence
		{
			get
			{
				return ConfidenceFactor.Medium;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0001361A File Offset: 0x0001181A
		public virtual PrimalityTest PrimalityTest
		{
			get
			{
				return new PrimalityTest(PrimalityTests.RabinMillerTest);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00013628 File Offset: 0x00011828
		public virtual int TrialDivisionBounds
		{
			get
			{
				return 4000;
			}
		}

		// Token: 0x06000333 RID: 819
		public abstract BigInteger GenerateNewPrime(int bits);
	}
}
