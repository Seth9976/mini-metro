using System;

namespace GAudio
{
	// Token: 0x0200048A RID: 1162
	public static class GATStringExtensions
	{
		// Token: 0x06002E66 RID: 11878 RVA: 0x0010ADE0 File Offset: 0x00108FE0
		public static string HumanReadableBytes(this int numBytes)
		{
			double num = (double)numBytes;
			string text;
			if (numBytes >= 1048576)
			{
				text = "MB";
				num = (double)(numBytes >> 10);
			}
			else
			{
				if (numBytes < 1024)
				{
					return numBytes.ToString("0 B");
				}
				text = "KB";
				num = (double)numBytes;
			}
			return (num / 1024.0).ToString("0.## ") + text;
		}
	}
}
