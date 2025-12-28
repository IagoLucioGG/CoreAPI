namespace Core.Models
{
    public class ResponseModel<T>
    {
        public string Mensagem { get; private set; } = string.Empty;
        public bool Sucesso { get; private set; }
        public T? Dados { get; private set; }

        // Construtor privado força o uso dos métodos estáticos
        private ResponseModel() { }

        public static ResponseModel<T> Ok(string mensagem, T? dados)
        {
            return new ResponseModel<T>
            {
                Sucesso = true,
                Mensagem = mensagem,
                Dados = dados
            };
        }

        public static ResponseModel<T> Error(string mensagem, T? dados)
        {
            return new ResponseModel<T>
            {
                Sucesso = false,
                Mensagem = mensagem,
                Dados = dados
            };
        }
    }
}