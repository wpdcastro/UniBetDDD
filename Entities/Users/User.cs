using UniBet.ValueObjects;

namespace UniBet.Entities.Users
{
    public class User : EntityBase
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // EF Core não persiste VOs diretamente sem configuração — guardamos o valor
        public string EmailValue { get; private set; }
        public Email Email
        {
            get => new Email(EmailValue);
            set => EmailValue = value.Value;
        }

        private string Password { get; set; }
        public DateTime BirthDate { get; set; }
        private string Cpf { get; set; }
        private string Rg { get; set; }

        public decimal Balance { get; private set; }

        public string UpdatePassword(string newPassword)
        {
            if (string.IsNullOrEmpty(newPassword))
                throw new ArgumentException("Senha nula");

            if (!newPassword.Contains("*"))
                throw new ArgumentException("Senha precisa ter *");

            if (!newPassword.Any(char.IsUpper))
                throw new ArgumentException("Senha precisa de char em letra maiúscula");

            this.Password = newPassword;
            return this.Password;
        }

        public void Deposit(Amount amount)
        {
            this.Balance += amount.Value;
        }

        public void ChangeProfile(string firstName, string lastName, Email email)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
        }

        public void Withdraw(Amount amount)
        {
            if (amount.Value > this.Balance)
                throw new Exception("Saldo insuficiente");

            this.Balance -= amount.Value;
        }
    }
}
