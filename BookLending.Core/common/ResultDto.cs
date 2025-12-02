using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Core.common
{
    public class ResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }

        public static ResultDto SuccessResult(string message, int statusCode = 200)
            => new ResultDto { Success = true, Message = message, StatusCode = statusCode };

        public static ResultDto Failure(string message, int statusCode = 400)
            => new ResultDto { Success = false, Message = message, StatusCode = statusCode };
    }

}
