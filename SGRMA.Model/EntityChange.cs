using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class EntityChange
    {
        public EntityChange()
        {
            EntityPropertyChanges = new HashSet<EntityPropertyChange>();
        }

        public long Id { get; set; }
        public DateTime ChangeTime { get; set; }
        public byte ChangeType { get; set; }
        public long EntityChangeSetId { get; set; }
        public string EntityId { get; set; }
        public string EntityTypeFullName { get; set; }
        public int? TenantId { get; set; }

        public virtual EntityChangeSet EntityChangeSet { get; set; }
        public virtual ICollection<EntityPropertyChange> EntityPropertyChanges { get; set; }
    }
}
