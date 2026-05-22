using System;

namespace System.Net
{
	// Token: 0x020003F1 RID: 1009
	internal enum SecurityStatusPalErrorCode
	{
		// Token: 0x04000EDC RID: 3804
		NotSet,
		// Token: 0x04000EDD RID: 3805
		OK,
		// Token: 0x04000EDE RID: 3806
		ContinueNeeded,
		// Token: 0x04000EDF RID: 3807
		CompleteNeeded,
		// Token: 0x04000EE0 RID: 3808
		CompAndContinue,
		// Token: 0x04000EE1 RID: 3809
		ContextExpired,
		// Token: 0x04000EE2 RID: 3810
		CredentialsNeeded,
		// Token: 0x04000EE3 RID: 3811
		Renegotiate,
		// Token: 0x04000EE4 RID: 3812
		OutOfMemory,
		// Token: 0x04000EE5 RID: 3813
		InvalidHandle,
		// Token: 0x04000EE6 RID: 3814
		Unsupported,
		// Token: 0x04000EE7 RID: 3815
		TargetUnknown,
		// Token: 0x04000EE8 RID: 3816
		InternalError,
		// Token: 0x04000EE9 RID: 3817
		PackageNotFound,
		// Token: 0x04000EEA RID: 3818
		NotOwner,
		// Token: 0x04000EEB RID: 3819
		CannotInstall,
		// Token: 0x04000EEC RID: 3820
		InvalidToken,
		// Token: 0x04000EED RID: 3821
		CannotPack,
		// Token: 0x04000EEE RID: 3822
		QopNotSupported,
		// Token: 0x04000EEF RID: 3823
		NoImpersonation,
		// Token: 0x04000EF0 RID: 3824
		LogonDenied,
		// Token: 0x04000EF1 RID: 3825
		UnknownCredentials,
		// Token: 0x04000EF2 RID: 3826
		NoCredentials,
		// Token: 0x04000EF3 RID: 3827
		MessageAltered,
		// Token: 0x04000EF4 RID: 3828
		OutOfSequence,
		// Token: 0x04000EF5 RID: 3829
		NoAuthenticatingAuthority,
		// Token: 0x04000EF6 RID: 3830
		IncompleteMessage,
		// Token: 0x04000EF7 RID: 3831
		IncompleteCredentials,
		// Token: 0x04000EF8 RID: 3832
		BufferNotEnough,
		// Token: 0x04000EF9 RID: 3833
		WrongPrincipal,
		// Token: 0x04000EFA RID: 3834
		TimeSkew,
		// Token: 0x04000EFB RID: 3835
		UntrustedRoot,
		// Token: 0x04000EFC RID: 3836
		IllegalMessage,
		// Token: 0x04000EFD RID: 3837
		CertUnknown,
		// Token: 0x04000EFE RID: 3838
		CertExpired,
		// Token: 0x04000EFF RID: 3839
		AlgorithmMismatch,
		// Token: 0x04000F00 RID: 3840
		SecurityQosFailed,
		// Token: 0x04000F01 RID: 3841
		SmartcardLogonRequired,
		// Token: 0x04000F02 RID: 3842
		UnsupportedPreauth,
		// Token: 0x04000F03 RID: 3843
		BadBinding,
		// Token: 0x04000F04 RID: 3844
		DowngradeDetected,
		// Token: 0x04000F05 RID: 3845
		ApplicationProtocolMismatch
	}
}
