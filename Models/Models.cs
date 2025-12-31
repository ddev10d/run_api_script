using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace run_api_scripts.Models
{

    public class LoginResponse
    {
        public bool requestSuccessful { get; set; }
        public string responseMessage { get; set; }
        public string responseCode { get; set; }
        public LoginResponsebody responseBody { get; set; }
    }

    public class LoginResponsebody
    {
        public string accessToken { get; set; }
        public int expiresIn { get; set; }
    }

    // A class that represents the api response object
    public class ApiResponse
    {
        public string ResponseMessage { get; set; }
        public string ResponseCode { get; set; }
        public FetchResponseBody ResponseBody { get; set; }
    }

    // A class that represents the response body object
    public class FetchResponseBody
    {
        public Content[] Content { get; set; }
        public Pageable Pageable { get; set; }
        public bool Last { get; set; }
        public int TotalPages { get; set; }
        public int TotalElements { get; set; }
        public Sort Sort { get; set; }
        public bool First { get; set; }
        public int NumberOfElements { get; set; }
        public int Size { get; set; }
        public int Number { get; set; }
        public bool Empty { get; set; }
    }

    // A class that represents the content object
    public class Content
    {
        public string Paycode { get; set; }
        public string TransactionReference { get; set; }
        public string PaycodeReference { get; set; }
        public string BeneficiaryName { get; set; }
        public float Amount { get; set; }
        public float Fee { get; set; }
        public string TransactionStatus { get; set; }
        public string ExpiryDate { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
    }

    // A class that represents the pageable object
    public class Pageable
    {
        public Sort Sort { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public int Offset { get; set; }
        public bool Unpaged { get; set; }
        public bool Paged { get; set; }
    }

    // A class that represents the sort object
    public class Sort
    {
        public bool Sorted { get; set; }
        public bool Unsorted { get; set; }
        public bool Empty { get; set; }
    }


    public class DeleteApiResponse
    {
        public string responseMessage { get; set; }
        public string responseCode { get; set; }
        public DeleteResponsebody responseBody { get; set; }
    }

    public class DeleteResponsebody
    {
        public string paycode { get; set; }
        public string transactionReference { get; set; }
        public string paycodeReference { get; set; }
        public string beneficiaryName { get; set; }
        public float amount { get; set; }
        public float fee { get; set; }
        public string transactionStatus { get; set; }
        public string expiryDate { get; set; }
        public DateTime createdOn { get; set; }
        public DateTime cancelDate { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
    }

}
