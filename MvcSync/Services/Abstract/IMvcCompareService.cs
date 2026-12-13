using MvcSync.Models;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MvcSync.Services.Abstract
{
    public interface IMvcCompareService
    {
        public string CheckMvcSyncAndCreateHtml(Assembly assembly);
    }
}
