using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JUICL
{
    public class StaticFunc
    {
        public static bool PrintStringS(string Input, out string _data)
        {
            if (Input == null)
            {
                _data = "Error";
                return false;
            }
            else
            {
                _data = Input;
                return true;
            }
        }
        public static bool HexToBytes(string hexString, out byte[] bytes)
        {
            bytes = null;
            if (hexString.Length % 2 == 1) return false;
            try
            {
                byte[] tempData = new byte[hexString.Length / 2];
                for (int i = 0; i < hexString.Length / 2; i++)
                {
                    tempData[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
                }
                bytes = tempData;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool HexToAscii(string hexString, out byte[] bytesAscii)
        {
            bytesAscii = null;
            if (hexString.Length % 2 == 1) return false;
            try
            {
                ASCIIEncoding ascii = new ASCIIEncoding();
                Byte[] bytes = ascii.GetBytes(hexString);
                bytesAscii = bytes;
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
