using System;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.BackgroundWorker.DoWork" /> event handler.</summary>
	// Token: 0x02000335 RID: 821
	public class DoWorkEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DoWorkEventArgs" /> class.</summary>
		/// <param name="argument">Specifies an argument for an asynchronous operation.</param>
		// Token: 0x06001455 RID: 5205 RVA: 0x0004DFB8 File Offset: 0x0004C1B8
		public DoWorkEventArgs(object argument)
		{
			this.argument = argument;
		}

		/// <summary>Gets a value that represents the argument of an asynchronous operation.</summary>
		/// <returns>An <see cref="T:System.Object" /> representing the argument of an asynchronous operation.</returns>
		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x0004DFC7 File Offset: 0x0004C1C7
		[SRDescription("Argument passed into the worker handler from BackgroundWorker.RunWorkerAsync.")]
		public object Argument
		{
			get
			{
				return this.argument;
			}
		}

		/// <summary>Gets or sets a value that represents the result of an asynchronous operation.</summary>
		/// <returns>An <see cref="T:System.Object" /> representing the result of an asynchronous operation.</returns>
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x0004DFCF File Offset: 0x0004C1CF
		// (set) Token: 0x06001458 RID: 5208 RVA: 0x0004DFD7 File Offset: 0x0004C1D7
		[SRDescription("Result from the worker function.")]
		public object Result
		{
			get
			{
				return this.result;
			}
			set
			{
				this.result = value;
			}
		}

		// Token: 0x04000C1D RID: 3101
		private object result;

		// Token: 0x04000C1E RID: 3102
		private object argument;
	}
}
