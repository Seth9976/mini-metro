using System;

namespace System.Net
{
	// Token: 0x02000467 RID: 1127
	internal enum SecurityStatus
	{
		// Token: 0x040011AF RID: 4527
		OK,
		// Token: 0x040011B0 RID: 4528
		ContinueNeeded = 590610,
		// Token: 0x040011B1 RID: 4529
		CompleteNeeded,
		// Token: 0x040011B2 RID: 4530
		CompAndContinue,
		// Token: 0x040011B3 RID: 4531
		ContextExpired = 590615,
		// Token: 0x040011B4 RID: 4532
		CredentialsNeeded = 590624,
		// Token: 0x040011B5 RID: 4533
		Renegotiate,
		// Token: 0x040011B6 RID: 4534
		OutOfMemory = -2146893056,
		// Token: 0x040011B7 RID: 4535
		InvalidHandle,
		// Token: 0x040011B8 RID: 4536
		Unsupported,
		// Token: 0x040011B9 RID: 4537
		TargetUnknown,
		// Token: 0x040011BA RID: 4538
		InternalError,
		// Token: 0x040011BB RID: 4539
		PackageNotFound,
		// Token: 0x040011BC RID: 4540
		NotOwner,
		// Token: 0x040011BD RID: 4541
		CannotInstall,
		// Token: 0x040011BE RID: 4542
		InvalidToken,
		// Token: 0x040011BF RID: 4543
		CannotPack,
		// Token: 0x040011C0 RID: 4544
		QopNotSupported,
		// Token: 0x040011C1 RID: 4545
		NoImpersonation,
		// Token: 0x040011C2 RID: 4546
		LogonDenied,
		// Token: 0x040011C3 RID: 4547
		UnknownCredentials,
		// Token: 0x040011C4 RID: 4548
		NoCredentials,
		// Token: 0x040011C5 RID: 4549
		MessageAltered,
		// Token: 0x040011C6 RID: 4550
		OutOfSequence,
		// Token: 0x040011C7 RID: 4551
		NoAuthenticatingAuthority,
		// Token: 0x040011C8 RID: 4552
		IncompleteMessage = -2146893032,
		// Token: 0x040011C9 RID: 4553
		IncompleteCredentials = -2146893024,
		// Token: 0x040011CA RID: 4554
		BufferNotEnough,
		// Token: 0x040011CB RID: 4555
		WrongPrincipal,
		// Token: 0x040011CC RID: 4556
		TimeSkew = -2146893020,
		// Token: 0x040011CD RID: 4557
		UntrustedRoot,
		// Token: 0x040011CE RID: 4558
		IllegalMessage,
		// Token: 0x040011CF RID: 4559
		CertUnknown,
		// Token: 0x040011D0 RID: 4560
		CertExpired,
		// Token: 0x040011D1 RID: 4561
		AlgorithmMismatch = -2146893007,
		// Token: 0x040011D2 RID: 4562
		SecurityQosFailed,
		// Token: 0x040011D3 RID: 4563
		SmartcardLogonRequired = -2146892994,
		// Token: 0x040011D4 RID: 4564
		UnsupportedPreauth = -2146892989,
		// Token: 0x040011D5 RID: 4565
		BadBinding = -2146892986
	}
}
