using System;
using Unity;

namespace System
{
	/// <summary>Provides data for the <see cref="E:System.Console.CancelKeyPress" /> event. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000161 RID: 353
	[Serializable]
	public sealed class ConsoleCancelEventArgs : EventArgs
	{
		// Token: 0x06000CBE RID: 3262 RVA: 0x00037498 File Offset: 0x00035698
		internal ConsoleCancelEventArgs(ConsoleSpecialKey type)
		{
			this._type = type;
		}

		/// <summary>Gets or sets a value that indicates whether simultaneously pressing the <see cref="F:System.ConsoleModifiers.Control" /> modifier key and the <see cref="F:System.ConsoleKey.C" /> console key (Ctrl+C) or the Ctrl+Break keys terminates the current process. The default is false, which terminates the current process. </summary>
		/// <returns>true if the current process should resume when the event handler concludes; false if the current process should terminate. The default value is false; the current process terminates when the event handler returns. If true, the current process continues. </returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x000374A7 File Offset: 0x000356A7
		public bool Cancel { get; }

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal ConsoleCancelEventArgs()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040004FD RID: 1277
		private readonly ConsoleSpecialKey _type;
	}
}
