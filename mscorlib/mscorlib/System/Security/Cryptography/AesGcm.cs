using System;

namespace System.Security.Cryptography
{
	// Token: 0x020003CE RID: 974
	public sealed class AesGcm : IDisposable
	{
		// Token: 0x06002178 RID: 8568 RVA: 0x00089546 File Offset: 0x00087746
		public AesGcm(byte[] key)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x00089546 File Offset: 0x00087746
		public AesGcm(ReadOnlySpan<byte> key)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x0600217A RID: 8570 RVA: 0x00014F8B File Offset: 0x0001318B
		public static KeySizes NonceByteSizes
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x00014F8B File Offset: 0x0001318B
		public static KeySizes TagByteSizes
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x00014F8B File Offset: 0x0001318B
		public void Decrypt(byte[] nonce, byte[] ciphertext, byte[] tag, byte[] plaintext, byte[] associatedData = null)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x00014F8B File Offset: 0x0001318B
		public void Decrypt(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, Span<byte> plaintext, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dispose()
		{
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x00014F8B File Offset: 0x0001318B
		public void Encrypt(byte[] nonce, byte[] plaintext, byte[] ciphertext, byte[] tag, byte[] associatedData = null)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x00014F8B File Offset: 0x0001318B
		public void Encrypt(ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, Span<byte> ciphertext, Span<byte> tag, ReadOnlySpan<byte> associatedData = default(ReadOnlySpan<byte>))
		{
			throw new PlatformNotSupportedException();
		}
	}
}
