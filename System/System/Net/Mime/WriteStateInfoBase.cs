using System;

namespace System.Net.Mime
{
	// Token: 0x020005E2 RID: 1506
	internal class WriteStateInfoBase
	{
		// Token: 0x06002847 RID: 10311 RVA: 0x0009F254 File Offset: 0x0009D454
		internal WriteStateInfoBase()
		{
			this._header = Array.Empty<byte>();
			this._footer = Array.Empty<byte>();
			this._maxLineLength = 70;
			this._buffer = new byte[1024];
			this._currentLineLength = 0;
			this._currentBufferUsed = 0;
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x0009F2A3 File Offset: 0x0009D4A3
		internal int FooterLength
		{
			get
			{
				return this._footer.Length;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002849 RID: 10313 RVA: 0x0009F2AD File Offset: 0x0009D4AD
		internal byte[] Footer
		{
			get
			{
				return this._footer;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x0009F2B5 File Offset: 0x0009D4B5
		internal byte[] Header
		{
			get
			{
				return this._header;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x0009F2BD File Offset: 0x0009D4BD
		internal byte[] Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x0009F2C5 File Offset: 0x0009D4C5
		internal int Length
		{
			get
			{
				return this._currentBufferUsed;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x0009F2CD File Offset: 0x0009D4CD
		internal int CurrentLineLength
		{
			get
			{
				return this._currentLineLength;
			}
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x0009F2D8 File Offset: 0x0009D4D8
		private void EnsureSpaceInBuffer(int moreBytes)
		{
			int num = this.Buffer.Length;
			while (this._currentBufferUsed + moreBytes >= num)
			{
				num *= 2;
			}
			if (num > this.Buffer.Length)
			{
				byte[] array = new byte[num];
				this._buffer.CopyTo(array, 0);
				this._buffer = array;
			}
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x0009F328 File Offset: 0x0009D528
		internal void Append(byte aByte)
		{
			this.EnsureSpaceInBuffer(1);
			byte[] buffer = this.Buffer;
			int currentBufferUsed = this._currentBufferUsed;
			this._currentBufferUsed = currentBufferUsed + 1;
			buffer[currentBufferUsed] = aByte;
			this._currentLineLength++;
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x0009F363 File Offset: 0x0009D563
		internal void Append(params byte[] bytes)
		{
			this.EnsureSpaceInBuffer(bytes.Length);
			bytes.CopyTo(this._buffer, this.Length);
			this._currentLineLength += bytes.Length;
			this._currentBufferUsed += bytes.Length;
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x0009F3A0 File Offset: 0x0009D5A0
		internal void AppendCRLF(bool includeSpace)
		{
			this.AppendFooter();
			this.Append(new byte[] { 13, 10 });
			this._currentLineLength = 0;
			if (includeSpace)
			{
				this.Append(32);
			}
			this.AppendHeader();
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x0009F3D6 File Offset: 0x0009D5D6
		internal void AppendHeader()
		{
			if (this.Header != null && this.Header.Length != 0)
			{
				this.Append(this.Header);
			}
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x0009F3F5 File Offset: 0x0009D5F5
		internal void AppendFooter()
		{
			if (this.Footer != null && this.Footer.Length != 0)
			{
				this.Append(this.Footer);
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x0009F414 File Offset: 0x0009D614
		internal int MaxLineLength
		{
			get
			{
				return this._maxLineLength;
			}
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x0009F41C File Offset: 0x0009D61C
		internal void Reset()
		{
			this._currentBufferUsed = 0;
			this._currentLineLength = 0;
		}

		// Token: 0x04001AC6 RID: 6854
		protected readonly byte[] _header;

		// Token: 0x04001AC7 RID: 6855
		protected readonly byte[] _footer;

		// Token: 0x04001AC8 RID: 6856
		protected readonly int _maxLineLength;

		// Token: 0x04001AC9 RID: 6857
		protected byte[] _buffer;

		// Token: 0x04001ACA RID: 6858
		protected int _currentLineLength;

		// Token: 0x04001ACB RID: 6859
		protected int _currentBufferUsed;
	}
}
