using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Authorizations
{
    internal class HasRoleAttribute  : AuthorizeAttribute
    {
        public HasRoleAttribute(string role) : base(policy: role) { }
    }
}
