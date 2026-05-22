using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Unity;

namespace System
{
	/// <summary>Identifies the activation context for the current application. This class cannot be inherited. </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020001AD RID: 429
	[ComVisible(false)]
	[Serializable]
	public sealed class ActivationContext : IDisposable, ISerializable
	{
		// Token: 0x060010B1 RID: 4273 RVA: 0x0004563C File Offset: 0x0004383C
		~ActivationContext()
		{
			this.Dispose(false);
		}

		/// <summary>Gets the application identity for the current application.</summary>
		/// <returns>An <see cref="T:System.ApplicationIdentity" /> object that identifies the current application.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x0004566C File Offset: 0x0004386C
		public ApplicationIdentity Identity
		{
			get
			{
				return this._appid;
			}
		}

		/// <summary>Releases all resources used by the <see cref="T:System.ActivationContext" />. </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060010B3 RID: 4275 RVA: 0x00045674 File Offset: 0x00043874
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x00045683 File Offset: 0x00043883
		private void Dispose(bool disposing)
		{
			if (this._disposed)
			{
				this._disposed = true;
			}
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="info">The object to populate with data.</param>
		/// <param name="context">The structure for this serialization.</param>
		// Token: 0x060010B5 RID: 4277 RVA: 0x00045696 File Offset: 0x00043896
		[MonoTODO("Missing serialization support")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal ActivationContext()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400072C RID: 1836
		private ApplicationIdentity _appid;

		// Token: 0x0400072D RID: 1837
		private bool _disposed;
	}
}
