using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.SignalR;

namespace Core.Models
{
    public class Cliente
    {

        //Parâmetros da classe Cliente.
        [Key]
        public int IdCliente { get; private set; }
        public string NmCliente { get; private set; } = string.Empty;
        public Telefone TelefoneCliente { get; private set; }
        public Email EmailCliente { get; private set; }
        public bool Ativo { get; private set; } = true;
        public Documento DocumentoCliente { get; private set; }

        // Construtor da classe Cliente
        protected Cliente() { }

        public Cliente(string nmCliente, Email email, Telefone telefone, Documento doc)
        {
            //Validação de Nome do cliente.
            if (string.IsNullOrWhiteSpace(nmCliente))
                throw new Exception("Nome do cliente no formato incorreto.");

            // Atribuição de valores ao parâmetros de Cliente.
            NmCliente = nmCliente;
            EmailCliente = email ?? throw new ArgumentNullException(nameof(email));
            TelefoneCliente = telefone ?? throw new ArgumentNullException(nameof(telefone));
            DocumentoCliente = doc ?? throw new ArgumentNullException(nameof(doc));


        }

        public void AlterarEmail(Email emailAlterado)
        {
            EmailCliente = emailAlterado ?? throw new ArgumentNullException(nameof(emailAlterado));
        }
        public void AlterarTelefone(Telefone telefoneAlterado)
        {
            TelefoneCliente = telefoneAlterado ?? throw new ArgumentNullException(nameof(telefoneAlterado));
        }

        public void Ativar() { Ativo = true; }
        public void Inativar() { Ativo = false; }

    }

    public enum TpPessoa
    {
        Fisica = 1,
        Juridica = 2
    }

    public record Documento
    {
        public TpPessoa TipoPessoa { get; init; }
        public string? CPF { get; init; }
        public string? CNPJ { get; init; }

        protected Documento() { }
        public Documento(string? cpf, string? cnpj)
        {
            if (string.IsNullOrWhiteSpace(cpf) && string.IsNullOrWhiteSpace(cnpj))
                throw new ArgumentNullException("Pelo menos um tipo de documento deve ser informado. Informe o CPF ou CNPJ do Cliente.");

            if (!string.IsNullOrWhiteSpace(cpf) && !string.IsNullOrWhiteSpace(cnpj))
                throw new ArgumentNullException("Não pode ser informado CPF e CNPJ. Informe o CPF ou CNPJ do Cliente.");

            if (!string.IsNullOrWhiteSpace(cpf))
            {
                var cpfLimpo = new string(cpf.Where(char.IsDigit).ToArray());

                if (cpfLimpo.Length != 11)
                    throw new ArgumentNullException("CPF Inválido.");

                CPF = cpfLimpo;
                TipoPessoa = TpPessoa.Fisica;
            }

            if (!string.IsNullOrWhiteSpace(cnpj))
            {
                var cnpjLimpo = new string(cnpj.Where(char.IsDigit).ToArray());

                if (cnpjLimpo.Length != 14)
                    throw new ArgumentNullException("CNPJ Inválido");

                if (cnpjLimpo.Distinct().Count() == 1)
                    throw new ArgumentException("CNPJ inválido.");

                if (!ValidarDigitos(cnpjLimpo))
                    throw new ArgumentException("CNPJ inválido.");

                CNPJ = cnpjLimpo;
                TipoPessoa = TpPessoa.Juridica;
            }
        }
        private static bool ValidarDigitos(string cnpj)
        {
            int[] pesos1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] pesos2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            var digitos = cnpj.Select(c => int.Parse(c.ToString())).ToArray();

            int soma1 = 0;
            for (int i = 0; i < 12; i++)
                soma1 += digitos[i] * pesos1[i];

            int resto1 = soma1 % 11;
            int dv1 = resto1 < 2 ? 0 : 11 - resto1;

            if (digitos[12] != dv1)
                return false;

            int soma2 = 0;
            for (int i = 0; i < 13; i++)
                soma2 += digitos[i] * pesos2[i];

            int resto2 = soma2 % 11;
            int dv2 = resto2 < 2 ? 0 : 11 - resto2;

            return digitos[13] == dv2;
        }

        public override string ToString()
        {
            if (TipoPessoa == TpPessoa.Fisica && !string.IsNullOrWhiteSpace(CPF))
            {
                return $"{CPF[..3]}.{CPF[3..6]}.{CPF[6..9]}-{CPF[9..]}";
            }
            else
            {
                return $"{CNPJ[..2]}.{CNPJ[2..5]}.{CNPJ[5..8]}/{CNPJ[8..12]}-{CNPJ[12..]}";
            }
        }


    }

    public record Telefone
    {
        public string NrTelefone { get; init; }
        protected Telefone() { }

        public Telefone(string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                throw new ArgumentException("Formato de Telefone inválido.");

            NrTelefone = telefone;
        }

        public override string ToString()
        {
            return NrTelefone;
        }
    }

    public record Email
    {
        public string Endereco { get; init; }
        public string Provedor { get; init; }

        protected Email() { }
        public Email(string email)
        {

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Formato de email inválido.");
            
            email = email.Trim().ToLowerInvariant();

            if (email.Count(e => e == '@') != 1)
                throw new ArgumentException("O email não pode conter mais de um @.");

            var emailProvedor = email.Split("@");

            if (string.IsNullOrWhiteSpace(emailProvedor[0]))
                throw new ArgumentException("Endereco de email inválido.");

            if (!emailProvedor[1].Contains('.') || emailProvedor[1].EndsWith('.'))
                throw new ArgumentException("Um email não pode ser finalizado com '.' . Por favor ajuste.");
            

            Endereco = emailProvedor[0];
            Provedor = emailProvedor[1];
        }

        public override string ToString()
            => $"{Endereco}@{Provedor}";


    }
}