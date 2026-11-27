using Einstein.Domain.Entities;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace Einstein.Domain.Services
{
    public class XMLPaymentServiceConfig : IPaymentServiceConfig
    {
        private string filename;
        private IXmlService xml;
        private ICryptoService crypto;
        public XMLPaymentServiceConfig(string _filename, IXmlService _xml,ICryptoService _crypto)
        {
          
            filename = _filename;
            xml = _xml;
            crypto = _crypto;
        }

        
        public void SaveSettings(PAYMENTSETTINGS settings)
        {
            settings.PASSWORD = crypto.EncryptPassword(settings.PASSWORD);
            xml.SaveSettings(settings, typeof(PAYMENTSETTINGS), filename);

        }

        public PAYMENTSETTINGS ReadSettings()
        {
            if (xml.FileExist(filename))
            {

                PAYMENTSETTINGS settings = (PAYMENTSETTINGS)xml.ReadSettings(typeof(PAYMENTSETTINGS), filename);
                settings.PASSWORD = crypto.DecryptPassword(settings.PASSWORD);
                return settings;
            }
            else
            {
                PAYMENTSETTINGS settings = new PAYMENTSETTINGS
                {
                    ENABLE = false,
                    APIURL= @"https://pay.api.ru/v2/Init",
                    TERMINALID = "TinkoffBankTest",
                    FRAME=false,
                    LANGUAGE= "ru",
                    PASSWORD= ""

                };

                SaveSettings(settings);

                return settings;
            }

        }

        public void Save(string text)
        {

            File.WriteAllText(Path.Combine(Path.GetDirectoryName(filename),"payresponce.txt"), text);
        }
    }
}
