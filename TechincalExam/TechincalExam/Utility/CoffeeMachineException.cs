namespace TechincalExam.Utility
{
    public class CoffeeMachineException : Exception
    {
        public int StatusCode { get; }

        public CoffeeMachineException(int statusCode)
        {
            StatusCode = statusCode;
        }
    }
}
