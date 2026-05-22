using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace System
{
	// Token: 0x0200010B RID: 267
	internal class LazyHelper
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00027C44 File Offset: 0x00025E44
		internal LazyState State { get; }

		// Token: 0x060008DA RID: 2266 RVA: 0x00027C4C File Offset: 0x00025E4C
		internal LazyHelper(LazyState state)
		{
			this.State = state;
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00027C5C File Offset: 0x00025E5C
		internal LazyHelper(LazyThreadSafetyMode mode, Exception exception)
		{
			switch (mode)
			{
			case LazyThreadSafetyMode.None:
				this.State = LazyState.NoneException;
				break;
			case LazyThreadSafetyMode.PublicationOnly:
				this.State = LazyState.PublicationOnlyException;
				break;
			case LazyThreadSafetyMode.ExecutionAndPublication:
				this.State = LazyState.ExecutionAndPublicationException;
				break;
			}
			this._exceptionDispatch = ExceptionDispatchInfo.Capture(exception);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00027CA9 File Offset: 0x00025EA9
		internal void ThrowException()
		{
			this._exceptionDispatch.Throw();
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00027CB8 File Offset: 0x00025EB8
		internal static LazyHelper Create(LazyThreadSafetyMode mode, bool useDefaultConstructor)
		{
			switch (mode)
			{
			case LazyThreadSafetyMode.None:
				if (!useDefaultConstructor)
				{
					return LazyHelper.NoneViaFactory;
				}
				return LazyHelper.NoneViaConstructor;
			case LazyThreadSafetyMode.PublicationOnly:
				if (!useDefaultConstructor)
				{
					return LazyHelper.PublicationOnlyViaFactory;
				}
				return LazyHelper.PublicationOnlyViaConstructor;
			case LazyThreadSafetyMode.ExecutionAndPublication:
				return new LazyHelper(useDefaultConstructor ? LazyState.ExecutionAndPublicationViaConstructor : LazyState.ExecutionAndPublicationViaFactory);
			default:
				throw new ArgumentOutOfRangeException("mode", "The mode argument specifies an invalid value.");
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00027D14 File Offset: 0x00025F14
		internal static object CreateViaDefaultConstructor(Type type)
		{
			object obj;
			try
			{
				obj = Activator.CreateInstance(type);
			}
			catch (MissingMethodException)
			{
				throw new MissingMemberException("The lazily-initialized type does not have a public, parameterless constructor.");
			}
			return obj;
		}

		// Token: 0x0400043C RID: 1084
		internal static readonly LazyHelper NoneViaConstructor = new LazyHelper(LazyState.NoneViaConstructor);

		// Token: 0x0400043D RID: 1085
		internal static readonly LazyHelper NoneViaFactory = new LazyHelper(LazyState.NoneViaFactory);

		// Token: 0x0400043E RID: 1086
		internal static readonly LazyHelper PublicationOnlyViaConstructor = new LazyHelper(LazyState.PublicationOnlyViaConstructor);

		// Token: 0x0400043F RID: 1087
		internal static readonly LazyHelper PublicationOnlyViaFactory = new LazyHelper(LazyState.PublicationOnlyViaFactory);

		// Token: 0x04000440 RID: 1088
		internal static readonly LazyHelper PublicationOnlyWaitForOtherThreadToPublish = new LazyHelper(LazyState.PublicationOnlyWait);

		// Token: 0x04000442 RID: 1090
		private readonly ExceptionDispatchInfo _exceptionDispatch;
	}
}
