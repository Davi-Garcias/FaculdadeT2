namespace FaculdadeT2.Estruturas
{
    public class ListaEncadeada<T>
    {
        public No<T>? Inicio { get; private set; }

        public void Inserir(T dado)
        {
            No<T> novo = new No<T>(dado);

            if (Inicio == null)
            {
                Inicio = novo;
                return;
            }

            No<T> atual = Inicio;

            while (atual.Proximo != null)
            {
                atual = atual.Proximo;
            }

            atual.Proximo = novo;
        }

        public No<T> ObterInicio()
        {
            return Inicio;
        }
    }
}