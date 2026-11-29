namespace HealthcareSystem.Results;
public class GenericResult<T>
{
 public bool IsSuccess{get;private set;} public T? Value{get;private set;} public string? Error{get;private set;}
 public static GenericResult<T> Success(T value)=>new(){IsSuccess=true,Value=value};
 public static GenericResult<T> Failure(string error="Operation failed.")=>new(){IsSuccess=false,Error=error};
}
