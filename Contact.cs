using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Metadata;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace PHC_Project
{
    public class Contact : BasePlugin
    {
        private readonly string _unsecureConfig;
        private readonly string _secureConfig;
        public Contact(string unsecureConfig, string secureConfig)
        {
            _unsecureConfig = unsecureConfig;
            _secureConfig = secureConfig;
        }
        protected override void ExecutePluginLogic(IServiceProvider serviceProvider)
        {
            Entity contacteEntity = (Entity)Context.InputParameters["Target"];

            if(contacteEntity != null && contacteEntity.LogicalName.ToLower() == "contact")
            {
                string email = contacteEntity.GetAttributeValue<string>("emailaddress1");
                DateTime DOB = contacteEntity.GetAttributeValue<DateTime>("birthdate");
                OptionSetValue maritalStatus = contacteEntity.GetAttributeValue<OptionSetValue>("familystatuscode");

                if (!string.IsNullOrEmpty(_unsecureConfig) && DOB != null && maritalStatus == null)
                {
                    var parts = _unsecureConfig.Split(':');
                    string unsecureValue = parts[1];

                    int age = DOB.Year - DateTime.Now.Year;
                    if (unsecureValue.All(char.IsDigit) && age >= int.Parse(unsecureValue))
                    {
                        throw new InvalidPluginExecutionException($"As your age is above {unsecureValue}, Marital status is Mandatory");
                    }

                }

                if(!string.IsNullOrEmpty(email) && DOB != null)
                {
                    QueryExpression qe = new QueryExpression("contact");
                    qe.ColumnSet.AddColumns("contactid");
                    qe.Criteria.AddCondition("emailaddress1", ConditionOperator.Equal, email);
                    qe.Criteria.AddCondition("birthdate", ConditionOperator.Equal, DOB);
                    qe.Criteria.AddCondition("statuscode", ConditionOperator.Equal, 1);

                    EntityCollection ec = Service.RetrieveMultiple(qe);

                    if (ec.Entities.Count > 0)
                        throw new InvalidPluginExecutionException("With this email & DOB. Already patient exisit, Cant create duplicates");
                    else
                        TracingService.Trace("New Patient Created Successfully");
                }
            }
        }
    }
}
