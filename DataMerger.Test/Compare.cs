using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace System.IO.FileHelper
{
    public class Compare
    {
        public static bool CompareFiles(string file1,string file2)
        {
            string r1, r2;
            
            using(var f1 = File.OpenText(file1))
            using (var f2 = File.OpenText(file2))
            {
                r1 = f1.ReadLine();
                r2 = f2.ReadLine();
                while (r1!=null && r2!=null)
                {
                    if (r1 != r2)
                        return false;
                    if (r1!=null) r1 = f1.ReadLine();
                    if (r2 != null) r2 = f2.ReadLine();
                }
            }
            return r1 == null && r2 == null;
        }
    }
}
