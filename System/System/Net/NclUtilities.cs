using System;
using System.Collections.Generic;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000461 RID: 1121
	internal static class NclUtilities
	{
		// Token: 0x06001D41 RID: 7489 RVA: 0x00075060 File Offset: 0x00073260
		internal static bool IsThreadPoolLow()
		{
			int num;
			int num2;
			ThreadPool.GetAvailableThreads(out num, out num2);
			return num < 2;
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x0007507A File Offset: 0x0007327A
		internal static bool HasShutdownStarted
		{
			get
			{
				return Environment.HasShutdownStarted || AppDomain.CurrentDomain.IsFinalizingForUnload();
			}
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x00075090 File Offset: 0x00073290
		internal static bool IsCredentialFailure(SecurityStatus error)
		{
			return error == SecurityStatus.LogonDenied || error == SecurityStatus.UnknownCredentials || error == SecurityStatus.NoImpersonation || error == SecurityStatus.NoAuthenticatingAuthority || error == SecurityStatus.UntrustedRoot || error == SecurityStatus.CertExpired || error == SecurityStatus.SmartcardLogonRequired || error == SecurityStatus.BadBinding;
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x000750E0 File Offset: 0x000732E0
		internal static bool IsClientFault(SecurityStatus error)
		{
			return error == SecurityStatus.InvalidToken || error == SecurityStatus.CannotPack || error == SecurityStatus.QopNotSupported || error == SecurityStatus.NoCredentials || error == SecurityStatus.MessageAltered || error == SecurityStatus.OutOfSequence || error == SecurityStatus.IncompleteMessage || error == SecurityStatus.IncompleteCredentials || error == SecurityStatus.WrongPrincipal || error == SecurityStatus.TimeSkew || error == SecurityStatus.IllegalMessage || error == SecurityStatus.CertUnknown || error == SecurityStatus.AlgorithmMismatch || error == SecurityStatus.SecurityQosFailed || error == SecurityStatus.UnsupportedPreauth;
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001D45 RID: 7493 RVA: 0x00075167 File Offset: 0x00073367
		internal static ContextCallback ContextRelativeDemandCallback
		{
			get
			{
				if (NclUtilities.s_ContextRelativeDemandCallback == null)
				{
					NclUtilities.s_ContextRelativeDemandCallback = new ContextCallback(NclUtilities.DemandCallback);
				}
				return NclUtilities.s_ContextRelativeDemandCallback;
			}
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x0000306C File Offset: 0x0000126C
		private static void DemandCallback(object state)
		{
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x0007518C File Offset: 0x0007338C
		internal static bool GuessWhetherHostIsLoopback(string host)
		{
			string text = host.ToLowerInvariant();
			return text == "localhost" || text == "loopback";
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x000751BD File Offset: 0x000733BD
		internal static bool IsFatal(Exception exception)
		{
			return exception != null && (exception is OutOfMemoryException || exception is StackOverflowException || exception is ThreadAbortException);
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x000751E0 File Offset: 0x000733E0
		internal static bool IsAddressLocal(IPAddress ipAddress)
		{
			IPAddress[] localAddresses = NclUtilities.LocalAddresses;
			for (int i = 0; i < localAddresses.Length; i++)
			{
				if (ipAddress.Equals(localAddresses[i], false))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x00075210 File Offset: 0x00073410
		private static IPHostEntry GetLocalHost()
		{
			return Dns.GetHostByName(Dns.GetHostName());
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001D4B RID: 7499 RVA: 0x0007521C File Offset: 0x0007341C
		internal static IPAddress[] LocalAddresses
		{
			get
			{
				IPAddress[] array = NclUtilities._LocalAddresses;
				if (array != null)
				{
					return array;
				}
				object localAddressesLock = NclUtilities.LocalAddressesLock;
				IPAddress[] array2;
				lock (localAddressesLock)
				{
					array = NclUtilities._LocalAddresses;
					if (array != null)
					{
						array2 = array;
					}
					else
					{
						List<IPAddress> list = new List<IPAddress>();
						try
						{
							IPHostEntry localHost = NclUtilities.GetLocalHost();
							if (localHost != null)
							{
								if (localHost.HostName != null)
								{
									int num = localHost.HostName.IndexOf('.');
									if (num != -1)
									{
										NclUtilities._LocalDomainName = localHost.HostName.Substring(num);
									}
								}
								IPAddress[] addressList = localHost.AddressList;
								if (addressList != null)
								{
									foreach (IPAddress ipaddress in addressList)
									{
										list.Add(ipaddress);
									}
								}
							}
						}
						catch
						{
						}
						array = new IPAddress[list.Count];
						int num2 = 0;
						foreach (IPAddress ipaddress2 in list)
						{
							array[num2] = ipaddress2;
							num2++;
						}
						NclUtilities._LocalAddresses = array;
						array2 = array;
					}
				}
				return array2;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x0007535C File Offset: 0x0007355C
		private static object LocalAddressesLock
		{
			get
			{
				if (NclUtilities._LocalAddressesLock == null)
				{
					Interlocked.CompareExchange(ref NclUtilities._LocalAddressesLock, new object(), null);
				}
				return NclUtilities._LocalAddressesLock;
			}
		}

		// Token: 0x04001194 RID: 4500
		private static volatile ContextCallback s_ContextRelativeDemandCallback;

		// Token: 0x04001195 RID: 4501
		private static volatile IPAddress[] _LocalAddresses;

		// Token: 0x04001196 RID: 4502
		private static object _LocalAddressesLock;

		// Token: 0x04001197 RID: 4503
		private const int HostNameBufferLength = 256;

		// Token: 0x04001198 RID: 4504
		internal static string _LocalDomainName;
	}
}
