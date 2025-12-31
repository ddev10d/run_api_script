using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace run_api_scripts
{
    public class ExcelDataProcessor
    {
        public void ProcessExcelFile(string filePath)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Load the Excel file using EPPlus
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null) return; // No worksheet found

                int rowCount = worksheet.Dimension.Rows;
                List<string> transactionUUIDs = new List<string>(); 
                for (int row = 2; row <= rowCount; row++)
                {
                    string cellValue = worksheet.Cells[row, 1].Value?.ToString();
                    if (string.IsNullOrEmpty(cellValue)) continue;

                    // Extract BALANCEDEDBODY and BALDEDRESP from the cell value
                    string requestBody = ExtractJsonFromBrackets(cellValue, "BALANCEDEDBODY");
                    string responseBody = ExtractJsonFromBrackets(cellValue, "BALDEDRESP");

                    if(string.IsNullOrEmpty(responseBody)) continue;
                    // Deserialize request and response JSON strings
                    var requestObj = JsonConvert.DeserializeObject<RequestObject>(requestBody);
                    var responseObj = JsonConvert.DeserializeObject<ResponseObject>(responseBody);

                    if (!responseObj.status) continue;
                    string transactionUUID = responseObj.providerResponse.data.responseData.transactionUUID;
                    transactionUUIDs.Add(transactionUUID);
                    // Log the extracted bodies
                    Console.WriteLine($"Request Body: {requestBody}");
                    Console.WriteLine($"Response Body: {responseBody}");
                    Console.WriteLine("-----------------------------------");
                }
                File.WriteAllLines("./TransactionIDs.txt", transactionUUIDs);
            }
        }

        private string ExtractJsonFromBrackets(string input, string key)
        {
            int startIndex = input.IndexOf($"[{key}:") + key.Length + 2;
            int endIndex = input.IndexOf("]", startIndex);

            if (startIndex >= 0 && endIndex >= 0 && endIndex > startIndex)
            {
                return input.Substring(startIndex, endIndex - startIndex);
            }

            return null;
        }
    }

    public class RequestObject
    {
        public string msisdn { get; set; }
        public string userIdentifierType { get; set; }
        public string channel { get; set; }
        // Add more properties based on the structure of the request JSON
    }

    public class ResponseObject
    {
        public bool status { get; set; }
        public string message { get; set; }
        public ProviderResponse providerResponse { get; set; }
        // Add more properties based on the structure of the response JSON
    }

    public class ProviderResponse
    {
        public bool status { get; set; }
        public Data data { get; set; }
        // Add more properties based on the structure of the provider response JSON
    }

    public class Data
    {
        public string requestId { get; set; }
        public string code { get; set; }
        public bool inError { get; set; }
        public ResponseData responseData { get; set; }
        // Add more properties based on the structure of the data JSON
    }

    public class ResponseData
    {
        public string transactionUUID { get; set; }
        // Add more properties based on the structure of the response data JSON
    }

}