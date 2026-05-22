using System;

namespace NVorbis
{
	// Token: 0x02000496 RID: 1174
	public interface IContainerReader : IDisposable
	{
		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06002EB9 RID: 11961
		int[] StreamSerials { get; }

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002EBA RID: 11962
		bool CanSeek { get; }

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06002EBB RID: 11963
		long WasteBits { get; }

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002EBC RID: 11964
		int PagesRead { get; }

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06002EBD RID: 11965
		// (remove) Token: 0x06002EBE RID: 11966
		event EventHandler<NewStreamEventArgs> NewStream;

		// Token: 0x06002EBF RID: 11967
		bool Init();

		// Token: 0x06002EC0 RID: 11968
		bool FindNextStream();

		// Token: 0x06002EC1 RID: 11969
		int GetTotalPageCount();
	}
}
