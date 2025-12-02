using System.Reflection.Metadata.Ecma335;

namespace CrudApi_2026.Entitis
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }

        public String NombreCompleto { get; set; }

        public double Sueldo { get; set; }

        public int IdPerfil { get; set; }

        public virtual Perfil PerfilReferencia{ get; set; }
    }
}
