namespace Core.Models;

public interface IActive<T>
{
    Task<bool> Delete(string data);
    Task<bool> Active(string data);
    Task<bool> Add(T data);
    Task<bool> Update(T data);
    Task<List<T>> Get();
    Task<T> GetById(string id);
    Task<bool> Change(T data);
}