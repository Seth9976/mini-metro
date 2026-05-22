using System;

// Token: 0x02000294 RID: 660
public class ShareAPI
{
	// Token: 0x06001CE9 RID: 7401 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int NativeCanShareImage()
	{
		return 1;
	}

	// Token: 0x06001CEA RID: 7402 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int NativeShareImage(IntPtr imageData, int imageDataLength)
	{
		return 1;
	}

	// Token: 0x06001CEB RID: 7403 RVA: 0x000C64C5 File Offset: 0x000C46C5
	public static bool CanShareImage()
	{
		return ShareAPI.NativeCanShareImage() != 0;
	}

	// Token: 0x06001CEC RID: 7404 RVA: 0x000C64CF File Offset: 0x000C46CF
	public static bool ShareImage(IntPtr imageData, int imageDataLength)
	{
		return ShareAPI.NativeShareImage(imageData, imageDataLength) != 0;
	}
}
