using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Customizes SOAP generation and processing for target types. This class cannot be inherited.</summary>
	// Token: 0x02000478 RID: 1144
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	public sealed class SoapTypeAttribute : SoapAttribute
	{
		/// <summary>Gets or sets a value indicating whether the target of the current attribute will be serialized as an XML attribute instead of an XML field.</summary>
		/// <returns>The current implementation always returns false.</returns>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">An attempt was made to set the current property. </exception>
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x000961FD File Offset: 0x000943FD
		public override bool UseAttribute
		{
			get
			{
				return this._useAttribute;
			}
		}

		/// <summary>Gets or sets the XML element name.</summary>
		/// <returns>The XML element name.</returns>
		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x00096205 File Offset: 0x00094405
		public string XmlElementName
		{
			get
			{
				return this._xmlElementName;
			}
		}

		/// <summary>Gets or sets the XML namespace that is used during serialization of the target object type.</summary>
		/// <returns>The XML namespace that is used during serialization of the target object type.</returns>
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x0600254E RID: 9550 RVA: 0x0009620D File Offset: 0x0009440D
		public override string XmlNamespace
		{
			get
			{
				return this._xmlNamespace;
			}
		}

		/// <summary>Gets or sets the XML type name for the target object type.</summary>
		/// <returns>The XML type name for the target object type.</returns>
		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x00096215 File Offset: 0x00094415
		public string XmlTypeName
		{
			get
			{
				return this._xmlTypeName;
			}
		}

		/// <summary>Gets or sets the XML type namespace for the current object type.</summary>
		/// <returns>The XML type namespace for the current object type.</returns>
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x0009621D File Offset: 0x0009441D
		public string XmlTypeNamespace
		{
			get
			{
				return this._xmlTypeNamespace;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x00096225 File Offset: 0x00094425
		internal bool IsInteropXmlElement
		{
			get
			{
				return this._isElement;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x0009622D File Offset: 0x0009442D
		internal bool IsInteropXmlType
		{
			get
			{
				return this._isType;
			}
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x00096238 File Offset: 0x00094438
		internal override void SetReflectionObject(object reflectionObject)
		{
			Type type = (Type)reflectionObject;
			if (this._xmlElementName == null)
			{
				this._xmlElementName = type.Name;
			}
			if (this._xmlTypeName == null)
			{
				this._xmlTypeName = type.Name;
			}
			if (this._xmlTypeNamespace == null)
			{
				string text;
				if (type.Assembly == typeof(object).Assembly)
				{
					text = string.Empty;
				}
				else
				{
					text = type.Assembly.GetName().Name;
				}
				this._xmlTypeNamespace = SoapServices.CodeXmlNamespaceForClrTypeNamespace(type.Namespace, text);
			}
			if (this._xmlNamespace == null)
			{
				this._xmlNamespace = this._xmlTypeNamespace;
			}
		}

		// Token: 0x0400129F RID: 4767
		private bool _useAttribute;

		// Token: 0x040012A0 RID: 4768
		private string _xmlElementName;

		// Token: 0x040012A1 RID: 4769
		private string _xmlNamespace;

		// Token: 0x040012A2 RID: 4770
		private string _xmlTypeName;

		// Token: 0x040012A3 RID: 4771
		private string _xmlTypeNamespace;

		// Token: 0x040012A4 RID: 4772
		private bool _isType;

		// Token: 0x040012A5 RID: 4773
		private bool _isElement;
	}
}
