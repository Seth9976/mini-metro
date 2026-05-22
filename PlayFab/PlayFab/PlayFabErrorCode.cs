using System;

namespace PlayFab
{
	// Token: 0x0200001F RID: 31
	public enum PlayFabErrorCode
	{
		// Token: 0x0400002E RID: 46
		Unknown = 1,
		// Token: 0x0400002F RID: 47
		ConnectionError,
		// Token: 0x04000030 RID: 48
		JsonParseError,
		// Token: 0x04000031 RID: 49
		Success = 0,
		// Token: 0x04000032 RID: 50
		UnkownError = 500,
		// Token: 0x04000033 RID: 51
		InvalidParams = 1000,
		// Token: 0x04000034 RID: 52
		AccountNotFound,
		// Token: 0x04000035 RID: 53
		AccountBanned,
		// Token: 0x04000036 RID: 54
		InvalidUsernameOrPassword,
		// Token: 0x04000037 RID: 55
		InvalidTitleId,
		// Token: 0x04000038 RID: 56
		InvalidEmailAddress,
		// Token: 0x04000039 RID: 57
		EmailAddressNotAvailable,
		// Token: 0x0400003A RID: 58
		InvalidUsername,
		// Token: 0x0400003B RID: 59
		InvalidPassword,
		// Token: 0x0400003C RID: 60
		UsernameNotAvailable,
		// Token: 0x0400003D RID: 61
		InvalidSteamTicket,
		// Token: 0x0400003E RID: 62
		AccountAlreadyLinked,
		// Token: 0x0400003F RID: 63
		LinkedAccountAlreadyClaimed,
		// Token: 0x04000040 RID: 64
		InvalidFacebookToken,
		// Token: 0x04000041 RID: 65
		AccountNotLinked,
		// Token: 0x04000042 RID: 66
		FailedByPaymentProvider,
		// Token: 0x04000043 RID: 67
		CouponCodeNotFound,
		// Token: 0x04000044 RID: 68
		InvalidContainerItem,
		// Token: 0x04000045 RID: 69
		ContainerNotOwned,
		// Token: 0x04000046 RID: 70
		KeyNotOwned,
		// Token: 0x04000047 RID: 71
		InvalidItemIdInTable,
		// Token: 0x04000048 RID: 72
		InvalidReceipt,
		// Token: 0x04000049 RID: 73
		ReceiptAlreadyUsed,
		// Token: 0x0400004A RID: 74
		ReceiptCancelled,
		// Token: 0x0400004B RID: 75
		GameNotFound,
		// Token: 0x0400004C RID: 76
		GameModeNotFound,
		// Token: 0x0400004D RID: 77
		InvalidGoogleToken,
		// Token: 0x0400004E RID: 78
		UserIsNotPartOfDeveloper,
		// Token: 0x0400004F RID: 79
		InvalidTitleForDeveloper,
		// Token: 0x04000050 RID: 80
		TitleNameConflicts,
		// Token: 0x04000051 RID: 81
		UserisNotValid,
		// Token: 0x04000052 RID: 82
		ValueAlreadyExists,
		// Token: 0x04000053 RID: 83
		BuildNotFound,
		// Token: 0x04000054 RID: 84
		PlayerNotInGame,
		// Token: 0x04000055 RID: 85
		InvalidTicket,
		// Token: 0x04000056 RID: 86
		InvalidDeveloper,
		// Token: 0x04000057 RID: 87
		InvalidOrderInfo,
		// Token: 0x04000058 RID: 88
		RegistrationIncomplete,
		// Token: 0x04000059 RID: 89
		InvalidPlatform,
		// Token: 0x0400005A RID: 90
		UnknownError,
		// Token: 0x0400005B RID: 91
		SteamApplicationNotOwned,
		// Token: 0x0400005C RID: 92
		WrongSteamAccount,
		// Token: 0x0400005D RID: 93
		TitleNotActivated,
		// Token: 0x0400005E RID: 94
		RegistrationSessionNotFound,
		// Token: 0x0400005F RID: 95
		NoSuchMod,
		// Token: 0x04000060 RID: 96
		FileNotFound,
		// Token: 0x04000061 RID: 97
		DuplicateEmail,
		// Token: 0x04000062 RID: 98
		ItemNotFound,
		// Token: 0x04000063 RID: 99
		ItemNotOwned,
		// Token: 0x04000064 RID: 100
		ItemNotRecycleable,
		// Token: 0x04000065 RID: 101
		ItemNotAffordable,
		// Token: 0x04000066 RID: 102
		InvalidVirtualCurrency,
		// Token: 0x04000067 RID: 103
		WrongVirtualCurrency,
		// Token: 0x04000068 RID: 104
		WrongPrice,
		// Token: 0x04000069 RID: 105
		NonPositiveValue,
		// Token: 0x0400006A RID: 106
		InvalidRegion,
		// Token: 0x0400006B RID: 107
		RegionAtCapacity,
		// Token: 0x0400006C RID: 108
		ServerFailedToStart,
		// Token: 0x0400006D RID: 109
		NameNotAvailable,
		// Token: 0x0400006E RID: 110
		InsufficientFunds,
		// Token: 0x0400006F RID: 111
		InvalidDeviceID,
		// Token: 0x04000070 RID: 112
		InvalidPushNotificationToken,
		// Token: 0x04000071 RID: 113
		NoRemainingUses,
		// Token: 0x04000072 RID: 114
		InvalidPaymentProvider,
		// Token: 0x04000073 RID: 115
		PurchaseInitializationFailure,
		// Token: 0x04000074 RID: 116
		DuplicateUsername,
		// Token: 0x04000075 RID: 117
		InvalidBuyerInfo,
		// Token: 0x04000076 RID: 118
		NoGameModeParamsSet,
		// Token: 0x04000077 RID: 119
		BodyTooLarge,
		// Token: 0x04000078 RID: 120
		ReservedWordInBody,
		// Token: 0x04000079 RID: 121
		InvalidTypeInBody,
		// Token: 0x0400007A RID: 122
		InvalidRequest,
		// Token: 0x0400007B RID: 123
		ReservedEventName,
		// Token: 0x0400007C RID: 124
		InvalidUserStatistics,
		// Token: 0x0400007D RID: 125
		NotAuthenticated,
		// Token: 0x0400007E RID: 126
		StreamAlreadyExists,
		// Token: 0x0400007F RID: 127
		ErrorCreatingStream,
		// Token: 0x04000080 RID: 128
		StreamNotFound,
		// Token: 0x04000081 RID: 129
		InvalidAccount,
		// Token: 0x04000082 RID: 130
		PurchaseDoesNotExist = 1080,
		// Token: 0x04000083 RID: 131
		InvalidPurchaseTransactionStatus,
		// Token: 0x04000084 RID: 132
		APINotEnabledForGameClientAccess,
		// Token: 0x04000085 RID: 133
		NoPushNotificationARNForTitle,
		// Token: 0x04000086 RID: 134
		BuildAlreadyExists,
		// Token: 0x04000087 RID: 135
		BuildPackageDoesNotExist,
		// Token: 0x04000088 RID: 136
		CustomAnalyticsEventsNotEnabledForTitle = 1087,
		// Token: 0x04000089 RID: 137
		InvalidSharedGroupId,
		// Token: 0x0400008A RID: 138
		NotAuthorized,
		// Token: 0x0400008B RID: 139
		MissingTitleGoogleProperties,
		// Token: 0x0400008C RID: 140
		InvalidItemProperties,
		// Token: 0x0400008D RID: 141
		InvalidPSNAuthCode,
		// Token: 0x0400008E RID: 142
		InvalidItemId,
		// Token: 0x0400008F RID: 143
		PushNotEnabledForAccount,
		// Token: 0x04000090 RID: 144
		PushServiceError,
		// Token: 0x04000091 RID: 145
		ReceiptDoesNotContainInAppItems,
		// Token: 0x04000092 RID: 146
		ReceiptContainsMultipleInAppItems,
		// Token: 0x04000093 RID: 147
		InvalidBundleID,
		// Token: 0x04000094 RID: 148
		JavascriptException,
		// Token: 0x04000095 RID: 149
		InvalidSessionTicket,
		// Token: 0x04000096 RID: 150
		UnableToConnectToDatabase,
		// Token: 0x04000097 RID: 151
		InternalServerError = 1110,
		// Token: 0x04000098 RID: 152
		InvalidReportDate,
		// Token: 0x04000099 RID: 153
		ReportNotAvailable,
		// Token: 0x0400009A RID: 154
		DatabaseThroughputExceeded,
		// Token: 0x0400009B RID: 155
		InvalidGameTicket = 1115,
		// Token: 0x0400009C RID: 156
		ExpiredGameTicket,
		// Token: 0x0400009D RID: 157
		GameTicketDoesNotMatchLobby,
		// Token: 0x0400009E RID: 158
		LinkedDeviceAlreadyClaimed,
		// Token: 0x0400009F RID: 159
		DeviceAlreadyLinked,
		// Token: 0x040000A0 RID: 160
		DeviceNotLinked,
		// Token: 0x040000A1 RID: 161
		PartialFailure,
		// Token: 0x040000A2 RID: 162
		PublisherNotSet,
		// Token: 0x040000A3 RID: 163
		ServiceUnavailable,
		// Token: 0x040000A4 RID: 164
		VersionNotFound,
		// Token: 0x040000A5 RID: 165
		RevisionNotFound,
		// Token: 0x040000A6 RID: 166
		InvalidPublisherId,
		// Token: 0x040000A7 RID: 167
		DownstreamServiceUnavailable,
		// Token: 0x040000A8 RID: 168
		APINotIncludedInTitleUsageTier,
		// Token: 0x040000A9 RID: 169
		DAULimitExceeded,
		// Token: 0x040000AA RID: 170
		APIRequestLimitExceeded,
		// Token: 0x040000AB RID: 171
		InvalidAPIEndpoint,
		// Token: 0x040000AC RID: 172
		BuildNotAvailable,
		// Token: 0x040000AD RID: 173
		ConcurrentEditError,
		// Token: 0x040000AE RID: 174
		ContentNotFound,
		// Token: 0x040000AF RID: 175
		CharacterNotFound,
		// Token: 0x040000B0 RID: 176
		CloudScriptNotFound,
		// Token: 0x040000B1 RID: 177
		ContentQuotaExceeded,
		// Token: 0x040000B2 RID: 178
		InvalidCharacterStatistics,
		// Token: 0x040000B3 RID: 179
		PhotonNotEnabledForTitle,
		// Token: 0x040000B4 RID: 180
		PhotonApplicationNotFound,
		// Token: 0x040000B5 RID: 181
		PhotonApplicationNotAssociatedWithTitle,
		// Token: 0x040000B6 RID: 182
		InvalidEmailOrPassword,
		// Token: 0x040000B7 RID: 183
		FacebookAPIError,
		// Token: 0x040000B8 RID: 184
		InvalidContentType,
		// Token: 0x040000B9 RID: 185
		KeyLengthExceeded,
		// Token: 0x040000BA RID: 186
		DataLengthExceeded,
		// Token: 0x040000BB RID: 187
		TooManyKeys,
		// Token: 0x040000BC RID: 188
		FreeTierCannotHaveVirtualCurrency,
		// Token: 0x040000BD RID: 189
		MissingAmazonSharedKey,
		// Token: 0x040000BE RID: 190
		AmazonValidationError,
		// Token: 0x040000BF RID: 191
		InvalidPSNIssuerId,
		// Token: 0x040000C0 RID: 192
		PSNInaccessible,
		// Token: 0x040000C1 RID: 193
		ExpiredAuthToken,
		// Token: 0x040000C2 RID: 194
		FailedToGetEntitlements,
		// Token: 0x040000C3 RID: 195
		FailedToConsumeEntitlement,
		// Token: 0x040000C4 RID: 196
		TradeAcceptingUserNotAllowed,
		// Token: 0x040000C5 RID: 197
		TradeInventoryItemIsAssignedToCharacter,
		// Token: 0x040000C6 RID: 198
		TradeInventoryItemIsBundle,
		// Token: 0x040000C7 RID: 199
		TradeStatusNotValidForCancelling,
		// Token: 0x040000C8 RID: 200
		TradeStatusNotValidForAccepting,
		// Token: 0x040000C9 RID: 201
		TradeDoesNotExist,
		// Token: 0x040000CA RID: 202
		TradeCancelled,
		// Token: 0x040000CB RID: 203
		TradeAlreadyFilled,
		// Token: 0x040000CC RID: 204
		TradeWaitForStatusTimeout,
		// Token: 0x040000CD RID: 205
		TradeInventoryItemExpired,
		// Token: 0x040000CE RID: 206
		TradeMissingOfferedAndAcceptedItems,
		// Token: 0x040000CF RID: 207
		TradeAcceptedItemIsBundle,
		// Token: 0x040000D0 RID: 208
		TradeAcceptedItemIsStackable,
		// Token: 0x040000D1 RID: 209
		TradeInventoryItemInvalidStatus,
		// Token: 0x040000D2 RID: 210
		TradeAcceptedCatalogItemInvalid,
		// Token: 0x040000D3 RID: 211
		TradeAllowedUsersInvalid,
		// Token: 0x040000D4 RID: 212
		TradeInventoryItemDoesNotExist,
		// Token: 0x040000D5 RID: 213
		TradeInventoryItemIsConsumed,
		// Token: 0x040000D6 RID: 214
		TradeInventoryItemIsStackable,
		// Token: 0x040000D7 RID: 215
		TradeAcceptedItemsMismatch,
		// Token: 0x040000D8 RID: 216
		InvalidKongregateToken,
		// Token: 0x040000D9 RID: 217
		FeatureNotConfiguredForTitle,
		// Token: 0x040000DA RID: 218
		NoMatchingCatalogItemForReceipt,
		// Token: 0x040000DB RID: 219
		InvalidCurrencyCode,
		// Token: 0x040000DC RID: 220
		NoRealMoneyPriceForCatalogItem,
		// Token: 0x040000DD RID: 221
		TradeInventoryItemIsNotTradable,
		// Token: 0x040000DE RID: 222
		TradeAcceptedCatalogItemIsNotTradable,
		// Token: 0x040000DF RID: 223
		UsersAlreadyFriends,
		// Token: 0x040000E0 RID: 224
		LinkedIdentifierAlreadyClaimed,
		// Token: 0x040000E1 RID: 225
		CustomIdNotLinked,
		// Token: 0x040000E2 RID: 226
		TotalDataSizeExceeded,
		// Token: 0x040000E3 RID: 227
		DeleteKeyConflict,
		// Token: 0x040000E4 RID: 228
		InvalidXboxLiveToken,
		// Token: 0x040000E5 RID: 229
		ExpiredXboxLiveToken,
		// Token: 0x040000E6 RID: 230
		ResettableStatisticVersionRequired,
		// Token: 0x040000E7 RID: 231
		NotAuthorizedByTitle,
		// Token: 0x040000E8 RID: 232
		NoPartnerEnabled,
		// Token: 0x040000E9 RID: 233
		InvalidPartnerResponse,
		// Token: 0x040000EA RID: 234
		APINotEnabledForGameServerAccess,
		// Token: 0x040000EB RID: 235
		StatisticNotFound,
		// Token: 0x040000EC RID: 236
		StatisticNameConflict,
		// Token: 0x040000ED RID: 237
		StatisticVersionClosedForWrites,
		// Token: 0x040000EE RID: 238
		StatisticVersionInvalid,
		// Token: 0x040000EF RID: 239
		APIClientRequestRateLimitExceeded,
		// Token: 0x040000F0 RID: 240
		InvalidJSONContent,
		// Token: 0x040000F1 RID: 241
		InvalidDropTable,
		// Token: 0x040000F2 RID: 242
		StatisticVersionAlreadyIncrementedForScheduledInterval,
		// Token: 0x040000F3 RID: 243
		StatisticCountLimitExceeded,
		// Token: 0x040000F4 RID: 244
		StatisticVersionIncrementRateExceeded,
		// Token: 0x040000F5 RID: 245
		ContainerKeyInvalid,
		// Token: 0x040000F6 RID: 246
		CloudScriptExecutionTimeLimitExceeded,
		// Token: 0x040000F7 RID: 247
		NoWritePermissionsForEvent,
		// Token: 0x040000F8 RID: 248
		CloudScriptFunctionArgumentSizeExceeded,
		// Token: 0x040000F9 RID: 249
		CloudScriptAPIRequestCountExceeded,
		// Token: 0x040000FA RID: 250
		CloudScriptAPIRequestError,
		// Token: 0x040000FB RID: 251
		CloudScriptHTTPRequestError,
		// Token: 0x040000FC RID: 252
		InsufficientGuildRole,
		// Token: 0x040000FD RID: 253
		GuildNotFound,
		// Token: 0x040000FE RID: 254
		OverLimit,
		// Token: 0x040000FF RID: 255
		EventNotFound,
		// Token: 0x04000100 RID: 256
		InvalidEventField,
		// Token: 0x04000101 RID: 257
		InvalidEventName,
		// Token: 0x04000102 RID: 258
		CatalogNotConfigured,
		// Token: 0x04000103 RID: 259
		OperationNotSupportedForPlatform,
		// Token: 0x04000104 RID: 260
		SegmentNotFound,
		// Token: 0x04000105 RID: 261
		StoreNotFound,
		// Token: 0x04000106 RID: 262
		InvalidStatisticName,
		// Token: 0x04000107 RID: 263
		TitleNotQualifiedForLimit,
		// Token: 0x04000108 RID: 264
		InvalidServiceLimitLevel,
		// Token: 0x04000109 RID: 265
		ServiceLimitLevelInTransition,
		// Token: 0x0400010A RID: 266
		CouponAlreadyRedeemed,
		// Token: 0x0400010B RID: 267
		GameServerBuildSizeLimitExceeded,
		// Token: 0x0400010C RID: 268
		GameServerBuildCountLimitExceeded,
		// Token: 0x0400010D RID: 269
		VirtualCurrencyCountLimitExceeded,
		// Token: 0x0400010E RID: 270
		VirtualCurrencyCodeExists,
		// Token: 0x0400010F RID: 271
		TitleNewsItemCountLimitExceeded,
		// Token: 0x04000110 RID: 272
		InvalidTwitchToken,
		// Token: 0x04000111 RID: 273
		TwitchResponseError,
		// Token: 0x04000112 RID: 274
		ProfaneDisplayName,
		// Token: 0x04000113 RID: 275
		UserAlreadyAdded,
		// Token: 0x04000114 RID: 276
		InvalidVirtualCurrencyCode,
		// Token: 0x04000115 RID: 277
		VirtualCurrencyCannotBeDeleted,
		// Token: 0x04000116 RID: 278
		IdentifierAlreadyClaimed,
		// Token: 0x04000117 RID: 279
		IdentifierNotLinked,
		// Token: 0x04000118 RID: 280
		InvalidContinuationToken,
		// Token: 0x04000119 RID: 281
		ExpiredContinuationToken,
		// Token: 0x0400011A RID: 282
		InvalidSegment,
		// Token: 0x0400011B RID: 283
		InvalidSessionId,
		// Token: 0x0400011C RID: 284
		SessionLogNotFound,
		// Token: 0x0400011D RID: 285
		InvalidSearchTerm,
		// Token: 0x0400011E RID: 286
		TwoFactorAuthenticationTokenRequired,
		// Token: 0x0400011F RID: 287
		GameServerHostCountLimitExceeded,
		// Token: 0x04000120 RID: 288
		PlayerTagCountLimitExceeded,
		// Token: 0x04000121 RID: 289
		RequestAlreadyRunning,
		// Token: 0x04000122 RID: 290
		ActionGroupNotFound,
		// Token: 0x04000123 RID: 291
		MaximumSegmentBulkActionJobsRunning,
		// Token: 0x04000124 RID: 292
		NoActionsOnPlayersInSegmentJob,
		// Token: 0x04000125 RID: 293
		DuplicateStatisticName,
		// Token: 0x04000126 RID: 294
		ScheduledTaskNameConflict,
		// Token: 0x04000127 RID: 295
		ScheduledTaskCreateConflict,
		// Token: 0x04000128 RID: 296
		InvalidScheduledTaskName,
		// Token: 0x04000129 RID: 297
		InvalidTaskSchedule,
		// Token: 0x0400012A RID: 298
		SteamNotEnabledForTitle,
		// Token: 0x0400012B RID: 299
		LimitNotAnUpgradeOption,
		// Token: 0x0400012C RID: 300
		NoSecretKeyEnabledForCloudScript,
		// Token: 0x0400012D RID: 301
		TaskNotFound,
		// Token: 0x0400012E RID: 302
		TaskInstanceNotFound,
		// Token: 0x0400012F RID: 303
		InvalidIdentityProviderId,
		// Token: 0x04000130 RID: 304
		MisconfiguredIdentityProvider,
		// Token: 0x04000131 RID: 305
		InvalidScheduledTaskType,
		// Token: 0x04000132 RID: 306
		BillingInformationRequired,
		// Token: 0x04000133 RID: 307
		LimitedEditionItemUnavailable,
		// Token: 0x04000134 RID: 308
		InvalidAdPlacementAndReward,
		// Token: 0x04000135 RID: 309
		AllAdPlacementViewsAlreadyConsumed,
		// Token: 0x04000136 RID: 310
		GoogleOAuthNotConfiguredForTitle,
		// Token: 0x04000137 RID: 311
		GoogleOAuthError,
		// Token: 0x04000138 RID: 312
		UserNotFriend,
		// Token: 0x04000139 RID: 313
		InvalidSignature,
		// Token: 0x0400013A RID: 314
		InvalidPublicKey,
		// Token: 0x0400013B RID: 315
		GoogleOAuthNoIdTokenIncludedInResponse,
		// Token: 0x0400013C RID: 316
		StatisticUpdateInProgress,
		// Token: 0x0400013D RID: 317
		LeaderboardVersionNotAvailable,
		// Token: 0x0400013E RID: 318
		StatisticAlreadyHasPrizeTable = 1279,
		// Token: 0x0400013F RID: 319
		PrizeTableHasOverlappingRanks,
		// Token: 0x04000140 RID: 320
		PrizeTableHasMissingRanks,
		// Token: 0x04000141 RID: 321
		PrizeTableRankStartsAtZero,
		// Token: 0x04000142 RID: 322
		InvalidStatistic,
		// Token: 0x04000143 RID: 323
		ExpressionParseFailure,
		// Token: 0x04000144 RID: 324
		ExpressionInvokeFailure,
		// Token: 0x04000145 RID: 325
		ExpressionTooLong,
		// Token: 0x04000146 RID: 326
		DataUpdateRateExceeded,
		// Token: 0x04000147 RID: 327
		RestrictedEmailDomain,
		// Token: 0x04000148 RID: 328
		EncryptionKeyDisabled,
		// Token: 0x04000149 RID: 329
		EncryptionKeyMissing,
		// Token: 0x0400014A RID: 330
		EncryptionKeyBroken,
		// Token: 0x0400014B RID: 331
		NoSharedSecretKeyConfigured,
		// Token: 0x0400014C RID: 332
		SecretKeyNotFound,
		// Token: 0x0400014D RID: 333
		PlayerSecretAlreadyConfigured,
		// Token: 0x0400014E RID: 334
		APIRequestsDisabledForTitle,
		// Token: 0x0400014F RID: 335
		InvalidSharedSecretKey,
		// Token: 0x04000150 RID: 336
		PrizeTableHasNoRanks,
		// Token: 0x04000151 RID: 337
		ProfileDoesNotExist,
		// Token: 0x04000152 RID: 338
		ContentS3OriginBucketNotConfigured,
		// Token: 0x04000153 RID: 339
		InvalidEnvironmentForReceipt,
		// Token: 0x04000154 RID: 340
		EncryptedRequestNotAllowed,
		// Token: 0x04000155 RID: 341
		SignedRequestNotAllowed,
		// Token: 0x04000156 RID: 342
		RequestViewConstraintParamsNotAllowed,
		// Token: 0x04000157 RID: 343
		BadPartnerConfiguration,
		// Token: 0x04000158 RID: 344
		XboxBPCertificateFailure,
		// Token: 0x04000159 RID: 345
		XboxXASSExchangeFailure,
		// Token: 0x0400015A RID: 346
		InvalidEntityId,
		// Token: 0x0400015B RID: 347
		StatisticValueAggregationOverflow,
		// Token: 0x0400015C RID: 348
		EmailMessageFromAddressIsMissing,
		// Token: 0x0400015D RID: 349
		EmailMessageToAddressIsMissing,
		// Token: 0x0400015E RID: 350
		SmtpServerAuthenticationError,
		// Token: 0x0400015F RID: 351
		SmtpServerLimitExceeded,
		// Token: 0x04000160 RID: 352
		SmtpServerInsufficientStorage,
		// Token: 0x04000161 RID: 353
		SmtpServerCommunicationError,
		// Token: 0x04000162 RID: 354
		SmtpServerGeneralFailure,
		// Token: 0x04000163 RID: 355
		EmailClientTimeout,
		// Token: 0x04000164 RID: 356
		EmailClientCanceledTask,
		// Token: 0x04000165 RID: 357
		EmailTemplateMissing,
		// Token: 0x04000166 RID: 358
		InvalidHostForTitleId,
		// Token: 0x04000167 RID: 359
		EmailConfirmationTokenDoesNotExist,
		// Token: 0x04000168 RID: 360
		EmailConfirmationTokenExpired,
		// Token: 0x04000169 RID: 361
		AccountDeleted,
		// Token: 0x0400016A RID: 362
		PlayerSecretNotConfigured,
		// Token: 0x0400016B RID: 363
		InvalidSignatureTime,
		// Token: 0x0400016C RID: 364
		NoContactEmailAddressFound,
		// Token: 0x0400016D RID: 365
		InvalidAuthToken,
		// Token: 0x0400016E RID: 366
		AuthTokenDoesNotExist,
		// Token: 0x0400016F RID: 367
		AuthTokenExpired,
		// Token: 0x04000170 RID: 368
		AuthTokenAlreadyUsedToResetPassword,
		// Token: 0x04000171 RID: 369
		MembershipNameTooLong,
		// Token: 0x04000172 RID: 370
		MembershipNotFound,
		// Token: 0x04000173 RID: 371
		GoogleServiceAccountInvalid,
		// Token: 0x04000174 RID: 372
		GoogleServiceAccountParseFailure,
		// Token: 0x04000175 RID: 373
		EntityTokenMissing,
		// Token: 0x04000176 RID: 374
		EntityTokenInvalid,
		// Token: 0x04000177 RID: 375
		EntityTokenExpired,
		// Token: 0x04000178 RID: 376
		EntityTokenRevoked,
		// Token: 0x04000179 RID: 377
		InvalidProductForSubscription,
		// Token: 0x0400017A RID: 378
		XboxInaccessible,
		// Token: 0x0400017B RID: 379
		SubscriptionAlreadyTaken,
		// Token: 0x0400017C RID: 380
		SmtpAddonNotEnabled,
		// Token: 0x0400017D RID: 381
		APIConcurrentRequestLimitExceeded,
		// Token: 0x0400017E RID: 382
		XboxRejectedXSTSExchangeRequest,
		// Token: 0x0400017F RID: 383
		VariableNotDefined,
		// Token: 0x04000180 RID: 384
		TemplateVersionNotDefined,
		// Token: 0x04000181 RID: 385
		FileTooLarge,
		// Token: 0x04000182 RID: 386
		TitleDeleted,
		// Token: 0x04000183 RID: 387
		TitleContainsUserAccounts,
		// Token: 0x04000184 RID: 388
		TitleDeletionPlayerCleanupFailure,
		// Token: 0x04000185 RID: 389
		EntityFileOperationPending,
		// Token: 0x04000186 RID: 390
		NoEntityFileOperationPending,
		// Token: 0x04000187 RID: 391
		EntityProfileVersionMismatch,
		// Token: 0x04000188 RID: 392
		TemplateVersionTooOld,
		// Token: 0x04000189 RID: 393
		MembershipDefinitionInUse,
		// Token: 0x0400018A RID: 394
		PaymentPageNotConfigured,
		// Token: 0x0400018B RID: 395
		FailedLoginAttemptRateLimitExceeded,
		// Token: 0x0400018C RID: 396
		EntityBlockedByGroup,
		// Token: 0x0400018D RID: 397
		RoleDoesNotExist,
		// Token: 0x0400018E RID: 398
		EntityIsAlreadyMember,
		// Token: 0x0400018F RID: 399
		DuplicateRoleId,
		// Token: 0x04000190 RID: 400
		GroupInvitationNotFound,
		// Token: 0x04000191 RID: 401
		GroupApplicationNotFound,
		// Token: 0x04000192 RID: 402
		OutstandingInvitationAcceptedInstead,
		// Token: 0x04000193 RID: 403
		OutstandingApplicationAcceptedInstead,
		// Token: 0x04000194 RID: 404
		RoleIsGroupDefaultMember,
		// Token: 0x04000195 RID: 405
		RoleIsGroupAdmin,
		// Token: 0x04000196 RID: 406
		RoleNameNotAvailable,
		// Token: 0x04000197 RID: 407
		GroupNameNotAvailable,
		// Token: 0x04000198 RID: 408
		EmailReportAlreadySent,
		// Token: 0x04000199 RID: 409
		EmailReportRecipientBlacklisted,
		// Token: 0x0400019A RID: 410
		EventNamespaceNotAllowed,
		// Token: 0x0400019B RID: 411
		EventEntityNotAllowed,
		// Token: 0x0400019C RID: 412
		InvalidEntityType,
		// Token: 0x0400019D RID: 413
		NullTokenResultFromAad,
		// Token: 0x0400019E RID: 414
		InvalidTokenResultFromAad,
		// Token: 0x0400019F RID: 415
		NoValidCertificateForAad,
		// Token: 0x040001A0 RID: 416
		InvalidCertificateForAad,
		// Token: 0x040001A1 RID: 417
		DuplicateDropTableId,
		// Token: 0x040001A2 RID: 418
		MultiplayerServerError,
		// Token: 0x040001A3 RID: 419
		MultiplayerServerTooManyRequests,
		// Token: 0x040001A4 RID: 420
		MultiplayerServerNoContent,
		// Token: 0x040001A5 RID: 421
		MultiplayerServerBadRequest,
		// Token: 0x040001A6 RID: 422
		MultiplayerServerUnauthorized,
		// Token: 0x040001A7 RID: 423
		MultiplayerServerForbidden,
		// Token: 0x040001A8 RID: 424
		MultiplayerServerNotFound,
		// Token: 0x040001A9 RID: 425
		MultiplayerServerConflict,
		// Token: 0x040001AA RID: 426
		MultiplayerServerInternalServerError,
		// Token: 0x040001AB RID: 427
		MultiplayerServerUnavailable,
		// Token: 0x040001AC RID: 428
		ExplicitContentDetected,
		// Token: 0x040001AD RID: 429
		PIIContentDetected,
		// Token: 0x040001AE RID: 430
		InvalidScheduledTaskParameter,
		// Token: 0x040001AF RID: 431
		PerEntityEventRateLimitExceeded,
		// Token: 0x040001B0 RID: 432
		TitleDefaultLanguageNotSet,
		// Token: 0x040001B1 RID: 433
		EmailTemplateMissingDefaultVersion,
		// Token: 0x040001B2 RID: 434
		FacebookInstantGamesIdNotLinked,
		// Token: 0x040001B3 RID: 435
		InvalidFacebookInstantGamesSignature,
		// Token: 0x040001B4 RID: 436
		FacebookInstantGamesAuthNotConfiguredForTitle,
		// Token: 0x040001B5 RID: 437
		EntityProfileConstraintValidationFailed,
		// Token: 0x040001B6 RID: 438
		TelemetryIngestionKeyPending,
		// Token: 0x040001B7 RID: 439
		TelemetryIngestionKeyNotFound,
		// Token: 0x040001B8 RID: 440
		StatisticChildNameInvalid = 1402,
		// Token: 0x040001B9 RID: 441
		DataIntegrityError,
		// Token: 0x040001BA RID: 442
		VirtualCurrencyCannotBeSetToOlderVersion,
		// Token: 0x040001BB RID: 443
		VirtualCurrencyMustBeWithinIntegerRange,
		// Token: 0x040001BC RID: 444
		EmailTemplateInvalidSyntax,
		// Token: 0x040001BD RID: 445
		EmailTemplateMissingCallback,
		// Token: 0x040001BE RID: 446
		PushNotificationTemplateInvalidPayload,
		// Token: 0x040001BF RID: 447
		InvalidLocalizedPushNotificationLanguage,
		// Token: 0x040001C0 RID: 448
		MissingLocalizedPushNotificationMessage,
		// Token: 0x040001C1 RID: 449
		PushNotificationTemplateMissingPlatformPayload,
		// Token: 0x040001C2 RID: 450
		PushNotificationTemplatePayloadContainsInvalidJson,
		// Token: 0x040001C3 RID: 451
		PushNotificationTemplateContainsInvalidIosPayload,
		// Token: 0x040001C4 RID: 452
		PushNotificationTemplateContainsInvalidAndroidPayload,
		// Token: 0x040001C5 RID: 453
		PushNotificationTemplateIosPayloadMissingNotificationBody,
		// Token: 0x040001C6 RID: 454
		PushNotificationTemplateAndroidPayloadMissingNotificationBody,
		// Token: 0x040001C7 RID: 455
		PushNotificationTemplateNotFound,
		// Token: 0x040001C8 RID: 456
		PushNotificationTemplateMissingDefaultVersion,
		// Token: 0x040001C9 RID: 457
		PushNotificationTemplateInvalidSyntax,
		// Token: 0x040001CA RID: 458
		PushNotificationTemplateNoCustomPayloadForV1,
		// Token: 0x040001CB RID: 459
		NoLeaderboardForStatistic,
		// Token: 0x040001CC RID: 460
		TitleNewsMissingDefaultLanguage,
		// Token: 0x040001CD RID: 461
		TitleNewsNotFound,
		// Token: 0x040001CE RID: 462
		TitleNewsDuplicateLanguage,
		// Token: 0x040001CF RID: 463
		TitleNewsMissingTitleOrBody,
		// Token: 0x040001D0 RID: 464
		TitleNewsInvalidLanguage,
		// Token: 0x040001D1 RID: 465
		EmailRecipientBlacklisted,
		// Token: 0x040001D2 RID: 466
		InvalidGameCenterAuthRequest,
		// Token: 0x040001D3 RID: 467
		GameCenterAuthenticationFailed,
		// Token: 0x040001D4 RID: 468
		CannotEnablePartiesForTitle,
		// Token: 0x040001D5 RID: 469
		PartyError,
		// Token: 0x040001D6 RID: 470
		PartyRequests,
		// Token: 0x040001D7 RID: 471
		PartyNoContent,
		// Token: 0x040001D8 RID: 472
		PartyBadRequest,
		// Token: 0x040001D9 RID: 473
		PartyUnauthorized,
		// Token: 0x040001DA RID: 474
		PartyForbidden,
		// Token: 0x040001DB RID: 475
		PartyNotFound,
		// Token: 0x040001DC RID: 476
		PartyConflict,
		// Token: 0x040001DD RID: 477
		PartyInternalServerError,
		// Token: 0x040001DE RID: 478
		PartyUnavailable,
		// Token: 0x040001DF RID: 479
		PartyTooManyRequests,
		// Token: 0x040001E0 RID: 480
		PushNotificationTemplateMissingName,
		// Token: 0x040001E1 RID: 481
		CannotEnableMultiplayerServersForTitle,
		// Token: 0x040001E2 RID: 482
		WriteAttemptedDuringExport,
		// Token: 0x040001E3 RID: 483
		MultiplayerServerTitleQuotaCoresExceeded,
		// Token: 0x040001E4 RID: 484
		AutomationRuleNotFound,
		// Token: 0x040001E5 RID: 485
		EntityAPIKeyLimitExceeded,
		// Token: 0x040001E6 RID: 486
		EntityAPIKeyNotFound,
		// Token: 0x040001E7 RID: 487
		EntityAPIKeyOrSecretInvalid,
		// Token: 0x040001E8 RID: 488
		EconomyServiceUnavailable,
		// Token: 0x040001E9 RID: 489
		EconomyServiceInternalError,
		// Token: 0x040001EA RID: 490
		QueryRateLimitExceeded,
		// Token: 0x040001EB RID: 491
		EntityAPIKeyCreationDisabledForEntity,
		// Token: 0x040001EC RID: 492
		ForbiddenByEntityPolicy,
		// Token: 0x040001ED RID: 493
		UpdateInventoryRateLimitExceeded,
		// Token: 0x040001EE RID: 494
		StudioCreationRateLimited,
		// Token: 0x040001EF RID: 495
		StudioCreationInProgress,
		// Token: 0x040001F0 RID: 496
		DuplicateStudioName,
		// Token: 0x040001F1 RID: 497
		StudioNotFound,
		// Token: 0x040001F2 RID: 498
		StudioDeleted,
		// Token: 0x040001F3 RID: 499
		StudioDeactivated,
		// Token: 0x040001F4 RID: 500
		StudioActivated,
		// Token: 0x040001F5 RID: 501
		TitleCreationRateLimited,
		// Token: 0x040001F6 RID: 502
		TitleCreationInProgress,
		// Token: 0x040001F7 RID: 503
		DuplicateTitleName,
		// Token: 0x040001F8 RID: 504
		TitleActivationRateLimited,
		// Token: 0x040001F9 RID: 505
		TitleActivationInProgress,
		// Token: 0x040001FA RID: 506
		TitleDeactivated,
		// Token: 0x040001FB RID: 507
		TitleActivated,
		// Token: 0x040001FC RID: 508
		CloudScriptAzureFunctionsExecutionTimeLimitExceeded,
		// Token: 0x040001FD RID: 509
		CloudScriptAzureFunctionsArgumentSizeExceeded,
		// Token: 0x040001FE RID: 510
		CloudScriptAzureFunctionsReturnSizeExceeded,
		// Token: 0x040001FF RID: 511
		CloudScriptAzureFunctionsHTTPRequestError,
		// Token: 0x04000200 RID: 512
		VirtualCurrencyBetaGetError,
		// Token: 0x04000201 RID: 513
		VirtualCurrencyBetaCreateError,
		// Token: 0x04000202 RID: 514
		VirtualCurrencyBetaInitialDepositSaveError,
		// Token: 0x04000203 RID: 515
		VirtualCurrencyBetaSaveError,
		// Token: 0x04000204 RID: 516
		VirtualCurrencyBetaDeleteError,
		// Token: 0x04000205 RID: 517
		VirtualCurrencyBetaRestoreError,
		// Token: 0x04000206 RID: 518
		VirtualCurrencyBetaSaveConflict,
		// Token: 0x04000207 RID: 519
		VirtualCurrencyBetaUpdateError,
		// Token: 0x04000208 RID: 520
		InsightsManagementDatabaseNotFound,
		// Token: 0x04000209 RID: 521
		InsightsManagementOperationNotFound,
		// Token: 0x0400020A RID: 522
		InsightsManagementErrorPendingOperationExists,
		// Token: 0x0400020B RID: 523
		InsightsManagementSetPerformanceLevelInvalidParameter,
		// Token: 0x0400020C RID: 524
		InsightsManagementSetStorageRetentionInvalidParameter,
		// Token: 0x0400020D RID: 525
		InsightsManagementGetStorageUsageInvalidParameter,
		// Token: 0x0400020E RID: 526
		InsightsManagementGetOperationStatusInvalidParameter,
		// Token: 0x0400020F RID: 527
		DuplicatePurchaseTransactionId,
		// Token: 0x04000210 RID: 528
		EvaluationModePlayerCountExceeded,
		// Token: 0x04000211 RID: 529
		GetPlayersInSegmentRateLimitExceeded,
		// Token: 0x04000212 RID: 530
		CloudScriptFunctionNameSizeExceeded,
		// Token: 0x04000213 RID: 531
		PaidInsightsFeaturesNotEnabled,
		// Token: 0x04000214 RID: 532
		CloudScriptAzureFunctionsQueueRequestError,
		// Token: 0x04000215 RID: 533
		EvaluationModeTitleCountExceeded,
		// Token: 0x04000216 RID: 534
		InsightsManagementTitleNotInFlight,
		// Token: 0x04000217 RID: 535
		LimitNotFound,
		// Token: 0x04000218 RID: 536
		LimitNotAvailableViaAPI,
		// Token: 0x04000219 RID: 537
		InsightsManagementSetStorageRetentionBelowMinimum,
		// Token: 0x0400021A RID: 538
		InsightsManagementSetStorageRetentionAboveMaximum,
		// Token: 0x0400021B RID: 539
		AppleNotEnabledForTitle,
		// Token: 0x0400021C RID: 540
		InsightsManagementNewActiveEventExportLimitInvalid,
		// Token: 0x0400021D RID: 541
		InsightsManagementSetPerformanceRateLimited,
		// Token: 0x0400021E RID: 542
		PartyRequestsThrottledFromRateLimiter,
		// Token: 0x0400021F RID: 543
		XboxServiceTooManyRequests,
		// Token: 0x04000220 RID: 544
		NintendoSwitchNotEnabledForTitle,
		// Token: 0x04000221 RID: 545
		RequestMultiplayerServersThrottledFromRateLimiter,
		// Token: 0x04000222 RID: 546
		TitleDataOverrideNotFound,
		// Token: 0x04000223 RID: 547
		DuplicateKeys,
		// Token: 0x04000224 RID: 548
		WasNotCreatedWithCloudRoot,
		// Token: 0x04000225 RID: 549
		LegacyMultiplayerServersDeprecated,
		// Token: 0x04000226 RID: 550
		VirtualCurrencyCurrentlyUnavailable,
		// Token: 0x04000227 RID: 551
		SteamUserNotFound,
		// Token: 0x04000228 RID: 552
		ElasticSearchOperationFailed,
		// Token: 0x04000229 RID: 553
		NotImplemented,
		// Token: 0x0400022A RID: 554
		PublisherNotFound,
		// Token: 0x0400022B RID: 555
		PublisherDeleted,
		// Token: 0x0400022C RID: 556
		ApiDisabledForMigration,
		// Token: 0x0400022D RID: 557
		ResourceNameUpdateNotAllowed,
		// Token: 0x0400022E RID: 558
		ApiNotEnabledForTitle,
		// Token: 0x0400022F RID: 559
		DuplicateTitleNameForPublisher,
		// Token: 0x04000230 RID: 560
		AzureTitleCreationInProgress,
		// Token: 0x04000231 RID: 561
		TitleConstraintsPublisherDeletion = 1524,
		// Token: 0x04000232 RID: 562
		InvalidPlayerAccountPoolId,
		// Token: 0x04000233 RID: 563
		PlayerAccountPoolNotFound,
		// Token: 0x04000234 RID: 564
		PlayerAccountPoolDeleted,
		// Token: 0x04000235 RID: 565
		TitleCleanupInProgress,
		// Token: 0x04000236 RID: 566
		AzureResourceConcurrentOperationInProgress,
		// Token: 0x04000237 RID: 567
		TitlePublisherUpdateNotAllowed,
		// Token: 0x04000238 RID: 568
		AzureResourceManagerNotSupportedInStamp,
		// Token: 0x04000239 RID: 569
		ApiNotIncludedInAzurePlayFabFeatureSet,
		// Token: 0x0400023A RID: 570
		GoogleServiceAccountFailedAuth,
		// Token: 0x0400023B RID: 571
		GoogleAPIServiceUnavailable,
		// Token: 0x0400023C RID: 572
		GoogleAPIServiceUnknownError,
		// Token: 0x0400023D RID: 573
		NoValidIdentityForAad,
		// Token: 0x0400023E RID: 574
		PlayerIdentityLinkNotFound,
		// Token: 0x0400023F RID: 575
		PhotonApplicationIdAlreadyInUse,
		// Token: 0x04000240 RID: 576
		CloudScriptUnableToDeleteProductionRevision,
		// Token: 0x04000241 RID: 577
		CustomIdNotFound,
		// Token: 0x04000242 RID: 578
		AutomationInvalidInput,
		// Token: 0x04000243 RID: 579
		AutomationInvalidRuleName,
		// Token: 0x04000244 RID: 580
		AutomationRuleAlreadyExists,
		// Token: 0x04000245 RID: 581
		AutomationRuleLimitExceeded,
		// Token: 0x04000246 RID: 582
		InvalidGooglePlayGamesServerAuthCode,
		// Token: 0x04000247 RID: 583
		StorageAccountNotFound,
		// Token: 0x04000248 RID: 584
		PlayStreamConnectionFailed,
		// Token: 0x04000249 RID: 585
		InvalidEventContents,
		// Token: 0x0400024A RID: 586
		MatchmakingEntityInvalid = 2001,
		// Token: 0x0400024B RID: 587
		MatchmakingPlayerAttributesInvalid,
		// Token: 0x0400024C RID: 588
		MatchmakingQueueNotFound = 2016,
		// Token: 0x0400024D RID: 589
		MatchmakingMatchNotFound,
		// Token: 0x0400024E RID: 590
		MatchmakingTicketNotFound,
		// Token: 0x0400024F RID: 591
		MatchmakingAlreadyJoinedTicket = 2028,
		// Token: 0x04000250 RID: 592
		MatchmakingTicketAlreadyCompleted,
		// Token: 0x04000251 RID: 593
		MatchmakingQueueConfigInvalid = 2031,
		// Token: 0x04000252 RID: 594
		MatchmakingMemberProfileInvalid,
		// Token: 0x04000253 RID: 595
		NintendoSwitchDeviceIdNotLinked = 2034,
		// Token: 0x04000254 RID: 596
		MatchmakingNotEnabled,
		// Token: 0x04000255 RID: 597
		MatchmakingPlayerAttributesTooLarge = 2043,
		// Token: 0x04000256 RID: 598
		MatchmakingNumberOfPlayersInTicketTooLarge,
		// Token: 0x04000257 RID: 599
		MatchmakingAttributeInvalid = 2046,
		// Token: 0x04000258 RID: 600
		MatchmakingPlayerHasNotJoinedTicket = 2053,
		// Token: 0x04000259 RID: 601
		MatchmakingRateLimitExceeded,
		// Token: 0x0400025A RID: 602
		MatchmakingTicketMembershipLimitExceeded,
		// Token: 0x0400025B RID: 603
		MatchmakingUnauthorized,
		// Token: 0x0400025C RID: 604
		MatchmakingQueueLimitExceeded,
		// Token: 0x0400025D RID: 605
		MatchmakingRequestTypeMismatch,
		// Token: 0x0400025E RID: 606
		MatchmakingBadRequest,
		// Token: 0x0400025F RID: 607
		PubSubFeatureNotEnabledForTitle = 2500,
		// Token: 0x04000260 RID: 608
		PubSubTooManyRequests,
		// Token: 0x04000261 RID: 609
		PubSubConnectionNotFoundForEntity,
		// Token: 0x04000262 RID: 610
		PubSubConnectionHandleInvalid,
		// Token: 0x04000263 RID: 611
		PubSubSubscriptionLimitExceeded,
		// Token: 0x04000264 RID: 612
		TitleConfigNotFound = 3001,
		// Token: 0x04000265 RID: 613
		TitleConfigUpdateConflict,
		// Token: 0x04000266 RID: 614
		TitleConfigSerializationError,
		// Token: 0x04000267 RID: 615
		CatalogApiNotImplemented = 4000,
		// Token: 0x04000268 RID: 616
		CatalogEntityInvalid,
		// Token: 0x04000269 RID: 617
		CatalogTitleIdMissing,
		// Token: 0x0400026A RID: 618
		CatalogPlayerIdMissing,
		// Token: 0x0400026B RID: 619
		CatalogClientIdentityInvalid,
		// Token: 0x0400026C RID: 620
		CatalogOneOrMoreFilesInvalid,
		// Token: 0x0400026D RID: 621
		CatalogItemMetadataInvalid,
		// Token: 0x0400026E RID: 622
		CatalogItemIdInvalid,
		// Token: 0x0400026F RID: 623
		CatalogSearchParameterInvalid,
		// Token: 0x04000270 RID: 624
		CatalogFeatureDisabled,
		// Token: 0x04000271 RID: 625
		CatalogConfigInvalid,
		// Token: 0x04000272 RID: 626
		CatalogItemTypeInvalid = 4012,
		// Token: 0x04000273 RID: 627
		CatalogBadRequest,
		// Token: 0x04000274 RID: 628
		CatalogTooManyRequests,
		// Token: 0x04000275 RID: 629
		ExportInvalidStatusUpdate = 5000,
		// Token: 0x04000276 RID: 630
		ExportInvalidPrefix,
		// Token: 0x04000277 RID: 631
		ExportBlobContainerDoesNotExist,
		// Token: 0x04000278 RID: 632
		ExportNotFound = 5004,
		// Token: 0x04000279 RID: 633
		ExportCouldNotUpdate,
		// Token: 0x0400027A RID: 634
		ExportInvalidStorageType,
		// Token: 0x0400027B RID: 635
		ExportAmazonBucketDoesNotExist,
		// Token: 0x0400027C RID: 636
		ExportInvalidBlobStorage,
		// Token: 0x0400027D RID: 637
		ExportKustoException,
		// Token: 0x0400027E RID: 638
		ExportKustoConnectionFailed = 5012,
		// Token: 0x0400027F RID: 639
		ExportUnknownError,
		// Token: 0x04000280 RID: 640
		ExportCantEditPendingExport,
		// Token: 0x04000281 RID: 641
		ExportLimitExports,
		// Token: 0x04000282 RID: 642
		ExportLimitEvents,
		// Token: 0x04000283 RID: 643
		ExportInvalidPartitionStatusModification,
		// Token: 0x04000284 RID: 644
		ExportCouldNotCreate,
		// Token: 0x04000285 RID: 645
		ExportNoBackingDatabaseFound,
		// Token: 0x04000286 RID: 646
		ExportCouldNotDelete,
		// Token: 0x04000287 RID: 647
		ExportCannotDetermineEventQuery,
		// Token: 0x04000288 RID: 648
		ExportInvalidQuerySchemaModification,
		// Token: 0x04000289 RID: 649
		ExportQuerySchemaMissingRequiredColumns,
		// Token: 0x0400028A RID: 650
		ExportCannotParseQuery,
		// Token: 0x0400028B RID: 651
		ExportControlCommandsNotAllowed,
		// Token: 0x0400028C RID: 652
		ExportQueryMissingTableReference,
		// Token: 0x0400028D RID: 653
		ExportInsightsV1Deprecated,
		// Token: 0x0400028E RID: 654
		ExplorerBasicInvalidQueryName = 5100,
		// Token: 0x0400028F RID: 655
		ExplorerBasicInvalidQueryDescription,
		// Token: 0x04000290 RID: 656
		ExplorerBasicInvalidQueryConditions,
		// Token: 0x04000291 RID: 657
		ExplorerBasicInvalidQueryStartDate,
		// Token: 0x04000292 RID: 658
		ExplorerBasicInvalidQueryEndDate,
		// Token: 0x04000293 RID: 659
		ExplorerBasicInvalidQueryGroupBy,
		// Token: 0x04000294 RID: 660
		ExplorerBasicInvalidQueryAggregateType,
		// Token: 0x04000295 RID: 661
		ExplorerBasicInvalidQueryAggregateProperty,
		// Token: 0x04000296 RID: 662
		ExplorerBasicLoadQueriesError,
		// Token: 0x04000297 RID: 663
		ExplorerBasicLoadQueryError,
		// Token: 0x04000298 RID: 664
		ExplorerBasicCreateQueryError,
		// Token: 0x04000299 RID: 665
		ExplorerBasicDeleteQueryError,
		// Token: 0x0400029A RID: 666
		ExplorerBasicUpdateQueryError,
		// Token: 0x0400029B RID: 667
		ExplorerBasicSavedQueriesLimit,
		// Token: 0x0400029C RID: 668
		ExplorerBasicSavedQueryNotFound,
		// Token: 0x0400029D RID: 669
		TenantShardMapperShardNotFound = 5500,
		// Token: 0x0400029E RID: 670
		TitleNotEnabledForParty = 6000,
		// Token: 0x0400029F RID: 671
		PartyVersionNotFound,
		// Token: 0x040002A0 RID: 672
		MultiplayerServerBuildReferencedByMatchmakingQueue,
		// Token: 0x040002A1 RID: 673
		MultiplayerServerBuildReferencedByBuildAlias,
		// Token: 0x040002A2 RID: 674
		MultiplayerServerBuildAliasReferencedByMatchmakingQueue,
		// Token: 0x040002A3 RID: 675
		ExperimentationExperimentStopped = 7000,
		// Token: 0x040002A4 RID: 676
		ExperimentationExperimentRunning,
		// Token: 0x040002A5 RID: 677
		ExperimentationExperimentNotFound,
		// Token: 0x040002A6 RID: 678
		ExperimentationExperimentNeverStarted,
		// Token: 0x040002A7 RID: 679
		ExperimentationExperimentDeleted,
		// Token: 0x040002A8 RID: 680
		ExperimentationClientTimeout,
		// Token: 0x040002A9 RID: 681
		ExperimentationInvalidVariantConfiguration,
		// Token: 0x040002AA RID: 682
		ExperimentationInvalidVariableConfiguration,
		// Token: 0x040002AB RID: 683
		ExperimentInvalidId,
		// Token: 0x040002AC RID: 684
		ExperimentationNoScorecard,
		// Token: 0x040002AD RID: 685
		ExperimentationTreatmentAssignmentFailed,
		// Token: 0x040002AE RID: 686
		ExperimentationTreatmentAssignmentDisabled,
		// Token: 0x040002AF RID: 687
		ExperimentationInvalidDuration,
		// Token: 0x040002B0 RID: 688
		ExperimentationMaxExperimentsReached,
		// Token: 0x040002B1 RID: 689
		ExperimentationExperimentSchedulingInProgress,
		// Token: 0x040002B2 RID: 690
		ExperimentationInvalidEndDate,
		// Token: 0x040002B3 RID: 691
		ExperimentationInvalidStartDate,
		// Token: 0x040002B4 RID: 692
		ExperimentationMaxDurationExceeded,
		// Token: 0x040002B5 RID: 693
		ExperimentationExclusionGroupNotFound,
		// Token: 0x040002B6 RID: 694
		ExperimentationExclusionGroupInsufficientCapacity,
		// Token: 0x040002B7 RID: 695
		ExperimentationExclusionGroupCannotDelete,
		// Token: 0x040002B8 RID: 696
		ExperimentationExclusionGroupInvalidTrafficAllocation,
		// Token: 0x040002B9 RID: 697
		ExperimentationExclusionGroupInvalidName,
		// Token: 0x040002BA RID: 698
		MaxActionDepthExceeded = 8000,
		// Token: 0x040002BB RID: 699
		TitleNotOnUpdatedPricingPlan = 9000,
		// Token: 0x040002BC RID: 700
		SegmentManagementTitleNotInFlight = 10000,
		// Token: 0x040002BD RID: 701
		SegmentManagementNoExpressionTree,
		// Token: 0x040002BE RID: 702
		SegmentManagementTriggerActionCountOverLimit,
		// Token: 0x040002BF RID: 703
		SegmentManagementSegmentCountOverLimit,
		// Token: 0x040002C0 RID: 704
		SegmentManagementInvalidSegmentId,
		// Token: 0x040002C1 RID: 705
		SegmentManagementInvalidInput,
		// Token: 0x040002C2 RID: 706
		SegmentManagementInvalidSegmentName,
		// Token: 0x040002C3 RID: 707
		DeleteSegmentRateLimitExceeded,
		// Token: 0x040002C4 RID: 708
		CreateSegmentRateLimitExceeded,
		// Token: 0x040002C5 RID: 709
		UpdateSegmentRateLimitExceeded,
		// Token: 0x040002C6 RID: 710
		GetSegmentsRateLimitExceeded,
		// Token: 0x040002C7 RID: 711
		AsyncExportNotInFlight,
		// Token: 0x040002C8 RID: 712
		AsyncExportNotFound,
		// Token: 0x040002C9 RID: 713
		AsyncExportRateLimitExceeded,
		// Token: 0x040002CA RID: 714
		SnapshotNotFound = 11000,
		// Token: 0x040002CB RID: 715
		InventoryApiNotImplemented = 12000,
		// Token: 0x040002CC RID: 716
		LobbyDoesNotExist = 13000,
		// Token: 0x040002CD RID: 717
		LobbyRateLimitExceeded,
		// Token: 0x040002CE RID: 718
		LobbyPlayerAlreadyJoined,
		// Token: 0x040002CF RID: 719
		LobbyNotJoinable,
		// Token: 0x040002D0 RID: 720
		LobbyMemberCannotRejoin,
		// Token: 0x040002D1 RID: 721
		LobbyCurrentPlayersMoreThanMaxPlayers,
		// Token: 0x040002D2 RID: 722
		LobbyPlayerNotPresent,
		// Token: 0x040002D3 RID: 723
		LobbyBadRequest,
		// Token: 0x040002D4 RID: 724
		LobbyPlayerMaxLobbyLimitExceeded,
		// Token: 0x040002D5 RID: 725
		LobbyNewOwnerMustBeConnected,
		// Token: 0x040002D6 RID: 726
		LobbyCurrentOwnerStillConnected,
		// Token: 0x040002D7 RID: 727
		LobbyMemberIsNotOwner,
		// Token: 0x040002D8 RID: 728
		EventSamplingInvalidRatio = 14000,
		// Token: 0x040002D9 RID: 729
		EventSamplingInvalidEventNamespace,
		// Token: 0x040002DA RID: 730
		EventSamplingInvalidEventName,
		// Token: 0x040002DB RID: 731
		EventSamplingRatioNotFound,
		// Token: 0x040002DC RID: 732
		EventSinkConnectionInvalid = 15000,
		// Token: 0x040002DD RID: 733
		EventSinkConnectionUnauthorized,
		// Token: 0x040002DE RID: 734
		EventSinkRegionInvalid,
		// Token: 0x040002DF RID: 735
		EventSinkLimitExceeded,
		// Token: 0x040002E0 RID: 736
		EventSinkSasTokenInvalid,
		// Token: 0x040002E1 RID: 737
		EventSinkNotFound,
		// Token: 0x040002E2 RID: 738
		EventSinkNameInvalid,
		// Token: 0x040002E3 RID: 739
		EventSinkSasTokenPermissionInvalid,
		// Token: 0x040002E4 RID: 740
		EventSinkSecretInvalid,
		// Token: 0x040002E5 RID: 741
		EventSinkTenantNotFound,
		// Token: 0x040002E6 RID: 742
		EventSinkAadNotFound,
		// Token: 0x040002E7 RID: 743
		EventSinkDatabaseNotFound,
		// Token: 0x040002E8 RID: 744
		OperationCanceled = 16000,
		// Token: 0x040002E9 RID: 745
		InvalidDisplayNameRandomSuffixLength = 17000,
		// Token: 0x040002EA RID: 746
		AllowNonUniquePlayerDisplayNamesDisableNotAllowed
	}
}
