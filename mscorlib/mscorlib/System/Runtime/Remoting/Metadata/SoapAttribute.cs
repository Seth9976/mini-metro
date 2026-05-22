using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Provides default functionality for all SOAP attributes.</summary>
	// Token: 0x02000474 RID: 1140
	[ComVisible(true)]
	public class SoapAttribute : Attribute
	{
		/// <summary>Gets or sets a value indicating whether the target of the current attribute will be serialized as an XML attribute instead of an XML field.</summary>
		/// <returns>true if the target object of the current attribute must be serialized as an XML attribute; false if the target object must be serialized as a subelement.</returns>
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x0600253F RID: 9535 RVA: 0x00096100 File Offset: 0x00094300
		public virtual bool UseAttribute
		{
			get
			{
				return this._useAttribute;
			}
		}

		/// <summary>Gets or sets the XML namespace name.</summary>
		/// <returns>The XML namespace name under which the target of the current attribute is serialized.</returns>
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x00096108 File Offset: 0x00094308
		public virtual string XmlNamespace
		{
			get
			{
				return this.ProtXmlNamespace;
			}
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x00096110 File Offset: 0x00094310
		internal virtual void SetReflectionObject(object reflectionObject)
		{
			this.ReflectInfo = reflectionObject;
		}

		// Token: 0x04001294 RID: 4756
		private bool _useAttribute;

		/// <summary>The XML namespace to which the target of the current SOAP attribute is serialized.</summary>
		// Token: 0x04001295 RID: 4757
		protected string ProtXmlNamespace;

		/// <summary>A reflection object used by attribute classes derived from the <see cref="T:System.Runtime.Remoting.Metadata.SoapAttribute" /> class to set XML serialization information.</summary>
		// Token: 0x04001296 RID: 4758
		protected object ReflectInfo;
	}
}
