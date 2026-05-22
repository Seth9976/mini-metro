using System;

namespace System.Net
{
	// Token: 0x02000465 RID: 1125
	internal static class ExceptionHelper
	{
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x00075678 File Offset: 0x00073878
		internal static NotImplementedException MethodNotImplementedException
		{
			get
			{
				return new NotImplementedException(SR.GetString("This method is not implemented by this class."));
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x00075689 File Offset: 0x00073889
		internal static NotImplementedException PropertyNotImplementedException
		{
			get
			{
				return new NotImplementedException(SR.GetString("This property is not implemented by this class."));
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x0007569A File Offset: 0x0007389A
		internal static WebException TimeoutException
		{
			get
			{
				return new WebException("The operation has timed out.");
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x000756A6 File Offset: 0x000738A6
		internal static NotSupportedException MethodNotSupportedException
		{
			get
			{
				return new NotSupportedException(SR.GetString("This method is not supported by this class."));
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x000756B7 File Offset: 0x000738B7
		internal static NotSupportedException PropertyNotSupportedException
		{
			get
			{
				return new NotSupportedException(SR.GetString("This property is not supported by this class."));
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x000756C8 File Offset: 0x000738C8
		internal static WebException IsolatedException
		{
			get
			{
				return new WebException(NetRes.GetWebStatusString("net_requestaborted", WebExceptionStatus.KeepAliveFailure), WebExceptionStatus.KeepAliveFailure, WebExceptionInternalStatus.Isolated, null);
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x000756DF File Offset: 0x000738DF
		internal static WebException RequestAbortedException
		{
			get
			{
				return new WebException(NetRes.GetWebStatusString("net_requestaborted", WebExceptionStatus.RequestCanceled), WebExceptionStatus.RequestCanceled);
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x000756F2 File Offset: 0x000738F2
		internal static WebException CacheEntryNotFoundException
		{
			get
			{
				return new WebException(NetRes.GetWebStatusString("net_requestaborted", WebExceptionStatus.CacheEntryNotFound), WebExceptionStatus.CacheEntryNotFound);
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x00075707 File Offset: 0x00073907
		internal static WebException RequestProhibitedByCachePolicyException
		{
			get
			{
				return new WebException(NetRes.GetWebStatusString("net_requestaborted", WebExceptionStatus.RequestProhibitedByCachePolicy), WebExceptionStatus.RequestProhibitedByCachePolicy);
			}
		}
	}
}
