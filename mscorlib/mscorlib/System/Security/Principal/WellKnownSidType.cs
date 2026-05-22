using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	/// <summary>Defines a set of commonly used security identifiers (SIDs).</summary>
	// Token: 0x020003E2 RID: 994
	[ComVisible(false)]
	public enum WellKnownSidType
	{
		/// <summary>Indicates a null SID.</summary>
		// Token: 0x0400109F RID: 4255
		NullSid,
		/// <summary>Indicates a SID that matches everyone.</summary>
		// Token: 0x040010A0 RID: 4256
		WorldSid,
		/// <summary>Indicates a local SID.</summary>
		// Token: 0x040010A1 RID: 4257
		LocalSid,
		/// <summary>Indicates a SID that matches the owner or creator of an object.</summary>
		// Token: 0x040010A2 RID: 4258
		CreatorOwnerSid,
		/// <summary>Indicates a SID that matches the creator group of an object.</summary>
		// Token: 0x040010A3 RID: 4259
		CreatorGroupSid,
		/// <summary>Indicates a creator owner server SID.</summary>
		// Token: 0x040010A4 RID: 4260
		CreatorOwnerServerSid,
		/// <summary>Indicates a creator group server SID.</summary>
		// Token: 0x040010A5 RID: 4261
		CreatorGroupServerSid,
		/// <summary>Indicates a SID for the Windows NT authority.</summary>
		// Token: 0x040010A6 RID: 4262
		NTAuthoritySid,
		/// <summary>Indicates a SID for a dial-up account.</summary>
		// Token: 0x040010A7 RID: 4263
		DialupSid,
		/// <summary>Indicates a SID for a network account. This SID is added to the process of a token when it logs on across a network.</summary>
		// Token: 0x040010A8 RID: 4264
		NetworkSid,
		/// <summary>Indicates a SID for a batch process. This SID is added to the process of a token when it logs on as a batch job.</summary>
		// Token: 0x040010A9 RID: 4265
		BatchSid,
		/// <summary>Indicates a SID for an interactive account. This SID is added to the process of a token when it logs on interactively.</summary>
		// Token: 0x040010AA RID: 4266
		InteractiveSid,
		/// <summary>Indicates a SID for a service. This SID is added to the process of a token when it logs on as a service.</summary>
		// Token: 0x040010AB RID: 4267
		ServiceSid,
		/// <summary>Indicates a SID for the anonymous account.</summary>
		// Token: 0x040010AC RID: 4268
		AnonymousSid,
		/// <summary>Indicates a proxy SID.</summary>
		// Token: 0x040010AD RID: 4269
		ProxySid,
		/// <summary>Indicates a SID for an enterprise controller.</summary>
		// Token: 0x040010AE RID: 4270
		EnterpriseControllersSid,
		/// <summary>Indicates a SID for self.</summary>
		// Token: 0x040010AF RID: 4271
		SelfSid,
		/// <summary>Indicates a SID for an authenticated user.</summary>
		// Token: 0x040010B0 RID: 4272
		AuthenticatedUserSid,
		/// <summary>Indicates a SID for restricted code.</summary>
		// Token: 0x040010B1 RID: 4273
		RestrictedCodeSid,
		/// <summary>Indicates a SID that matches a terminal server account.</summary>
		// Token: 0x040010B2 RID: 4274
		TerminalServerSid,
		/// <summary>Indicates a SID that matches remote logons.</summary>
		// Token: 0x040010B3 RID: 4275
		RemoteLogonIdSid,
		/// <summary>Indicates a SID that matches logon IDs.</summary>
		// Token: 0x040010B4 RID: 4276
		LogonIdsSid,
		/// <summary>Indicates a SID that matches the local system.</summary>
		// Token: 0x040010B5 RID: 4277
		LocalSystemSid,
		/// <summary>Indicates a SID that matches a local service.</summary>
		// Token: 0x040010B6 RID: 4278
		LocalServiceSid,
		/// <summary>Indicates a SID that matches a network service.</summary>
		// Token: 0x040010B7 RID: 4279
		NetworkServiceSid,
		/// <summary>Indicates a SID that matches the domain account.</summary>
		// Token: 0x040010B8 RID: 4280
		BuiltinDomainSid,
		/// <summary>Indicates a SID that matches the administrator account.</summary>
		// Token: 0x040010B9 RID: 4281
		BuiltinAdministratorsSid,
		/// <summary>Indicates a SID that matches built-in user accounts.</summary>
		// Token: 0x040010BA RID: 4282
		BuiltinUsersSid,
		/// <summary>Indicates a SID that matches the guest account.</summary>
		// Token: 0x040010BB RID: 4283
		BuiltinGuestsSid,
		/// <summary>Indicates a SID that matches the power users group.</summary>
		// Token: 0x040010BC RID: 4284
		BuiltinPowerUsersSid,
		/// <summary>Indicates a SID that matches the account operators account.</summary>
		// Token: 0x040010BD RID: 4285
		BuiltinAccountOperatorsSid,
		/// <summary>Indicates a SID that matches the system operators group.</summary>
		// Token: 0x040010BE RID: 4286
		BuiltinSystemOperatorsSid,
		/// <summary>Indicates a SID that matches the print operators group.</summary>
		// Token: 0x040010BF RID: 4287
		BuiltinPrintOperatorsSid,
		/// <summary>Indicates a SID that matches the backup operators group.</summary>
		// Token: 0x040010C0 RID: 4288
		BuiltinBackupOperatorsSid,
		/// <summary>Indicates a SID that matches the replicator account.</summary>
		// Token: 0x040010C1 RID: 4289
		BuiltinReplicatorSid,
		/// <summary>Indicates a SID that matches pre-Windows 2000 compatible accounts.</summary>
		// Token: 0x040010C2 RID: 4290
		BuiltinPreWindows2000CompatibleAccessSid,
		/// <summary>Indicates a SID that matches remote desktop users.</summary>
		// Token: 0x040010C3 RID: 4291
		BuiltinRemoteDesktopUsersSid,
		/// <summary>Indicates a SID that matches the network operators group.</summary>
		// Token: 0x040010C4 RID: 4292
		BuiltinNetworkConfigurationOperatorsSid,
		/// <summary>Indicates a SID that matches the account administrators group.</summary>
		// Token: 0x040010C5 RID: 4293
		AccountAdministratorSid,
		/// <summary>Indicates a SID that matches the account guest group.</summary>
		// Token: 0x040010C6 RID: 4294
		AccountGuestSid,
		/// <summary>Indicates a SID that matches the account Kerberos target group.</summary>
		// Token: 0x040010C7 RID: 4295
		AccountKrbtgtSid,
		/// <summary>Indicates a SID that matches the account domain administrator group.</summary>
		// Token: 0x040010C8 RID: 4296
		AccountDomainAdminsSid,
		/// <summary>Indicates a SID that matches the account domain users group.</summary>
		// Token: 0x040010C9 RID: 4297
		AccountDomainUsersSid,
		/// <summary>Indicates a SID that matches the account domain guests group.</summary>
		// Token: 0x040010CA RID: 4298
		AccountDomainGuestsSid,
		/// <summary>Indicates a SID that matches the account computer group.</summary>
		// Token: 0x040010CB RID: 4299
		AccountComputersSid,
		/// <summary>Indicates a SID that matches the account controller group.</summary>
		// Token: 0x040010CC RID: 4300
		AccountControllersSid,
		/// <summary>Indicates a SID that matches the certificate administrators group.</summary>
		// Token: 0x040010CD RID: 4301
		AccountCertAdminsSid,
		/// <summary>Indicates a SID that matches the schema administrators group.</summary>
		// Token: 0x040010CE RID: 4302
		AccountSchemaAdminsSid,
		/// <summary>Indicates a SID that matches the enterprise administrators group.</summary>
		// Token: 0x040010CF RID: 4303
		AccountEnterpriseAdminsSid,
		/// <summary>Indicates a SID that matches the policy administrators group.</summary>
		// Token: 0x040010D0 RID: 4304
		AccountPolicyAdminsSid,
		/// <summary>Indicates a SID that matches the RAS and IAS server account.</summary>
		// Token: 0x040010D1 RID: 4305
		AccountRasAndIasServersSid,
		/// <summary>Indicates a SID present when the Microsoft NTLM authentication package authenticated the client.</summary>
		// Token: 0x040010D2 RID: 4306
		NtlmAuthenticationSid,
		/// <summary>Indicates a SID present when the Microsoft Digest authentication package authenticated the client.</summary>
		// Token: 0x040010D3 RID: 4307
		DigestAuthenticationSid,
		/// <summary>Indicates a SID present when the Secure Channel (SSL/TLS) authentication package authenticated the client.</summary>
		// Token: 0x040010D4 RID: 4308
		SChannelAuthenticationSid,
		/// <summary>Indicates a SID present when the user authenticated from within the forest or across a trust that does not have the selective authentication option enabled. If this SID is present, then <see cref="F:System.Security.Principal.WellKnownSidType.OtherOrganizationSid" /> cannot be present.</summary>
		// Token: 0x040010D5 RID: 4309
		ThisOrganizationSid,
		/// <summary>Indicates a SID present when the user authenticated across a forest with the selective authentication option enabled. If this SID is present, then <see cref="F:System.Security.Principal.WellKnownSidType.ThisOrganizationSid" /> cannot be present.</summary>
		// Token: 0x040010D6 RID: 4310
		OtherOrganizationSid,
		/// <summary>Indicates a SID that allows a user to create incoming forest trusts. It is added to the token of users who are a member of the Incoming Forest Trust Builders built-in group in the root domain of the forest.</summary>
		// Token: 0x040010D7 RID: 4311
		BuiltinIncomingForestTrustBuildersSid,
		/// <summary>Indicates a SID that matches the group of users that have remote access to schedule logging of performance counters on this computer.</summary>
		// Token: 0x040010D8 RID: 4312
		BuiltinPerformanceMonitoringUsersSid,
		/// <summary>Indicates a SID that matches the group of users that have remote access to monitor the computer.</summary>
		// Token: 0x040010D9 RID: 4313
		BuiltinPerformanceLoggingUsersSid,
		/// <summary>Indicates a SID that matches the Windows Authorization Access group.</summary>
		// Token: 0x040010DA RID: 4314
		BuiltinAuthorizationAccessSid,
		/// <summary>Indicates a SID is present in a server that can issue Terminal Server licenses.</summary>
		// Token: 0x040010DB RID: 4315
		WinBuiltinTerminalServerLicenseServersSid,
		/// <summary>Indicates the maximum defined SID in the <see cref="T:System.Security.Principal.WellKnownSidType" /> enumeration.</summary>
		// Token: 0x040010DC RID: 4316
		MaxDefined = 60,
		// Token: 0x040010DD RID: 4317
		WinBuiltinDCOMUsersSid,
		// Token: 0x040010DE RID: 4318
		WinBuiltinIUsersSid,
		// Token: 0x040010DF RID: 4319
		WinIUserSid,
		// Token: 0x040010E0 RID: 4320
		WinBuiltinCryptoOperatorsSid,
		// Token: 0x040010E1 RID: 4321
		WinUntrustedLabelSid,
		// Token: 0x040010E2 RID: 4322
		WinLowLabelSid,
		// Token: 0x040010E3 RID: 4323
		WinMediumLabelSid,
		// Token: 0x040010E4 RID: 4324
		WinHighLabelSid,
		// Token: 0x040010E5 RID: 4325
		WinSystemLabelSid,
		// Token: 0x040010E6 RID: 4326
		WinWriteRestrictedCodeSid,
		// Token: 0x040010E7 RID: 4327
		WinCreatorOwnerRightsSid,
		// Token: 0x040010E8 RID: 4328
		WinCacheablePrincipalsGroupSid,
		// Token: 0x040010E9 RID: 4329
		WinNonCacheablePrincipalsGroupSid,
		// Token: 0x040010EA RID: 4330
		WinEnterpriseReadonlyControllersSid,
		// Token: 0x040010EB RID: 4331
		WinAccountReadonlyControllersSid,
		// Token: 0x040010EC RID: 4332
		WinBuiltinEventLogReadersGroup,
		// Token: 0x040010ED RID: 4333
		WinNewEnterpriseReadonlyControllersSid,
		// Token: 0x040010EE RID: 4334
		WinBuiltinCertSvcDComAccessGroup,
		// Token: 0x040010EF RID: 4335
		WinMediumPlusLabelSid,
		// Token: 0x040010F0 RID: 4336
		WinLocalLogonSid,
		// Token: 0x040010F1 RID: 4337
		WinConsoleLogonSid,
		// Token: 0x040010F2 RID: 4338
		WinThisOrganizationCertificateSid,
		// Token: 0x040010F3 RID: 4339
		WinApplicationPackageAuthoritySid,
		// Token: 0x040010F4 RID: 4340
		WinBuiltinAnyPackageSid,
		// Token: 0x040010F5 RID: 4341
		WinCapabilityInternetClientSid,
		// Token: 0x040010F6 RID: 4342
		WinCapabilityInternetClientServerSid,
		// Token: 0x040010F7 RID: 4343
		WinCapabilityPrivateNetworkClientServerSid,
		// Token: 0x040010F8 RID: 4344
		WinCapabilityPicturesLibrarySid,
		// Token: 0x040010F9 RID: 4345
		WinCapabilityVideosLibrarySid,
		// Token: 0x040010FA RID: 4346
		WinCapabilityMusicLibrarySid,
		// Token: 0x040010FB RID: 4347
		WinCapabilityDocumentsLibrarySid,
		// Token: 0x040010FC RID: 4348
		WinCapabilitySharedUserCertificatesSid,
		// Token: 0x040010FD RID: 4349
		WinCapabilityEnterpriseAuthenticationSid,
		// Token: 0x040010FE RID: 4350
		WinCapabilityRemovableStorageSid
	}
}
