using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities.GlobalClasses
{
    public class GenericClass<T>
    {
        public T Value { get; set; }

        public GenericClass(T value)
        {
            Value = value;
        }
    }

    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public T Data { get; set; }
        public string ErrorMessage { get; set; }

        public static Result<T> Success(T data)
        {
            Result<T> result = new Result<T>() { IsSuccess = true, Data = data };
            return result;
        }

        public static Result<T> Failure(string error)
        {
            return new Result<T>() { IsSuccess = false, ErrorMessage = error };
        }
    }
}
