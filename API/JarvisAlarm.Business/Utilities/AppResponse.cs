using System;
using static JarvisAlarm.Business.Utilities.Enums;

namespace JarvisAlarm.Business.Utilities;

public class AppResponse<T> where T : class
{
    public ResponseCode StatusCode { get; set; } = ResponseCode.Failed;
    public string Message { get; set; }
    public T? Data { get; set; }
}
