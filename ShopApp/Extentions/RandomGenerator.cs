namespace ShopApp.Extentions
{
    public class RandomGenerator
    {
        private static readonly Random random = new();
        public static string RandomAlphanumeric(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public static string RandomCardNumber(int length)
        {
            var random = new Random();
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public static string RandomNumber(int length)
        {
            var random = new Random();
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public static string RandomExpireMonth()
        {
            var random = new Random();
            int month = random.Next(1, 13);
            return month.ToString("D2");
        }

        public static string RandomExpireYear()
        {
            var random = new Random();
            int year = random.Next(DateTime.Now.Year, DateTime.Now.Year + 10);
            return year.ToString();
        }

        public static string RandomCvc()
        {
            var random = new Random();
            int cvc = random.Next(100, 1000);
            return cvc.ToString();
        }
    }
}
