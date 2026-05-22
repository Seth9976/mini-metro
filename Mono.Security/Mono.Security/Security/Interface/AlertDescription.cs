using System;

namespace Mono.Security.Interface
{
	// Token: 0x0200004B RID: 75
	public enum AlertDescription : byte
	{
		// Token: 0x0400010C RID: 268
		CloseNotify,
		// Token: 0x0400010D RID: 269
		UnexpectedMessage = 10,
		// Token: 0x0400010E RID: 270
		BadRecordMAC = 20,
		// Token: 0x0400010F RID: 271
		DecryptionFailed_RESERVED,
		// Token: 0x04000110 RID: 272
		RecordOverflow,
		// Token: 0x04000111 RID: 273
		DecompressionFailure = 30,
		// Token: 0x04000112 RID: 274
		HandshakeFailure = 40,
		// Token: 0x04000113 RID: 275
		NoCertificate_RESERVED,
		// Token: 0x04000114 RID: 276
		BadCertificate,
		// Token: 0x04000115 RID: 277
		UnsupportedCertificate,
		// Token: 0x04000116 RID: 278
		CertificateRevoked,
		// Token: 0x04000117 RID: 279
		CertificateExpired,
		// Token: 0x04000118 RID: 280
		CertificateUnknown,
		// Token: 0x04000119 RID: 281
		IlegalParameter,
		// Token: 0x0400011A RID: 282
		UnknownCA,
		// Token: 0x0400011B RID: 283
		AccessDenied,
		// Token: 0x0400011C RID: 284
		DecodeError,
		// Token: 0x0400011D RID: 285
		DecryptError,
		// Token: 0x0400011E RID: 286
		ExportRestriction = 60,
		// Token: 0x0400011F RID: 287
		ProtocolVersion = 70,
		// Token: 0x04000120 RID: 288
		InsuficientSecurity,
		// Token: 0x04000121 RID: 289
		InternalError = 80,
		// Token: 0x04000122 RID: 290
		UserCancelled = 90,
		// Token: 0x04000123 RID: 291
		NoRenegotiation = 100,
		// Token: 0x04000124 RID: 292
		UnsupportedExtension = 110
	}
}
