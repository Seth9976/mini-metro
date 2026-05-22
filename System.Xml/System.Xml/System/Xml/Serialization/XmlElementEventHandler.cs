using System;

namespace System.Xml.Serialization
{
	/// <summary>Represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownElement" /> event of an <see cref="T:System.Xml.Serialization.XmlSerializer" />.</summary>
	/// <param name="sender">The source of the event. </param>
	/// <param name="e">A <see cref="T:System.Xml.Serialization.XmlElementEventArgs" />  that contains the event data. </param>
	// Token: 0x02000193 RID: 403
	// (Invoke) Token: 0x06001602 RID: 5634
	public delegate void XmlElementEventHandler(object sender, XmlElementEventArgs e);
}
