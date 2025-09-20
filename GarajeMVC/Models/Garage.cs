namespace GarajeMVC.Models
{
    public class Garage
    {

        public int numeroGaraje { get; set; }
        public string descripcion { get; set; }
        public int capacidad { get; set; }
        public int espaciosOcupados { get; set; }

        public List<Auto> autos { get; set; }


        // constructor para inicializar todos los atributos
        public Garage(int numeroGaraje, string descripcion, int capacidad, int espaciosOcupados)
        {
            this.numeroGaraje = numeroGaraje;
            this.descripcion = descripcion;
            this.capacidad = capacidad;
            this.espaciosOcupados = espaciosOcupados;
            this.autos = new List<Auto>();
        }


        // método para ingresar un auto al garaje
        public void ingresarAuto(Auto auto)
        {
            this.autos.Add(auto);
        }

        // método para obtener la lista de autos

        public List<Auto> getAutos()
        {
            return this.autos;
        }

        // Método para obtener la descripción del garaje
        public string getDescripcion()
        {
            return this.descripcion;
        }



    }
}
