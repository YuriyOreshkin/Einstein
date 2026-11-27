using Einstein.Domain.Entities;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Einstein.Domain.Services
{
    public class TBankApiPaymentService : IPaymentService
    {
        private IPaymentServiceConfig payconfig;
        public TBankApiPaymentService(IPaymentServiceConfig _payconfig)
        {
            payconfig = _payconfig;
        }
        public PAYMENTINITRESPONSETBANK InitPayment(PAYMENTINITREQUESTTBANK request)
        {
            var settings = payconfig.ReadSettings();
            request.SetSettings(settings);
            //string data = JsonConvert.SerializeObject(request);
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var client = new HttpClient())
            {
                var responce = client.PostAsJsonAsync(new Uri(settings.APIURL),request).Result;
                var resultString = responce.Content.ReadAsStringAsync().Result;
                var result = JsonConvert.DeserializeObject<PAYMENTINITRESPONSETBANK>(resultString);
                result.Frame = settings.FRAME;

                return result;
            }
        }
    }
}
