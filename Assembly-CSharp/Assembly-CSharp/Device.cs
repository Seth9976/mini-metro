using System;

// Token: 0x02000308 RID: 776
public static class Device
{
	// Token: 0x17000815 RID: 2069
	// (get) Token: 0x06002086 RID: 8326 RVA: 0x000D47D3 File Offset: 0x000D29D3
	public static string Id
	{
		get
		{
			if (Device._deviceId == null)
			{
				Device._deviceId = Device.GetDeviceId();
			}
			return Device._deviceId;
		}
	}

	// Token: 0x06002087 RID: 8327 RVA: 0x000D47EB File Offset: 0x000D29EB
	private static string GetDeviceId()
	{
		return "default";
	}

	// Token: 0x040015EB RID: 5611
	private static string _deviceId;
}
