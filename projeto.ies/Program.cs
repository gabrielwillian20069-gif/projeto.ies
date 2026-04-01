using projeto.ies;

internal class Program
{
    private static void Main(string[] args)
    {
     Janela janelaDaSala;    //identificadores das Janelas
     Janela janelaDaCozinha; 

     janelaDaSala = new Janela(); //instanciando a Janela Da Sala
     janelaDaCozinha = new Janela(); //instanciando a Janela Da Cozinha


     janelaDaSala.cor = "Branca";
     janelaDaSala.material = "madeira";
     janelaDaSala.tipoDeAbertura = "de correr";
     janelaDaSala.largura = 3 ;
     janelaDaSala.altura = 2 ;

     janelaDaCozinha.cor = "Preta";
     janelaDaCozinha.material = "metal";
     janelaDaCozinha.tipoDeAbertura = "lateral";
     janelaDaCozinha.largura = 4 ;
     janelaDaCozinha.altura = 4 ;

     janelaDaSala.mostrarInformacoes();
     janelaDaCozinha.mostrarInformacoes(); 
    }
}

