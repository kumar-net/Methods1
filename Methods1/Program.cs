namespace Methods1
{
    internal class Program
    {
        public void empty()//here we are creating a method and methods are two types
        {
            Console.WriteLine("we just created a void method this method doesnot return any value");
        }//this is a void method and it doesnot return any value

        public int addnum()
        {
            int i = 10;
            int j = 20;
            int k = i + j;
            return k;//this nonvoid method and it returns  acvalue
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.empty();
            int result = p.addnum();
            Console.WriteLine(result);
            Console.ReadLine();
        }
    }
}
