using System;

namespace System.Xml
{
	/// <summary>Specifies the state of the <see cref="T:System.Xml.XmlWriter" />.</summary>
	// Token: 0x02000079 RID: 121
	public enum WriteState
	{
		/// <summary>Indicates that a Write method has not yet been called.</summary>
		// Token: 0x04000320 RID: 800
		Start,
		/// <summary>Indicates that the prolog is being written.</summary>
		// Token: 0x04000321 RID: 801
		Prolog,
		/// <summary>Indicates that an element start tag is being written.</summary>
		// Token: 0x04000322 RID: 802
		Element,
		/// <summary>Indicates that an attribute value is being written.</summary>
		// Token: 0x04000323 RID: 803
		Attribute,
		/// <summary>Indicates that element content is being written.</summary>
		// Token: 0x04000324 RID: 804
		Content,
		/// <summary>Indicates that the <see cref="M:System.Xml.XmlWriter.Close" /> method has been called.</summary>
		// Token: 0x04000325 RID: 805
		Closed,
		/// <summary>An exception has been thrown, which has left the <see cref="T:System.Xml.XmlWriter" /> in an invalid state. You can call the <see cref="M:System.Xml.XmlWriter.Close" /> method to put the <see cref="T:System.Xml.XmlWriter" /> in the <see cref="F:System.Xml.WriteState.Closed" /> state. Any other <see cref="T:System.Xml.XmlWriter" /> method calls results in an <see cref="T:System.InvalidOperationException" />.</summary>
		// Token: 0x04000326 RID: 806
		Error
	}
}
