using System;

namespace UnityEngine
{
	// Token: 0x0200001A RID: 26
	public sealed class ExitGUIException : Exception
	{
		// Token: 0x0600012D RID: 301 RVA: 0x00005BB2 File Offset: 0x00003DB2
		public ExitGUIException()
		{
			GUIUtility.guiIsExiting = true;
		}
	}
}
