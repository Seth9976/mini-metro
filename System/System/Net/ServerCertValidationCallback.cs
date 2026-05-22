using System;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace System.Net
{
	// Token: 0x020004EB RID: 1259
	internal class ServerCertValidationCallback
	{
		// Token: 0x060020C4 RID: 8388 RVA: 0x00083040 File Offset: 0x00081240
		internal ServerCertValidationCallback(RemoteCertificateValidationCallback validationCallback)
		{
			this.m_ValidationCallback = validationCallback;
			this.m_Context = ExecutionContext.Capture();
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x0008305A File Offset: 0x0008125A
		internal RemoteCertificateValidationCallback ValidationCallback
		{
			get
			{
				return this.m_ValidationCallback;
			}
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x00083064 File Offset: 0x00081264
		internal void Callback(object state)
		{
			ServerCertValidationCallback.CallbackContext callbackContext = (ServerCertValidationCallback.CallbackContext)state;
			callbackContext.result = this.m_ValidationCallback(callbackContext.request, callbackContext.certificate, callbackContext.chain, callbackContext.sslPolicyErrors);
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x000830A4 File Offset: 0x000812A4
		internal bool Invoke(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if (this.m_Context == null)
			{
				return this.m_ValidationCallback(request, certificate, chain, sslPolicyErrors);
			}
			ExecutionContext executionContext = this.m_Context.CreateCopy();
			ServerCertValidationCallback.CallbackContext callbackContext = new ServerCertValidationCallback.CallbackContext(request, certificate, chain, sslPolicyErrors);
			ExecutionContext.Run(executionContext, new ContextCallback(this.Callback), callbackContext);
			return callbackContext.result;
		}

		// Token: 0x040014EA RID: 5354
		private readonly RemoteCertificateValidationCallback m_ValidationCallback;

		// Token: 0x040014EB RID: 5355
		private readonly ExecutionContext m_Context;

		// Token: 0x020004EC RID: 1260
		private class CallbackContext
		{
			// Token: 0x060020C8 RID: 8392 RVA: 0x000830F8 File Offset: 0x000812F8
			internal CallbackContext(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
			{
				this.request = request;
				this.certificate = certificate;
				this.chain = chain;
				this.sslPolicyErrors = sslPolicyErrors;
			}

			// Token: 0x040014EC RID: 5356
			internal readonly object request;

			// Token: 0x040014ED RID: 5357
			internal readonly X509Certificate certificate;

			// Token: 0x040014EE RID: 5358
			internal readonly X509Chain chain;

			// Token: 0x040014EF RID: 5359
			internal readonly SslPolicyErrors sslPolicyErrors;

			// Token: 0x040014F0 RID: 5360
			internal bool result;
		}
	}
}
