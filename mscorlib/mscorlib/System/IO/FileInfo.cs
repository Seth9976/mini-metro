using System;
using System.Runtime.Serialization;

namespace System.IO
{
	/// <summary>Provides properties and instance methods for the creation, copying, deletion, moving, and opening of files, and aids in the creation of <see cref="T:System.IO.FileStream" /> objects. This class cannot be inherited.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200079B RID: 1947
	[Serializable]
	public sealed class FileInfo : FileSystemInfo
	{
		// Token: 0x06003F26 RID: 16166 RVA: 0x000EFA32 File Offset: 0x000EDC32
		private FileInfo()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileInfo" /> class, which acts as a wrapper for a file path.</summary>
		/// <param name="fileName">The fully qualified name of the new file, or the relative file name. Do not end the path with the directory separator character.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="fileName" /> is null. </exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission. </exception>
		/// <exception cref="T:System.ArgumentException">The file name is empty, contains only white spaces, or contains invalid characters. </exception>
		/// <exception cref="T:System.UnauthorizedAccessException">Access to <paramref name="fileName" /> is denied. </exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. For example, on Windows-based platforms, paths must be less than 248 characters, and file names must be less than 260 characters. </exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="fileName" /> contains a colon (:) in the middle of the string. </exception>
		// Token: 0x06003F27 RID: 16167 RVA: 0x000EFA3A File Offset: 0x000EDC3A
		public FileInfo(string fileName)
			: this(fileName, null, null, false)
		{
		}

		// Token: 0x06003F28 RID: 16168 RVA: 0x000EFA48 File Offset: 0x000EDC48
		internal FileInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false)
		{
			if (originalPath == null)
			{
				throw new ArgumentNullException("fileName");
			}
			this.OriginalPath = originalPath;
			fullPath = fullPath ?? originalPath;
			this.FullPath = (isNormalized ? (fullPath ?? originalPath) : Path.GetFullPath(fullPath));
			this._name = fileName ?? Path.GetFileName(originalPath);
		}

		/// <summary>Gets the size, in bytes, of the current file.</summary>
		/// <returns>The size of the current file in bytes.</returns>
		/// <exception cref="T:System.IO.IOException">
		///   <see cref="M:System.IO.FileSystemInfo.Refresh" /> cannot update the state of the file or directory. </exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file does not exist.-or- The Length property is called for a directory. </exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06003F29 RID: 16169 RVA: 0x000EFAA2 File Offset: 0x000EDCA2
		public long Length
		{
			get
			{
				if ((base.Attributes & FileAttributes.Directory) == FileAttributes.Directory)
				{
					throw new FileNotFoundException(SR.Format("Could not find file '{0}'.", this.FullPath), this.FullPath);
				}
				return base.LengthCore;
			}
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x000EF3B1 File Offset: 0x000ED5B1
		private FileInfo(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Gets the name of the file.</summary>
		/// <returns>The name of the file.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06003F2B RID: 16171 RVA: 0x000EFAD3 File Offset: 0x000EDCD3
		public override string Name
		{
			get
			{
				return this._name;
			}
		}
	}
}
