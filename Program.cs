namespace class0519_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 建立 Person 實例（實作了 IName, IGuild, ISchool）
            Person p1 = new Person("AAA", "Guild", "ISchool");
            Console.WriteLine(p1.name);
            Console.WriteLine(p1.guild);
            Console.WriteLine(p1.school);
            // 透過 IName 介面呼叫 GetName 方法
            IName n1 = p1;
            Console.WriteLine(n1.GetName("CCC"));
            Console.WriteLine(n1.GetGuild("EEE"));
            Console.WriteLine(n1.GetSchool("FFF"));

            IGuild g1 = p1;
            Console.WriteLine(g1.GetGuild("New Guild"));

            ISchool s1 = p1;
            Console.WriteLine(s1.GetSchool("New School"));
        }
    }
}
