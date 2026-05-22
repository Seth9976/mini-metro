using System;
using System.Security.Cryptography.X509Certificates;

namespace System.Net
{
	// Token: 0x020004F7 RID: 1271
	internal class DefaultCertificatePolicy : ICertificatePolicy
	{
		// Token: 0x060020F8 RID: 8440 RVA: 0x00083DBD File Offset: 0x00081FBD
		public bool CheckValidationResult(ServicePoint point, X509Certificate certificate, WebRequest request, int certificateProblem)
		{
			return ServicePointManager.ServerCertificateValidationCallback != null || (certificateProblem == -2146762495 || certificateProblem == 0);
		}
	}
}
