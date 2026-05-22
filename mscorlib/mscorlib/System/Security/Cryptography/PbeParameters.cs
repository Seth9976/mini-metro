using System;

namespace System.Security.Cryptography
{
	// Token: 0x020003D1 RID: 977
	public sealed class PbeParameters
	{
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x0008956C File Offset: 0x0008776C
		public PbeEncryptionAlgorithm EncryptionAlgorithm { get; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x00089574 File Offset: 0x00087774
		public HashAlgorithmName HashAlgorithm { get; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x0008957C File Offset: 0x0008777C
		public int IterationCount { get; }

		// Token: 0x06002186 RID: 8582 RVA: 0x00089584 File Offset: 0x00087784
		public PbeParameters(PbeEncryptionAlgorithm encryptionAlgorithm, HashAlgorithmName hashAlgorithm, int iterationCount)
		{
			if (iterationCount < 1)
			{
				throw new ArgumentOutOfRangeException("iterationCount", iterationCount, "Positive number required.");
			}
			this.EncryptionAlgorithm = encryptionAlgorithm;
			this.HashAlgorithm = hashAlgorithm;
			this.IterationCount = iterationCount;
		}
	}
}
