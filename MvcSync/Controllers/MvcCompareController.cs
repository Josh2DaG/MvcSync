using Microsoft.AspNetCore.Mvc;
using MvcSync.Services;
using MvcSync.Services.Abstract;
using System;
using System.Reflection;

namespace MvcSync.Controllers
{
    [Route("MvcCompare")]
    public class MvcCompareController : ControllerBase
    {
        private IMvcCompareService _compareService;

        public MvcCompareController(IMvcCompareService compareService)
        {
            if (compareService == null)
            {
                throw new ArgumentNullException($"{nameof(MvcCompareService)} not found. Are you missing the necessary DI in startup?");
            }

            _compareService = compareService;
        }

        [HttpGet]
        public ContentResult CompareModels()
        {
            Assembly currentAssem = Assembly.GetExecutingAssembly();

            return new ContentResult()
            {
                Content = _compareService.CheckMvcSyncAndCreateHtml(currentAssem),
                ContentType = "text/html",
                StatusCode = 200
            };
        }
    }
}
