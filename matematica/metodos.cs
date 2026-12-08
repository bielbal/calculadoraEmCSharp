namespace Calculadora;

public static class Metodos
{
    public static int Adicao(int n1, int n2)
    {
        return n1 + n2;
    }
    
    public static int Subtrair(int n1, int n2)
    {
        return n1 - n2;
    }

    public static int Dividir(int n1, int n2)
    {
        if (n2 == 0)
        {
            throw new DivideByZeroException($"Não é possivel dividir por 0.");
        }

        return n1 / n2;
    }

    public static int Multiplicar(int n1, int n2)
    {
        return n1 * n2;
    }

    public static int Proporcao(int n1, int n2)
    {
        return n1 % n2;
    }

    /*int Potencia(int n1, int n2)
    {
        for (int i = 1; i < n2; i++)
        {
            
        }
        return 0;
    }*/
}