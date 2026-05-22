using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Net
{
	// Token: 0x020004E3 RID: 1251
	internal static class UnsafeNclNativeMethods
	{
		// Token: 0x020004E4 RID: 1252
		internal static class HttpApi
		{
			// Token: 0x040014C2 RID: 5314
			private const int HttpHeaderRequestMaximum = 41;

			// Token: 0x040014C3 RID: 5315
			private const int HttpHeaderResponseMaximum = 30;

			// Token: 0x040014C4 RID: 5316
			private static string[] m_Strings = new string[]
			{
				"Cache-Control", "Connection", "Date", "Keep-Alive", "Pragma", "Trailer", "Transfer-Encoding", "Upgrade", "Via", "Warning",
				"Allow", "Content-Length", "Content-Type", "Content-Encoding", "Content-Language", "Content-Location", "Content-MD5", "Content-Range", "Expires", "Last-Modified",
				"Accept-Ranges", "Age", "ETag", "Location", "Proxy-Authenticate", "Retry-After", "Server", "Set-Cookie", "Vary", "WWW-Authenticate"
			};

			// Token: 0x020004E5 RID: 1253
			internal static class HTTP_REQUEST_HEADER_ID
			{
				// Token: 0x060020AC RID: 8364 RVA: 0x00082DAA File Offset: 0x00080FAA
				internal static string ToString(int position)
				{
					return UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID.m_Strings[position];
				}

				// Token: 0x040014C5 RID: 5317
				private static string[] m_Strings = new string[]
				{
					"Cache-Control", "Connection", "Date", "Keep-Alive", "Pragma", "Trailer", "Transfer-Encoding", "Upgrade", "Via", "Warning",
					"Allow", "Content-Length", "Content-Type", "Content-Encoding", "Content-Language", "Content-Location", "Content-MD5", "Content-Range", "Expires", "Last-Modified",
					"Accept", "Accept-Charset", "Accept-Encoding", "Accept-Language", "Authorization", "Cookie", "Expect", "From", "Host", "If-Match",
					"If-Modified-Since", "If-None-Match", "If-Range", "If-Unmodified-Since", "Max-Forwards", "Proxy-Authorization", "Referer", "Range", "Te", "Translate",
					"User-Agent"
				};
			}

			// Token: 0x020004E6 RID: 1254
			internal static class HTTP_RESPONSE_HEADER_ID
			{
				// Token: 0x060020AE RID: 8366 RVA: 0x00082F38 File Offset: 0x00081138
				static HTTP_RESPONSE_HEADER_ID()
				{
					for (int i = 0; i < 30; i++)
					{
						UnsafeNclNativeMethods.HttpApi.HTTP_RESPONSE_HEADER_ID.m_Hashtable.Add(UnsafeNclNativeMethods.HttpApi.m_Strings[i], i);
					}
				}

				// Token: 0x060020AF RID: 8367 RVA: 0x00082F78 File Offset: 0x00081178
				internal static int IndexOfKnownHeader(string HeaderName)
				{
					object obj = UnsafeNclNativeMethods.HttpApi.HTTP_RESPONSE_HEADER_ID.m_Hashtable[HeaderName];
					if (obj != null)
					{
						return (int)obj;
					}
					return -1;
				}

				// Token: 0x060020B0 RID: 8368 RVA: 0x00082F9C File Offset: 0x0008119C
				internal static string ToString(int position)
				{
					return UnsafeNclNativeMethods.HttpApi.m_Strings[position];
				}

				// Token: 0x040014C6 RID: 5318
				private static Hashtable m_Hashtable = new Hashtable(30);
			}

			// Token: 0x020004E7 RID: 1255
			internal enum Enum
			{
				// Token: 0x040014C8 RID: 5320
				HttpHeaderCacheControl,
				// Token: 0x040014C9 RID: 5321
				HttpHeaderConnection,
				// Token: 0x040014CA RID: 5322
				HttpHeaderDate,
				// Token: 0x040014CB RID: 5323
				HttpHeaderKeepAlive,
				// Token: 0x040014CC RID: 5324
				HttpHeaderPragma,
				// Token: 0x040014CD RID: 5325
				HttpHeaderTrailer,
				// Token: 0x040014CE RID: 5326
				HttpHeaderTransferEncoding,
				// Token: 0x040014CF RID: 5327
				HttpHeaderUpgrade,
				// Token: 0x040014D0 RID: 5328
				HttpHeaderVia,
				// Token: 0x040014D1 RID: 5329
				HttpHeaderWarning,
				// Token: 0x040014D2 RID: 5330
				HttpHeaderAllow,
				// Token: 0x040014D3 RID: 5331
				HttpHeaderContentLength,
				// Token: 0x040014D4 RID: 5332
				HttpHeaderContentType,
				// Token: 0x040014D5 RID: 5333
				HttpHeaderContentEncoding,
				// Token: 0x040014D6 RID: 5334
				HttpHeaderContentLanguage,
				// Token: 0x040014D7 RID: 5335
				HttpHeaderContentLocation,
				// Token: 0x040014D8 RID: 5336
				HttpHeaderContentMd5,
				// Token: 0x040014D9 RID: 5337
				HttpHeaderContentRange,
				// Token: 0x040014DA RID: 5338
				HttpHeaderExpires,
				// Token: 0x040014DB RID: 5339
				HttpHeaderLastModified,
				// Token: 0x040014DC RID: 5340
				HttpHeaderAcceptRanges,
				// Token: 0x040014DD RID: 5341
				HttpHeaderAge,
				// Token: 0x040014DE RID: 5342
				HttpHeaderEtag,
				// Token: 0x040014DF RID: 5343
				HttpHeaderLocation,
				// Token: 0x040014E0 RID: 5344
				HttpHeaderProxyAuthenticate,
				// Token: 0x040014E1 RID: 5345
				HttpHeaderRetryAfter,
				// Token: 0x040014E2 RID: 5346
				HttpHeaderServer,
				// Token: 0x040014E3 RID: 5347
				HttpHeaderSetCookie,
				// Token: 0x040014E4 RID: 5348
				HttpHeaderVary,
				// Token: 0x040014E5 RID: 5349
				HttpHeaderWwwAuthenticate,
				// Token: 0x040014E6 RID: 5350
				HttpHeaderResponseMaximum,
				// Token: 0x040014E7 RID: 5351
				HttpHeaderMaximum = 41
			}
		}

		// Token: 0x020004E8 RID: 1256
		internal static class SecureStringHelper
		{
			// Token: 0x060020B1 RID: 8369 RVA: 0x00082FA8 File Offset: 0x000811A8
			internal static string CreateString(SecureString secureString)
			{
				IntPtr intPtr = IntPtr.Zero;
				if (secureString == null || secureString.Length == 0)
				{
					return string.Empty;
				}
				string text;
				try
				{
					intPtr = Marshal.SecureStringToGlobalAllocUnicode(secureString);
					text = Marshal.PtrToStringUni(intPtr);
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
					}
				}
				return text;
			}

			// Token: 0x060020B2 RID: 8370 RVA: 0x00083004 File Offset: 0x00081204
			internal unsafe static SecureString CreateSecureString(string plainString)
			{
				if (plainString == null || plainString.Length == 0)
				{
					return new SecureString();
				}
				SecureString secureString;
				fixed (string text = plainString)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					secureString = new SecureString(ptr, plainString.Length);
				}
				return secureString;
			}
		}
	}
}
