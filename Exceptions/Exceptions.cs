namespace Core.Exceptions
{
    public class NotFoundException<T>(string mensagem, T? dados) : Exception(mensagem)
    {
        public T? Dados { get; set; } = dados;
    }

    public class ConflictException<T>(string mensagem, T? dados) : Exception(mensagem)
    {
        public T? Dados { get; set; } = dados;
    }

    public class BadRequestException(string mensagem) : Exception(mensagem)
    {
    }


}