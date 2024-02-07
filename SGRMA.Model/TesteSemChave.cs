using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class TesteSemChave
    {
        public string TesteChave { get; set; }
        public string Nome { get; set; }
        public string DataTeste { get; set; }
        public int Id { get; set; }
        public DateTime CreationTime { get; set; }
        public long? CreatorUserId { get; set; }
        public DateTime? LastModificationTime { get; set; }
        public long? LastModifierUserId { get; set; }
        public bool IsDeleted { get; set; }
        public long? DeleterUserId { get; set; }
        public DateTime? DeletionTime { get; set; }
    }
}
