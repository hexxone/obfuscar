namespace ObfuscarTests
{
    public class MyAttribute : System.Attribute {}
    public class ComplexRenaming
    {
        public void SimpleMethod(int param1, string param2)
        {
            int local1 = param1;
            string local2 = param2;
            System.Console.WriteLine(local1 + local2);
        }

        public void GenericMethod<T1, T2>(T1 p1, T2 p2)
        {
            T1 l1 = p1;
            T2 l2 = p2;
            System.Console.WriteLine(l1.ToString() + l2.ToString());
        }

        public void OverloadedMethod(int p1) { int l1 = p1; }
        public void OverloadedMethod(string p1) { string l1 = p1; }

        public void MethodWithAttribute([MyAttribute] int p1)
        {
             int l1 = p1;
        }
    }
}
