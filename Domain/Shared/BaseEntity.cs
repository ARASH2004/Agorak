using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Shared
{
    public abstract class BaseEntity
    {
       public Guid Id {  get;private protected set; }
        public DateTime CreatedAt {  get;internal set; } = DateTime.Now;
        public DateTime UpdatedAt { get;private protected set; }
        public DateTime DeletedAt { get;private protected set; }
        public bool IsDeleted { get; private set; } = false;
        
        public void Remove()
        {
            this.DeletedAt = DateTime.Now;
            this.IsDeleted = true;
        }

    }
}
