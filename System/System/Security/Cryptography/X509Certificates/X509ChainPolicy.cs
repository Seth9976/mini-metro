using System;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents the chain policy to be applied when building an X509 certificate chain. This class cannot be inherited.</summary>
	// Token: 0x02000214 RID: 532
	public sealed class X509ChainPolicy
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainPolicy" /> class. </summary>
		// Token: 0x06000CE1 RID: 3297 RVA: 0x0003D061 File Offset: 0x0003B261
		public X509ChainPolicy()
		{
			this.Reset();
		}

		/// <summary>Represents an additional collection of certificates that can be searched by the chaining engine when validating a certificate chain.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> object.</returns>
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x0003D070 File Offset: 0x0003B270
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x0003D0F8 File Offset: 0x0003B2F8
		public X509Certificate2Collection ExtraStore
		{
			get
			{
				if (this.store2 != null)
				{
					return this.store2;
				}
				this.store2 = new X509Certificate2Collection();
				if (this.store != null)
				{
					foreach (X509Certificate x509Certificate in this.store)
					{
						this.store2.Add(new X509Certificate2(x509Certificate));
					}
				}
				return this.store2;
			}
			internal set
			{
				this.store2 = value;
			}
		}

		/// <summary>Gets or sets values for X509 revocation flags.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509RevocationFlag" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Security.Cryptography.X509Certificates.X509RevocationFlag" /> value supplied is not a valid flag. </exception>
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0003D101 File Offset: 0x0003B301
		public X509RevocationFlag RevocationFlag
		{
			get
			{
				return this.rflag;
			}
		}

		/// <summary>Gets or sets values for X509 certificate revocation mode.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509RevocationMode" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Security.Cryptography.X509Certificates.X509RevocationMode" /> value supplied is not a valid flag. </exception>
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0003D109 File Offset: 0x0003B309
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x0003D111 File Offset: 0x0003B311
		public X509RevocationMode RevocationMode
		{
			get
			{
				return this.mode;
			}
			set
			{
				if (value < X509RevocationMode.NoCheck || value > X509RevocationMode.Offline)
				{
					throw new ArgumentException("RevocationMode");
				}
				this.mode = value;
			}
		}

		/// <summary>Gets verification flags for the certificate.</summary>
		/// <returns>A value from the <see cref="T:System.Security.Cryptography.X509Certificates.X509VerificationFlags" /> enumeration.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Security.Cryptography.X509Certificates.X509VerificationFlags" /> value supplied is not a valid flag. <see cref="F:System.Security.Cryptography.X509Certificates.X509VerificationFlags.NoFlag" /> is the default value. </exception>
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x0003D12D File Offset: 0x0003B32D
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x0003D135 File Offset: 0x0003B335
		public X509VerificationFlags VerificationFlags
		{
			get
			{
				return this.vflags;
			}
			set
			{
				if ((value | X509VerificationFlags.AllFlags) != X509VerificationFlags.AllFlags)
				{
					throw new ArgumentException("VerificationFlags");
				}
				this.vflags = value;
			}
		}

		/// <summary>The time that the certificate was verified expressed in local time.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> object.</returns>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x0003D157 File Offset: 0x0003B357
		public DateTime VerificationTime
		{
			get
			{
				return this.vtime;
			}
		}

		/// <summary>Resets the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainPolicy" /> members to their default values.</summary>
		// Token: 0x06000CEA RID: 3306 RVA: 0x0003D160 File Offset: 0x0003B360
		public void Reset()
		{
			this.apps = new OidCollection();
			this.cert = new OidCollection();
			this.store2 = null;
			this.rflag = X509RevocationFlag.ExcludeRoot;
			this.mode = X509RevocationMode.Online;
			this.timeout = TimeSpan.Zero;
			this.vflags = X509VerificationFlags.NoFlag;
			this.vtime = DateTime.Now;
		}

		// Token: 0x0400095D RID: 2397
		private OidCollection apps;

		// Token: 0x0400095E RID: 2398
		private OidCollection cert;

		// Token: 0x0400095F RID: 2399
		private X509CertificateCollection store;

		// Token: 0x04000960 RID: 2400
		private X509Certificate2Collection store2;

		// Token: 0x04000961 RID: 2401
		private X509RevocationFlag rflag;

		// Token: 0x04000962 RID: 2402
		private X509RevocationMode mode;

		// Token: 0x04000963 RID: 2403
		private TimeSpan timeout;

		// Token: 0x04000964 RID: 2404
		private X509VerificationFlags vflags;

		// Token: 0x04000965 RID: 2405
		private DateTime vtime;
	}
}
