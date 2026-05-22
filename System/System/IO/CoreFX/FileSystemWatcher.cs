using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Enumeration;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.IO.CoreFX
{
	// Token: 0x020003C5 RID: 965
	public class FileSystemWatcher : Component, ISupportInitialize
	{
		// Token: 0x06001889 RID: 6281 RVA: 0x00063638 File Offset: 0x00061838
		private void StartRaisingEvents()
		{
			if (this.IsSuspended())
			{
				this._enabled = true;
				return;
			}
			if (!FileSystemWatcher.IsHandleInvalid(this._directoryHandle))
			{
				return;
			}
			this._directoryHandle = global::Interop.Kernel32.CreateFile(this._directory, 1, FileShare.Read | FileShare.Write | FileShare.Delete, FileMode.Open, 1107296256);
			if (FileSystemWatcher.IsHandleInvalid(this._directoryHandle))
			{
				this._directoryHandle = null;
				throw new FileNotFoundException(SR.Format("Error reading the {0} directory.", this._directory));
			}
			FileSystemWatcher.AsyncReadState asyncReadState;
			try
			{
				int num = Interlocked.Increment(ref this._currentSession);
				byte[] array = this.AllocateBuffer();
				asyncReadState = new FileSystemWatcher.AsyncReadState(num, array, this._directoryHandle, ThreadPoolBoundHandle.BindHandle(this._directoryHandle));
				asyncReadState.PreAllocatedOverlapped = new PreAllocatedOverlapped(new IOCompletionCallback(this.ReadDirectoryChangesCallback), asyncReadState, array);
			}
			catch
			{
				this._directoryHandle.Dispose();
				this._directoryHandle = null;
				throw;
			}
			this._enabled = true;
			this.Monitor(asyncReadState);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x00063720 File Offset: 0x00061920
		private void StopRaisingEvents()
		{
			this._enabled = false;
			if (this.IsSuspended())
			{
				return;
			}
			if (FileSystemWatcher.IsHandleInvalid(this._directoryHandle))
			{
				return;
			}
			Interlocked.Increment(ref this._currentSession);
			this._directoryHandle.Dispose();
			this._directoryHandle = null;
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x0006375E File Offset: 0x0006195E
		private void FinalizeDispose()
		{
			if (!FileSystemWatcher.IsHandleInvalid(this._directoryHandle))
			{
				this._directoryHandle.Dispose();
			}
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x00063778 File Offset: 0x00061978
		private static bool IsHandleInvalid(SafeFileHandle handle)
		{
			return handle == null || handle.IsInvalid || handle.IsClosed;
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00063790 File Offset: 0x00061990
		private unsafe void Monitor(FileSystemWatcher.AsyncReadState state)
		{
			NativeOverlapped* ptr = null;
			bool flag = false;
			try
			{
				if (this._enabled && !FileSystemWatcher.IsHandleInvalid(state.DirectoryHandle))
				{
					ptr = state.ThreadPoolBinding.AllocateNativeOverlapped(state.PreAllocatedOverlapped);
					int num;
					flag = global::Interop.Kernel32.ReadDirectoryChangesW(state.DirectoryHandle, state.Buffer, this._internalBufferSize, this._includeSubdirectories, (int)this._notifyFilters, out num, ptr, IntPtr.Zero);
				}
			}
			catch (ObjectDisposedException)
			{
			}
			catch (ArgumentNullException)
			{
			}
			finally
			{
				if (!flag)
				{
					if (ptr != null)
					{
						state.ThreadPoolBinding.FreeNativeOverlapped(ptr);
					}
					state.PreAllocatedOverlapped.Dispose();
					state.ThreadPoolBinding.Dispose();
					if (!FileSystemWatcher.IsHandleInvalid(state.DirectoryHandle))
					{
						this.OnError(new ErrorEventArgs(new Win32Exception()));
					}
				}
			}
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x00063874 File Offset: 0x00061A74
		private unsafe void ReadDirectoryChangesCallback(uint errorCode, uint numBytes, NativeOverlapped* overlappedPointer)
		{
			FileSystemWatcher.AsyncReadState asyncReadState = (FileSystemWatcher.AsyncReadState)ThreadPoolBoundHandle.GetNativeOverlappedState(overlappedPointer);
			try
			{
				if (!FileSystemWatcher.IsHandleInvalid(asyncReadState.DirectoryHandle))
				{
					if (errorCode != 0U)
					{
						if (errorCode != 995U)
						{
							this.OnError(new ErrorEventArgs(new Win32Exception((int)errorCode)));
							this.EnableRaisingEvents = false;
						}
					}
					else if (asyncReadState.Session == Volatile.Read(ref this._currentSession))
					{
						if (numBytes == 0U)
						{
							this.NotifyInternalBufferOverflowEvent();
						}
						else
						{
							this.ParseEventBufferAndNotifyForEach(asyncReadState.Buffer);
						}
					}
				}
			}
			finally
			{
				asyncReadState.ThreadPoolBinding.FreeNativeOverlapped(overlappedPointer);
				this.Monitor(asyncReadState);
			}
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x00063914 File Offset: 0x00061B14
		private unsafe void ParseEventBufferAndNotifyForEach(byte[] buffer)
		{
			int num = 0;
			string text = null;
			int num2;
			do
			{
				int num3;
				string text2;
				fixed (byte* ptr = &buffer[0])
				{
					byte* ptr2 = ptr;
					num2 = *(int*)(ptr2 + num);
					num3 = *(int*)(ptr2 + num + 4);
					int num4 = *(int*)(ptr2 + num + 8);
					text2 = new string((char*)(ptr2 + num + 12), 0, num4 / 2);
				}
				if (num3 == 4)
				{
					text = text2;
				}
				else if (num3 == 5)
				{
					this.NotifyRenameEventArgs(WatcherChangeTypes.Renamed, text2, text);
					text = null;
				}
				else
				{
					if (text != null)
					{
						this.NotifyRenameEventArgs(WatcherChangeTypes.Renamed, null, text);
						text = null;
					}
					switch (num3)
					{
					case 1:
						this.NotifyFileSystemEventArgs(WatcherChangeTypes.Created, text2);
						break;
					case 2:
						this.NotifyFileSystemEventArgs(WatcherChangeTypes.Deleted, text2);
						break;
					case 3:
						this.NotifyFileSystemEventArgs(WatcherChangeTypes.Changed, text2);
						break;
					}
				}
				num += num2;
			}
			while (num2 != 0);
			if (text != null)
			{
				this.NotifyRenameEventArgs(WatcherChangeTypes.Renamed, null, text);
			}
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x000639F9 File Offset: 0x00061BF9
		public FileSystemWatcher()
		{
			this._directory = string.Empty;
		}

		// Token: 0x17000541 RID: 1345
		// (set) Token: 0x06001891 RID: 6289 RVA: 0x00063A2C File Offset: 0x00061C2C
		public NotifyFilters NotifyFilter
		{
			set
			{
				if ((value & ~(NotifyFilters.Attributes | NotifyFilters.CreationTime | NotifyFilters.DirectoryName | NotifyFilters.FileName | NotifyFilters.LastAccess | NotifyFilters.LastWrite | NotifyFilters.Security | NotifyFilters.Size)) != (NotifyFilters)0)
				{
					throw new ArgumentException(SR.Format("The value of argument '{0}' ({1}) is invalid for Enum type '{2}'.", "value", (int)value, "NotifyFilters"));
				}
				if (this._notifyFilters != value)
				{
					this._notifyFilters = value;
					this.Restart();
				}
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x00063A78 File Offset: 0x00061C78
		public Collection<string> Filters
		{
			get
			{
				return this._filters;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (set) Token: 0x06001893 RID: 6291 RVA: 0x00063A80 File Offset: 0x00061C80
		public bool EnableRaisingEvents
		{
			set
			{
				if (this._enabled == value)
				{
					return;
				}
				if (this.IsSuspended())
				{
					this._enabled = value;
					return;
				}
				if (value)
				{
					this.StartRaisingEventsIfNotDisposed();
					return;
				}
				this.StopRaisingEvents();
			}
		}

		// Token: 0x17000544 RID: 1348
		// (set) Token: 0x06001894 RID: 6292 RVA: 0x00063AAC File Offset: 0x00061CAC
		public string Filter
		{
			set
			{
				this.Filters.Clear();
				this.Filters.Add(value);
			}
		}

		// Token: 0x17000545 RID: 1349
		// (set) Token: 0x06001895 RID: 6293 RVA: 0x00063AC5 File Offset: 0x00061CC5
		public bool IncludeSubdirectories
		{
			set
			{
				if (this._includeSubdirectories != value)
				{
					this._includeSubdirectories = value;
					this.Restart();
				}
			}
		}

		// Token: 0x17000546 RID: 1350
		// (set) Token: 0x06001896 RID: 6294 RVA: 0x00063ADD File Offset: 0x00061CDD
		public int InternalBufferSize
		{
			set
			{
				if ((ulong)this._internalBufferSize != (ulong)((long)value))
				{
					if (value < 4096)
					{
						this._internalBufferSize = 4096U;
					}
					else
					{
						this._internalBufferSize = (uint)value;
					}
					this.Restart();
				}
			}
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00063B0C File Offset: 0x00061D0C
		private byte[] AllocateBuffer()
		{
			byte[] array;
			try
			{
				array = new byte[this._internalBufferSize];
			}
			catch (OutOfMemoryException)
			{
				throw new OutOfMemoryException(SR.Format("The specified buffer size is too large. FileSystemWatcher cannot allocate {0} bytes for the internal buffer.", this._internalBufferSize));
			}
			return array;
		}

		// Token: 0x17000547 RID: 1351
		// (set) Token: 0x06001898 RID: 6296 RVA: 0x00063B54 File Offset: 0x00061D54
		public string Path
		{
			set
			{
				value = ((value == null) ? string.Empty : value);
				if (!string.Equals(this._directory, value, PathInternal.StringComparison))
				{
					if (value.Length == 0)
					{
						throw new ArgumentException(SR.Format("The directory name {0} is invalid.", value), "Path");
					}
					if (!Directory.Exists(value))
					{
						throw new ArgumentException(SR.Format("The directory name '{0}' does not exist.", value), "Path");
					}
					this._directory = value;
					this.Restart();
				}
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06001899 RID: 6297 RVA: 0x00063BCA File Offset: 0x00061DCA
		// (remove) Token: 0x0600189A RID: 6298 RVA: 0x00063BE3 File Offset: 0x00061DE3
		public event FileSystemEventHandler Changed
		{
			add
			{
				this._onChangedHandler = (FileSystemEventHandler)Delegate.Combine(this._onChangedHandler, value);
			}
			remove
			{
				this._onChangedHandler = (FileSystemEventHandler)Delegate.Remove(this._onChangedHandler, value);
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x0600189B RID: 6299 RVA: 0x00063BFC File Offset: 0x00061DFC
		// (remove) Token: 0x0600189C RID: 6300 RVA: 0x00063C15 File Offset: 0x00061E15
		public event FileSystemEventHandler Created
		{
			add
			{
				this._onCreatedHandler = (FileSystemEventHandler)Delegate.Combine(this._onCreatedHandler, value);
			}
			remove
			{
				this._onCreatedHandler = (FileSystemEventHandler)Delegate.Remove(this._onCreatedHandler, value);
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x0600189D RID: 6301 RVA: 0x00063C2E File Offset: 0x00061E2E
		// (remove) Token: 0x0600189E RID: 6302 RVA: 0x00063C47 File Offset: 0x00061E47
		public event FileSystemEventHandler Deleted
		{
			add
			{
				this._onDeletedHandler = (FileSystemEventHandler)Delegate.Combine(this._onDeletedHandler, value);
			}
			remove
			{
				this._onDeletedHandler = (FileSystemEventHandler)Delegate.Remove(this._onDeletedHandler, value);
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x0600189F RID: 6303 RVA: 0x00063C60 File Offset: 0x00061E60
		// (remove) Token: 0x060018A0 RID: 6304 RVA: 0x00063C79 File Offset: 0x00061E79
		public event ErrorEventHandler Error
		{
			add
			{
				this._onErrorHandler = (ErrorEventHandler)Delegate.Combine(this._onErrorHandler, value);
			}
			remove
			{
				this._onErrorHandler = (ErrorEventHandler)Delegate.Remove(this._onErrorHandler, value);
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060018A1 RID: 6305 RVA: 0x00063C92 File Offset: 0x00061E92
		// (remove) Token: 0x060018A2 RID: 6306 RVA: 0x00063CAB File Offset: 0x00061EAB
		public event RenamedEventHandler Renamed
		{
			add
			{
				this._onRenamedHandler = (RenamedEventHandler)Delegate.Combine(this._onRenamedHandler, value);
			}
			remove
			{
				this._onRenamedHandler = (RenamedEventHandler)Delegate.Remove(this._onRenamedHandler, value);
			}
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x00063CC4 File Offset: 0x00061EC4
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.StopRaisingEvents();
					this._onChangedHandler = null;
					this._onCreatedHandler = null;
					this._onDeletedHandler = null;
					this._onRenamedHandler = null;
					this._onErrorHandler = null;
				}
				else
				{
					this.FinalizeDispose();
				}
			}
			finally
			{
				this._disposed = true;
				base.Dispose(disposing);
			}
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00063D28 File Offset: 0x00061F28
		private bool MatchPattern(ReadOnlySpan<char> relativePath)
		{
			if (relativePath.IsWhiteSpace())
			{
				return false;
			}
			ReadOnlySpan<char> fileName = global::System.IO.Path.GetFileName(relativePath);
			if (fileName.Length == 0)
			{
				return false;
			}
			string[] filters = this._filters.GetFilters();
			if (filters.Length == 0)
			{
				return true;
			}
			string[] array = filters;
			for (int i = 0; i < array.Length; i++)
			{
				if (FileSystemName.MatchesSimpleExpression(array[i], fileName, !PathInternal.IsCaseSensitive))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x00063D8E File Offset: 0x00061F8E
		private void NotifyInternalBufferOverflowEvent()
		{
			ErrorEventHandler onErrorHandler = this._onErrorHandler;
			if (onErrorHandler == null)
			{
				return;
			}
			onErrorHandler(this, new ErrorEventArgs(new InternalBufferOverflowException(SR.Format("Too many changes at once in directory:{0}.", this._directory))));
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x00063DBC File Offset: 0x00061FBC
		private void NotifyRenameEventArgs(WatcherChangeTypes action, ReadOnlySpan<char> name, ReadOnlySpan<char> oldName)
		{
			RenamedEventHandler onRenamedHandler = this._onRenamedHandler;
			if (onRenamedHandler != null && (this.MatchPattern(name) || this.MatchPattern(oldName)))
			{
				onRenamedHandler(this, new RenamedEventArgs(action, this._directory, name.IsEmpty ? null : name.ToString(), oldName.IsEmpty ? null : oldName.ToString()));
			}
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x00063E2A File Offset: 0x0006202A
		private FileSystemEventHandler GetHandler(WatcherChangeTypes changeType)
		{
			switch (changeType)
			{
			case WatcherChangeTypes.Created:
				return this._onCreatedHandler;
			case WatcherChangeTypes.Deleted:
				return this._onDeletedHandler;
			case WatcherChangeTypes.Changed:
				return this._onChangedHandler;
			}
			return null;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00063E5C File Offset: 0x0006205C
		private void NotifyFileSystemEventArgs(WatcherChangeTypes changeType, string name)
		{
			FileSystemEventHandler handler = this.GetHandler(changeType);
			if (handler != null && this.MatchPattern(string.IsNullOrEmpty(name) ? this._directory : name))
			{
				handler(this, new FileSystemEventArgs(changeType, this._directory, name));
			}
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x00063EA8 File Offset: 0x000620A8
		protected void OnError(ErrorEventArgs e)
		{
			ErrorEventHandler onErrorHandler = this._onErrorHandler;
			if (onErrorHandler != null)
			{
				ISynchronizeInvoke synchronizingObject = this.SynchronizingObject;
				if (synchronizingObject != null && synchronizingObject.InvokeRequired)
				{
					synchronizingObject.BeginInvoke(onErrorHandler, new object[] { this, e });
					return;
				}
				onErrorHandler(this, e);
			}
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x00063EF0 File Offset: 0x000620F0
		private void Restart()
		{
			if (!this.IsSuspended() && this._enabled)
			{
				this.StopRaisingEvents();
				this.StartRaisingEventsIfNotDisposed();
			}
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x00063F0E File Offset: 0x0006210E
		private void StartRaisingEventsIfNotDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException(base.GetType().Name);
			}
			this.StartRaisingEvents();
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x0001CEB7 File Offset: 0x0001B0B7
		// (set) Token: 0x060018AD RID: 6317 RVA: 0x00063F2F File Offset: 0x0006212F
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				if (this.Site != null && this.Site.DesignMode)
				{
					this.EnableRaisingEvents = true;
				}
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x00063F54 File Offset: 0x00062154
		public ISynchronizeInvoke SynchronizingObject { get; }

		// Token: 0x060018AF RID: 6319 RVA: 0x00063F5C File Offset: 0x0006215C
		public void BeginInit()
		{
			bool enabled = this._enabled;
			this.StopRaisingEvents();
			this._enabled = enabled;
			this._initializing = true;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x00063F84 File Offset: 0x00062184
		public void EndInit()
		{
			this._initializing = false;
			if (this._directory.Length != 0 && this._enabled)
			{
				this.StartRaisingEvents();
			}
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x00063FA8 File Offset: 0x000621A8
		private bool IsSuspended()
		{
			return this._initializing || base.DesignMode;
		}

		// Token: 0x04000E2A RID: 3626
		private int _currentSession;

		// Token: 0x04000E2B RID: 3627
		private SafeFileHandle _directoryHandle;

		// Token: 0x04000E2C RID: 3628
		private readonly FileSystemWatcher.NormalizedFilterCollection _filters = new FileSystemWatcher.NormalizedFilterCollection();

		// Token: 0x04000E2D RID: 3629
		private string _directory;

		// Token: 0x04000E2E RID: 3630
		private NotifyFilters _notifyFilters = NotifyFilters.DirectoryName | NotifyFilters.FileName | NotifyFilters.LastWrite;

		// Token: 0x04000E2F RID: 3631
		private bool _includeSubdirectories;

		// Token: 0x04000E30 RID: 3632
		private bool _enabled;

		// Token: 0x04000E31 RID: 3633
		private bool _initializing;

		// Token: 0x04000E32 RID: 3634
		private uint _internalBufferSize = 8192U;

		// Token: 0x04000E33 RID: 3635
		private bool _disposed;

		// Token: 0x04000E34 RID: 3636
		private FileSystemEventHandler _onChangedHandler;

		// Token: 0x04000E35 RID: 3637
		private FileSystemEventHandler _onCreatedHandler;

		// Token: 0x04000E36 RID: 3638
		private FileSystemEventHandler _onDeletedHandler;

		// Token: 0x04000E37 RID: 3639
		private RenamedEventHandler _onRenamedHandler;

		// Token: 0x04000E38 RID: 3640
		private ErrorEventHandler _onErrorHandler;

		// Token: 0x04000E39 RID: 3641
		private static readonly char[] s_wildcards = new char[] { '?', '*' };

		// Token: 0x020003C6 RID: 966
		private sealed class AsyncReadState
		{
			// Token: 0x060018B3 RID: 6323 RVA: 0x00063FD1 File Offset: 0x000621D1
			internal AsyncReadState(int session, byte[] buffer, SafeFileHandle handle, ThreadPoolBoundHandle binding)
			{
				this.Session = session;
				this.Buffer = buffer;
				this.DirectoryHandle = handle;
				this.ThreadPoolBinding = binding;
			}

			// Token: 0x1700054A RID: 1354
			// (get) Token: 0x060018B4 RID: 6324 RVA: 0x00063FF6 File Offset: 0x000621F6
			// (set) Token: 0x060018B5 RID: 6325 RVA: 0x00063FFE File Offset: 0x000621FE
			internal int Session { get; private set; }

			// Token: 0x1700054B RID: 1355
			// (get) Token: 0x060018B6 RID: 6326 RVA: 0x00064007 File Offset: 0x00062207
			// (set) Token: 0x060018B7 RID: 6327 RVA: 0x0006400F File Offset: 0x0006220F
			internal byte[] Buffer { get; private set; }

			// Token: 0x1700054C RID: 1356
			// (get) Token: 0x060018B8 RID: 6328 RVA: 0x00064018 File Offset: 0x00062218
			// (set) Token: 0x060018B9 RID: 6329 RVA: 0x00064020 File Offset: 0x00062220
			internal SafeFileHandle DirectoryHandle { get; private set; }

			// Token: 0x1700054D RID: 1357
			// (get) Token: 0x060018BA RID: 6330 RVA: 0x00064029 File Offset: 0x00062229
			// (set) Token: 0x060018BB RID: 6331 RVA: 0x00064031 File Offset: 0x00062231
			internal ThreadPoolBoundHandle ThreadPoolBinding { get; private set; }

			// Token: 0x1700054E RID: 1358
			// (get) Token: 0x060018BC RID: 6332 RVA: 0x0006403A File Offset: 0x0006223A
			// (set) Token: 0x060018BD RID: 6333 RVA: 0x00064042 File Offset: 0x00062242
			internal PreAllocatedOverlapped PreAllocatedOverlapped { get; set; }
		}

		// Token: 0x020003C7 RID: 967
		private sealed class NormalizedFilterCollection : Collection<string>
		{
			// Token: 0x060018BE RID: 6334 RVA: 0x0006404B File Offset: 0x0006224B
			internal NormalizedFilterCollection()
				: base(new FileSystemWatcher.NormalizedFilterCollection.ImmutableStringList())
			{
			}

			// Token: 0x060018BF RID: 6335 RVA: 0x00064058 File Offset: 0x00062258
			protected override void InsertItem(int index, string item)
			{
				base.InsertItem(index, (string.IsNullOrEmpty(item) || item == "*.*") ? "*" : item);
			}

			// Token: 0x060018C0 RID: 6336 RVA: 0x0006407E File Offset: 0x0006227E
			protected override void SetItem(int index, string item)
			{
				base.SetItem(index, (string.IsNullOrEmpty(item) || item == "*.*") ? "*" : item);
			}

			// Token: 0x060018C1 RID: 6337 RVA: 0x000640A4 File Offset: 0x000622A4
			internal string[] GetFilters()
			{
				return ((FileSystemWatcher.NormalizedFilterCollection.ImmutableStringList)base.Items).Items;
			}

			// Token: 0x020003C8 RID: 968
			private sealed class ImmutableStringList : IList<string>, ICollection<string>, IEnumerable<string>, IEnumerable
			{
				// Token: 0x1700054F RID: 1359
				public string this[int index]
				{
					get
					{
						string[] items = this.Items;
						if (index >= items.Length)
						{
							throw new ArgumentOutOfRangeException("index");
						}
						return items[index];
					}
					set
					{
						string[] array = (string[])this.Items.Clone();
						array[index] = value;
						this.Items = array;
					}
				}

				// Token: 0x17000550 RID: 1360
				// (get) Token: 0x060018C4 RID: 6340 RVA: 0x00064109 File Offset: 0x00062309
				public int Count
				{
					get
					{
						return this.Items.Length;
					}
				}

				// Token: 0x17000551 RID: 1361
				// (get) Token: 0x060018C5 RID: 6341 RVA: 0x0000297A File Offset: 0x00000B7A
				public bool IsReadOnly
				{
					get
					{
						return false;
					}
				}

				// Token: 0x060018C6 RID: 6342 RVA: 0x000031FE File Offset: 0x000013FE
				public void Add(string item)
				{
					throw new NotSupportedException();
				}

				// Token: 0x060018C7 RID: 6343 RVA: 0x00064113 File Offset: 0x00062313
				public void Clear()
				{
					this.Items = Array.Empty<string>();
				}

				// Token: 0x060018C8 RID: 6344 RVA: 0x00064120 File Offset: 0x00062320
				public bool Contains(string item)
				{
					return Array.IndexOf<string>(this.Items, item) != -1;
				}

				// Token: 0x060018C9 RID: 6345 RVA: 0x00064134 File Offset: 0x00062334
				public void CopyTo(string[] array, int arrayIndex)
				{
					this.Items.CopyTo(array, arrayIndex);
				}

				// Token: 0x060018CA RID: 6346 RVA: 0x00064143 File Offset: 0x00062343
				public IEnumerator<string> GetEnumerator()
				{
					return ((IEnumerable<string>)this.Items).GetEnumerator();
				}

				// Token: 0x060018CB RID: 6347 RVA: 0x00064150 File Offset: 0x00062350
				public int IndexOf(string item)
				{
					return Array.IndexOf<string>(this.Items, item);
				}

				// Token: 0x060018CC RID: 6348 RVA: 0x00064160 File Offset: 0x00062360
				public void Insert(int index, string item)
				{
					string[] items = this.Items;
					string[] array = new string[items.Length + 1];
					items.AsSpan(0, index).CopyTo(array);
					items.AsSpan(index).CopyTo(array.AsSpan(index + 1));
					array[index] = item;
					this.Items = array;
				}

				// Token: 0x060018CD RID: 6349 RVA: 0x000031FE File Offset: 0x000013FE
				public bool Remove(string item)
				{
					throw new NotSupportedException();
				}

				// Token: 0x060018CE RID: 6350 RVA: 0x000641B8 File Offset: 0x000623B8
				public void RemoveAt(int index)
				{
					string[] items = this.Items;
					string[] array = new string[items.Length - 1];
					items.AsSpan(0, index).CopyTo(array);
					items.AsSpan(index + 1).CopyTo(array.AsSpan(index));
					this.Items = array;
				}

				// Token: 0x060018CF RID: 6351 RVA: 0x0006420A File Offset: 0x0006240A
				IEnumerator IEnumerable.GetEnumerator()
				{
					return this.GetEnumerator();
				}

				// Token: 0x04000E40 RID: 3648
				public string[] Items = Array.Empty<string>();
			}
		}
	}
}
