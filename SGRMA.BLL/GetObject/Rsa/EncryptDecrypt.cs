using System;
using System.Text;

namespace SGRMA.BLL.GetObject.Rsa
{
   public class EncryptDecrypt
    {
        private const bool Privatekey = true;
        private const bool Oaep = true;
        private const int Modulusize = 1024;
        private const bool Publickey = false;
        //private string _txtKeys;
        public EncryptDecrypt()
        {

        }
        public static string RsaEncrypt(string password, string txtKeys)
        {
            try
            {
                var rsax = new RsAx(txtKeys, Convert.ToInt16(Modulusize)) { RSAxHashAlgorithm = HaTypes[0] };
                var ct = rsax.Encrypt(Encoding.UTF8.GetBytes(password), Privatekey, Oaep);
                return Convert.ToBase64String(ct);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public  static string RsaDecription(string campoEncriptado, string txtKeys)
        {
            try
            {
                var rsax = new RsAx(txtKeys, Convert.ToInt16(Modulusize)) { RSAxHashAlgorithm = HaTypes[0] };
                var password = rsax.Decrypt(Convert.FromBase64String(campoEncriptado), Publickey, Oaep);
                return Encoding.UTF8.GetString(password);
            }
            catch (Exception exception)
            {
                return @"Utilizador nao existente "+exception;
                //MessageBox.Show(@"Utilizador nao existente" + exception);
            }
            
        }

        
        private static readonly RsAxParameters.RSAxHashAlgorithm[] HaTypes = {
            RsAxParameters.RSAxHashAlgorithm.SHA1,
            RsAxParameters.RSAxHashAlgorithm.SHA256,
            RsAxParameters.RSAxHashAlgorithm.SHA512
         };
    }
}
