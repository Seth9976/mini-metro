using System;

namespace System.Security.Cryptography
{
	/// <summary>Defines methods that allow an <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> class to enumerate key container information, and import and export Microsoft Cryptographic API (CAPI)–compatible key blobs.</summary>
	// Token: 0x02000362 RID: 866
	public interface ICspAsymmetricAlgorithm
	{
		/// <summary>Gets a <see cref="T:System.Security.Cryptography.CspKeyContainerInfo" /> object that describes additional information about a cryptographic key pair.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.CspKeyContainerInfo" /> object that describes additional information about a cryptographic key pair.</returns>
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06001DEA RID: 7658
		CspKeyContainerInfo CspKeyContainerInfo { get; }

		/// <summary>Exports a blob that contains the key information associated with an <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object.  </summary>
		/// <returns>A byte array that contains the key information associated with an <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object.</returns>
		/// <param name="includePrivateParameters">true to include the private key; otherwise, false.</param>
		// Token: 0x06001DEB RID: 7659
		byte[] ExportCspBlob(bool includePrivateParameters);

		/// <summary>Imports a blob that represents asymmetric key information.  </summary>
		/// <param name="rawData">A byte array that represents an asymmetric key blob.</param>
		// Token: 0x06001DEC RID: 7660
		void ImportCspBlob(byte[] rawData);
	}
}
