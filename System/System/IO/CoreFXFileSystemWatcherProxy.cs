using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO.CoreFX;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x02000398 RID: 920
	internal class CoreFXFileSystemWatcherProxy : IFileWatcher
	{
		// Token: 0x060017D2 RID: 6098 RVA: 0x0006006C File Offset: 0x0005E26C
		protected void Operation(Action<IDictionary<object, FileSystemWatcher>, ConditionalWeakTable<object, FileSystemWatcher>, IDictionary<object, object>, object> map_op = null, Action<FileSystemWatcher, FileSystemWatcher> object_op = null, object handle = null, Action<FileSystemWatcher, FileSystemWatcher> cancel_op = null)
		{
			FileSystemWatcher internal_fsw = null;
			FileSystemWatcher fsw = null;
			bool flag2;
			if (cancel_op != null)
			{
				bool flag = Monitor.TryEnter(CoreFXFileSystemWatcherProxy.instance, 300);
				flag2 = handle != null && (CoreFXFileSystemWatcherProxy.internal_map.TryGetValue(handle, out internal_fsw) || CoreFXFileSystemWatcherProxy.external_map.TryGetValue(handle, out fsw));
				if (flag2 && flag)
				{
					try
					{
						cancel_op(internal_fsw, fsw);
					}
					catch (Exception)
					{
					}
				}
				if (flag)
				{
					Monitor.Exit(CoreFXFileSystemWatcherProxy.instance);
				}
				if (flag2 && !flag)
				{
					try
					{
						Task.Run<bool>(delegate
						{
							cancel_op(internal_fsw, fsw);
							return true;
						}).Wait(300);
					}
					catch (Exception)
					{
					}
				}
				return;
			}
			IFileWatcher fileWatcher;
			if (map_op != null && handle == null)
			{
				fileWatcher = CoreFXFileSystemWatcherProxy.instance;
				lock (fileWatcher)
				{
					try
					{
						map_op(CoreFXFileSystemWatcherProxy.internal_map, CoreFXFileSystemWatcherProxy.external_map, CoreFXFileSystemWatcherProxy.event_map, null);
					}
					catch (Exception ex)
					{
						throw new InvalidOperationException("map_op", ex);
					}
				}
				return;
			}
			if (handle == null)
			{
				return;
			}
			fileWatcher = CoreFXFileSystemWatcherProxy.instance;
			lock (fileWatcher)
			{
				flag2 = CoreFXFileSystemWatcherProxy.internal_map.TryGetValue(handle, out internal_fsw) && CoreFXFileSystemWatcherProxy.external_map.TryGetValue(handle, out fsw);
				if (flag2 && map_op != null)
				{
					try
					{
						map_op(CoreFXFileSystemWatcherProxy.internal_map, CoreFXFileSystemWatcherProxy.external_map, CoreFXFileSystemWatcherProxy.event_map, handle);
					}
					catch (Exception ex2)
					{
						throw new InvalidOperationException("map_op", ex2);
					}
				}
			}
			if (!flag2 || object_op == null)
			{
				return;
			}
			try
			{
				object_op(internal_fsw, fsw);
			}
			catch (Exception ex3)
			{
				throw new InvalidOperationException("object_op", ex3);
			}
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x00060278 File Offset: 0x0005E478
		protected void ProxyDispatch(object sender, FileAction action, FileSystemEventArgs args)
		{
			RenamedEventArgs renamed = ((action == FileAction.RenamedNewName) ? ((RenamedEventArgs)args) : null);
			object handle = null;
			this.Operation(delegate(IDictionary<object, FileSystemWatcher> in_map, ConditionalWeakTable<object, FileSystemWatcher> out_map, IDictionary<object, object> event_map, object h)
			{
				event_map.TryGetValue(sender, out handle);
			}, null, null, null);
			this.Operation(null, delegate(FileSystemWatcher _, FileSystemWatcher fsw)
			{
				if (!fsw.EnableRaisingEvents)
				{
					return;
				}
				fsw.DispatchEvents(action, args.Name, ref renamed);
				if (fsw.Waiting)
				{
					fsw.Waiting = false;
					Monitor.PulseAll(fsw);
				}
			}, handle, null);
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x000602F4 File Offset: 0x0005E4F4
		protected void ProxyDispatchError(object sender, ErrorEventArgs args)
		{
			object handle = null;
			this.Operation(delegate(IDictionary<object, FileSystemWatcher> in_map, ConditionalWeakTable<object, FileSystemWatcher> out_map, IDictionary<object, object> event_map, object _)
			{
				event_map.TryGetValue(sender, out handle);
			}, null, null, null);
			this.Operation(null, delegate(FileSystemWatcher _, FileSystemWatcher fsw)
			{
				fsw.DispatchErrorEvents(args);
			}, handle, null);
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0006034C File Offset: 0x0005E54C
		public object NewWatcher(FileSystemWatcher fsw)
		{
			object handle = new object();
			FileSystemWatcher result = new FileSystemWatcher();
			result.Changed += delegate(object o, FileSystemEventArgs args)
			{
				Task.Run(delegate
				{
					this.ProxyDispatch(o, FileAction.Modified, args);
				});
			};
			result.Created += delegate(object o, FileSystemEventArgs args)
			{
				Task.Run(delegate
				{
					this.ProxyDispatch(o, FileAction.Added, args);
				});
			};
			result.Deleted += delegate(object o, FileSystemEventArgs args)
			{
				Task.Run(delegate
				{
					this.ProxyDispatch(o, FileAction.Removed, args);
				});
			};
			result.Renamed += delegate(object o, RenamedEventArgs args)
			{
				Task.Run(delegate
				{
					this.ProxyDispatch(o, FileAction.RenamedNewName, args);
				});
			};
			result.Error += delegate(object o, ErrorEventArgs args)
			{
				Task.Run(delegate
				{
					this.ProxyDispatchError(handle, args);
				});
			};
			this.Operation(delegate(IDictionary<object, FileSystemWatcher> in_map, ConditionalWeakTable<object, FileSystemWatcher> out_map, IDictionary<object, object> event_map, object _)
			{
				in_map.Add(handle, result);
				out_map.Add(handle, fsw);
				event_map.Add(result, handle);
			}, null, null, null);
			return handle;
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x00060411 File Offset: 0x0005E611
		public void StartDispatching(object handle)
		{
			if (handle == null)
			{
				return;
			}
			this.Operation(null, delegate(FileSystemWatcher internal_fsw, FileSystemWatcher fsw)
			{
				internal_fsw.Path = fsw.Path;
				internal_fsw.Filter = fsw.Filter;
				internal_fsw.IncludeSubdirectories = fsw.IncludeSubdirectories;
				internal_fsw.InternalBufferSize = fsw.InternalBufferSize;
				internal_fsw.NotifyFilter = fsw.NotifyFilter;
				internal_fsw.Site = fsw.Site;
				internal_fsw.EnableRaisingEvents = true;
			}, handle, null);
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0006043F File Offset: 0x0005E63F
		public void StopDispatching(object handle)
		{
			if (handle == null)
			{
				return;
			}
			this.Operation(null, null, handle, delegate(FileSystemWatcher internal_fsw, FileSystemWatcher fsw)
			{
				if (internal_fsw != null)
				{
					internal_fsw.EnableRaisingEvents = false;
				}
			});
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x00060470 File Offset: 0x0005E670
		public void Dispose(object handle)
		{
			if (handle == null)
			{
				return;
			}
			this.Operation(null, null, handle, delegate(FileSystemWatcher internal_fsw, FileSystemWatcher fsw)
			{
				if (internal_fsw != null)
				{
					internal_fsw.Dispose();
				}
				FileSystemWatcher fileSystemWatcher = CoreFXFileSystemWatcherProxy.internal_map[handle];
				CoreFXFileSystemWatcherProxy.internal_map.Remove(handle);
				CoreFXFileSystemWatcherProxy.external_map.Remove(handle);
				CoreFXFileSystemWatcherProxy.event_map.Remove(fileSystemWatcher);
				handle = null;
			});
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x000604B0 File Offset: 0x0005E6B0
		public static bool GetInstance(out IFileWatcher watcher)
		{
			if (CoreFXFileSystemWatcherProxy.instance != null)
			{
				watcher = CoreFXFileSystemWatcherProxy.instance;
				return true;
			}
			CoreFXFileSystemWatcherProxy.internal_map = new ConcurrentDictionary<object, FileSystemWatcher>();
			CoreFXFileSystemWatcherProxy.external_map = new ConditionalWeakTable<object, FileSystemWatcher>();
			CoreFXFileSystemWatcherProxy.event_map = new ConcurrentDictionary<object, object>();
			IFileWatcher fileWatcher;
			watcher = (fileWatcher = new CoreFXFileSystemWatcherProxy());
			CoreFXFileSystemWatcherProxy.instance = fileWatcher;
			return true;
		}

		// Token: 0x04000D2C RID: 3372
		private static IFileWatcher instance;

		// Token: 0x04000D2D RID: 3373
		private static IDictionary<object, FileSystemWatcher> internal_map;

		// Token: 0x04000D2E RID: 3374
		private static ConditionalWeakTable<object, FileSystemWatcher> external_map;

		// Token: 0x04000D2F RID: 3375
		private static IDictionary<object, object> event_map;
	}
}
