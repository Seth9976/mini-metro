using System;

// Token: 0x02000299 RID: 665
public class GameRatingDialogAPI
{
	// Token: 0x06001CF9 RID: 7417 RVA: 0x00003D18 File Offset: 0x00001F18
	private static int NativeIsRatingDialogSupported()
	{
		return 0;
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x00004B87 File Offset: 0x00002D87
	public static void DisplayRatingDialog()
	{
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x000C64DB File Offset: 0x000C46DB
	public static bool IsRatingDialogSupported()
	{
		return GameRatingDialogAPI.NativeIsRatingDialogSupported() != 0;
	}
}
