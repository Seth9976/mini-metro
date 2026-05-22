using System;

namespace System.IO
{
	// Token: 0x02000799 RID: 1945
	public class EnumerationOptions
	{
		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06003EFF RID: 16127 RVA: 0x000EF3BB File Offset: 0x000ED5BB
		internal static EnumerationOptions Compatible { get; } = new EnumerationOptions
		{
			MatchType = MatchType.Win32,
			AttributesToSkip = (FileAttributes)0,
			IgnoreInaccessible = false
		};

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06003F00 RID: 16128 RVA: 0x000EF3C2 File Offset: 0x000ED5C2
		internal static EnumerationOptions Default { get; }

		// Token: 0x06003F01 RID: 16129 RVA: 0x000EF3C9 File Offset: 0x000ED5C9
		public EnumerationOptions()
		{
			this.IgnoreInaccessible = true;
			this.AttributesToSkip = FileAttributes.Hidden | FileAttributes.System;
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06003F02 RID: 16130 RVA: 0x000EF3DF File Offset: 0x000ED5DF
		// (set) Token: 0x06003F03 RID: 16131 RVA: 0x000EF3E7 File Offset: 0x000ED5E7
		public bool RecurseSubdirectories { get; set; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06003F04 RID: 16132 RVA: 0x000EF3F0 File Offset: 0x000ED5F0
		// (set) Token: 0x06003F05 RID: 16133 RVA: 0x000EF3F8 File Offset: 0x000ED5F8
		public bool IgnoreInaccessible { get; set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06003F06 RID: 16134 RVA: 0x000EF401 File Offset: 0x000ED601
		public int BufferSize { get; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06003F07 RID: 16135 RVA: 0x000EF409 File Offset: 0x000ED609
		// (set) Token: 0x06003F08 RID: 16136 RVA: 0x000EF411 File Offset: 0x000ED611
		public FileAttributes AttributesToSkip { get; set; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06003F09 RID: 16137 RVA: 0x000EF41A File Offset: 0x000ED61A
		// (set) Token: 0x06003F0A RID: 16138 RVA: 0x000EF422 File Offset: 0x000ED622
		public MatchType MatchType { get; set; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06003F0B RID: 16139 RVA: 0x000EF42B File Offset: 0x000ED62B
		public MatchCasing MatchCasing { get; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x000EF433 File Offset: 0x000ED633
		public bool ReturnSpecialDirectories { get; }

		// Token: 0x06003F0D RID: 16141 RVA: 0x000EF43C File Offset: 0x000ED63C
		// Note: this type is marked as 'beforefieldinit'.
		static EnumerationOptions()
		{
			EnumerationOptions.<CompatibleRecursive>k__BackingField = new EnumerationOptions
			{
				RecurseSubdirectories = true,
				MatchType = MatchType.Win32,
				AttributesToSkip = (FileAttributes)0,
				IgnoreInaccessible = false
			};
			EnumerationOptions.Default = new EnumerationOptions();
		}
	}
}
