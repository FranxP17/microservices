using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Common
{
    public class BaseEntity
    {
        public Guid Id { get; protected set; }
    }
}
