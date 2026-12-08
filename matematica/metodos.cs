namespace Calculadora;

public static class Metodo
{
    public static int Somar(int numero1, string tipo, int numero2)
    {
        switch (tipo)
        {
            case "+":
            return numero1 + numero2;
            case "-":
            return numero1 - numero2;
            case "/":
            if (numero1 < 1)
                {
                    return 0;
                    throw new DivideByZeroException("Não é possível dividir por zero.");      
                }
            return numero1 / numero2;
            case "*":
            return numero1 * numero2;
            case "%":
            return numero1 % numero2;
            default:
            throw new ArgumentException("Tipo incorreto de soma.");
        }
    }
}