using System;
using System.Security.Cryptography;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200005B RID: 91
	public class ARC4Managed : RC4, ICryptoTransform, IDisposable
	{
		// Token: 0x06000253 RID: 595 RVA: 0x0000DC59 File Offset: 0x0000BE59
		public ARC4Managed()
		{
			this.state = new byte[256];
			this.m_disposed = false;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000DC78 File Offset: 0x0000BE78
		~ARC4Managed()
		{
			this.Dispose(true);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000DCA8 File Offset: 0x0000BEA8
		protected override void Dispose(bool disposing)
		{
			if (!this.m_disposed)
			{
				this.x = 0;
				this.y = 0;
				if (this.key != null)
				{
					Array.Clear(this.key, 0, this.key.Length);
					this.key = null;
				}
				Array.Clear(this.state, 0, this.state.Length);
				this.state = null;
				GC.SuppressFinalize(this);
				this.m_disposed = true;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000DD16 File Offset: 0x0000BF16
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000DD38 File Offset: 0x0000BF38
		public override byte[] Key
		{
			get
			{
				if (this.KeyValue == null)
				{
					this.GenerateKey();
				}
				return (byte[])this.KeyValue.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Key");
				}
				this.KeyValue = (this.key = (byte[])value.Clone());
				this.KeySetup(this.key);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000DD79 File Offset: 0x0000BF79
		public bool CanReuseTransform
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000DD7C File Offset: 0x0000BF7C
		public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgvIV)
		{
			this.Key = rgbKey;
			return this;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000DD86 File Offset: 0x0000BF86
		public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgvIV)
		{
			this.Key = rgbKey;
			return this.CreateEncryptor();
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000DD95 File Offset: 0x0000BF95
		public override void GenerateIV()
		{
			this.IV = new byte[0];
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000DDA3 File Offset: 0x0000BFA3
		public override void GenerateKey()
		{
			this.KeyValue = KeyBuilder.Key(this.KeySizeValue >> 3);
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		public bool CanTransformMultipleBlocks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		public int InputBlockSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		public int OutputBlockSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000DDBC File Offset: 0x0000BFBC
		private void KeySetup(byte[] key)
		{
			byte b = 0;
			byte b2 = 0;
			for (int i = 0; i < 256; i++)
			{
				this.state[i] = (byte)i;
			}
			this.x = 0;
			this.y = 0;
			for (int j = 0; j < 256; j++)
			{
				b2 = key[(int)b] + this.state[j] + b2;
				byte b3 = this.state[j];
				this.state[j] = this.state[(int)b2];
				this.state[(int)b2] = b3;
				b = (byte)((int)(b + 1) % key.Length);
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000DE44 File Offset: 0x0000C044
		private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			if (inputBuffer == null)
			{
				throw new ArgumentNullException("inputBuffer");
			}
			if (inputOffset < 0)
			{
				throw new ArgumentOutOfRangeException("inputOffset", "< 0");
			}
			if (inputCount < 0)
			{
				throw new ArgumentOutOfRangeException("inputCount", "< 0");
			}
			if (inputOffset > inputBuffer.Length - inputCount)
			{
				throw new ArgumentException(Locale.GetText("Overflow"), "inputBuffer");
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000DEA4 File Offset: 0x0000C0A4
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			this.CheckInput(inputBuffer, inputOffset, inputCount);
			if (outputBuffer == null)
			{
				throw new ArgumentNullException("outputBuffer");
			}
			if (outputOffset < 0)
			{
				throw new ArgumentOutOfRangeException("outputOffset", "< 0");
			}
			if (outputOffset > outputBuffer.Length - inputCount)
			{
				throw new ArgumentException(Locale.GetText("Overflow"), "outputBuffer");
			}
			return this.InternalTransformBlock(inputBuffer, inputOffset, inputCount, outputBuffer, outputOffset);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000DF0C File Offset: 0x0000C10C
		private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			for (int i = 0; i < inputCount; i++)
			{
				this.x += 1;
				this.y = this.state[(int)this.x] + this.y;
				byte b = this.state[(int)this.x];
				this.state[(int)this.x] = this.state[(int)this.y];
				this.state[(int)this.y] = b;
				byte b2 = this.state[(int)this.x] + this.state[(int)this.y];
				outputBuffer[outputOffset + i] = inputBuffer[inputOffset + i] ^ this.state[(int)b2];
			}
			return inputCount;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000DFC0 File Offset: 0x0000C1C0
		public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			this.CheckInput(inputBuffer, inputOffset, inputCount);
			byte[] array = new byte[inputCount];
			this.InternalTransformBlock(inputBuffer, inputOffset, inputCount, array, 0);
			return array;
		}

		// Token: 0x04000265 RID: 613
		private byte[] key;

		// Token: 0x04000266 RID: 614
		private byte[] state;

		// Token: 0x04000267 RID: 615
		private byte x;

		// Token: 0x04000268 RID: 616
		private byte y;

		// Token: 0x04000269 RID: 617
		private bool m_disposed;
	}
}
