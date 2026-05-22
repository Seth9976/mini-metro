using System;

namespace System.Xml
{
	/// <summary>Specifies the state of the reader.</summary>
	// Token: 0x02000030 RID: 48
	public enum ReadState
	{
		/// <summary>The Read method has not been called.</summary>
		// Token: 0x0400008B RID: 139
		Initial,
		/// <summary>The Read method has been called. Additional methods may be called on the reader.</summary>
		// Token: 0x0400008C RID: 140
		Interactive,
		/// <summary>An error occurred that prevents the read operation from continuing.</summary>
		// Token: 0x0400008D RID: 141
		Error,
		/// <summary>The end of the file has been reached successfully.</summary>
		// Token: 0x0400008E RID: 142
		EndOfFile,
		/// <summary>The <see cref="M:System.Xml.XmlReader.Close" /> method has been called.</summary>
		// Token: 0x0400008F RID: 143
		Closed
	}
}
