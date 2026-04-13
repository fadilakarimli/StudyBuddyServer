using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Domain.Common
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
