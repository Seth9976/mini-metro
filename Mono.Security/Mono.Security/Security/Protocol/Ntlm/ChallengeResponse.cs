using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Mono.Security.Cryptography;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000041 RID: 65
	[Obsolete("Use of this API is highly discouraged, it selects legacy-mode LM/NTLM authentication, which sends your password in very weak encryption over the wire even if the server supports the more secure NTLMv2 / NTLMv2 Session. You need to use the new `Type3Message (Type2Message)' constructor to use the more secure NTLMv2 / NTLMv2 Session authentication modes. These require the Type 2 message from the server to compute the response.")]
	public class ChallengeResponse : IDisposable
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x0000C2EA File Offset: 0x0000A4EA
		public ChallengeResponse()
		{
			this._disposed = false;
			this._lmpwd = new byte[21];
			this._ntpwd = new byte[21];
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000C313 File Offset: 0x0000A513
		public ChallengeResponse(string password, byte[] challenge)
			: this()
		{
			this.Password = password;
			this.Challenge = challenge;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000C32C File Offset: 0x0000A52C
		~ChallengeResponse()
		{
			if (!this._disposed)
			{
				this.Dispose();
			}
		}

		// Token: 0x17000081 RID: 129
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000C360 File Offset: 0x0000A560
		public string Password
		{
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("too late");
				}
				DES des = DES.Create();
				des.Mode = CipherMode.ECB;
				if (value == null || value.Length < 1)
				{
					Buffer.BlockCopy(ChallengeResponse.nullEncMagic, 0, this._lmpwd, 0, 8);
				}
				else
				{
					des.Key = this.PasswordToKey(value, 0);
					des.CreateEncryptor().TransformBlock(ChallengeResponse.magic, 0, 8, this._lmpwd, 0);
				}
				if (value == null || value.Length < 8)
				{
					Buffer.BlockCopy(ChallengeResponse.nullEncMagic, 0, this._lmpwd, 8, 8);
				}
				else
				{
					des.Key = this.PasswordToKey(value, 7);
					des.CreateEncryptor().TransformBlock(ChallengeResponse.magic, 0, 8, this._lmpwd, 8);
				}
				HashAlgorithm hashAlgorithm = MD4.Create();
				byte[] array = ((value == null) ? new byte[0] : Encoding.Unicode.GetBytes(value));
				byte[] array2 = hashAlgorithm.ComputeHash(array);
				Buffer.BlockCopy(array2, 0, this._ntpwd, 0, 16);
				Array.Clear(array, 0, array.Length);
				Array.Clear(array2, 0, array2.Length);
				des.Clear();
			}
		}

		// Token: 0x17000082 RID: 130
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0000C46C File Offset: 0x0000A66C
		public byte[] Challenge
		{
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Challenge");
				}
				if (this._disposed)
				{
					throw new ObjectDisposedException("too late");
				}
				this._challenge = (byte[])value.Clone();
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000C4A0 File Offset: 0x0000A6A0
		public byte[] LM
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("too late");
				}
				return this.GetResponse(this._lmpwd);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000C4C1 File Offset: 0x0000A6C1
		public byte[] NT
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("too late");
				}
				return this.GetResponse(this._ntpwd);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000C4E2 File Offset: 0x0000A6E2
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000C4F4 File Offset: 0x0000A6F4
		private void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				Array.Clear(this._lmpwd, 0, this._lmpwd.Length);
				Array.Clear(this._ntpwd, 0, this._ntpwd.Length);
				if (this._challenge != null)
				{
					Array.Clear(this._challenge, 0, this._challenge.Length);
				}
				this._disposed = true;
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000C554 File Offset: 0x0000A754
		private byte[] GetResponse(byte[] pwd)
		{
			byte[] array = new byte[24];
			DES des = DES.Create();
			des.Mode = CipherMode.ECB;
			des.Key = this.PrepareDESKey(pwd, 0);
			des.CreateEncryptor().TransformBlock(this._challenge, 0, 8, array, 0);
			des.Key = this.PrepareDESKey(pwd, 7);
			des.CreateEncryptor().TransformBlock(this._challenge, 0, 8, array, 8);
			des.Key = this.PrepareDESKey(pwd, 14);
			des.CreateEncryptor().TransformBlock(this._challenge, 0, 8, array, 16);
			return array;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000C5E4 File Offset: 0x0000A7E4
		private byte[] PrepareDESKey(byte[] key56bits, int position)
		{
			return new byte[]
			{
				key56bits[position],
				(byte)(((int)key56bits[position] << 7) | (key56bits[position + 1] >> 1)),
				(byte)(((int)key56bits[position + 1] << 6) | (key56bits[position + 2] >> 2)),
				(byte)(((int)key56bits[position + 2] << 5) | (key56bits[position + 3] >> 3)),
				(byte)(((int)key56bits[position + 3] << 4) | (key56bits[position + 4] >> 4)),
				(byte)(((int)key56bits[position + 4] << 3) | (key56bits[position + 5] >> 5)),
				(byte)(((int)key56bits[position + 5] << 2) | (key56bits[position + 6] >> 6)),
				(byte)(key56bits[position + 6] << 1)
			};
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000C678 File Offset: 0x0000A878
		private byte[] PasswordToKey(string password, int position)
		{
			byte[] array = new byte[7];
			int num = Math.Min(password.Length - position, 7);
			Encoding.ASCII.GetBytes(password.ToUpper(CultureInfo.CurrentCulture), position, num, array, 0);
			byte[] array2 = this.PrepareDESKey(array, 0);
			Array.Clear(array, 0, array.Length);
			return array2;
		}

		// Token: 0x040000DE RID: 222
		private static byte[] magic = new byte[] { 75, 71, 83, 33, 64, 35, 36, 37 };

		// Token: 0x040000DF RID: 223
		private static byte[] nullEncMagic = new byte[] { 170, 211, 180, 53, 181, 20, 4, 238 };

		// Token: 0x040000E0 RID: 224
		private bool _disposed;

		// Token: 0x040000E1 RID: 225
		private byte[] _challenge;

		// Token: 0x040000E2 RID: 226
		private byte[] _lmpwd;

		// Token: 0x040000E3 RID: 227
		private byte[] _ntpwd;
	}
}
