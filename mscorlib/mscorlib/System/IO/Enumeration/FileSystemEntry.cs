using System;

namespace System.IO.Enumeration
{
	// Token: 0x020007BE RID: 1982
	public ref struct FileSystemEntry
	{
		// Token: 0x060040B4 RID: 16564 RVA: 0x000F5AE1 File Offset: 0x000F3CE1
		internal unsafe static void Initialize(ref FileSystemEntry entry, Interop.NtDll.FILE_FULL_DIR_INFORMATION* info, ReadOnlySpan<char> directory, ReadOnlySpan<char> rootDirectory, ReadOnlySpan<char> originalRootDirectory)
		{
			entry._info = info;
			entry.Directory = directory;
			entry.RootDirectory = rootDirectory;
			entry.OriginalRootDirectory = originalRootDirectory;
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x060040B5 RID: 16565 RVA: 0x000F5B00 File Offset: 0x000F3D00
		// (set) Token: 0x060040B6 RID: 16566 RVA: 0x000F5B08 File Offset: 0x000F3D08
		public ReadOnlySpan<char> Directory { readonly get; private set; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x060040B7 RID: 16567 RVA: 0x000F5B11 File Offset: 0x000F3D11
		// (set) Token: 0x060040B8 RID: 16568 RVA: 0x000F5B19 File Offset: 0x000F3D19
		public ReadOnlySpan<char> RootDirectory { readonly get; private set; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x060040B9 RID: 16569 RVA: 0x000F5B22 File Offset: 0x000F3D22
		// (set) Token: 0x060040BA RID: 16570 RVA: 0x000F5B2A File Offset: 0x000F3D2A
		public ReadOnlySpan<char> OriginalRootDirectory { readonly get; private set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x060040BB RID: 16571 RVA: 0x000F5B33 File Offset: 0x000F3D33
		public unsafe ReadOnlySpan<char> FileName
		{
			get
			{
				return this._info->FileName;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x060040BC RID: 16572 RVA: 0x000F5B40 File Offset: 0x000F3D40
		public unsafe FileAttributes Attributes
		{
			get
			{
				return this._info->FileAttributes;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x060040BD RID: 16573 RVA: 0x000F5B4D File Offset: 0x000F3D4D
		public bool IsDirectory
		{
			get
			{
				return (this.Attributes & FileAttributes.Directory) > (FileAttributes)0;
			}
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x000F5B5B File Offset: 0x000F3D5B
		public FileSystemInfo ToFileSystemInfo()
		{
			return FileSystemInfo.Create(Path.Join(this.Directory, this.FileName), ref this);
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x000F5B74 File Offset: 0x000F3D74
		public string ToSpecifiedFullPath()
		{
			ReadOnlySpan<char> readOnlySpan = this.Directory.Slice(this.RootDirectory.Length);
			if (PathInternal.EndsInDirectorySeparator(this.OriginalRootDirectory) && PathInternal.StartsWithDirectorySeparator(readOnlySpan))
			{
				readOnlySpan = readOnlySpan.Slice(1);
			}
			return Path.Join(this.OriginalRootDirectory, readOnlySpan, this.FileName);
		}

		// Token: 0x040021BA RID: 8634
		internal unsafe Interop.NtDll.FILE_FULL_DIR_INFORMATION* _info;
	}
}
