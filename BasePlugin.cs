using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PHC_Project
{
    public abstract class BasePlugin : IPlugin
    {
        protected IPluginExecutionContext Context { get; private set; }
        protected IOrganizationService Service { get; private set; }
        protected ITracingService TracingService { get; private set; }

        public void Execute(IServiceProvider serviceProvider)
        {
            // Common setup
            Context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            IOrganizationServiceFactory serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            Service = serviceFactory.CreateOrganizationService(Context.UserId);
            TracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            ExecutePluginLogic(serviceProvider);
        }

        // Each entity plugin overrides this
        protected abstract void ExecutePluginLogic(IServiceProvider serviceProvider);
    }
}
