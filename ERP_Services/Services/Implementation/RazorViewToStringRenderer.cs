using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;

namespace ERP_Services.Services.Implementation
{
    public class RazorViewToStringRenderer : IRazorViewToStringRenderer
    {

        private readonly IRazorViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IServiceProvider _serviceProvider;

        public RazorViewToStringRenderer(
            IRazorViewEngine viewEngine,
            ITempDataProvider tempDataProvider,
            IServiceProvider serviceProvider)
        {
            _viewEngine = viewEngine ?? throw new ArgumentNullException(nameof(viewEngine));
            _tempDataProvider = tempDataProvider ?? throw new ArgumentNullException(nameof(tempDataProvider));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public async Task<string> RenderViewToStringAsync(Controller controller, string viewName, object model)
        {
            if (controller == null) throw new ArgumentNullException(nameof(controller));
            controller.ViewData.Model = model;

            using (var sw = new StringWriter())
            {
                var actionContext = new ActionContext(
                    controller.HttpContext,
                    controller.RouteData,
                    controller.ControllerContext.ActionDescriptor);

                var viewResult = _viewEngine.FindView(actionContext, viewName, isMainPage: false);

                // fallback to GetView (if FindView fails)
                if (viewResult.View == null)
                {
                    // try with a full path
                    viewResult = _viewEngine.GetView(executingFilePath: null, viewPath: viewName, isMainPage: false);

                    if (viewResult.View == null)
                    {
                        throw new InvalidOperationException($"View '{viewName}' was not found. Searched locations: {string.Join(", ", viewResult?.SearchedLocations ?? Array.Empty<string>())}");
                    }
                }

                var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = model
                };

                var viewContext = new ViewContext(
                    actionContext,
                    viewResult.View,
                    viewDictionary,
                    new TempDataDictionary(controller.HttpContext, _tempDataProvider),
                    sw,
                    new HtmlHelperOptions()
                );

                await viewResult.View.RenderAsync(viewContext);
                return sw.ToString();
            }


        }
    }
}
