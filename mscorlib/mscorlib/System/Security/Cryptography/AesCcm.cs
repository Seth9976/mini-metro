using System;

namespace System.Security.Cryptography
{
	// Token: 0x020003CD RID: 973
	public sealed class AesCcm : IDisposable
	{
		// Token: 0x0600216F RID: 8559 RVA: 0x00089546 File Offset: 0x00087746
		public AesCcm(byte[] key)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x00089546 File Offset: 0x00087746
		public AesCcm(ReadOnlySpan<byte> key)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x00014F8B File Offset: 0x0001318B
		public static KeySizes NonceByteSizes
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06002172 RID: 8562 RVA: 0x00014F8B File Offset: 0x0001318B
		public static KeySizes TagByteSizes
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x00014F8B File Offset: 0x0001318B
		public void Decrypt(byte[] nonce, byte[] ciphertext, byte[] tag, byte[] plaintext, byte[] associatedData = null)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x00014F8B File Offset: 0x0001318B
		public void Decrypt(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, Span<byte> plaintext, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dispose()
		{
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x00014F8B File Offset: 0x0001318B
		public void Encrypt(byte[] nonce, byte[] plaintext, byte[] ciphertext, byte[] tag, byte[] associatedData = null)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x00014F8B File Offset: 0x0001318B
		public void Encrypt(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, Span<byte> ciphertext, Span<byte> tag, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
		{
			throw new PlatformNotSupportedException();
		}
	}
}
