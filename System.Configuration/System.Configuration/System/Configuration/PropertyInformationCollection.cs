using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;

namespace System.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Configuration.PropertyInformation" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000038 RID: 56
	[Serializable]
	public sealed class PropertyInformationCollection : NameObjectCollectionBase
	{
		// Token: 0x0600019A RID: 410 RVA: 0x00006C0A File Offset: 0x00004E0A
		internal PropertyInformationCollection()
			: base(StringComparer.Ordinal)
		{
		}

		/// <summary>Gets the <see cref="T:System.Configuration.PropertyInformation" /> object in the collection, based on the specified property name.</summary>
		/// <returns>A <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		/// <param name="propertyName">The name of the configuration attribute contained in the <see cref="T:System.Configuration.PropertyInformationCollection" />object.</param>
		// Token: 0x17000080 RID: 128
		public PropertyInformation this[string propertyName]
		{
			get
			{
				return (PropertyInformation)base.BaseGet(propertyName);
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> object, which is used to iterate through this <see cref="T:System.Configuration.PropertyInformationCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object, which is used to iterate through this <see cref="T:System.Configuration.PropertyInformationCollection" />.</returns>
		// Token: 0x0600019C RID: 412 RVA: 0x00006C25 File Offset: 0x00004E25
		public override IEnumerator GetEnumerator()
		{
			return new PropertyInformationCollection.PropertyInformationEnumerator(this);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00006C2D File Offset: 0x00004E2D
		internal void Add(PropertyInformation pi)
		{
			base.BaseAdd(pi.Name, pi);
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data needed to serialize the <see cref="T:System.Configuration.PropertyInformationCollection" /> instance.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Configuration.PropertyInformationCollection" /> instance.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the <see cref="T:System.Configuration.PropertyInformationCollection" /> instance.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is null.</exception>
		// Token: 0x0600019E RID: 414 RVA: 0x00005F29 File Offset: 0x00004129
		[MonoTODO]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x02000039 RID: 57
		private class PropertyInformationEnumerator : IEnumerator
		{
			// Token: 0x0600019F RID: 415 RVA: 0x00006C3C File Offset: 0x00004E3C
			public PropertyInformationEnumerator(PropertyInformationCollection collection)
			{
				this.collection = collection;
				this.position = -1;
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x060001A0 RID: 416 RVA: 0x00006C52 File Offset: 0x00004E52
			public object Current
			{
				get
				{
					if (this.position < this.collection.Count && this.position >= 0)
					{
						return this.collection.BaseGet(this.position);
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x060001A1 RID: 417 RVA: 0x00006C88 File Offset: 0x00004E88
			public bool MoveNext()
			{
				int num = this.position + 1;
				this.position = num;
				return num < this.collection.Count;
			}

			// Token: 0x060001A2 RID: 418 RVA: 0x00006CB6 File Offset: 0x00004EB6
			public void Reset()
			{
				this.position = -1;
			}

			// Token: 0x040000BB RID: 187
			private PropertyInformationCollection collection;

			// Token: 0x040000BC RID: 188
			private int position;
		}
	}
}
