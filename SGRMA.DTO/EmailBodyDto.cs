using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGRMA.DTO
{
    public static class EmailBodyDto
    {
        public static string EmailStringBody(string nome,string login, string emailToken)
        {
            var reset = "reset";
            //return $@"<html>
            //  <head>
            //  </head>
            //  <body style=""margin:0;font-family: Arial, Helvetica, sans-serif;"">
            //    <div style=""height: auto;background: linear-gradient(to top, #c9c9ff 50%, #6e6ef6 90%) no-repeat;"">
            //      <div style=""width:400px; height:auto;padding:15px; background:#fff;position:absolute;top:20%;left:50%;transform:translate(-50%,-20%"">
            //        <div>
            //          <h1>Redefinir sua senha</h1>
            //          <hr>
            //          <p style=""color:grey"">{nome}, recebeu este e-mail porque solicitou uma redefinição de senha para sua conta do SGRM</p>

            //          <p style=""color:grey"">Por favor, click no botão abaixo para definir uma nova senha.</p>

            //          <a href=""http://localhost:4200/#/account/login?reset={reset}&login={login}&code={emailToken}"" target=""_blank"" style=""background:#0d6efd;padding:10px;border:none;
            //          color:white;border-radius:4px;display:block;margin:0 auto;width:50%;text-align:center;text-decoration:none"">Redefinir senha</a><br>
            //        </div>
            //      </div>
            //    </div>
            //  </body>
            //</html>";
            return $@"<html>
              <head>
              </head>
              <body style=""margin:0;font-family: Arial, Helvetica, sans-serif;"">
                <div style=""height: auto;background: linear-gradient(to top, #c9c9ff 50%, #6e6ef6 90%) no-repeat;"">
                  <div style=""width:400px; height:auto;padding:15px; background:#fff;position:absolute;top:20%;left:50%;transform:translate(-50%,-20%"">
                    <div>
                      <h1>Redefinir sua senha</h1>
                      <hr>
                      <p style=""color:grey"">{nome}, recebeu este e-mail porque solicitou uma redefinição de senha para sua conta do SGRM</p>

                      <p style=""color:grey"">Por favor, click no botão abaixo para definir uma nova senha.</p>

                      <a href=""http://www.sgrm-mdn.gov.mz/#/account/login?reset={reset}&login={login}&code={emailToken}"" target=""_blank"" style=""background:#0d6efd;padding:10px;border:none;
                      color:white;border-radius:4px;display:block;margin:0 auto;width:50%;text-align:center;text-decoration:none"">Redefinir senha</a><br>
                    </div>
                  </div>
                </div>
              </body>
            </html>";


        }
    }
}
