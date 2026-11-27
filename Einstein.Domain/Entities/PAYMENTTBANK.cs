using System;
using System.Collections.Generic;
using System.Text;

namespace Einstein.Domain.Entities
{
    public class PAYMENTINITREQUESTTBANK
    {
        
       
        //Идентификатор терминала. 
        public string TerminalKey { get; set; }
        
        //Сумма в копейках.
        public string Amount { get; set; }
        //Идентификатор заказа в системе мерчанта. 
        public string OrderId { get; set; }
          
        //Описание заказа. Значение параметра будет отображено на платежной форме
        public string Description { get;set; }

        
        //Подпись запроса
        public string Token{ get; set; }

       public DATA DATA { get; set; }
      
       public void SetSettings(PAYMENTSETTINGS settings)
        {
            TerminalKey = settings.TERMINALID;
            Token = Services.HashHelper.Sha256Utf8(String.Format("{0}{1}{2}{3}{4}", Amount, Description, OrderId.ToString(), settings.PASSWORD, TerminalKey));

        }


    }

    public class DATA
    {
        public string Phone { get; set; }
        public string Email { get; set; }
    }

    public class PAYMENTINITRESPONSETBANK
    {
        //Success bool Успешность операции
        public bool Success { get; set; }
        //ErrorCode String Код ошибки, «0» - если успешно
        public string ErrorCode { get; set; }
        //TerminalKey String Идентификатор терминала, выдается Продавцу Банком
        public string TerminalKey { get; set; }
        //Status String Статус транзакции
        public string Status { get; set; }
        //PaymentId String Уникальный идентификатор транзакции в системе Банка
        public string PaymentId { get; set; }
        //String URI ссылка на платежную форму
        public string PaymentURL { get; set; }
        public string Message { get; set; }
        public string Details { get; set; }
        
        public bool Frame { get; set; }

}
}
