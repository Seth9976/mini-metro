using System;
using System.Collections;
using System.Threading;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000440 RID: 1088
	internal class Lease : MarshalByRefObject, ILease
	{
		// Token: 0x06002467 RID: 9319 RVA: 0x00093800 File Offset: 0x00091A00
		public Lease()
		{
			this._currentState = LeaseState.Initial;
			this._initialLeaseTime = LifetimeServices.LeaseTime;
			this._renewOnCallTime = LifetimeServices.RenewOnCallTime;
			this._sponsorshipTimeout = LifetimeServices.SponsorshipTimeout;
			this._leaseExpireTime = DateTime.UtcNow + this._initialLeaseTime;
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06002468 RID: 9320 RVA: 0x00093851 File Offset: 0x00091A51
		public TimeSpan CurrentLeaseTime
		{
			get
			{
				return this._leaseExpireTime - DateTime.UtcNow;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x00093863 File Offset: 0x00091A63
		public LeaseState CurrentState
		{
			get
			{
				return this._currentState;
			}
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x0009386B File Offset: 0x00091A6B
		public void Activate()
		{
			this._currentState = LeaseState.Active;
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x00093874 File Offset: 0x00091A74
		public TimeSpan RenewOnCallTime
		{
			get
			{
				return this._renewOnCallTime;
			}
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x0009387C File Offset: 0x00091A7C
		public TimeSpan Renew(TimeSpan renewalTime)
		{
			DateTime dateTime = DateTime.UtcNow + renewalTime;
			if (dateTime > this._leaseExpireTime)
			{
				this._leaseExpireTime = dateTime;
			}
			return this.CurrentLeaseTime;
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x000938B0 File Offset: 0x00091AB0
		public void Unregister(ISponsor obj)
		{
			lock (this)
			{
				if (this._sponsors != null)
				{
					for (int i = 0; i < this._sponsors.Count; i++)
					{
						if (this._sponsors[i] == obj)
						{
							this._sponsors.RemoveAt(i);
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x00093924 File Offset: 0x00091B24
		internal void UpdateState()
		{
			if (this._currentState != LeaseState.Active)
			{
				return;
			}
			if (this.CurrentLeaseTime > TimeSpan.Zero)
			{
				return;
			}
			if (this._sponsors != null)
			{
				this._currentState = LeaseState.Renewing;
				lock (this)
				{
					this._renewingSponsors = new Queue(this._sponsors);
				}
				this.CheckNextSponsor();
				return;
			}
			this._currentState = LeaseState.Expired;
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x000939A4 File Offset: 0x00091BA4
		private void CheckNextSponsor()
		{
			if (this._renewingSponsors.Count == 0)
			{
				this._currentState = LeaseState.Expired;
				this._renewingSponsors = null;
				return;
			}
			ISponsor sponsor = (ISponsor)this._renewingSponsors.Peek();
			this._renewalDelegate = new Lease.RenewalDelegate(sponsor.Renewal);
			IAsyncResult asyncResult = this._renewalDelegate.BeginInvoke(this, null, null);
			ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, new WaitOrTimerCallback(this.ProcessSponsorResponse), asyncResult, this._sponsorshipTimeout, true);
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x00093A20 File Offset: 0x00091C20
		private void ProcessSponsorResponse(object state, bool timedOut)
		{
			if (!timedOut)
			{
				try
				{
					IAsyncResult asyncResult = (IAsyncResult)state;
					TimeSpan timeSpan = this._renewalDelegate.EndInvoke(asyncResult);
					if (timeSpan != TimeSpan.Zero)
					{
						this.Renew(timeSpan);
						this._currentState = LeaseState.Active;
						this._renewingSponsors = null;
						return;
					}
				}
				catch
				{
				}
			}
			this.Unregister((ISponsor)this._renewingSponsors.Dequeue());
			this.CheckNextSponsor();
		}

		// Token: 0x04001243 RID: 4675
		private DateTime _leaseExpireTime;

		// Token: 0x04001244 RID: 4676
		private LeaseState _currentState;

		// Token: 0x04001245 RID: 4677
		private TimeSpan _initialLeaseTime;

		// Token: 0x04001246 RID: 4678
		private TimeSpan _renewOnCallTime;

		// Token: 0x04001247 RID: 4679
		private TimeSpan _sponsorshipTimeout;

		// Token: 0x04001248 RID: 4680
		private ArrayList _sponsors;

		// Token: 0x04001249 RID: 4681
		private Queue _renewingSponsors;

		// Token: 0x0400124A RID: 4682
		private Lease.RenewalDelegate _renewalDelegate;

		// Token: 0x02000441 RID: 1089
		// (Invoke) Token: 0x06002472 RID: 9330
		private delegate TimeSpan RenewalDelegate(ILease lease);
	}
}
