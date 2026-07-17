namespace ved
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.CancelKeyPress += new ConsoleCancelEventHandler(HelperFunctionClass.Command);
            Commnder.Execute(string.Join(" ", args));
        }
    }
}
