using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.IO.Enumeration
{
	// Token: 0x020007CB RID: 1995
	public abstract class FileSystemEnumerator<TResult> : CriticalFinalizerObject, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		// Token: 0x060040EB RID: 16619 RVA: 0x000F6188 File Offset: 0x000F4388
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool GetData()
		{
			Interop.NtDll.IO_STATUS_BLOCK io_STATUS_BLOCK;
			int num = Interop.NtDll.NtQueryDirectoryFile(this._directoryHandle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, out io_STATUS_BLOCK, this._buffer, (uint)this._bufferLength, Interop.NtDll.FILE_INFORMATION_CLASS.FileFullDirectoryInformation, Interop.BOOLEAN.FALSE, null, Interop.BOOLEAN.FALSE);
			uint num2 = (uint)num;
			if (num2 == 0U)
			{
				return true;
			}
			if (num2 == 2147483654U)
			{
				this.DirectoryFinished();
				return false;
			}
			int num3 = (int)Interop.NtDll.RtlNtStatusToDosError(num);
			if ((num3 == 5 && this._options.IgnoreInaccessible) || this.ContinueOnError(num3))
			{
				this.DirectoryFinished();
				return false;
			}
			throw Win32Marshal.GetExceptionForWin32Error(num3, this._currentPath);
		}

		// Token: 0x060040EC RID: 16620 RVA: 0x000F6210 File Offset: 0x000F4410
		private IntPtr CreateRelativeDirectoryHandle(ReadOnlySpan<char> relativePath, string fullPath)
		{
			ValueTuple<int, IntPtr> valueTuple = Interop.NtDll.CreateFile(relativePath, this._directoryHandle, Interop.NtDll.CreateDisposition.FILE_OPEN, Interop.NtDll.DesiredAccess.FILE_READ_DATA | Interop.NtDll.DesiredAccess.SYNCHRONIZE, FileShare.Read | FileShare.Write | FileShare.Delete, (FileAttributes)0, (Interop.NtDll.CreateOptions)16417U, Interop.NtDll.ObjectAttributes.OBJ_CASE_INSENSITIVE);
			int item = valueTuple.Item1;
			IntPtr item2 = valueTuple.Item2;
			if (item == 0)
			{
				return item2;
			}
			int num = (int)Interop.NtDll.RtlNtStatusToDosError(item);
			if (this.ContinueOnDirectoryError(num, true))
			{
				return IntPtr.Zero;
			}
			throw Win32Marshal.GetExceptionForWin32Error(num, fullPath);
		}

		// Token: 0x060040ED RID: 16621 RVA: 0x000F6268 File Offset: 0x000F4468
		public FileSystemEnumerator(string directory, EnumerationOptions options = null)
		{
			if (directory == null)
			{
				throw new ArgumentNullException("directory");
			}
			this._originalRootDirectory = directory;
			this._rootDirectory = PathInternal.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
			this._options = options ?? EnumerationOptions.Default;
			using (default(DisableMediaInsertionPrompt))
			{
				this._directoryHandle = this.CreateDirectoryHandle(this._rootDirectory, false);
				if (this._directoryHandle == IntPtr.Zero)
				{
					this._lastEntryFound = true;
				}
			}
			this._currentPath = this._rootDirectory;
			int bufferSize = this._options.BufferSize;
			this._bufferLength = ((bufferSize <= 0) ? 4096 : Math.Max(1024, bufferSize));
			try
			{
				this._buffer = Marshal.AllocHGlobal(this._bufferLength);
			}
			catch
			{
				this.CloseDirectoryHandle();
				throw;
			}
		}

		// Token: 0x060040EE RID: 16622 RVA: 0x000F6370 File Offset: 0x000F4570
		private void CloseDirectoryHandle()
		{
			IntPtr intPtr = Interlocked.Exchange(ref this._directoryHandle, IntPtr.Zero);
			if (intPtr != IntPtr.Zero)
			{
				Interop.Kernel32.CloseHandle(intPtr);
			}
		}

		// Token: 0x060040EF RID: 16623 RVA: 0x000F63A4 File Offset: 0x000F45A4
		private IntPtr CreateDirectoryHandle(string path, bool ignoreNotFound = false)
		{
			IntPtr intPtr = Interop.Kernel32.CreateFile_IntPtr(path, 1, FileShare.Read | FileShare.Write | FileShare.Delete, FileMode.Open, 33554432);
			if (!(intPtr == IntPtr.Zero) && !(intPtr == (IntPtr)(-1)))
			{
				return intPtr;
			}
			int num = Marshal.GetLastWin32Error();
			if (this.ContinueOnDirectoryError(num, ignoreNotFound))
			{
				return IntPtr.Zero;
			}
			if (num == 2)
			{
				num = 3;
			}
			throw Win32Marshal.GetExceptionForWin32Error(num, path);
		}

		// Token: 0x060040F0 RID: 16624 RVA: 0x000F6400 File Offset: 0x000F4600
		private bool ContinueOnDirectoryError(int error, bool ignoreNotFound)
		{
			return (ignoreNotFound && (error == 2 || error == 3 || error == 267)) || (error == 5 && this._options.IgnoreInaccessible) || this.ContinueOnError(error);
		}

		// Token: 0x060040F1 RID: 16625 RVA: 0x000F6430 File Offset: 0x000F4630
		public unsafe bool MoveNext()
		{
			if (this._lastEntryFound)
			{
				return false;
			}
			FileSystemEntry fileSystemEntry = default(FileSystemEntry);
			object @lock = this._lock;
			bool flag2;
			lock (@lock)
			{
				if (this._lastEntryFound)
				{
					flag2 = false;
				}
				else
				{
					for (;;)
					{
						this.FindNextEntry();
						if (this._lastEntryFound)
						{
							break;
						}
						FileSystemEntry.Initialize(ref fileSystemEntry, this._entry, this._currentPath, this._rootDirectory, this._originalRootDirectory);
						if ((this._entry->FileAttributes & this._options.AttributesToSkip) == (FileAttributes)0)
						{
							if ((this._entry->FileAttributes & FileAttributes.Directory) != (FileAttributes)0)
							{
								if (this._entry->FileName.Length <= 2 && *this._entry->FileName[0] == 46 && (this._entry->FileName.Length != 2 || *this._entry->FileName[1] == 46))
								{
									if (!this._options.ReturnSpecialDirectories)
									{
										continue;
									}
								}
								else if (this._options.RecurseSubdirectories && this.ShouldRecurseIntoEntry(ref fileSystemEntry))
								{
									string text = Path.Join(this._currentPath, this._entry->FileName);
									IntPtr intPtr = this.CreateRelativeDirectoryHandle(this._entry->FileName, text);
									if (intPtr != IntPtr.Zero)
									{
										try
										{
											if (this._pending == null)
											{
												this._pending = new Queue<ValueTuple<IntPtr, string>>();
											}
											this._pending.Enqueue(new ValueTuple<IntPtr, string>(intPtr, text));
										}
										catch
										{
											Interop.Kernel32.CloseHandle(intPtr);
											throw;
										}
									}
								}
							}
							if (this.ShouldIncludeEntry(ref fileSystemEntry))
							{
								goto Block_15;
							}
						}
					}
					return false;
					Block_15:
					this._current = this.TransformEntry(ref fileSystemEntry);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060040F2 RID: 16626 RVA: 0x000F6640 File Offset: 0x000F4840
		private unsafe void FindNextEntry()
		{
			this._entry = Interop.NtDll.FILE_FULL_DIR_INFORMATION.GetNextInfo(this._entry);
			if (this._entry != null)
			{
				return;
			}
			if (this.GetData())
			{
				this._entry = (Interop.NtDll.FILE_FULL_DIR_INFORMATION*)(void*)this._buffer;
			}
		}

		// Token: 0x060040F3 RID: 16627 RVA: 0x000F6678 File Offset: 0x000F4878
		private bool DequeueNextDirectory()
		{
			if (this._pending == null || this._pending.Count == 0)
			{
				return false;
			}
			ValueTuple<IntPtr, string> valueTuple = this._pending.Dequeue();
			this._directoryHandle = valueTuple.Item1;
			this._currentPath = valueTuple.Item2;
			return true;
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x000F66C4 File Offset: 0x000F48C4
		private void InternalDispose(bool disposing)
		{
			if (this._lock != null)
			{
				object @lock = this._lock;
				lock (@lock)
				{
					this._lastEntryFound = true;
					this.CloseDirectoryHandle();
					if (this._pending != null)
					{
						while (this._pending.Count > 0)
						{
							Interop.Kernel32.CloseHandle(this._pending.Dequeue().Item1);
						}
						this._pending = null;
					}
					if (this._buffer != (IntPtr)0)
					{
						Marshal.FreeHGlobal(this._buffer);
					}
					this._buffer = 0;
				}
			}
			this.Dispose(disposing);
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected virtual bool ShouldIncludeEntry(ref FileSystemEntry entry)
		{
			return true;
		}

		// Token: 0x060040F6 RID: 16630 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected virtual bool ShouldRecurseIntoEntry(ref FileSystemEntry entry)
		{
			return true;
		}

		// Token: 0x060040F7 RID: 16631
		protected abstract TResult TransformEntry(ref FileSystemEntry entry);

		// Token: 0x060040F8 RID: 16632 RVA: 0x00002BF5 File Offset: 0x00000DF5
		protected virtual void OnDirectoryFinished(ReadOnlySpan<char> directory)
		{
		}

		// Token: 0x060040F9 RID: 16633 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected virtual bool ContinueOnError(int error)
		{
			return false;
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x000F6778 File Offset: 0x000F4978
		public TResult Current
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x060040FB RID: 16635 RVA: 0x000F6780 File Offset: 0x000F4980
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060040FC RID: 16636 RVA: 0x000F678D File Offset: 0x000F498D
		private unsafe void DirectoryFinished()
		{
			this._entry = default(Interop.NtDll.FILE_FULL_DIR_INFORMATION*);
			this.CloseDirectoryHandle();
			this.OnDirectoryFinished(this._currentPath);
			if (!this.DequeueNextDirectory())
			{
				this._lastEntryFound = true;
				return;
			}
			this.FindNextEntry();
		}

		// Token: 0x060040FD RID: 16637 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public void Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060040FE RID: 16638 RVA: 0x000F67C8 File Offset: 0x000F49C8
		public void Dispose()
		{
			this.InternalDispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060040FF RID: 16639 RVA: 0x00002BF5 File Offset: 0x00000DF5
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x000F67D8 File Offset: 0x000F49D8
		~FileSystemEnumerator()
		{
			this.InternalDispose(false);
		}

		// Token: 0x040021D9 RID: 8665
		private readonly string _originalRootDirectory;

		// Token: 0x040021DA RID: 8666
		private readonly string _rootDirectory;

		// Token: 0x040021DB RID: 8667
		private readonly EnumerationOptions _options;

		// Token: 0x040021DC RID: 8668
		private readonly object _lock = new object();

		// Token: 0x040021DD RID: 8669
		private unsafe Interop.NtDll.FILE_FULL_DIR_INFORMATION* _entry;

		// Token: 0x040021DE RID: 8670
		private TResult _current;

		// Token: 0x040021DF RID: 8671
		private IntPtr _buffer;

		// Token: 0x040021E0 RID: 8672
		private int _bufferLength;

		// Token: 0x040021E1 RID: 8673
		private IntPtr _directoryHandle;

		// Token: 0x040021E2 RID: 8674
		private string _currentPath;

		// Token: 0x040021E3 RID: 8675
		private bool _lastEntryFound;

		// Token: 0x040021E4 RID: 8676
		[TupleElementNames(new string[] { "Handle", "Path" })]
		private Queue<ValueTuple<IntPtr, string>> _pending;
	}
}
