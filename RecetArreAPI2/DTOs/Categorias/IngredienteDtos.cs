namespace RecetArreAPI2.DTOs.Categorias
{
    public class IngredienteDtos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public string Descripcion { get; set; }
        public DateTime CreadoUtc { get; set; }
    }

    public class IngredienteCreacionDto
    {
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public string? Descripcion { get; set; }

    }

    public class IngredienteModificacionDto
    {
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public string? Descripcion { get; set; }
    }
}