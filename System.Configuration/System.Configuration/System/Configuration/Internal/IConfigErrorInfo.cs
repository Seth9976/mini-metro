using System;

namespace System.Configuration.Internal
{
	/// <summary>Defines an interface used by the .NET Framework to support creating error configuration records.</summary>
	// Token: 0x02000047 RID: 71
	public interface IConfigErrorInfo
	{
		/// <summary>Gets a string specifying the file name related to the configuration details.</summary>
		/// <returns>A string specifying a filename.</returns>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600020C RID: 524
		string Filename { get; }

		/// <summary>Gets an integer specifying the line number related to the configuration details.</summary>
		/// <returns>An integer specifying a line number.</returns>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600020D RID: 525
		int LineNumber { get; }
	}
}
