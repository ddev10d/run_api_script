using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace run_api_scripts
{
    public class LargeLogFileProcessor
    {
        public void ProcessLargeLogFile(string filePath)
        {
            using FileStream fs = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using BufferedStream bs = new BufferedStream(fs);
            using StreamReader sr = new StreamReader(bs);
            string line;
            
            while ((line = sr.ReadLine()) != null)
            {
                if (line.StartsWith('['))
                {
                    (string date, bool isDate) = IsDate(line.Substring(1, line.IndexOf(']')-1));
                    if (isDate)
                    {
                        var debugMessage = line.Split(']')[1].Split(':')[1].Trim();
                        StringBuilder sb = new StringBuilder();
                        if(debugMessage == "received mt notify request")
                        {
                            for(int i=1; i < 18; i++)
                            {
                                sb.AppendLine(sr.ReadLine());
                            }
                            //Console.WriteLine(sb.ToString());
                            string[] lines = sb.ToString().Split("\n");
                            List<string> responseList = lines.ToList();
                            File.AppendAllLines($"../../../ResponseData/MI_Response_{date}.txt", responseList);
                        }
                    }
                }
            }
        }
        public (string, bool) IsDate(string inputString)
        {
            if(DateTime.TryParse(inputString, out var date))
            {
                return (date.ToString("yyyy-MM-dd"), true);
            }
            return (String.Empty, false);
        }
    }
}
