using System;

namespace Steamworks
{
	// Token: 0x02000144 RID: 324
	[Flags]
	public enum EAppOwnershipFlags
	{
		// Token: 0x0400087A RID: 2170
		k_EAppOwnershipFlags_None = 0,
		// Token: 0x0400087B RID: 2171
		k_EAppOwnershipFlags_OwnsLicense = 1,
		// Token: 0x0400087C RID: 2172
		k_EAppOwnershipFlags_FreeLicense = 2,
		// Token: 0x0400087D RID: 2173
		k_EAppOwnershipFlags_RegionRestricted = 4,
		// Token: 0x0400087E RID: 2174
		k_EAppOwnershipFlags_LowViolence = 8,
		// Token: 0x0400087F RID: 2175
		k_EAppOwnershipFlags_InvalidPlatform = 16,
		// Token: 0x04000880 RID: 2176
		k_EAppOwnershipFlags_SharedLicense = 32,
		// Token: 0x04000881 RID: 2177
		k_EAppOwnershipFlags_FreeWeekend = 64,
		// Token: 0x04000882 RID: 2178
		k_EAppOwnershipFlags_RetailLicense = 128,
		// Token: 0x04000883 RID: 2179
		k_EAppOwnershipFlags_LicenseLocked = 256,
		// Token: 0x04000884 RID: 2180
		k_EAppOwnershipFlags_LicensePending = 512,
		// Token: 0x04000885 RID: 2181
		k_EAppOwnershipFlags_LicenseExpired = 1024,
		// Token: 0x04000886 RID: 2182
		k_EAppOwnershipFlags_LicensePermanent = 2048,
		// Token: 0x04000887 RID: 2183
		k_EAppOwnershipFlags_LicenseRecurring = 4096,
		// Token: 0x04000888 RID: 2184
		k_EAppOwnershipFlags_LicenseCanceled = 8192,
		// Token: 0x04000889 RID: 2185
		k_EAppOwnershipFlags_AutoGrant = 16384,
		// Token: 0x0400088A RID: 2186
		k_EAppOwnershipFlags_PendingGift = 32768,
		// Token: 0x0400088B RID: 2187
		k_EAppOwnershipFlags_RentalNotActivated = 65536,
		// Token: 0x0400088C RID: 2188
		k_EAppOwnershipFlags_Rental = 131072,
		// Token: 0x0400088D RID: 2189
		k_EAppOwnershipFlags_SiteLicense = 262144,
		// Token: 0x0400088E RID: 2190
		k_EAppOwnershipFlags_LegacyFreeSub = 524288,
		// Token: 0x0400088F RID: 2191
		k_EAppOwnershipFlags_InvalidOSType = 1048576,
		// Token: 0x04000890 RID: 2192
		k_EAppOwnershipFlags_TimedTrial = 2097152
	}
}
