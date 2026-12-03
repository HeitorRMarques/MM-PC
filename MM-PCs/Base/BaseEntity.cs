using System;
using System.Collections.Generic;
using System.Text;

namespace MM_PCs.Base
{
    public abstract class BaseEntity : IBaseEntity
    {
        public int Id { get; set; }
    }
}
