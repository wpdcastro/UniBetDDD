namespace UniBet.ValueObjects
{
    public class Email
    {
        public string Value { get; private set; }
        public Email(string value) {
            if (string.IsNullOrEmpty(value) || !value.Contains("@"))
            {
                throw new Exception("Email com formato invalido");
            }
             
            this.Value = value.Trim(); 
        }
    }
}
