
namespace CrudApi.Models{
    public class InfoPessoa
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataDeNascimento { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public string Profissao { get; set; } = string.Empty;
    }
}