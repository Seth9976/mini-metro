using System;

namespace System.IO
{
	// Token: 0x02000778 RID: 1912
	internal struct DisableMediaInsertionPrompt : IDisposable
	{
		// Token: 0x06003D84 RID: 15748 RVA: 0x000EA72C File Offset: 0x000E892C
		public static DisableMediaInsertionPrompt Create()
		{
			DisableMediaInsertionPrompt disableMediaInsertionPrompt = default(DisableMediaInsertionPrompt);
			disableMediaInsertionPrompt._disableSuccess = Interop.Kernel32.SetThreadErrorMode(1U, out disableMediaInsertionPrompt._oldMode);
			return disableMediaInsertionPrompt;
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x000EA758 File Offset: 0x000E8958
		public void Dispose()
		{
			if (this._disableSuccess)
			{
				uint num;
				Interop.Kernel32.SetThreadErrorMode(this._oldMode, out num);
			}
		}

		// Token: 0x0400208A RID: 8330
		private bool _disableSuccess;

		// Token: 0x0400208B RID: 8331
		private uint _oldMode;
	}
}
