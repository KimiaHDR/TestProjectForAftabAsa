using System.Text.Json;

namespace test.AllServices.CommonServices.Application.Contracts.Dtos
{
    public class ResultDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
    public class ResultDto<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public static ResultDto<T> CreatWithMessage(bool isSuccsess, string message)
        {
            return new ResultDto<T>()
            {
                IsSuccess = isSuccsess,
                Message = message

            };

        }
        public static ResultDto<T> CreatWithMessageAndData(bool isSuccsess, string message, T data)
        {
            return new ResultDto<T>()
            {
                IsSuccess = isSuccsess,
                Message = message,
                Data = data
            };

        }
        public override string ToString()
        {
            return JsonSerializer.Serialize(this);
        }
        public static ResultDto<T> CreatWithData(bool isSuccsess, T data)
        {
            return new ResultDto<T>()
            {
                IsSuccess = isSuccsess,
                Data = data
            };

        }
    }


}
