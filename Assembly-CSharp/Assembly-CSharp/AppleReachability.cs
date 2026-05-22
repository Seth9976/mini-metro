using System;
using System.Runtime.InteropServices;
using AOT;
using Metro;

// Token: 0x020002AC RID: 684
public class AppleReachability
{
	// Token: 0x17000787 RID: 1927
	// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x000C94DA File Offset: 0x000C76DA
	public static AppleReachability Instance
	{
		get
		{
			if (AppleReachability._instance == null)
			{
				AppleReachability._instance = new AppleReachability();
			}
			return AppleReachability._instance;
		}
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x000C94F2 File Offset: 0x000C76F2
	private AppleReachability()
	{
		AppleReachability.StartCheckingReachability(Marshal.GetFunctionPointerForDelegate<Action<bool>>(new Action<bool>(AppleReachability.OnReachabilityChanged)));
	}

	// Token: 0x17000788 RID: 1928
	// (get) Token: 0x06001DCB RID: 7627 RVA: 0x000C9510 File Offset: 0x000C7710
	public InternetConnectivity Connectivity
	{
		get
		{
			return this._connectivity;
		}
	}

	// Token: 0x1400000F RID: 15
	// (add) Token: 0x06001DCC RID: 7628 RVA: 0x000C9518 File Offset: 0x000C7718
	// (remove) Token: 0x06001DCD RID: 7629 RVA: 0x000C9550 File Offset: 0x000C7750
	public event Action<InternetConnectivity> ConnectivityChanged;

	// Token: 0x06001DCE RID: 7630 RVA: 0x000C9588 File Offset: 0x000C7788
	[MonoPInvokeCallback(typeof(Action<bool>))]
	private static void OnReachabilityChanged(bool reachable)
	{
		Debug.Log("Reachability changed to {0}.", new object[] { reachable });
		if (AppleReachability.Instance != null)
		{
			InternetConnectivity internetConnectivity = (reachable ? InternetConnectivity.Connected : InternetConnectivity.Disconnected);
			if (AppleReachability.Instance._connectivity != internetConnectivity)
			{
				AppleReachability.Instance._connectivity = internetConnectivity;
				Action<InternetConnectivity> connectivityChanged = AppleReachability.Instance.ConnectivityChanged;
				if (connectivityChanged == null)
				{
					return;
				}
				connectivityChanged(internetConnectivity);
			}
		}
	}

	// Token: 0x06001DCF RID: 7631 RVA: 0x00004B87 File Offset: 0x00002D87
	public static void StartCheckingReachability(IntPtr reachabilityChangedHandler)
	{
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x0000F230 File Offset: 0x0000D430
	public static bool IsReachable()
	{
		return true;
	}

	// Token: 0x0400147F RID: 5247
	private InternetConnectivity _connectivity;

	// Token: 0x04001480 RID: 5248
	private static AppleReachability _instance;
}
