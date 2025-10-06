namespace NoSaveStydy;

public class Estudo
{
    public static void Main(string[] args)
    {
        Estudo estudo = new Estudo();

        int valor = 444;
        int[] meuarray = { 33, 4, 91, 24, 75, 78, 55, 22, 19, 119 };
        Array.Sort(meuarray);
        for (int i = 0; i < meuarray.Length; i++)
        {
            Console.Write($"[{meuarray[i]}]  ");

        }
        Console.WriteLine();
        estudo.EncontrarItem(meuarray, valor);
    }

    public void EncontrarItem(int[] arr, int valor)
    {

        int tamanho = arr.Length - 1; // 9
        Console.WriteLine($"Tamanho: {tamanho}");
        int inicio = 0;




        while (inicio <= tamanho)
        {
            //0 + 9 = 9;
            int metade = (inicio + tamanho) / 2; // 4
            Console.WriteLine($"Valor: {valor}\nMetade: {metade}\nValor da metade: {arr[metade]}");
            Console.WriteLine(inicio);

            try
            {
                if (valor == arr[metade] || valor == arr[inicio])
                {
                    Console.WriteLine($"Encontramos o {valor} na posição {metade}");
                    inicio = tamanho;
                    break;
                }
                else if (valor >= arr[metade])
                {
                    Console.WriteLine($"Nosso valor: {valor} é maior que {arr[metade]}\nExecutando" +
                        $"a busca ajustada");
                    inicio = metade + 1;


                    Console.WriteLine($"Novo valor do Inicio ajustado para {inicio}, " +
                        $"indice da Inicio : {arr[inicio]}");

                    Console.WriteLine($"Novo valor da metade ajustado para {metade}, " +
                        $"indice da metade : {arr[metade]}");
                }
                else
                {
                    tamanho = metade - 1;

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"O valor {valor} não foi encontrado no array.");
                Console.WriteLine(ex);
            }
        }

    }


}
