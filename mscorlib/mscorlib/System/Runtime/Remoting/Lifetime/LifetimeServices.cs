using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Lifetime
{
	/// <summary>Controls the.NET remoting lifetime services.</summary>
	// Token: 0x02000445 RID: 1093
	[ComVisible(true)]
	public sealed class LifetimeServices
	{
		/// <summary>Gets or sets the time interval between each activation of the lease manager to clean up expired leases.</summary>
		/// <returns>The default amount of time the lease manager sleeps after checking for expired leases.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value. </exception>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="RemotingConfiguration, Infrastructure" />
		/// </PermissionSet>
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06002481 RID: 9345 RVA: 0x00093D8F File Offset: 0x00091F8F
		// (set) Token: 0x06002482 RID: 9346 RVA: 0x00093D96 File Offset: 0x00091F96
		public static TimeSpan LeaseManagerPollTime
		{
			get
			{
				return LifetimeServices._leaseManagerPollTime;
			}
			set
			{
				LifetimeServices._leaseManagerPollTime = value;
				LifetimeServices._leaseManager.SetPollTime(value);
			}
		}

		/// <summary>Gets or sets the initial lease time span for an <see cref="T:System.AppDomain" />.</summary>
		/// <returns>The initial lease <see cref="T:System.TimeSpan" /> for objects that can have leases in the <see cref="T:System.AppDomain" />.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value. </exception>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="RemotingConfiguration, Infrastructure" />
		/// </PermissionSet>
		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06002483 RID: 9347 RVA: 0x00093DA9 File Offset: 0x00091FA9
		// (set) Token: 0x06002484 RID: 9348 RVA: 0x00093DB0 File Offset: 0x00091FB0
		public static TimeSpan LeaseTime
		{
			get
			{
				return LifetimeServices._leaseTime;
			}
			set
			{
				LifetimeServices._leaseTime = value;
			}
		}

		/// <summary>Gets or sets the amount of time by which the lease is extended every time a call comes in on the server object.</summary>
		/// <returns>The <see cref="T:System.TimeSpan" /> by which a lifetime lease in the current <see cref="T:System.AppDomain" /> is extended after each call.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value. </exception>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="RemotingConfiguration, Infrastructure" />
		/// </PermissionSet>
		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x00093DB8 File Offset: 0x00091FB8
		// (set) Token: 0x06002486 RID: 9350 RVA: 0x00093DBF File Offset: 0x00091FBF
		public static TimeSpan RenewOnCallTime
		{
			get
			{
				return LifetimeServices._renewOnCallTime;
			}
			set
			{
				LifetimeServices._renewOnCallTime = value;
			}
		}

		/// <summary>Gets or sets the amount of time the lease manager waits for a sponsor to return with a lease renewal time.</summary>
		/// <returns>The initial sponsorship time-out.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value. </exception>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="RemotingConfiguration, Infrastructure" />
		/// </PermissionSet>
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x00093DC7 File Offset: 0x00091FC7
		// (set) Token: 0x06002488 RID: 9352 RVA: 0x00093DCE File Offset: 0x00091FCE
		public static TimeSpan SponsorshipTimeout
		{
			get
			{
				return LifetimeServices._sponsorshipTimeout;
			}
			set
			{
				LifetimeServices._sponsorshipTimeout = value;
			}
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x00093DD6 File Offset: 0x00091FD6
		internal static void TrackLifetime(ServerIdentity identity)
		{
			LifetimeServices._leaseManager.TrackLifetime(identity);
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x00093DE3 File Offset: 0x00091FE3
		internal static void StopTrackingLifetime(ServerIdentity identity)
		{
			LifetimeServices._leaseManager.StopTrackingLifetime(identity);
		}

		// Token: 0x04001254 RID: 4692
		private static TimeSpan _leaseManagerPollTime = TimeSpan.FromSeconds(10.0);

		// Token: 0x04001255 RID: 4693
		private static TimeSpan _leaseTime = TimeSpan.FromMinutes(5.0);

		// Token: 0x04001256 RID: 4694
		private static TimeSpan _renewOnCallTime = TimeSpan.FromMinutes(2.0);

		// Token: 0x04001257 RID: 4695
		private static TimeSpan _sponsorshipTimeout = TimeSpan.FromMinutes(2.0);

		// Token: 0x04001258 RID: 4696
		private static LeaseManager _leaseManager = new LeaseManager();
	}
}
