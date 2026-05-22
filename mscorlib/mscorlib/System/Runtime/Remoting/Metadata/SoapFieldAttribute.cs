using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Customizes SOAP generation and processing for a field. This class cannot be inherited.</summary>
	// Token: 0x02000475 RID: 1141
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class SoapFieldAttribute : SoapAttribute
	{
		/// <summary>Gets or sets the XML element name of the field contained in the <see cref="T:System.Runtime.Remoting.Metadata.SoapFieldAttribute" /> attribute.</summary>
		/// <returns>The XML element name of the field contained in this attribute.</returns>
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06002543 RID: 9539 RVA: 0x00096121 File Offset: 0x00094321
		public string XmlElementName
		{
			get
			{
				return this._elementName;
			}
		}

		/// <summary>Returns a value indicating whether the current attribute contains interop XML element values.</summary>
		/// <returns>true if the current attribute contains interop XML element values; otherwise, false.</returns>
		// Token: 0x06002544 RID: 9540 RVA: 0x00096129 File Offset: 0x00094329
		public bool IsInteropXmlElement()
		{
			return this._isElement;
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x00096134 File Offset: 0x00094334
		internal override void SetReflectionObject(object reflectionObject)
		{
			FieldInfo fieldInfo = (FieldInfo)reflectionObject;
			if (this._elementName == null)
			{
				this._elementName = fieldInfo.Name;
			}
		}

		// Token: 0x04001297 RID: 4759
		private string _elementName;

		// Token: 0x04001298 RID: 4760
		private bool _isElement;
	}
}
