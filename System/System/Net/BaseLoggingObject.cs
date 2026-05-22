using System;

namespace System.Net
{
	// Token: 0x020004B2 RID: 1202
	internal class BaseLoggingObject
	{
		// Token: 0x06001EFB RID: 7931 RVA: 0x000027B1 File Offset: 0x000009B1
		internal BaseLoggingObject()
		{
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void EnterFunc(string funcname)
		{
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void LeaveFunc(string funcname)
		{
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void DumpArrayToConsole()
		{
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void PrintLine(string msg)
		{
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void DumpArray(bool shouldClose)
		{
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void DumpArrayToFile(bool shouldClose)
		{
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void Flush()
		{
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void Flush(bool close)
		{
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void LoggingMonitorTick()
		{
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void Dump(byte[] buffer)
		{
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void Dump(byte[] buffer, int length)
		{
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void Dump(byte[] buffer, int offset, int length)
		{
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void Dump(IntPtr pBuffer, int offset, int length)
		{
		}
	}
}
