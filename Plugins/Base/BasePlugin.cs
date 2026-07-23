using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.Base
{
    public abstract class BasePlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var localContext = new LocalPluginContext(serviceProvider);
            try
            {
                ExecutePlugin(localContext);
            }
            catch (InvalidPluginExecutionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                localContext.TracingService.Trace($"Exception: {ex.ToString()}");
                throw new InvalidPluginExecutionException($"An error occurred in the {this.GetType().Name} plugin.", ex);
            }
        }

        protected abstract void ExecutePlugin(LocalPluginContext localContext);
    }
}
