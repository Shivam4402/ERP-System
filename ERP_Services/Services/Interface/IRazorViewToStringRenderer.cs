using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ERP_Services.Services.Interface
{
    public interface IRazorViewToStringRenderer
    {
        Task<string> RenderViewToStringAsync(Controller controller, string viewName, object model);
    }
}
