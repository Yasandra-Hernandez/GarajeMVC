namespace GarajeMVC.Models
{
    public class Auto
    {

        // atributos públicos
        public int numeroAuto { get; set; }
        public string marca { get; set; }
        public string placa { get; set; }

        // constructor para inicializar todos los atributos
        public Auto(int numeroAuto, string marca, string placa)
        {
            this.numeroAuto = numeroAuto;
            this.marca = marca;
            this.placa = placa;
        }


    }
}
