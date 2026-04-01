using System;
using System.Collections.Generic;
using System.Text;

namespace projeto.ies
{
    internal class Janela
    {
        public String cor;
        public String material;
        public String tipoDeAbertura;
        public int largura;
        public int altura;
        

        public void mostrarInformacoes()
        {
            Console.WriteLine($"A cor da janela é {cor}, feita de {material},que possui o tipo de abertura {tipoDeAbertura}," +
                $"suas dimensoes sao {largura} de largura por {altura} de altura");
        }
    }
        
}
