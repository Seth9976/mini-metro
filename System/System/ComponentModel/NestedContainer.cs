using System;
using System.Globalization;

namespace System.ComponentModel
{
	/// <summary>Provides the base implementation for the <see cref="T:System.ComponentModel.INestedContainer" /> interface, which enables containers to have an owning component.</summary>
	// Token: 0x020002FD RID: 765
	public class NestedContainer : Container, INestedContainer, IContainer, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.NestedContainer" /> class.</summary>
		/// <param name="owner">The <see cref="T:System.ComponentModel.IComponent" /> that owns this nested container.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="owner" /> is null.</exception>
		// Token: 0x060012C7 RID: 4807 RVA: 0x0004A25A File Offset: 0x0004845A
		public NestedContainer(IComponent owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.Owner = owner;
			this.Owner.Disposed += this.OnOwnerDisposed;
		}

		/// <summary>Gets the owning component for this nested container.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.IComponent" /> that owns this nested container.</returns>
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x0004A28E File Offset: 0x0004848E
		public IComponent Owner { get; }

		/// <summary>Gets the name of the owning component.</summary>
		/// <returns>The name of the owning component.</returns>
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x0004A298 File Offset: 0x00048498
		protected virtual string OwnerName
		{
			get
			{
				string text = null;
				if (this.Owner != null && this.Owner.Site != null)
				{
					INestedSite nestedSite = this.Owner.Site as INestedSite;
					if (nestedSite != null)
					{
						text = nestedSite.FullName;
					}
					else
					{
						text = this.Owner.Site.Name;
					}
				}
				return text;
			}
		}

		/// <summary>Creates a site for the component within the container.</summary>
		/// <returns>The newly created <see cref="T:System.ComponentModel.ISite" />.</returns>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to create a site for.</param>
		/// <param name="name">The name to assign to <paramref name="component" />, or null to skip the name assignment.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="component" /> is null.</exception>
		// Token: 0x060012CA RID: 4810 RVA: 0x0004A2EB File Offset: 0x000484EB
		protected override ISite CreateSite(IComponent component, string name)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return new NestedContainer.Site(component, this, name);
		}

		/// <summary>Releases the resources used by the nested container.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x060012CB RID: 4811 RVA: 0x0004A303 File Offset: 0x00048503
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Owner.Disposed -= this.OnOwnerDisposed;
			}
			base.Dispose(disposing);
		}

		/// <summary>Gets the service object of the specified type, if it is available.</summary>
		/// <returns>An <see cref="T:System.Object" /> that implements the requested service, or null if the service cannot be resolved.</returns>
		/// <param name="service">The <see cref="T:System.Type" /> of the service to retrieve.</param>
		// Token: 0x060012CC RID: 4812 RVA: 0x0004A326 File Offset: 0x00048526
		protected override object GetService(Type service)
		{
			if (service == typeof(INestedContainer))
			{
				return this;
			}
			return base.GetService(service);
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0004A343 File Offset: 0x00048543
		private void OnOwnerDisposed(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x020002FE RID: 766
		private class Site : INestedSite, ISite, IServiceProvider
		{
			// Token: 0x060012CE RID: 4814 RVA: 0x0004A34B File Offset: 0x0004854B
			internal Site(IComponent component, NestedContainer container, string name)
			{
				this.Component = component;
				this.Container = container;
				this._name = name;
			}

			// Token: 0x17000421 RID: 1057
			// (get) Token: 0x060012CF RID: 4815 RVA: 0x0004A368 File Offset: 0x00048568
			public IComponent Component { get; }

			// Token: 0x17000422 RID: 1058
			// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0004A370 File Offset: 0x00048570
			public IContainer Container { get; }

			// Token: 0x060012D1 RID: 4817 RVA: 0x0004A378 File Offset: 0x00048578
			public object GetService(Type service)
			{
				if (!(service == typeof(ISite)))
				{
					return ((NestedContainer)this.Container).GetService(service);
				}
				return this;
			}

			// Token: 0x17000423 RID: 1059
			// (get) Token: 0x060012D2 RID: 4818 RVA: 0x0004A3A0 File Offset: 0x000485A0
			public bool DesignMode
			{
				get
				{
					IComponent owner = ((NestedContainer)this.Container).Owner;
					return owner != null && owner.Site != null && owner.Site.DesignMode;
				}
			}

			// Token: 0x17000424 RID: 1060
			// (get) Token: 0x060012D3 RID: 4819 RVA: 0x0004A3D8 File Offset: 0x000485D8
			public string FullName
			{
				get
				{
					if (this._name != null)
					{
						string ownerName = ((NestedContainer)this.Container).OwnerName;
						string text = this._name;
						if (ownerName != null)
						{
							text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", ownerName, text);
						}
						return text;
					}
					return this._name;
				}
			}

			// Token: 0x17000425 RID: 1061
			// (get) Token: 0x060012D4 RID: 4820 RVA: 0x0004A422 File Offset: 0x00048622
			// (set) Token: 0x060012D5 RID: 4821 RVA: 0x0004A42A File Offset: 0x0004862A
			public string Name
			{
				get
				{
					return this._name;
				}
				set
				{
					if (value == null || this._name == null || !value.Equals(this._name))
					{
						((NestedContainer)this.Container).ValidateName(this.Component, value);
						this._name = value;
					}
				}
			}

			// Token: 0x04000BAD RID: 2989
			private string _name;
		}
	}
}
