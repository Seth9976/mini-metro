using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace System.Security.Claims
{
	/// <summary>Represents a claim.</summary>
	// Token: 0x020003E7 RID: 999
	[Serializable]
	public class Claim
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Claims.Claim" /> class with the specified claim type, value, value type, issuer, original issuer and subject.</summary>
		/// <param name="type">The claim type.</param>
		/// <param name="value">The claim value.</param>
		/// <param name="valueType">The claim value type. If this parameter is null, then <see cref="F:System.Security.Claims.ClaimValueTypes.String" /> is used.</param>
		/// <param name="issuer">The claim issuer. If this parameter is empty or null, then <see cref="F:System.Security.Claims.ClaimsIdentity.DefaultIssuer" /> is used.</param>
		/// <param name="originalIssuer">The original issuer of the claim. If this parameter is empty or null, then the <see cref="P:System.Security.Claims.Claim.OriginalIssuer" /> property is set to the value of the <see cref="P:System.Security.Claims.Claim.Issuer" /> property.</param>
		/// <param name="subject">The subject that this claim describes.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> or <paramref name="value" /> is null.</exception>
		// Token: 0x0600222B RID: 8747 RVA: 0x0008B8BC File Offset: 0x00089ABC
		public Claim(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject)
			: this(type, value, valueType, issuer, originalIssuer, subject, null, null)
		{
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x0008B8DC File Offset: 0x00089ADC
		internal Claim(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject, string propertyKey, string propertyValue)
		{
			this.m_propertyLock = new object();
			base..ctor();
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_type = type;
			this.m_value = value;
			if (string.IsNullOrEmpty(valueType))
			{
				this.m_valueType = "http://www.w3.org/2001/XMLSchema#string";
			}
			else
			{
				this.m_valueType = valueType;
			}
			if (string.IsNullOrEmpty(issuer))
			{
				this.m_issuer = "LOCAL AUTHORITY";
			}
			else
			{
				this.m_issuer = issuer;
			}
			if (string.IsNullOrEmpty(originalIssuer))
			{
				this.m_originalIssuer = this.m_issuer;
			}
			else
			{
				this.m_originalIssuer = originalIssuer;
			}
			this.m_subject = subject;
			if (propertyKey != null)
			{
				this.Properties.Add(propertyKey, propertyValue);
			}
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x0008B998 File Offset: 0x00089B98
		protected Claim(Claim other, ClaimsIdentity subject)
		{
			this.m_propertyLock = new object();
			base..ctor();
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			this.m_issuer = other.m_issuer;
			this.m_originalIssuer = other.m_originalIssuer;
			this.m_subject = subject;
			this.m_type = other.m_type;
			this.m_value = other.m_value;
			this.m_valueType = other.m_valueType;
			if (other.m_properties != null)
			{
				this.m_properties = new Dictionary<string, string>();
				foreach (string text in other.m_properties.Keys)
				{
					this.m_properties.Add(text, other.m_properties[text]);
				}
			}
			if (other.m_userSerializationData != null)
			{
				this.m_userSerializationData = other.m_userSerializationData.Clone() as byte[];
			}
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x0008BA94 File Offset: 0x00089C94
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			this.m_propertyLock = new object();
		}

		/// <summary>Gets a dictionary that contains additional properties associated with this claim.</summary>
		/// <returns>A dictionary that contains additional properties associated with the claim. The properties are represented as name-value pairs.</returns>
		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x0008BAA4 File Offset: 0x00089CA4
		public IDictionary<string, string> Properties
		{
			get
			{
				if (this.m_properties == null)
				{
					object propertyLock = this.m_propertyLock;
					lock (propertyLock)
					{
						if (this.m_properties == null)
						{
							this.m_properties = new Dictionary<string, string>();
						}
					}
				}
				return this.m_properties;
			}
		}

		/// <summary>Gets the subject of the claim.</summary>
		/// <returns>The subject of the claim.</returns>
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x0008BB00 File Offset: 0x00089D00
		// (set) Token: 0x06002231 RID: 8753 RVA: 0x0008BB08 File Offset: 0x00089D08
		public ClaimsIdentity Subject
		{
			get
			{
				return this.m_subject;
			}
			internal set
			{
				this.m_subject = value;
			}
		}

		/// <summary>Gets the claim type of the claim.</summary>
		/// <returns>The claim type.</returns>
		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06002232 RID: 8754 RVA: 0x0008BB11 File Offset: 0x00089D11
		public string Type
		{
			get
			{
				return this.m_type;
			}
		}

		/// <summary>Gets the value of the claim.</summary>
		/// <returns>The claim value.</returns>
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x0008BB19 File Offset: 0x00089D19
		public string Value
		{
			get
			{
				return this.m_value;
			}
		}

		/// <summary>Returns a new <see cref="T:System.Security.Claims.Claim" /> object copied from this object. The subject of the new claim is set to the specified ClaimsIdentity.</summary>
		/// <returns>The new claim object.</returns>
		/// <param name="identity">The intended subject of the new claim.</param>
		// Token: 0x06002234 RID: 8756 RVA: 0x0008BB21 File Offset: 0x00089D21
		public virtual Claim Clone(ClaimsIdentity identity)
		{
			return new Claim(this, identity);
		}

		/// <summary>Returns a string representation of this <see cref="T:System.Security.Claims.Claim" /> object.</summary>
		/// <returns>The string representation of this <see cref="T:System.Security.Claims.Claim" /> object.</returns>
		// Token: 0x06002235 RID: 8757 RVA: 0x0008BB2A File Offset: 0x00089D2A
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", this.m_type, this.m_value);
		}

		// Token: 0x0400110E RID: 4366
		private string m_issuer;

		// Token: 0x0400110F RID: 4367
		private string m_originalIssuer;

		// Token: 0x04001110 RID: 4368
		private string m_type;

		// Token: 0x04001111 RID: 4369
		private string m_value;

		// Token: 0x04001112 RID: 4370
		private string m_valueType;

		// Token: 0x04001113 RID: 4371
		[NonSerialized]
		private byte[] m_userSerializationData;

		// Token: 0x04001114 RID: 4372
		private Dictionary<string, string> m_properties;

		// Token: 0x04001115 RID: 4373
		[NonSerialized]
		private object m_propertyLock;

		// Token: 0x04001116 RID: 4374
		[NonSerialized]
		private ClaimsIdentity m_subject;
	}
}
