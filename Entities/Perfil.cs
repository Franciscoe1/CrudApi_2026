namespace CrudApi_2026.Entitis
{
    public class Perfil
    {

        public int idPerfil { get; set; }

        public String Nombre { get; set; }

        public virtual ICollection <Empleado> EmpleadosReferencia { get; set; }
    }
}
