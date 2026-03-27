using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types
{
    public interface IJournalEntity : IEntity
    {
        int AccountId { get; set; }
    }
}
