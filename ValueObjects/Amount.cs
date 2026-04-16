namespace UniBet.ValueObjects
{
    public class Amount
    {
        public decimal Value { get; private set; }

        public Amount(decimal value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("Amount precisa ser positivo");
            }

            this.Value = value; 
        }
    }
}
