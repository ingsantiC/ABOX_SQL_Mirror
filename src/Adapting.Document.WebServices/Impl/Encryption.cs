using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Adapting.Document.WebServices.Impl
{
    public class Encryption
    {
        //Encrypted Pti99ada! Base64
        protected const string Key = "UHRpOs2Kq+CqiHoPELrsWkdLUeZQS8TlhZGEfFUgUUNx9gLhfdrfGofgz6j8sKE3Pv2+XCyRUqFXjJtTGc/QNvBsXp8uNMUDNyNok6jeUocDclok3vFPxeTr2VpvsfM";
        private byte[] Encrypt(byte[] clearData, byte[] Key, byte[] IV)
        {
            MemoryStream ms = new MemoryStream();
            Rijndael alg = Rijndael.Create();
            alg.Key = Key;
            alg.IV = IV;
            CryptoStream cs = new CryptoStream(ms, alg.CreateEncryptor(), CryptoStreamMode.Write);
            cs.Write(clearData, 0, clearData.Length);
            cs.Close();
            byte[] encryptedData = ms.ToArray();
            return encryptedData;
        }
        public string Encrypt(string Data, int Bits)
        {
            //entrada de datos normales
            byte[] clearBytes = System.Text.Encoding.Unicode.GetBytes(Data);//NIVEL 1
            PasswordDeriveBytes pdb = new PasswordDeriveBytes(Key, new byte[] { 0x0, 0x7f, 0x80, 0x81, 0x82, 0x83, 0x84, 0x1, 0x2, 0x1C, 0x1D, 0x1E, 0x3, 0x4, 0x5, 0xF, 0x20, 0x21, 0xAD, 0xAF, 0xA4 });
            if (Bits == 128)
            {
                byte[] encryptedData = Encrypt(clearBytes, pdb.GetBytes(16), pdb.GetBytes(16));//NIVEL2
                byte[] encoded = UrlBase64.Encode(encryptedData);//NIVEL 3
                return Encoding.UTF8.GetString(encoded);//NIVEL 3
            }
            else if (Bits == 192)
            {
                byte[] encryptedData = Encrypt(clearBytes, pdb.GetBytes(24), pdb.GetBytes(16));//NIVEL2
                byte[] encoded = UrlBase64.Encode(encryptedData);//NIVEL 3
                return Encoding.UTF8.GetString(encoded);//NIVEL 3
            }
            else if (Bits == 256)
            {
                byte[] encryptedData = Encrypt(clearBytes, pdb.GetBytes(32), pdb.GetBytes(16));//NIVEL2
                byte[] encoded = UrlBase64.Encode(encryptedData);//NIVEL 3
                return Encoding.UTF8.GetString(encoded);//NIVEL 3
            }
            else
            {
                return String.Concat(Bits);
            }

        }
        private byte[] Decrypt(byte[] cipherData, byte[] Key, byte[] IV)
        {
            MemoryStream ms = new MemoryStream();
            Rijndael alg = Rijndael.Create();
            alg.Key = Key;
            alg.IV = IV;
            CryptoStream cs = new CryptoStream(ms, alg.CreateDecryptor(), CryptoStreamMode.Write);
            cs.Write(cipherData, 0, cipherData.Length);
            cs.Close();
            byte[] decryptedData = ms.ToArray();
            return decryptedData;
        }
        public string Decrypt(string Data, int Bits)
        {
            try
            {
                byte[] cipherBytes = UrlBase64.Decode(Encoding.UTF8.GetBytes(Data));//NIVEL 3
                PasswordDeriveBytes pdb = new PasswordDeriveBytes(Key, new byte[] { 0x0, 0x7f, 0x80, 0x81, 0x82, 0x83, 0x84, 0x1, 0x2, 0x1C, 0x1D, 0x1E, 0x3, 0x4, 0x5, 0xF, 0x20, 0x21, 0xAD, 0xAF, 0xA4 });
                if (Bits == 128)
                {
                    byte[] decryptedData = Decrypt(cipherBytes, pdb.GetBytes(16), pdb.GetBytes(16));//NIVEL2
                    return System.Text.Encoding.Unicode.GetString(decryptedData);//NIVEL 1
                }
                else if (Bits == 192)
                {
                    byte[] decryptedData = Decrypt(cipherBytes, pdb.GetBytes(24), pdb.GetBytes(16));//NIVEL2
                    return System.Text.Encoding.Unicode.GetString(decryptedData);//NIVEL 1
                }
                else if (Bits == 256)
                {
                    byte[] decryptedData = Decrypt(cipherBytes, pdb.GetBytes(32), pdb.GetBytes(16));//NIVEL2
                    return System.Text.Encoding.Unicode.GetString(decryptedData);//NIVEL 1
                }
                else
                {
                    return String.Concat(Bits);
                }
            }
            catch (Exception ex)
            {
                return String.Concat(Bits);
            }
        }
    }
}
