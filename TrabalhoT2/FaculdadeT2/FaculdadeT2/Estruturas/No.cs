namespace FaculdadeT2.Estruturas
{
    public class No<T>
    {
        public T Dado { get; set; }

        public No<T>? Proximo { get; set; }

        public No(T dado)
        {
            Dado = dado;
            Proximo = null;
        }
    }
}