using System;

namespace ProjetoProgramacaoVisual
{
    //A primeira letra da classe é maiúscula (CamelCase).
    class Carro
    {
        //Atributos encapsulados utilizando Getters e Setters (Propriedades).
        //Internamente o C# gera o armazenamento para essas propriedades públicas.
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Cor { get; set; }
        public double Preco { get; set; } // [4, 5] Variável global da classe.
        public int CapacidadeTanque { get; set; } // [6] Adicionado para o cálculo de Km.
        public int KmPorLitro { get; set; } // [6] Adicionado para o cálculo de Km.

        private int _km; //Atributo privado para controle de lógica no Set.
        public int Km
        {
            get { return _km; }
            set
            {
                //Requisito: Apenas veículos de 0 a 20.000 km são aceitos.
                if (value >= 0 && value <= 20000)
                {
                    _km = value;
                }
                else
                {
                    //Se a km for inválida, o sistema é abandonado.
                    Console.WriteLine("Kilometragem fora do limite permitido (0-20.000).");
                    Environment.Exit(0);
                }
            }
        }

        //Construtor Padrão: Deve ser declarado explicitamente se houver outro construtor.
        public Carro() { }

        //Construtor com parâmetro: Finalidade primária de inicializar atributos.
        public Carro(int km)
        {
            //O uso de 'this' refere-se a este objeto/instância.
            this.Km = km; 
        }

        //Método para calcular a autonomia com tanque cheio.
        public int CalcularKm()
        {
            //Substitui números fixos pelos atributos do objeto.
            return CapacidadeTanque * KmPorLitro;
        }

        //SOBRECARGA DE MÉTODOS: assinaturas diferentes para o mesmo nome.
        
        //v1 Desconto apenas do vendedor (máximo 4%).
        public double CalcularDesconto(double percentualVendedor)
        {
            //Regra de negócio: entre 0% e 4%.
            if (percentualVendedor < 0) percentualVendedor = 0;
            if (percentualVendedor > 4) percentualVendedor = 4;
            
            return Preco * (percentualVendedor / 100);
        }

        //v2 Desconto do vendedor + desconto do gerente (máximo 2%).
        public double CalcularDesconto(double percentualVendedor, double percentualGerente)
        {
            //Requisito: Gerente pode adicionar até 2% de desconto.
            if (percentualVendedor < 0) percentualVendedor = 0;
            if (percentualVendedor > 4) percentualVendedor = 4;
            if (percentualGerente < 0) percentualGerente = 0;
            if (percentualGerente > 2) percentualGerente = 2;

            return Preco * ((percentualVendedor + percentualGerente) / 100);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //Instanciação de um novo objeto da classe Carro.
            //Criando o objeto e passando a KM inicial pelo construtor.
            Carro novoCarro = new Carro(15560);

            //Atribuição de valores através das propriedades (setters).
            novoCarro.Marca = "VW";
            novoCarro.Modelo = "Fox";
            novoCarro.Cor = "Azul";
            novoCarro.Preco = 40000;
            novoCarro.CapacidadeTanque = 50; 
            novoCarro.KmPorLitro = 12;

            //Exibição de resultados no Console.
            Console.WriteLine($"Veículo: {novoCarro.Marca} {novoCarro.Modelo}");
            Console.WriteLine($"Kilometragem Atual: {novoCarro.Km}");
            
            //Chamada do método de cálculo de autonomia.
            Console.WriteLine($"Autonomia com tanque cheio: {novoCarro.CalcularKm()} km");

            //Teste de sobrecarga de métodos de desconto.
            double descVendedor = novoCarro.CalcularDesconto(2.5);
            double descTotal = novoCarro.CalcularDesconto(2.5, 2.0);

            Console.WriteLine($"Desconto Vendedor (2.5%): R$ {descVendedor}");
            Console.WriteLine($"Desconto Total (Vendedor 2.5% + Gerente 2%): R$ {descTotal}");
            
            //Mantém a tela aberta para ver o resultado.
            Console.ReadLine();
        }
    }
}