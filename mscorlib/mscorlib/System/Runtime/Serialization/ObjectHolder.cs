using System;
using System.Reflection;

namespace System.Runtime.Serialization
{
	// Token: 0x020004C5 RID: 1221
	internal sealed class ObjectHolder
	{
		// Token: 0x06002728 RID: 10024 RVA: 0x0009C1C6 File Offset: 0x0009A3C6
		internal ObjectHolder(long objID)
			: this(null, objID, null, null, 0L, null, null)
		{
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x0009C1D8 File Offset: 0x0009A3D8
		internal ObjectHolder(object obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, int[] arrayIndex)
		{
			this.m_object = obj;
			this.m_id = objID;
			this.m_flags = 0;
			this.m_missingElementsRemaining = 0;
			this.m_missingDecendents = 0;
			this.m_dependentObjects = null;
			this.m_next = null;
			this.m_serInfo = info;
			this.m_surrogate = surrogate;
			this.m_markForFixupWhenAvailable = false;
			if (obj is TypeLoadExceptionHolder)
			{
				this.m_typeLoad = (TypeLoadExceptionHolder)obj;
			}
			if (idOfContainingObj != 0L && ((field != null && field.FieldType.IsValueType) || arrayIndex != null))
			{
				if (idOfContainingObj == objID)
				{
					throw new SerializationException(Environment.GetResourceString("The ID of the containing object cannot be the same as the object ID."));
				}
				this.m_valueFixup = new ValueTypeFixupInfo(idOfContainingObj, field, arrayIndex);
			}
			this.SetFlags();
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x0009C294 File Offset: 0x0009A494
		internal ObjectHolder(string obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, int[] arrayIndex)
		{
			this.m_object = obj;
			this.m_id = objID;
			this.m_flags = 0;
			this.m_missingElementsRemaining = 0;
			this.m_missingDecendents = 0;
			this.m_dependentObjects = null;
			this.m_next = null;
			this.m_serInfo = info;
			this.m_surrogate = surrogate;
			this.m_markForFixupWhenAvailable = false;
			if (idOfContainingObj != 0L && arrayIndex != null)
			{
				this.m_valueFixup = new ValueTypeFixupInfo(idOfContainingObj, field, arrayIndex);
			}
			if (this.m_valueFixup != null)
			{
				this.m_flags |= 8;
			}
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x0009C31D File Offset: 0x0009A51D
		private void IncrementDescendentFixups(int amount)
		{
			this.m_missingDecendents += amount;
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x0009C32D File Offset: 0x0009A52D
		internal void DecrementFixupsRemaining(ObjectManager manager)
		{
			this.m_missingElementsRemaining--;
			if (this.RequiresValueTypeFixup)
			{
				this.UpdateDescendentDependencyChain(-1, manager);
			}
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x0009C34D File Offset: 0x0009A54D
		internal void RemoveDependency(long id)
		{
			this.m_dependentObjects.RemoveElement(id);
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x0009C35C File Offset: 0x0009A55C
		internal void AddFixup(FixupHolder fixup, ObjectManager manager)
		{
			if (this.m_missingElements == null)
			{
				this.m_missingElements = new FixupHolderList();
			}
			this.m_missingElements.Add(fixup);
			this.m_missingElementsRemaining++;
			if (this.RequiresValueTypeFixup)
			{
				this.UpdateDescendentDependencyChain(1, manager);
			}
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x0009C39C File Offset: 0x0009A59C
		private void UpdateDescendentDependencyChain(int amount, ObjectManager manager)
		{
			ObjectHolder objectHolder = this;
			do
			{
				objectHolder = manager.FindOrCreateObjectHolder(objectHolder.ContainerID);
				objectHolder.IncrementDescendentFixups(amount);
			}
			while (objectHolder.RequiresValueTypeFixup);
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x0009C3C7 File Offset: 0x0009A5C7
		internal void AddDependency(long dependentObject)
		{
			if (this.m_dependentObjects == null)
			{
				this.m_dependentObjects = new LongList();
			}
			this.m_dependentObjects.Add(dependentObject);
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x0009C3E8 File Offset: 0x0009A5E8
		internal void UpdateData(object obj, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainer, FieldInfo field, int[] arrayIndex, ObjectManager manager)
		{
			this.SetObjectValue(obj, manager);
			this.m_serInfo = info;
			this.m_surrogate = surrogate;
			if (idOfContainer != 0L && ((field != null && field.FieldType.IsValueType) || arrayIndex != null))
			{
				if (idOfContainer == this.m_id)
				{
					throw new SerializationException(Environment.GetResourceString("The ID of the containing object cannot be the same as the object ID."));
				}
				this.m_valueFixup = new ValueTypeFixupInfo(idOfContainer, field, arrayIndex);
			}
			this.SetFlags();
			if (this.RequiresValueTypeFixup)
			{
				this.UpdateDescendentDependencyChain(this.m_missingElementsRemaining, manager);
			}
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x0009C473 File Offset: 0x0009A673
		internal void MarkForCompletionWhenAvailable()
		{
			this.m_markForFixupWhenAvailable = true;
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x0009C47C File Offset: 0x0009A67C
		internal void SetFlags()
		{
			if (this.m_object is IObjectReference)
			{
				this.m_flags |= 1;
			}
			this.m_flags &= -7;
			if (this.m_surrogate != null)
			{
				this.m_flags |= 4;
			}
			else if (this.m_object is ISerializable)
			{
				this.m_flags |= 2;
			}
			if (this.m_valueFixup != null)
			{
				this.m_flags |= 8;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x0009C4FC File Offset: 0x0009A6FC
		// (set) Token: 0x06002735 RID: 10037 RVA: 0x0009C509 File Offset: 0x0009A709
		internal bool IsIncompleteObjectReference
		{
			get
			{
				return (this.m_flags & 1) != 0;
			}
			set
			{
				if (value)
				{
					this.m_flags |= 1;
					return;
				}
				this.m_flags &= -2;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x0009C52C File Offset: 0x0009A72C
		internal bool RequiresDelayedFixup
		{
			get
			{
				return (this.m_flags & 7) != 0;
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06002737 RID: 10039 RVA: 0x0009C539 File Offset: 0x0009A739
		internal bool RequiresValueTypeFixup
		{
			get
			{
				return (this.m_flags & 8) != 0;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06002738 RID: 10040 RVA: 0x0009C546 File Offset: 0x0009A746
		// (set) Token: 0x06002739 RID: 10041 RVA: 0x0009C57A File Offset: 0x0009A77A
		internal bool ValueTypeFixupPerformed
		{
			get
			{
				return (this.m_flags & 32768) != 0 || (this.m_object != null && (this.m_dependentObjects == null || this.m_dependentObjects.Count == 0));
			}
			set
			{
				if (value)
				{
					this.m_flags |= 32768;
				}
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600273A RID: 10042 RVA: 0x0009C591 File Offset: 0x0009A791
		internal bool HasISerializable
		{
			get
			{
				return (this.m_flags & 2) != 0;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x0009C59E File Offset: 0x0009A79E
		internal bool HasSurrogate
		{
			get
			{
				return (this.m_flags & 4) != 0;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x0009C5AB File Offset: 0x0009A7AB
		internal bool CanSurrogatedObjectValueChange
		{
			get
			{
				return this.m_surrogate == null || this.m_surrogate.GetType() != typeof(SurrogateForCyclicalReference);
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x0009C5D1 File Offset: 0x0009A7D1
		internal bool CanObjectValueChange
		{
			get
			{
				return this.IsIncompleteObjectReference || (this.HasSurrogate && this.CanSurrogatedObjectValueChange);
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x0009C5ED File Offset: 0x0009A7ED
		internal int DirectlyDependentObjects
		{
			get
			{
				return this.m_missingElementsRemaining;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600273F RID: 10047 RVA: 0x0009C5F5 File Offset: 0x0009A7F5
		internal int TotalDependentObjects
		{
			get
			{
				return this.m_missingElementsRemaining + this.m_missingDecendents;
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06002740 RID: 10048 RVA: 0x0009C604 File Offset: 0x0009A804
		// (set) Token: 0x06002741 RID: 10049 RVA: 0x0009C60C File Offset: 0x0009A80C
		internal bool Reachable
		{
			get
			{
				return this.m_reachable;
			}
			set
			{
				this.m_reachable = value;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06002742 RID: 10050 RVA: 0x0009C615 File Offset: 0x0009A815
		internal bool TypeLoadExceptionReachable
		{
			get
			{
				return this.m_typeLoad != null;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x0009C620 File Offset: 0x0009A820
		// (set) Token: 0x06002744 RID: 10052 RVA: 0x0009C628 File Offset: 0x0009A828
		internal TypeLoadExceptionHolder TypeLoadException
		{
			get
			{
				return this.m_typeLoad;
			}
			set
			{
				this.m_typeLoad = value;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x0009C631 File Offset: 0x0009A831
		internal object ObjectValue
		{
			get
			{
				return this.m_object;
			}
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x0009C639 File Offset: 0x0009A839
		internal void SetObjectValue(object obj, ObjectManager manager)
		{
			this.m_object = obj;
			if (obj == manager.TopObject)
			{
				this.m_reachable = true;
			}
			if (obj is TypeLoadExceptionHolder)
			{
				this.m_typeLoad = (TypeLoadExceptionHolder)obj;
			}
			if (this.m_markForFixupWhenAvailable)
			{
				manager.CompleteObject(this, true);
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x0009C676 File Offset: 0x0009A876
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x0009C67E File Offset: 0x0009A87E
		internal SerializationInfo SerializationInfo
		{
			get
			{
				return this.m_serInfo;
			}
			set
			{
				this.m_serInfo = value;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06002749 RID: 10057 RVA: 0x0009C687 File Offset: 0x0009A887
		internal ISerializationSurrogate Surrogate
		{
			get
			{
				return this.m_surrogate;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x0600274A RID: 10058 RVA: 0x0009C68F File Offset: 0x0009A88F
		// (set) Token: 0x0600274B RID: 10059 RVA: 0x0009C697 File Offset: 0x0009A897
		internal LongList DependentObjects
		{
			get
			{
				return this.m_dependentObjects;
			}
			set
			{
				this.m_dependentObjects = value;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600274C RID: 10060 RVA: 0x0009C6A0 File Offset: 0x0009A8A0
		// (set) Token: 0x0600274D RID: 10061 RVA: 0x0009C6C7 File Offset: 0x0009A8C7
		internal bool RequiresSerInfoFixup
		{
			get
			{
				return ((this.m_flags & 4) != 0 || (this.m_flags & 2) != 0) && (this.m_flags & 16384) == 0;
			}
			set
			{
				if (!value)
				{
					this.m_flags |= 16384;
					return;
				}
				this.m_flags &= -16385;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600274E RID: 10062 RVA: 0x0009C6F1 File Offset: 0x0009A8F1
		internal ValueTypeFixupInfo ValueFixup
		{
			get
			{
				return this.m_valueFixup;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x0009C6F9 File Offset: 0x0009A8F9
		internal bool CompletelyFixed
		{
			get
			{
				return !this.RequiresSerInfoFixup && !this.IsIncompleteObjectReference;
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06002750 RID: 10064 RVA: 0x0009C70E File Offset: 0x0009A90E
		internal long ContainerID
		{
			get
			{
				if (this.m_valueFixup != null)
				{
					return this.m_valueFixup.ContainerID;
				}
				return 0L;
			}
		}

		// Token: 0x04001367 RID: 4967
		private object m_object;

		// Token: 0x04001368 RID: 4968
		internal long m_id;

		// Token: 0x04001369 RID: 4969
		private int m_missingElementsRemaining;

		// Token: 0x0400136A RID: 4970
		private int m_missingDecendents;

		// Token: 0x0400136B RID: 4971
		internal SerializationInfo m_serInfo;

		// Token: 0x0400136C RID: 4972
		internal ISerializationSurrogate m_surrogate;

		// Token: 0x0400136D RID: 4973
		internal FixupHolderList m_missingElements;

		// Token: 0x0400136E RID: 4974
		internal LongList m_dependentObjects;

		// Token: 0x0400136F RID: 4975
		internal ObjectHolder m_next;

		// Token: 0x04001370 RID: 4976
		internal int m_flags;

		// Token: 0x04001371 RID: 4977
		private bool m_markForFixupWhenAvailable;

		// Token: 0x04001372 RID: 4978
		private ValueTypeFixupInfo m_valueFixup;

		// Token: 0x04001373 RID: 4979
		private TypeLoadExceptionHolder m_typeLoad;

		// Token: 0x04001374 RID: 4980
		private bool m_reachable;
	}
}
