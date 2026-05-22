using System;
using System.Runtime.InteropServices;

// Token: 0x020002DC RID: 732
public class OriginAPI
{
	// Token: 0x06001EEC RID: 7916
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool Startup(IntPtr logDelegate);

	// Token: 0x06001EED RID: 7917
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern void Shutdown();

	// Token: 0x06001EEE RID: 7918
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool Update();

	// Token: 0x06001EEF RID: 7919
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SetRichPresence(string location);

	// Token: 0x06001EF0 RID: 7920
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr GetLanguage();

	// Token: 0x06001EF1 RID: 7921
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool IsAchievementComplete(int achievementId);

	// Token: 0x06001EF2 RID: 7922
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool CompleteAchievement(int achievementId);

	// Token: 0x06001EF3 RID: 7923
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool IsAchievementRequestFinished();

	// Token: 0x06001EF4 RID: 7924
	[DllImport("corigin", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool IsIGOUp();

	// Token: 0x04001515 RID: 5397
	private const string dllName = "corigin";

	// Token: 0x020002DD RID: 733
	// (Invoke) Token: 0x06001EF7 RID: 7927
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void LogDelegate(string message);
}
