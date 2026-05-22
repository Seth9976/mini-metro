using System;
using System.Runtime.InteropServices;

// Token: 0x020002F4 RID: 756
public class StoneAPI
{
	// Token: 0x06001FE7 RID: 8167
	[DllImport("cstone", CallingConvention = CallingConvention.Cdecl, EntryPoint = "start")]
	public static extern int Start(IntPtr logDelegate);

	// Token: 0x06001FE8 RID: 8168
	[DllImport("cstone", CallingConvention = CallingConvention.Cdecl, EntryPoint = "reportPlayTime")]
	public static extern int ReportPlayTime(int playTime);

	// Token: 0x06001FE9 RID: 8169
	[DllImport("cstone", CallingConvention = CallingConvention.Cdecl, EntryPoint = "isStoneRunning")]
	public static extern bool IsStoneRunning();

	// Token: 0x04001582 RID: 5506
	private const string dllName = "cstone";
}
