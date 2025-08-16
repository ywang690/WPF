using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JUICL
{
    public class VTC5D
    {
        private static Array ResizeArray(Array arr, int[] newSizes)
        {
            if (newSizes.Length != arr.Rank)
                throw new ArgumentException("arr must have the same number of dimensions " +
                                            "as there are elements in newSizes", "newSizes");

            var temp = Array.CreateInstance(arr.GetType().GetElementType(), newSizes);
            int length = arr.Length <= temp.Length ? arr.Length : temp.Length;
            Array.ConstrainedCopy(arr, 0, temp, 0, length);
            return temp;
        }
        private void AlignData()
        { 
        }
        private void ReadInData()
        { 
        }
        private string GetfilesPath(string _filePath)
        {
            var _filePath_g = string.Empty;
            string path = _filePath;
            return _filePath_g;
        }
        private void PrintOut()
        { 
        }
    }
}
