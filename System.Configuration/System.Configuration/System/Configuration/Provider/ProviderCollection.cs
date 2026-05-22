using System;
using System.Collections;

namespace System.Configuration.Provider
{
	/// <summary>Represents a collection of provider objects that inherit from <see cref="T:System.Configuration.Provider.ProviderBase" />.</summary>
	// Token: 0x02000046 RID: 70
	public class ProviderCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Provider.ProviderCollection" /> class. </summary>
		// Token: 0x06000204 RID: 516 RVA: 0x000085E0 File Offset: 0x000067E0
		public ProviderCollection()
		{
			this.lookup = new Hashtable(10, StringComparer.InvariantCultureIgnoreCase);
			this.values = new ArrayList();
		}

		/// <summary>Adds a provider to the collection.</summary>
		/// <param name="provider">The provider to be added.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="provider" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> of <paramref name="provider" /> is null.- or -The length of the <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> of <paramref name="provider" /> is less than 1.</exception>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000205 RID: 517 RVA: 0x00008608 File Offset: 0x00006808
		public virtual void Add(ProviderBase provider)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			if (provider == null || provider.Name == null)
			{
				throw new ArgumentNullException();
			}
			int num = this.values.Add(provider);
			try
			{
				this.lookup.Add(provider.Name, num);
			}
			catch
			{
				this.values.RemoveAt(num);
				throw;
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Configuration.Provider.ProviderCollection" /> to an array, starting at a particular array index.</summary>
		/// <param name="array">The array to copy the elements of the collection to.</param>
		/// <param name="index">The index of the array at which to start copying provider instances from the collection.</param>
		// Token: 0x06000206 RID: 518 RVA: 0x0000867C File Offset: 0x0000687C
		void ICollection.CopyTo(Array array, int index)
		{
			this.values.CopyTo(array, index);
		}

		/// <summary>Returns an object that implements the <see cref="T:System.Collections.IEnumerator" /> interface to iterate through the collection.</summary>
		/// <returns>An object that implements <see cref="T:System.Collections.IEnumerator" /> to iterate through the collection.</returns>
		// Token: 0x06000207 RID: 519 RVA: 0x0000868B File Offset: 0x0000688B
		public IEnumerator GetEnumerator()
		{
			return this.values.GetEnumerator();
		}

		/// <summary>Gets the number of providers in the collection.</summary>
		/// <returns>The number of providers in the collection.</returns>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00008698 File Offset: 0x00006898
		public int Count
		{
			get
			{
				return this.values.Count;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection is synchronized (thread safe).</summary>
		/// <returns>false in all cases.</returns>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00003728 File Offset: 0x00001928
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the current object.</summary>
		/// <returns>The current object.</returns>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000040CC File Offset: 0x000022CC
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets the provider with the specified name.</summary>
		/// <returns>The provider with the specified name.</returns>
		/// <param name="name">The key by which the provider is identified.</param>
		// Token: 0x1700009D RID: 157
		public ProviderBase this[string name]
		{
			get
			{
				object obj = this.lookup[name];
				if (obj == null)
				{
					return null;
				}
				return this.values[(int)obj] as ProviderBase;
			}
		}

		// Token: 0x040000E4 RID: 228
		private Hashtable lookup;

		// Token: 0x040000E5 RID: 229
		private bool readOnly;

		// Token: 0x040000E6 RID: 230
		private ArrayList values;
	}
}
