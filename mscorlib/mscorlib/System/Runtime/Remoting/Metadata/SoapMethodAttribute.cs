using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Customizes SOAP generation and processing for a method. This class cannot be inherited.</summary>
	// Token: 0x02000476 RID: 1142
	[AttributeUsage(AttributeTargets.Method)]
	[ComVisible(true)]
	public sealed class SoapMethodAttribute : SoapAttribute
	{
		/// <summary>Gets or sets a value indicating whether the target of the current attribute will be serialized as an XML attribute instead of an XML field.</summary>
		/// <returns>The current implementation always returns false.</returns>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">An attempt was made to set the current property. </exception>
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x0009615C File Offset: 0x0009435C
		public override bool UseAttribute
		{
			get
			{
				return this._useAttribute;
			}
		}

		/// <summary>Gets or sets the XML namespace that is used during serialization of remote method calls of the target method.</summary>
		/// <returns>The XML namespace that is used during serialization of remote method calls of the target method.</returns>
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x00096164 File Offset: 0x00094364
		public override string XmlNamespace
		{
			get
			{
				return this._namespace;
			}
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x0009616C File Offset: 0x0009436C
		internal override void SetReflectionObject(object reflectionObject)
		{
			MethodBase methodBase = (MethodBase)reflectionObject;
			if (this._responseElement == null)
			{
				this._responseElement = methodBase.Name + "Response";
			}
			if (this._responseNamespace == null)
			{
				this._responseNamespace = SoapServices.GetXmlNamespaceForMethodResponse(methodBase);
			}
			if (this._returnElement == null)
			{
				this._returnElement = "return";
			}
			if (this._soapAction == null)
			{
				this._soapAction = SoapServices.GetXmlNamespaceForMethodCall(methodBase) + "#" + methodBase.Name;
			}
			if (this._namespace == null)
			{
				this._namespace = SoapServices.GetXmlNamespaceForMethodCall(methodBase);
			}
		}

		// Token: 0x04001299 RID: 4761
		private string _responseElement;

		// Token: 0x0400129A RID: 4762
		private string _responseNamespace;

		// Token: 0x0400129B RID: 4763
		private string _returnElement;

		// Token: 0x0400129C RID: 4764
		private string _soapAction;

		// Token: 0x0400129D RID: 4765
		private bool _useAttribute;

		// Token: 0x0400129E RID: 4766
		private string _namespace;
	}
}
