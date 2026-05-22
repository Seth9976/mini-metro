using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA1" /> hash value for the input data using the implementation provided by the cryptographic service provider (CSP). This class cannot be inherited. </summary>
	// Token: 0x020003CB RID: 971
	[ComVisible(true)]
	public sealed class SHA1CryptoServiceProvider : SHA1
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SHA1CryptoServiceProvider" /> class.</summary>
		// Token: 0x06002166 RID: 8550 RVA: 0x0008931C File Offset: 0x0008751C
		public SHA1CryptoServiceProvider()
		{
			this.sha = new SHA1Internal();
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x00089330 File Offset: 0x00087530
		~SHA1CryptoServiceProvider()
		{
			this.Dispose(false);
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x00089360 File Offset: 0x00087560
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x00089369 File Offset: 0x00087569
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
			this.State = 1;
			this.sha.HashCore(rgb, ibStart, cbSize);
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x00089380 File Offset: 0x00087580
		protected override byte[] HashFinal()
		{
			this.State = 0;
			return this.sha.HashFinal();
		}

		/// <summary>Initializes an instance of <see cref="T:System.Security.Cryptography.SHA1CryptoServiceProvider" />.</summary>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.KeyContainerPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600216B RID: 8555 RVA: 0x00089394 File Offset: 0x00087594
		public override void Initialize()
		{
			this.sha.Initialize();
		}

		// Token: 0x04001059 RID: 4185
		private SHA1Internal sha;
	}
}
