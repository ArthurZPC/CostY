using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CostY.Messaging.Contracts.Messages.Accounts
{
    public interface AccountsResponse
    {
        public Guid RequestId { get; set; }
        public IEnumerable<AccountResponse> Accounts { get; set; }
    }
}
