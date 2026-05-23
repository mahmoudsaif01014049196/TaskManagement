using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.Common.Wrappers
{
    public class GeneralResponse<T>
    {
        public string Message { get; set; } = string.Empty;
        public T? Resource { get; set; }
        public bool Success { get; set; }

        public GeneralResponse(T resource, string message, bool success)
        {
            Success = success;
            Message = message;
            Resource = resource;
        }

        public GeneralResponse(T resource)
        {
            Success = true;
            Message = string.Empty;
            Resource = resource;
        }

        public GeneralResponse(string message, bool success)
        {
            Success = success;
            Message = message;
            Resource = default;
        }

        public GeneralResponse() { }
    }
}
