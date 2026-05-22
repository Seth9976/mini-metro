using System;

namespace Steamworks
{
	// Token: 0x02000158 RID: 344
	public enum EHTTPStatusCode
	{
		// Token: 0x0400096F RID: 2415
		k_EHTTPStatusCodeInvalid,
		// Token: 0x04000970 RID: 2416
		k_EHTTPStatusCode100Continue = 100,
		// Token: 0x04000971 RID: 2417
		k_EHTTPStatusCode101SwitchingProtocols,
		// Token: 0x04000972 RID: 2418
		k_EHTTPStatusCode200OK = 200,
		// Token: 0x04000973 RID: 2419
		k_EHTTPStatusCode201Created,
		// Token: 0x04000974 RID: 2420
		k_EHTTPStatusCode202Accepted,
		// Token: 0x04000975 RID: 2421
		k_EHTTPStatusCode203NonAuthoritative,
		// Token: 0x04000976 RID: 2422
		k_EHTTPStatusCode204NoContent,
		// Token: 0x04000977 RID: 2423
		k_EHTTPStatusCode205ResetContent,
		// Token: 0x04000978 RID: 2424
		k_EHTTPStatusCode206PartialContent,
		// Token: 0x04000979 RID: 2425
		k_EHTTPStatusCode300MultipleChoices = 300,
		// Token: 0x0400097A RID: 2426
		k_EHTTPStatusCode301MovedPermanently,
		// Token: 0x0400097B RID: 2427
		k_EHTTPStatusCode302Found,
		// Token: 0x0400097C RID: 2428
		k_EHTTPStatusCode303SeeOther,
		// Token: 0x0400097D RID: 2429
		k_EHTTPStatusCode304NotModified,
		// Token: 0x0400097E RID: 2430
		k_EHTTPStatusCode305UseProxy,
		// Token: 0x0400097F RID: 2431
		k_EHTTPStatusCode307TemporaryRedirect = 307,
		// Token: 0x04000980 RID: 2432
		k_EHTTPStatusCode400BadRequest = 400,
		// Token: 0x04000981 RID: 2433
		k_EHTTPStatusCode401Unauthorized,
		// Token: 0x04000982 RID: 2434
		k_EHTTPStatusCode402PaymentRequired,
		// Token: 0x04000983 RID: 2435
		k_EHTTPStatusCode403Forbidden,
		// Token: 0x04000984 RID: 2436
		k_EHTTPStatusCode404NotFound,
		// Token: 0x04000985 RID: 2437
		k_EHTTPStatusCode405MethodNotAllowed,
		// Token: 0x04000986 RID: 2438
		k_EHTTPStatusCode406NotAcceptable,
		// Token: 0x04000987 RID: 2439
		k_EHTTPStatusCode407ProxyAuthRequired,
		// Token: 0x04000988 RID: 2440
		k_EHTTPStatusCode408RequestTimeout,
		// Token: 0x04000989 RID: 2441
		k_EHTTPStatusCode409Conflict,
		// Token: 0x0400098A RID: 2442
		k_EHTTPStatusCode410Gone,
		// Token: 0x0400098B RID: 2443
		k_EHTTPStatusCode411LengthRequired,
		// Token: 0x0400098C RID: 2444
		k_EHTTPStatusCode412PreconditionFailed,
		// Token: 0x0400098D RID: 2445
		k_EHTTPStatusCode413RequestEntityTooLarge,
		// Token: 0x0400098E RID: 2446
		k_EHTTPStatusCode414RequestURITooLong,
		// Token: 0x0400098F RID: 2447
		k_EHTTPStatusCode415UnsupportedMediaType,
		// Token: 0x04000990 RID: 2448
		k_EHTTPStatusCode416RequestedRangeNotSatisfiable,
		// Token: 0x04000991 RID: 2449
		k_EHTTPStatusCode417ExpectationFailed,
		// Token: 0x04000992 RID: 2450
		k_EHTTPStatusCode4xxUnknown,
		// Token: 0x04000993 RID: 2451
		k_EHTTPStatusCode429TooManyRequests = 429,
		// Token: 0x04000994 RID: 2452
		k_EHTTPStatusCode444ConnectionClosed = 444,
		// Token: 0x04000995 RID: 2453
		k_EHTTPStatusCode500InternalServerError = 500,
		// Token: 0x04000996 RID: 2454
		k_EHTTPStatusCode501NotImplemented,
		// Token: 0x04000997 RID: 2455
		k_EHTTPStatusCode502BadGateway,
		// Token: 0x04000998 RID: 2456
		k_EHTTPStatusCode503ServiceUnavailable,
		// Token: 0x04000999 RID: 2457
		k_EHTTPStatusCode504GatewayTimeout,
		// Token: 0x0400099A RID: 2458
		k_EHTTPStatusCode505HTTPVersionNotSupported,
		// Token: 0x0400099B RID: 2459
		k_EHTTPStatusCode5xxUnknown = 599
	}
}
