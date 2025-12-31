using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace run_api_scripts
{
    public static class ProcessLogs
    {
        public static string connection = "Data Source=192.168.0.136\\REOPRTS;Initial Catalog=USSDMTN;User ID=sa;Password=pa$$w0rd123";
        public static IEnumerable<IEnumerable<string>> ProcessLogsFromDb()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = @"select top 100 *
                                from tblLogs
                                where test_desc like '%BYC-%'
                                order by log_date desc";
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            var result = dt.AsEnumerable().ToList().Select(row => ProcessJsonInLog(row["log_desc"].ToString()));
            foreach (var item in result)
            {
                 yield return item;
                //Console.WriteLine(item.First());
            }
        }

        public static List<string> ProcessJsonInLog(string log_desc)
        {
            string pattern = @"\{(?:[^{}]|(?<Open>{)|(?<-Open>}))*\}(?(Open)(?!))";

            // Use Regex.Matches to find all matches
            MatchCollection matches = Regex.Matches(log_desc, pattern);
            var results = matches.Select(match => match.Value).ToList();

            return results;
        }
        
    }
}
