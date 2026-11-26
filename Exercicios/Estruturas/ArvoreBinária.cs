

namespace Exercicios.Algoritmos;

class No
{
    public int? valor { get; set; }

    public No? ponteiroEsquerdo { get; set; }

    public No? ponteiroDireito { get; set; }


    public No(int valor)
    {
        this.valor = valor;
        ponteiroEsquerdo = null;
        ponteiroDireito = null;

    }
}

class ArvoreBinaria
{
    No? Raiz = null;

    public void InserirNodulo(int NovoValor)
    {
        No? NovoNo = new No(NovoValor);
        if (Raiz == null)
        {
            Raiz = NovoNo;

        }

        else
        {
            No? atual = Raiz;

            while (true)
            {

                if (NovoNo.valor > atual.valor)
                {
                    if (atual.ponteiroDireito == null)
                    {
                        atual.ponteiroDireito = NovoNo;
                        return;
                    }

                    else
                    {

                        atual = atual.ponteiroDireito;
                    }



                }
                else
                {
                    if (atual.ponteiroEsquerdo == null)
                    {
                        atual.ponteiroEsquerdo = NovoNo;
                        return;
                    }
                    else
                        atual = atual.ponteiroEsquerdo;


                }
            }
        }


    }

    public bool Buscar(int ValorDaBusca)
    {
        No? atual = Raiz;

        while (atual != null)
        {
            if (ValorDaBusca == atual.valor)
                return true;
            if (ValorDaBusca > atual.valor)
            {
                atual = atual.ponteiroDireito;


            }
            else
            {
                atual = atual.ponteiroEsquerdo;


            }
        }
        return false;


    }

    public void ImprimirEmOrdem()
    {
        ImprimirRecursivo(Raiz);
    }

    private void ImprimirRecursivo(No? atual)
    {
        if (atual == null)
            return;
        else
        {
            ImprimirRecursivo(atual.ponteiroEsquerdo);
            Console.WriteLine($"{atual.valor}");
            ImprimirRecursivo(atual.ponteiroDireito);
        }
    }


    public void RemoverNó(int valor)
    {
        No? atual = Raiz;
        No? pai = null;

        while (atual != null)
        {
            if (atual.valor == valor)
                break;
            if (valor > atual.valor)
            {
                pai = atual;
                atual = atual.ponteiroDireito;

            }

            else
            {
                pai = atual;
                atual = atual.ponteiroEsquerdo;
            }


        }
        if (atual == null) { return; }

        if (atual.ponteiroEsquerdo == null || atual.ponteiroDireito == null)
        {
            No? substituto;
            if (atual.ponteiroEsquerdo != null)

                substituto = atual.ponteiroEsquerdo;


            else
                substituto = atual.ponteiroDireito;


            if (pai == null)
            {
                Raiz = substituto;
            }
            else if (pai.ponteiroEsquerdo == atual)
            {
                pai.ponteiroEsquerdo = substituto;
            }
            else
            {
                pai.ponteiroDireito = substituto;
            }
        }
        else
        {
            No? PaiSucessor = atual;
            No? Sucessor = atual.ponteiroDireito;

            while (Sucessor.ponteiroEsquerdo != null)
            {
                PaiSucessor = Sucessor;
                Sucessor = Sucessor.ponteiroEsquerdo;

            }
            atual.valor = Sucessor.valor;

            if (PaiSucessor == atual)
                PaiSucessor.ponteiroDireito = Sucessor.ponteiroDireito;
            else
                PaiSucessor.ponteiroEsquerdo = Sucessor.ponteiroDireito;

        }
    }

}
