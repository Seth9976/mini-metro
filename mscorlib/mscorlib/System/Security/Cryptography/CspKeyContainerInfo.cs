using System;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace System.Security.Cryptography
{
	/// <summary>Provides additional information about a cryptographic key pair. This class cannot be inherited.</summary>
	// Token: 0x020003C2 RID: 962
	[ComVisible(true)]
	public sealed class CspKeyContainerInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CspKeyContainerInfo" /> class using the specified parameters.</summary>
		/// <param name="parameters">A <see cref="T:System.Security.Cryptography.CspParameters" /> object that provides information about the key.</param>
		// Token: 0x06002100 RID: 8448 RVA: 0x00085AE7 File Offset: 0x00083CE7
		public CspKeyContainerInfo(CspParameters parameters)
		{
			this._params = parameters;
			this._random = true;
		}

		/// <summary>Gets a value indicating whether a key in a key container is accessible.</summary>
		/// <returns>true if the key is accessible; otherwise, false.</returns>
		/// <exception cref="T:System.NotSupportedException">The key type is not supported.</exception>
		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06002101 RID: 8449 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public bool Accessible
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a <see cref="T:System.Security.AccessControl.CryptoKeySecurity" /> object that represents access rights and audit rules for a container. </summary>
		/// <returns>A <see cref="T:System.Security.AccessControl.CryptoKeySecurity" /> object that represents access rights and audit rules for a container.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key type is not supported.</exception>
		/// <exception cref="T:System.NotSupportedException">The cryptographic service provider cannot be found.-or-The key container was not found.</exception>
		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x0000823E File Offset: 0x0000643E
		public CryptoKeySecurity CryptoKeySecurity
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether a key can be exported from a key container.</summary>
		/// <returns>true if the key can be exported; otherwise, false.</returns>
		/// <exception cref="T:System.NotSupportedException">The key type is not supported.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider cannot be found.-or-The key container was not found.</exception>
		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public bool Exportable
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value indicating whether a key is a hardware key.</summary>
		/// <returns>true if the key is a hardware key; otherwise, false.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider cannot be found.</exception>
		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool HardwareDevice
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a key container name.</summary>
		/// <returns>The key container name.</returns>
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06002105 RID: 8453 RVA: 0x00085AFD File Offset: 0x00083CFD
		public string KeyContainerName
		{
			get
			{
				return this._params.KeyContainerName;
			}
		}

		/// <summary>Gets a value that describes whether an asymmetric key was created as a signature key or an exchange key.</summary>
		/// <returns>One of the <see cref="T:System.Security.Cryptography.KeyNumber" /> values that describes whether an asymmetric key was created as a signature key or an exchange key.</returns>
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x00085B0A File Offset: 0x00083D0A
		public KeyNumber KeyNumber
		{
			get
			{
				return (KeyNumber)this._params.KeyNumber;
			}
		}

		/// <summary>Gets a value indicating whether a key is from a machine key set.</summary>
		/// <returns>true if the key is from the machine key set; otherwise, false.</returns>
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06002107 RID: 8455 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool MachineKeyStore
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether a key pair is protected.</summary>
		/// <returns>true if the key pair is protected; otherwise, false.</returns>
		/// <exception cref="T:System.NotSupportedException">The key type is not supported.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider cannot be found.-or-The key container was not found.</exception>
		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool Protected
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the provider name of a key.</summary>
		/// <returns>The provider name.</returns>
		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x00085B17 File Offset: 0x00083D17
		public string ProviderName
		{
			get
			{
				return this._params.ProviderName;
			}
		}

		/// <summary>Gets the provider type of a key.</summary>
		/// <returns>The provider type. The default is 1.</returns>
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x00085B24 File Offset: 0x00083D24
		public int ProviderType
		{
			get
			{
				return this._params.ProviderType;
			}
		}

		/// <summary>Gets a value indicating whether a key container was randomly generated by a managed cryptography class.</summary>
		/// <returns>true if the key container was randomly generated; otherwise, false.</returns>
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x00085B31 File Offset: 0x00083D31
		public bool RandomlyGenerated
		{
			get
			{
				return this._random;
			}
		}

		/// <summary>Gets a value indicating whether a key can be removed from a key container.</summary>
		/// <returns>true if the key is removable; otherwise, false.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider (CSP) was not found.</exception>
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool Removable
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a unique key container name.</summary>
		/// <returns>The unique key container name.</returns>
		/// <exception cref="T:System.NotSupportedException">The key type is not supported.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider cannot be found.-or-The key container was not found.</exception>
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x0600210D RID: 8461 RVA: 0x00085B39 File Offset: 0x00083D39
		public string UniqueKeyContainerName
		{
			get
			{
				return this._params.ProviderName + "\\" + this._params.KeyContainerName;
			}
		}

		// Token: 0x04001028 RID: 4136
		private CspParameters _params;

		// Token: 0x04001029 RID: 4137
		internal bool _random;
	}
}
