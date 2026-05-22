using System;
using System.Reflection;
using System.Threading;

namespace System.Xml.Serialization
{
	/// <summary>An abstract class that is the base class for <see cref="T:System.Xml.Serialization.XmlSerializationReader" /> and <see cref="T:System.Xml.Serialization.XmlSerializationWriter" /> and that contains methods common to both of these types.</summary>
	// Token: 0x0200016D RID: 365
	public abstract class XmlSerializationGeneratedCode
	{
		// Token: 0x060012C0 RID: 4800 RVA: 0x0005A9C4 File Offset: 0x00058BC4
		internal void Init(TempAssembly tempAssembly)
		{
			this.tempAssembly = tempAssembly;
			if (tempAssembly != null && tempAssembly.NeedAssembyResolve)
			{
				this.threadCode = Thread.CurrentThread.GetHashCode();
				this.assemblyResolver = new ResolveEventHandler(this.OnAssemblyResolve);
				AppDomain.CurrentDomain.AssemblyResolve += this.assemblyResolver;
			}
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x0005AA15 File Offset: 0x00058C15
		internal void Dispose()
		{
			if (this.assemblyResolver != null)
			{
				AppDomain.CurrentDomain.AssemblyResolve -= this.assemblyResolver;
			}
			this.assemblyResolver = null;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0005AA36 File Offset: 0x00058C36
		internal Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
		{
			if (this.tempAssembly != null && Thread.CurrentThread.GetHashCode() == this.threadCode)
			{
				return this.tempAssembly.GetReferencedAssembly(args.Name);
			}
			return null;
		}

		// Token: 0x04000761 RID: 1889
		private TempAssembly tempAssembly;

		// Token: 0x04000762 RID: 1890
		private int threadCode;

		// Token: 0x04000763 RID: 1891
		private ResolveEventHandler assemblyResolver;
	}
}
