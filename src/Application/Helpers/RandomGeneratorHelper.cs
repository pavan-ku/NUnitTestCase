namespace Naava.Application.Helpers
{
    public class RandomGeneratorHelper
    {
        public RandomGeneratorHelper()
        {

        }
        public int GenerateRandomOTP()
        {
            Random random = new Random();
            int otpValue = random.Next(10000000, 99999999); // Generate a random 8-digit number
            return otpValue;
        }
    }
}
