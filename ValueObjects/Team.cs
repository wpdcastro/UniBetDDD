namespace UniBet.ValueObjects
{
    public class Team
    {
        public string Value { get; private set; }

        public Team(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Time não pode ser vazio");
            }

            this.Value = value.Trim();
        }

        public override bool Equals(object? obj)
        {
            if (obj is Team other)
                return Value == other.Value;
            return false;
        }

        public override int GetHashCode() => Value.GetHashCode();
    }
}
