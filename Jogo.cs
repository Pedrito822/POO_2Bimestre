namespace POO
{
    internal class Jogo
    {
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public string Desenvolvedora { get; set; }
        public int Ano { get; set; }
        public string NomeImagem { get; set; }

        public Jogo(string titulo, string genero, string dev, int ano, string img)
        {
            Titulo = titulo;
            Genero = genero;
            Desenvolvedora = dev;
            Ano = ano;
            NomeImagem = img;
        }
    }
}